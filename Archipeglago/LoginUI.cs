using System;
using Archipelago.MultiClient.Net;

namespace Archipeglago;

public class LoginUI {
	private Action onComplete;

	public LoginUI(Action onComplete) {
		this.onComplete = onComplete;
	}

	public void Start() {
		// No UI yet, just some hardcoded testing details
		Plugin.Logger.LogInfo("Connecting to AP...");

		var res = Archipelago.Instance.Connect("localhost:38281", "testuser", null);

		if (res is LoginSuccessful success) {
			Plugin.Logger.LogInfo("Connection successful!");
		} else if (res is LoginFailure failure) {
			Plugin.Logger.LogInfo("Connection failed!");
			foreach (var i in failure.ErrorCodes) {
				Plugin.Logger.LogInfo($"Code: {i}");
			}
			foreach (var i in failure.Errors) {
				Plugin.Logger.LogInfo($"Message: {i}");
			}
		}

		onComplete();
	}
}
