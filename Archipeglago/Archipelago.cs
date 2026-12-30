using System;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.MessageLog.Messages;
using Archipelago.MultiClient.Net.Models;
using Newtonsoft.Json.Linq;

namespace Archipeglago;

public class Archipelago {
	public const string GAME_NAME = "Peglin";
	public const string UUID = "244eecbc-e0e2-4748-b8d8-322b9b1a59e2";
	public readonly Version AP_VER = new Version(0, 6, 8);

	private static Archipelago _instance = null;
	public static Archipelago Instance {
		get {
			if (_instance == null)
				_instance = new Archipelago();
			return _instance;
		}
	}

	public ArchipelagoSession session = null;
	public Options options = null;
	public State state = null;

	public LoginResult Connect(string host, string name, string password) {
		LoginResult res;
		try {
			session = ArchipelagoSessionFactory.CreateSession(host);
#if DEBUG
			session.Socket.PacketsSent += OnPacketSent;
			session.Socket.PacketReceived += OnPacketReceived;
#endif
			session.MessageLog.OnMessageReceived += OnMessageReceived;

			res = session.TryConnectAndLogin(
				GAME_NAME,
				name,
				ItemsHandlingFlags.AllItems,
				AP_VER,
				[],
				UUID,
				password,
				true
			);
		} catch (Exception e) {
			res = new LoginFailure(e.GetBaseException().Message);
		}

		if (res.Successful) {
			var optionData = (res as LoginSuccessful).SlotData["options"] as JObject;
			options = optionData.ToObject<Options>();
			state = session.DataStorage[Scope.Slot, "state"].To<State>() ?? new State();
		} else {
			session = null;
			options = null;
			state = null;
		}

		return res;
	}

	public void Disconnect() {
		if (session != null) {
			session.Socket.DisconnectAsync();
		}

		session = null;
		options = null;
		state = null;
	}

	private void OnPacketSent(ArchipelagoPacketBase[] packets) {
		foreach (var packet in packets) {
			// This field isn't often already set for outgoing packets
			var json = packet.ToJObject() ?? JObject.FromObject(packet);
			Plugin.Logger.LogDebug($"TX: {json.ToString(0, [])}");
		}
	}
	private void OnPacketReceived(ArchipelagoPacketBase packet) {
		// This seems to always be set for incoming packets, but check anyway
		var json = packet.ToJObject() ?? JObject.FromObject(packet);
		Plugin.Logger.LogDebug($"RX: {json.ToString(0, [])}");
	}

	public void Save() {
		if (session == null)
			return;

		session.DataStorage[Scope.Slot, "state"] = JObject.FromObject(state);
	}

	public ItemType? ItemPump() {
		if (session == null)
			return null;

		while (state.itemIndexRun < session.Items.Index) {
			var item = session.Items.AllItemsReceived[state.itemIndexRun];
			state.itemIndexRun++;

			bool shouldReturn = false;
			if (state.itemIndexRun < state.itemIndex) {
				// If we're re-running through old items at the start of a new run
				// then only include "progression" or "useful" items
				// no filler or traps
				shouldReturn = (item.Flags & (ItemFlags.Advancement | ItemFlags.NeverExclude)) != 0;
			} else {
				shouldReturn = true;
				state.itemIndex = state.itemIndexRun;
			}

			if (shouldReturn) {
				Save();
				ItemToast(item, null);
				return (ItemType)item.ItemId;
			}
		}
		// Note: don't need to save here, even if itemIndexRun has changed
		// since if we end up loading an old value, it'll just end up skipping past
		// all those filler items again anyway
		return null;
	}

	private void OnMessageReceived(LogMessage message) {
		if (message is ItemSendLogMessage itemsend) {
			// Show toast if this is an item we're sending to someone else
			// (items we're sending to ourselves will show up as received-item toasts)
			if (itemsend.IsSenderTheActivePlayer && !itemsend.IsReceiverTheActivePlayer) {
				ItemToast(itemsend.Item, itemsend.Receiver);
			}
		}
	}

	/*
	public const string COLOUR_PROGRESSION = "#AF99EF"; // plum
	public const string COLOUR_USEFUL = "#6D8BE8"; // slateblue
	public const string COLOUR_FILLER = "#00EEEE"; // cyan
	public const string COLOUR_TRAP = "#FA8072"; // salmon
	*/
	// The official colours are intended for a dark background
	// make these colours darker for our light background
	public const string COLOUR_PROGRESSION = "#7C6CA9";
	public const string COLOUR_USEFUL = "#4D62A4";
	public const string COLOUR_FILLER = "#00A8A8";
	public const string COLOUR_TRAP = "#B15B51";

	private void ItemToast(ItemInfo item, PlayerInfo receiver) {
		string sprite, colour;
		if (item.Flags.HasFlag(ItemFlags.Advancement)) {
			sprite = Assets.SPRITE_PROGRESSION;
			colour = COLOUR_PROGRESSION;
		} else if (item.Flags.HasFlag(ItemFlags.NeverExclude)) {
			sprite = Assets.SPRITE_USEFUL;
			colour = COLOUR_USEFUL;
		} else if (item.Flags.HasFlag(ItemFlags.Trap)) {
			sprite = Assets.SPRITE_TRAP;
			colour = COLOUR_TRAP;
		} else {
			sprite = Assets.SPRITE_AP;
			colour = COLOUR_FILLER;
		}

		string message;
		if (receiver != null) {
			message = $"Sent <color={colour}>{item.ItemDisplayName}</color> to {receiver.Name} {sprite}";
		} else if (item.Player == session.Players.ActivePlayer) {
			message = $"{sprite} Found <color={colour}>{item.ItemDisplayName}</color>!";
		} else {
			message = $"{sprite} Received <color={colour}>{item.ItemDisplayName}</color> from {item.Player.Name}";
		}
		ToastUI.ShowThreaded(message);
	}

	public void NewRun() {
		if (session == null)
			return;

		// Reset for a new run - all useful and progression items will be reprocessed
		Plugin.Logger.LogInfo("Resetting for a new run");
		state.itemIndexRun = 0;
		state.runComplete = false;
		Save();
	}
}
