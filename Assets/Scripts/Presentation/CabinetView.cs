using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Animation;
using SlotMachine.Core;
using SlotMachine.Reels;

namespace SlotMachine.Presentation
{
    /// <summary>
    /// The cabinet: the supplied background art, the three reel windows cut into it and
    /// the pull lever on the right. All positions are authored in the art's own pixel
    /// space (816x624) and multiplied by one scale factor, so the layout matches the
    /// design document exactly at any screen size.
    /// </summary>
    public sealed class CabinetView
    {
        // Window rectangles measured from the supplied cabinet art, in art pixels.
        private static readonly Rect[] WindowRects =
        {
            new Rect(229f, 283f, 108f, 136f),
            new Rect(359f, 283f, 108f, 136f),
            new Rect(489f, 283f, 108f, 136f)
        };

        private const float LeverLeft = 673f;
        private const float LeverTop = 296f;
        private const float LeverRight = 764f;
        private const float LeverBottom = 565f;

        private readonly RectTransform _root;
        private readonly Image _leverUp;
        private readonly Image _leverDown;
        private readonly float _scale;

        public RectTransform Root => _root;
        public ReelView[] Reels { get; }

        /// <summary>Raised when the player clicks the lever.</summary>
        public event Action LeverPulled;

        public CabinetView(Transform parent, SpriteLibrary library, ReelStrip[] strips,
            Func<SymbolId, Sprite> spriteFor)
        {
            _scale = UITheme.CabinetScale;

            _root = UIFactory.CreateRect("Cabinet", parent);
            _root.anchorMin = new Vector2(0.5f, 0.5f);
            _root.anchorMax = new Vector2(0.5f, 0.5f);
            _root.pivot = new Vector2(0.5f, 0.5f);
            UIFactory.SetSize(_root, UITheme.CabinetArtWidth * _scale, UITheme.CabinetArtHeight * _scale);

            // Cabinet body. The supplied art bakes the lever into the same image, so the
            // body is cropped just before the lever and the lever is drawn as its own
            // two-frame overlay underneath.
            var body = UIFactory.CreateImage("CabinetBody", _root, library.Load("Art/cabinet"));
            PlaceInArtSpace(body.rectTransform, 0f, 0f, 690f, 624f);

            // The art leaves the bottom panel of the cabinet blank, so the paytable goes
            // there, where a player actually looks for it.
            var payInfo = UIFactory.CreateText("PayInfo", _root,
                "7  x60      BELL  x25      CHERRY  x10      BAR  x6\n3 BELLS = 3 FREE SPINS",
                UITheme.FontSmall - 4, UITheme.TextGold, TextAnchor.MiddleCenter);
            PlaceInArtSpace(payInfo.rectTransform, 150f, 546f, 510f, 70f);

            _leverUp = UIFactory.CreateImage("LeverUp", _root, library.Load("Art/lever_up"));
            PlaceInArtSpace(_leverUp.rectTransform, 0f, 0f, UITheme.CabinetArtWidth, UITheme.CabinetArtHeight);

            _leverDown = UIFactory.CreateImage("LeverDown", _root, library.Load("Art/lever_down"));
            PlaceInArtSpace(_leverDown.rectTransform, 0f, 0f, UITheme.CabinetArtWidth, UITheme.CabinetArtHeight);
            _leverDown.enabled = false;

            // The lever itself is the spin button.
            var hotspot = UIFactory.CreateImage("LeverHotspot", _root, library.White);
            hotspot.color = new Color(1f, 1f, 1f, 0f);
            hotspot.raycastTarget = true;
            PlaceInArtSpace(hotspot.rectTransform, LeverLeft, LeverTop,
                LeverRight - LeverLeft, LeverBottom - LeverTop);
            var button = hotspot.gameObject.AddComponent<Button>();
            button.targetGraphic = hotspot;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => LeverPulled?.Invoke());

            Reels = new ReelView[strips.Length];
            for (int i = 0; i < strips.Length; i++)
            {
                var window = UIFactory.CreateRect($"ReelWindow{i}", _root);
                PlaceInArtSpace(window, WindowRects[i].x, WindowRects[i].y,
                    WindowRects[i].width, WindowRects[i].height);
                Reels[i] = new ReelView(window, strips[i], spriteFor, WindowRects[i].height * _scale);
            }

            // A thin payline drawn across the centre row of each window, so it is obvious
            // which line pays.
            for (int i = 0; i < WindowRects.Length; i++)
            {
                var line = UIFactory.CreateImage($"Payline{i}", _root, library.White);
                line.color = new Color(1f, 0.82f, 0.3f, 0.35f);
                Rect window = WindowRects[i];
                PlaceInArtSpace(line.rectTransform, window.x, window.y + window.height * 0.5f - 1f,
                    window.width, 2f);
            }

        }

        /// <summary>
        /// Anchors a child to the cabinet's top-left corner and places it using the art's
        /// pixel coordinates, so numbers can be copied straight from the design.
        /// </summary>
        private void PlaceInArtSpace(RectTransform rect, float left, float top, float width, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(width * _scale, height * _scale);
            rect.anchoredPosition = new Vector2(left * _scale, -top * _scale);
        }

        /// <summary>Animates the lever down and back up, calling back at the bottom of the pull.</summary>
        public IEnumerator PlayLeverPull(Action atBottom)
        {
            _leverUp.enabled = false;
            _leverDown.enabled = true;
            atBottom?.Invoke();

            yield return new WaitForSeconds(0.22f);

            _leverDown.enabled = false;
            _leverUp.enabled = true;

            // Small rebound on the cabinet so the pull has weight.
            yield return Tween.Run(0.18f, t =>
            {
                float nudge = Mathf.Sin(t * Mathf.PI) * 4f;
                _root.anchoredPosition = new Vector2(_root.anchoredPosition.x, _root.anchoredPosition.y - nudge);
            });
        }

        /// <summary>Shakes the whole cabinet, used when the jackpot lands.</summary>
        public IEnumerator PlayCelebration()
        {
            Vector2 origin = _root.anchoredPosition;
            yield return Tween.Run(0.9f, t =>
            {
                float amplitude = Mathf.Sin(t * Mathf.PI * 6f) * (1f - t) * 10f;
                _root.anchoredPosition = origin + new Vector2(amplitude, 0f);
            });
            _root.anchoredPosition = origin;
        }

        public void SetPosition(float x, float y)
        {
            _root.anchoredPosition = new Vector2(x, y);
        }
    }
}
