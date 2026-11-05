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

	public LoginResult Connect(string host, string name, string password) {
		LoginResult res;
		try {
			session = ArchipelagoSessionFactory.CreateSession(host);
			res = session.TryConnectAndLogin(
				GAME_NAME,
				name,
				ItemsHandlingFlags.NoItems,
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
}
