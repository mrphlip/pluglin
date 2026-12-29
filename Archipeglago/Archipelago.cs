using System;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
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
				return (ItemType)item.ItemId;
			}
		}
		// Note: don't need to save here, even if itemIndexRun has changed
		// since if we end up loading an old value, it'll just end up skipping past
		// all those filler items again anyway
		return null;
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
