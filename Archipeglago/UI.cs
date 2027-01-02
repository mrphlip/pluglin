using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using Rewired.Integration.UnityUI;

namespace Archipeglago;

public class UIKit {
	public static GameObject CreateObject(string name, GameObject parent, float width, float height) {
		var obj = new GameObject(name, typeof(RectTransform));
		var transform = obj.GetComponent<RectTransform>();
		if (parent != null) {
			transform.SetParent(parent.transform, false);
		}
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		transform.sizeDelta = new Vector2(width, height);
		return obj;
	}

	public static GameObject CreateImage(string name, GameObject parent, Sprite sprite) {
		var obj = CreateObject(name, parent, sprite.rect.width, sprite.rect.height);
		var img = obj.AddComponent<Image>();
		img.sprite = sprite;
		img.pixelsPerUnitMultiplier = 1;
		img.type = Image.Type.Simple;
		img.color = Color.white;
		return obj;
	}

	public static GameObject CreateImage(string name, GameObject parent, Sprite sprite, float width, float height) {
		var obj = CreateImage(name, parent, sprite);
		obj.transform.localScale = new Vector3(width / sprite.rect.width, height / sprite.rect.height, 1);
		return obj;
	}

	public static readonly Color COLOR_OK = new Color(0.2078f, 0.5686f, 0.3373f, 1f);
	public static readonly Color COLOR_CANCEL = new Color(0.783f, 0.3049f, 0.2992f, 1f);

	public static GameObject CreateButton(
		string name, GameObject parent, string label, float width, float height,
		Color color
	) {
		var obj = CreateImage(name, parent, Assets.BUTTONBG);
		obj.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);
		var img = obj.GetComponent<Image>();
		img.type = Image.Type.Sliced;
		img.color = color;

		obj.AddComponent<UI.ButtonHandleHover>();
		var button = obj.AddComponent<Button>();
		var btnHandler = obj.AddComponent<PeglinUI.UIUtils.ButtonDownUpHandler>();
		button.transition = Selectable.Transition.SpriteSwap;
		button.spriteState = new SpriteState() { pressedSprite = Assets.BUTTONPRESSBG };

		var text = CreateText(name + "Label", obj, label, width, height, TextAlignmentOptions.Midline, 20, 20);
		var textHandler = text.AddComponent<PeglinUI.TextReactToButtonPressDepress>();
		if (btnHandler.onPointerDown == null) btnHandler.onPointerDown = new UnityEvent();
		if (btnHandler.onPointerUp == null) btnHandler.onPointerUp = new UnityEvent();
		btnHandler.onPointerDown.AddListener(textHandler.Press);
		btnHandler.onPointerUp.AddListener(textHandler.Depress);

		return obj;
	}

	public static GameObject CreateText(
		string name, GameObject parent, string label, float width, float height,
		TextAlignmentOptions align, float fontSizeMin, float fontSizeMax
	) {
		var obj = CreateObject(name, parent, width, height);
		var text = obj.AddComponent<TextMeshProUGUI>();
		text.text = label;
		text.alignment = align;
		text.color = Color.black;
		text.enableAutoSizing = true;
		text.enableKerning = true;
		text.enableWordWrapping = false;
		text.fontSize = fontSizeMax;
		text.fontSizeMax = fontSizeMax;
		text.fontSizeMin = fontSizeMin;
		return obj;
	}

	public static GameObject CreateTextField(
		string name, GameObject parent, string initval, float width, float height,
		TextAlignmentOptions align, float fontSizeMin, float fontSizeMax, float padding
	) {
		var bg = CreateImage(name, parent, Assets.TEXTFIELDBG);
		bg.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);
		bg.GetComponent<Image>().type = Image.Type.Sliced;

		var txt = CreateText(name + "Text", bg, initval, width-padding*2, height-padding*2, align, fontSizeMin, fontSizeMax);

		//var inp = bg.AddComponent<RewiredInputField>();
		var inp = bg.AddComponent<TMP_InputField>();
		inp.text = initval;
		inp.textViewport = bg.GetComponent<RectTransform>();
		inp.textComponent = txt.GetComponent<TextMeshProUGUI>();
		inp.fontAsset = inp.textComponent.font;
		inp.richText = false;
		inp.textComponent.richText = false;

		// ensure OnEnable is called for the text input _after_ it's been configured
		// as it does some more setup
		inp.enabled = false;
		inp.enabled = true;

		return bg;
	}
}
