using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.TextCore;
using TMPro;

namespace Archipeglago;

public class Assets {
	public static readonly Texture2D ARCHIPELAGOES = MakeTexture(typeof(Assets).Assembly, "archipelago.png");
	public static readonly Sprite ARCHIPELAGO = MakeSprite(ARCHIPELAGOES, new Rect(0, 0, 16, 16));
	public static readonly Sprite USEFUL = MakeSprite(ARCHIPELAGOES, new Rect(16, 0, 16, 16));
	public static readonly Sprite PROGRESSION = MakeSprite(ARCHIPELAGOES, new Rect(32, 0, 16, 16));
	public static readonly Sprite TRAP = MakeSprite(ARCHIPELAGOES, new Rect(48, 0, 16, 16));
	public static readonly Sprite TOASTBG = MakeSprite(typeof(Assets).Assembly, "toast.png");
	public static readonly Sprite LOGINBG = MakeSprite(typeof(Assets).Assembly, "loginpane.png");
	public static readonly Sprite TEXTFIELDBG = MakeSprite(typeof(Assets).Assembly, "textfield.png", new Vector4(4, 4, 4, 4));
	public static readonly Sprite BUTTONBG = MakeSprite(typeof(Assets).Assembly, "button.png", new Vector4(2, 4, 2, 4));
	public static readonly Sprite BUTTONPRESSBG = MakeSprite(typeof(Assets).Assembly, "buttonpressed.png", new Vector4(2, 3, 2, 4));

	public const string SPRITE_AP = "<voffset=-0.2em><size=200%><sprite name=\"ARCHIPELAGO\"></size></voffset>";
	public const string SPRITE_USEFUL = "<voffset=-0.2em><size=200%><sprite name=\"ARCHIPELAGO_USEFUL\"></size></voffset>";
	public const string SPRITE_PROGRESSION = "<voffset=-0.2em><size=200%><sprite name=\"ARCHIPELAGO_PROGRESSION\"></size></voffset>";
	public const string SPRITE_TRAP = "<voffset=-0.2em><size=200%><sprite name=\"ARCHIPELAGO_TRAP\"></size></voffset>";

	public static byte[] GetAsset(Assembly assembly, string assetname) {
		string fullname = $"{assembly.GetName().Name}.assets.{assetname}";
		Stream datastream = assembly.GetManifestResourceStream(fullname);
		int len = (int)datastream.Length, n = 0;
		byte[] data = new byte[len];
		while (n < len) {
			int i = datastream.Read(data, n, len - n);
			if (i == 0) break;
			n += i;
		}
		return data;
	}

	public static Texture2D MakeTexture(Assembly assembly, string assetname) {
		return MakeTexture(GetAsset(assembly, assetname));
	}

	public static Texture2D MakeTexture(byte[] imagedata) {
		Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, 1, false);
		tex.LoadImage(imagedata);
		tex.filterMode = FilterMode.Point;
		tex.wrapMode = TextureWrapMode.Clamp;
		tex.wrapModeU = TextureWrapMode.Clamp;
		tex.wrapModeV = TextureWrapMode.Clamp;
		tex.wrapModeW = TextureWrapMode.Clamp;
		return tex;
	}

	public static Sprite MakeSprite(Assembly assembly, string assetname, Vector4? border = null) {
		return MakeSprite(MakeTexture(GetAsset(assembly, assetname)), border);
	}

	public static Sprite MakeSprite(byte[] imagedata, Vector4? border = null) {
		return MakeSprite(MakeTexture(imagedata), border);
	}

	public static Sprite MakeSprite(Texture2D tex, Vector4? border = null) {
		return MakeSprite(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), border);
	}

	public static Sprite MakeSprite(Texture2D tex, Rect bounds, Vector4? border = null) {
		return Sprite.Create(
			texture: tex,
			rect: bounds,
			pivot: new Vector2(0.5f, 0.5f),
			pixelsPerUnit: 100,
			extrude: 0,
			meshType: SpriteMeshType.Tight,
			border: border ?? Vector4.zero
		);
	}

	private static bool isRegistered = false;
	public static void Register() {
		if (isRegistered)
			return;

		RegisterTextSprites();

		isRegistered = true;
	}

	private static void RegisterTextSprites() {
		var spriteAsset = TMPro.TMP_Settings.defaultSpriteAsset;

		// Stitch our Archipelago icons onto the top of the sprite sheet
		// Specifically on top because it measures texture coords from the bottom
		Texture2D baseSheet = (Texture2D)spriteAsset.spriteSheet;
		int width = Math.Max(baseSheet.width, ARCHIPELAGOES.width);
		int height = baseSheet.height + ARCHIPELAGOES.height;

		Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, 1, false);
		tex.filterMode = FilterMode.Point;
		tex.wrapMode = TextureWrapMode.Clamp;
		tex.wrapModeU = TextureWrapMode.Clamp;
		tex.wrapModeV = TextureWrapMode.Clamp;
		tex.wrapModeW = TextureWrapMode.Clamp;

		Graphics.CopyTexture(
			baseSheet, 0, 0, 0, 0, baseSheet.width, baseSheet.height,
			tex, 0, 0, 0, 0
		);
		Graphics.CopyTexture(
			ARCHIPELAGOES, 0, 0, 0, 0, ARCHIPELAGOES.width, ARCHIPELAGOES.height,
			tex, 0, 0, 0, baseSheet.height
		);

		spriteAsset.spriteSheet = tex;
		spriteAsset.material.SetTexture(ShaderUtilities.ID_MainTex, tex);

		// Create new sprite entries for our icons
		RegisterTextSprite(spriteAsset, "ARCHIPELAGO", 0, baseSheet.height, 16, 16);
		RegisterTextSprite(spriteAsset, "ARCHIPELAGO_USEFUL", 16, baseSheet.height, 16, 16);
		RegisterTextSprite(spriteAsset, "ARCHIPELAGO_PROGRESSION", 32, baseSheet.height, 16, 16);
		RegisterTextSprite(spriteAsset, "ARCHIPELAGO_TRAP", 48, baseSheet.height, 16, 16);
		spriteAsset.UpdateLookupTables();
	}
	private static void RegisterTextSprite(TMP_SpriteAsset spriteAsset, string name, int x, int y, int w, int h) {
		var metrics = new GlyphMetrics(8, 8, 0.12f, 7, 9);
		var glyph = new TMP_SpriteGlyph(
			index: (uint)spriteAsset.spriteGlyphTable.Count,
			metrics: metrics,
			glyphRect: new GlyphRect(x, y, w, h),
			scale: 1,
			atlasIndex: spriteAsset.spriteGlyphTable.Count
		);
		var character = new TMP_SpriteCharacter(
			unicode: 0xFFFE,
			spriteAsset: spriteAsset,
			glyph: glyph
		);
		character.name = name;

		spriteAsset.spriteGlyphTable.Add(glyph);
		spriteAsset.spriteCharacterTable.Add(character);
	}
}
