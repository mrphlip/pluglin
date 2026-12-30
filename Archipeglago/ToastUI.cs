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
		var panel = new GameObject(
			"ArchipelagoToast",
			typeof(RectTransform),
			typeof(ToastUI),
			typeof(Canvas)
		);
		var newobj = panel.GetComponent<ToastUI>();

		float width = Assets.TOASTBG.rect.width * BGIMGSCALE;
		float height = Assets.TOASTBG.rect.height * BGIMGSCALE;

		var cam = Camera.main;

		var transform = panel.GetComponent<RectTransform>();
		transform.SetParent(cam.transform, false);
		transform.sizeDelta = new Vector2(width, height);
		// Figure out location and scaling factors based off camera settings
		// so that it ends up in the same position/size on screen
		float viewheight = cam.orthographic ? cam.orthographicSize : Mathf.Tan(Mathf.Deg2Rad * (90 - cam.fieldOfView));
		transform.localScale = new Vector3(viewheight, viewheight, viewheight);
		newobj.onscreenPos = -viewheight + height * viewheight / 2;
		newobj.offscreenPos = -viewheight - height * viewheight / 2;
		transform.localPosition = new Vector3(0, newobj.offscreenPos, 1);

		var canvas = panel.GetComponent<Canvas>();
		canvas.sortingLayerName = "UI Overlay";

		var bg = new GameObject(
			"ArchipelagoToastBackground",
			typeof(RectTransform),
			typeof(Image)
		);

		var bgtransform = bg.GetComponent<RectTransform>();
		bgtransform.SetParent(transform, false);
		bgtransform.localPosition = Vector3.zero;
		bgtransform.sizeDelta = new Vector2(
			Assets.TOASTBG.rect.width, Assets.TOASTBG.rect.height
		);
		bgtransform.localScale = new Vector3(BGIMGSCALE, BGIMGSCALE, BGIMGSCALE);

		var bgimg = bg.GetComponent<Image>();
		bgimg.sprite = Assets.TOASTBG;
		bgimg.pixelsPerUnitMultiplier = 1;
		bgimg.type = Image.Type.Simple;
		bgimg.color = Color.white;

		var textmesh = new GameObject(
			"ArchipelagoToastText",
			typeof(RectTransform),
			typeof(TextMeshProUGUI)
		);
		var texttransform = textmesh.GetComponent<RectTransform>();
		texttransform.SetParent(transform, false);
		texttransform.localPosition = Vector3.zero;
		texttransform.sizeDelta = new Vector2(width / TEXTSCALE, height / TEXTSCALE);
		texttransform.localScale = new Vector3(TEXTSCALE, TEXTSCALE, TEXTSCALE);

		var text = newobj.text = textmesh.GetComponent<TextMeshProUGUI>();
		text.text = $"{Assets.SPRITE_AP} Placeholder";
		text.alignment = TextAlignmentOptions.Midline;
		text.color = Color.black;
		text.enableAutoSizing = true;
		text.enableKerning = true;
		text.enableWordWrapping = false;
		text.margin = new Vector4(TEXTMARGIN_H, TEXTMARGIN_V, TEXTMARGIN_H, TEXTMARGIN_V);
		text.fontSize = FONTSIZE;
		text.fontSizeMax = FONTSIZE;
		text.fontSizeMin = FONTSIZE / 2;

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
