using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine.Presentation
{
    /// <summary>
    /// Small builders for the runtime UI. Every widget in the game is created through
    /// these helpers so anchors, fonts and colours stay consistent.
    /// </summary>
    public static class UIFactory
    {
        public static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.localScale = Vector3.one;
            return rect;
        }

        public static Image CreateImage(string name, Transform parent, Sprite sprite)
        {
            var rect = CreateRect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.preserveAspect = false;
            return image;
        }

        public static Text CreateText(string name, Transform parent, string content, int fontSize,
            Color color, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var rect = CreateRect(name, parent);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = FontProvider.Font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = anchor;
            text.text = content;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = true;

            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return text;
        }

        /// <summary>
        /// Builds a button whose normal/hover/pressed/disabled art comes from a
        /// 4-frame sheet, which is exactly how the supplied button textures are laid out.
        /// </summary>
        public static Button CreateSpriteButton(string name, Transform parent, SpriteLibrary library,
            string sheetResourcePath, int frameCount, System.Action onClick)
        {
            // The button sheets stack their states vertically: one column, frameCount rows.
            // The frame index is the row, not the column - passing it as the column put the
            // rect past the right edge of a 256-wide texture.
            Sprite Frame(int index) => library.LoadFrame(sheetResourcePath, 0,
                Mathf.Clamp(index, 0, frameCount - 1), 1, frameCount);

            var normal = Frame(0);
            var rect = CreateRect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = normal;
            image.raycastTarget = true;

            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = Frame(1),
                pressedSprite = Frame(2),
                disabledSprite = Frame(3)
            };
            if (onClick != null) button.onClick.AddListener(() => onClick());
            return button;
        }

        public static void SetSize(RectTransform rect, float width, float height)
        {
            rect.sizeDelta = new Vector2(width, height);
        }

        public static void SetAnchoredPosition(RectTransform rect, float x, float y)
        {
            rect.anchoredPosition = new Vector2(x, y);
        }

        /// <summary>Makes a rect fill its parent.</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        /// <summary>Anchors a rect to a fixed point (0..1 on each axis) with a fixed size.</summary>
        public static void Anchor(RectTransform rect, Vector2 anchor, Vector2 pivot,
            float width, float height, float x, float y)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
        }
    }
}
