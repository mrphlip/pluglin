using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace Archipeglago;

public class ToastUI : MonoBehaviour {
	public const float BGIMGSCALE = 0.005f;
	public const float TEXTSCALE = 0.005f;
	public const float TEXTMARGIN_H = 5f;
	public const float TEXTMARGIN_V = 1f;
	public const int FONTSIZE = 16;

	public const float ANIMTIME = 0.3f;
	public const float WAITTIME = 2f;

	internal float onscreenPos, offscreenPos;
	internal TextMeshProUGUI text;
	internal enum State { INACTIVE = 0, ENTERING, ACTIVE, LEAVING }
	internal State state = State.INACTIVE;
	internal float stateStart;
	internal Queue<string> messageQueue = new();

	private static ToastUI _instance = null;
	public static ToastUI Instance {
		get {
			// In Unity's infinite wisdom, checking "== null" will check both
			// if we haven't built the UI yet, _or_ if it's been destroyed
			// eg because of a scene transition
			if (_instance == null)
				_instance = BuildUI();
			return _instance;
		}
	}

	private static ToastUI BuildUI() {
		var cam = Camera.main;

		float width = Assets.TOASTBG.rect.width * BGIMGSCALE;
		float height = Assets.TOASTBG.rect.height * BGIMGSCALE;
		var panel = UI.CreateObject("ArchipelagoToast", cam.gameObject, width, height);
		var newobj = panel.AddComponent<ToastUI>();
		var canvas = panel.AddComponent<Canvas>();
		canvas.sortingLayerName = "UI Overlay";

		// Figure out location and scaling factors based off camera settings
		// so that it ends up in the same position/size on screen
		// With this calculation, a point at [0, -viewheight, 1] would be right at the bottom of screen
		float viewheight = cam.orthographic ? cam.orthographicSize : Mathf.Tan(Mathf.Deg2Rad * (90 - cam.fieldOfView));
		panel.transform.localScale = new Vector3(viewheight, viewheight, viewheight);
		newobj.onscreenPos = -viewheight + height * viewheight / 2;
		newobj.offscreenPos = -viewheight - height * viewheight / 2;
		panel.transform.localPosition = new Vector3(0, newobj.offscreenPos, 1);

		var bg = UI.CreateImage("ArchipelagoToastBackground", panel, Assets.TOASTBG);
		bg.transform.localScale = new Vector3(BGIMGSCALE, BGIMGSCALE, BGIMGSCALE);

		var textmesh = UI.CreateText(
			"ArchipelagoToastText", panel, "", width / TEXTSCALE, height / TEXTSCALE,
			TextAlignmentOptions.Midline, FONTSIZE/2, FONTSIZE
		);
		textmesh.transform.localScale = new Vector3(TEXTSCALE, TEXTSCALE, TEXTSCALE);
		newobj.text = textmesh.GetComponent<TextMeshProUGUI>();
		newobj.text.margin = new Vector4(TEXTMARGIN_H, TEXTMARGIN_V, TEXTMARGIN_H, TEXTMARGIN_V);

		return newobj;
	}

	public static void ShowThreaded(string message) {
		// Convenience method for when we're responding to something off the main thread
		// eg from the Archipelago socket, which is read in a background thread

		// This is a static method and access `Instance` in the callback too, so that
		// even BuildUI is called in the main thread
		BepInEx.ThreadingHelper.Instance.StartSyncInvoke(() => Instance.Show(message));
	}

	public void Show(string message) {
		switch (state) {
			case State.INACTIVE:
				text.text = message;
				SetState(State.ENTERING);
				break;
			case State.ENTERING:
			case State.ACTIVE:
				messageQueue.Enqueue(message);
				break;
			case State.LEAVING:
				text.text = message;
				SetState(State.ACTIVE);
				break;
		}
	}

	internal void SetState(State newstate) {
		state = newstate;
		stateStart = Time.unscaledTime;
		gameObject.SetActive(newstate != State.INACTIVE);
	}

	void Update() {
		float newpos; // 0 = fully onscreen, 1 = fully offscreen
		float stateTime = Time.unscaledTime - stateStart;
		switch (state) {
			case State.ENTERING:
				stateTime = 1 - stateTime/ANIMTIME;
				if (stateTime <= 0) {
					SetState(State.ACTIVE);
					newpos = 0;
				} else {
					newpos = stateTime * stateTime;
				}
				break;
			case State.ACTIVE:
				if (stateTime >= WAITTIME) {
					string nextmessage;
					if (messageQueue.TryDequeue(out nextmessage)) {
						text.text = nextmessage;
						SetState(State.ACTIVE); // reset timer
					} else {
						SetState(State.LEAVING);
					}
				}
				newpos = 0;
				break;
			case State.LEAVING:
				stateTime = stateTime/ANIMTIME;
				if (stateTime >= 1) {
					SetState(State.INACTIVE);
					newpos = 1;
				} else {
					newpos = stateTime * stateTime;
				}
				break;
			case State.INACTIVE:
			default:
				gameObject.SetActive(false);
				newpos = 1;
				break;
		}
		transform.localPosition = new Vector3(0, Mathf.Lerp(onscreenPos, offscreenPos, newpos), 1);
	}
}
