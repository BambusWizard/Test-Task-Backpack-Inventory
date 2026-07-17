using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Player
{
	public class InteractionPromptView : MonoBehaviour
	{
		[SerializeField] private CanvasGroup canvasGroup;
		[SerializeField] private Image icon;
		[SerializeField] private TextMeshProUGUI promptText;

		[SerializeField] private List<CrosshairSprite> crosshairSprites;

		private Canvas canvas;

		[Serializable]
		public class CrosshairSprite
		{
			public CrosshairType type;
			public Sprite sprite;
		}

		public enum CrosshairType
		{
			None,
			Default,
			Drag,
		}

		private void Awake()
		{
			canvas = GetComponent<Canvas>();

			SetPrompt(null);
			SetCrosshair();
		}

		// disables the canvas so it doesn't render on top of world-space UI (e.g. backpack)
		public void SetVisible(bool isVisible)
		{
			canvas.enabled = isVisible;
		}

		public void SetPrompt(string text)
		{
			var isVisible = !string.IsNullOrEmpty(text);
			canvasGroup.alpha = isVisible ? 1f : 0f;

			if (!isVisible)
				return;

			promptText.text = text;
		}

		public void SetCrosshair(CrosshairType type = CrosshairType.Default)
		{
			icon.sprite = crosshairSprites.Find(x => x.type == type).sprite;
		}
	}
}