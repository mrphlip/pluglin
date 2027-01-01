using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace Archipeglago;

public class UI {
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
}
