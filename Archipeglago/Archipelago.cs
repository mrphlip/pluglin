using System;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;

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

	public int itemIndex = 0;
	public int itemIndexRun = 0;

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
				false
			);
		} catch (Exception e) {
			res = new LoginFailure(e.GetBaseException().Message);
		}

		if (!res.Successful)
			session = null;

		return res;
	}

	private void OnPacketSent(ArchipelagoPacketBase[] packets) {
		foreach (var packet in packets) {
			Plugin.Logger.LogDebug($"TX: {packet.ToJObject().ToString(0, [])}");
		}
	}
	private void OnPacketReceived(ArchipelagoPacketBase packet) {
		Plugin.Logger.LogDebug($"RX: {packet.ToJObject().ToString(0, [])}");
	}

	public ItemType? ItemPump() {
		if (session == null)
			return null;

		while (itemIndexRun < session.Items.Index) {
			var item = session.Items.AllItemsReceived[itemIndexRun];
			itemIndexRun++;

			bool shouldReturn = false;
			if (itemIndexRun < itemIndex) {
				// If we're re-running through old items at the start of a new run
				// then only include "progression" or "useful" items
				// no filler or traps
				shouldReturn = (item.Flags & (ItemFlags.Advancement | ItemFlags.NeverExclude)) != 0;
			} else {
				shouldReturn = true;
				itemIndex = itemIndexRun;
			}
			
			if (shouldReturn) {
				return (ItemType)item.ItemId;
			}
		}
		return null;
	}

	public void NewRun() {
		// Reset for a new run - all useful and progression items will be reprocessed
		itemIndexRun = 0;
	}
}
