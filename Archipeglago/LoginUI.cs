using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Archipelago.MultiClient.Net;

namespace Archipeglago;

[HarmonyPatch]
public class LoginUI : MonoBehaviour {
	public const float WIDTH = 200;
	public const float HEIGHT = 125;
	public static readonly Vector3 PANELPOS = new Vector3(120, -30, 0);
	public static readonly Vector3 PANELSCALE = new Vector3(2.0f/3.0f, 2.0f/3.0f, 1);
	public const float PADDING = 3;
	public const float COLUMNSPLIT = 0.35f;

	private static LoginUI _instance = null;
	public static LoginUI Instance => _instance;

	[HarmonyPatch(typeof(Loading.PeglinSceneLoader), "HideLoadingScreen")]
	[HarmonyPostfix]
	private static void HookSceneChange() {
		if (SceneManager.GetActiveScene().name == "MainMenu" && _instance == null) {
			_instance = BuildUI();
		}
	}

	private GameObject panel, loginPane, statusPane;
	private TMP_InputField fldHost, fldPort, fldName, fldPassword;
	private TMP_Text statusText;

	public static LoginUI BuildUI() {
		// find the main menu canvas
		var playButton = UnityEngine.Object.FindAnyObjectByType<PeglinUI.MainMenu.PlayButton>();
		GameObject menu = playButton._mainCanvasGroup.gameObject;

		// build our UI
		var panel = UIKit.CreateObject("APLogin", menu, WIDTH, HEIGHT);
		var newobj = panel.AddComponent<LoginUI>();
		panel.transform.localPosition = PANELPOS;
		panel.transform.localScale = PANELSCALE;
		newobj.panel = panel;

		var bg = UIKit.CreateImage("APLoginBackground", panel, Assets.LOGINBG, WIDTH, HEIGHT);

		float leftColWidth = (WIDTH - PADDING * 3) * COLUMNSPLIT;
		float rightColWidth = (WIDTH - PADDING * 3) * (1 - COLUMNSPLIT);
		float leftColPos = -WIDTH/2 + PADDING + leftColWidth/2;
		float rightColPos = WIDTH/2 - PADDING - rightColWidth/2;

		float rowHeight = (HEIGHT - PADDING * 6) / 5;
		float[] rowPos = new float[5];
		for (int i = 0; i < 5; i++) {
			rowPos[i] = HEIGHT/2 - PADDING*(i+1) - rowHeight*(i+0.5f);
		}

		var apIcon = UIKit.CreateImage("APLoginLogo", panel, Assets.ARCHIPELAGO, rowHeight, rowHeight);
		apIcon.transform.localPosition = new Vector3(-WIDTH/2 + PADDING + rowHeight/2, rowPos[4], 0);

		// Build pane for all the login controls, so we can hide them all in one step
		var loginPane = UIKit.CreateObject("APLoginForm", panel, WIDTH, HEIGHT);
		newobj.loginPane = loginPane;

		TMP_InputField MakeRow(int i, string label, string initval) {
			var lbl = UIKit.CreateText(
				$"APLoginLabel{label}", loginPane, label, leftColWidth, rowHeight, TextAlignmentOptions.CaplineRight, 10, 24);
			lbl.transform.localPosition = new Vector3(leftColPos, rowPos[i], 0);

			var input = UIKit.CreateTextField(
				$"APLoginInput{label}", loginPane, initval, rightColWidth, rowHeight, TextAlignmentOptions.CaplineLeft, 10, 24, PADDING);
			input.transform.localPosition = new Vector3(rightColPos, rowPos[i], 0);

			return input.GetComponent<TMP_InputField>();
		}
		newobj.fldHost = MakeRow(0, "Host", "archipelago.gg");
		newobj.fldPort = MakeRow(1, "Port", "38281");
		newobj.fldName = MakeRow(2, "Name", "testuser");
		newobj.fldPassword = MakeRow(3, "Password", "");

		newobj.fldHost.contentType = TMP_InputField.ContentType.Autocorrected;
		newobj.fldHost.keyboardType = TouchScreenKeyboardType.URL;
		// Use password-masked content type for the port number, as if there is
		// no room password (the default) then the port is effectively the password
		// Don't want, eg, streamers to accidentally show this right there on the main menu
		// (Thank you, Tunic AP mod for making me aware of this)
		//newobj.fldPort.contentType = TMP_InputField.ContentType.IntegerNumber;
		newobj.fldPort.contentType = TMP_InputField.ContentType.Pin;
		newobj.fldPort.characterValidation = TMP_InputField.CharacterValidation.Digit;
		newobj.fldName.contentType = TMP_InputField.ContentType.Autocorrected;
		newobj.fldPassword.contentType = TMP_InputField.ContentType.Password;

		var connectButton = UIKit.CreateButton("APLoginConnect", loginPane, "Connect", rightColWidth, rowHeight, UIKit.COLOR_OK);
		connectButton.transform.localPosition = new Vector3(rightColPos, rowPos[4], 0);

		// Build a second pane for controls to show once we're connected
		var statusPane = UIKit.CreateObject("APLoginStatus", panel, WIDTH, HEIGHT);
		newobj.statusPane = statusPane;
		statusPane.SetActive(false);

		var statusText = UIKit.CreateText(
			"APLoginStatusText", statusPane, "", WIDTH - PADDING*2, rowHeight*4 + PADDING*3,
			TextAlignmentOptions.Midline, 10, 24
		);
		statusText.transform.localPosition = new Vector3(0, (rowPos[1] + rowPos[2])/2, 0);
		newobj.statusText = statusText.GetComponent<TMP_Text>();

		var disconnectButton = UIKit.CreateButton("APLoginDisconnect", statusPane, "Disconnect", rightColWidth, rowHeight, UIKit.COLOR_CANCEL);
		disconnectButton.transform.localPosition = new Vector3(rightColPos, rowPos[4], 0);

		return newobj;
	}

	/*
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
	*/
}
