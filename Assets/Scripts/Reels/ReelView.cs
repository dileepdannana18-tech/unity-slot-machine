using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Animation;
using SlotMachine.Core;
using SlotMachine.Presentation;

namespace SlotMachine.Reels
{
    /// <summary>
    /// One spinning reel: a masked window with a tall column of symbol images behind it.
    /// Spinning is the column sliding past the window and stopping on a strip index that
    /// the game logic already decided, so the animation can never change the outcome.
    ///
    /// The column holds two copies of the strip so the window is always covered while
    /// the column wraps around, which is what makes an endless spin possible.
    /// </summary>
    public sealed class ReelView
    {
        private readonly RectTransform _window;
        private readonly RectTransform _content;
        private readonly Image[] _cells;
        private readonly float _cellHeight;
        private readonly float _stripHeight;
        private readonly int _stripLength;
        private readonly Color _idleTint = Color.white;

        private float _offset;

        /// <summary>True while the column is moving; the controller uses it to block input.</summary>
        public bool IsSpinning { get; private set; }

        public ReelView(RectTransform window, ReelStrip strip, Func<SymbolId, Sprite> spriteFor,
            float windowHeight)
        {
            _window = window;
            _stripLength = strip.Length;
            _cellHeight = windowHeight / GameSettings.VisibleRows;
            _stripHeight = _cellHeight * _stripLength;

            // Clip whatever the column shows to the window opening.
            var mask = window.gameObject.AddComponent<RectMask2D>();
            mask.padding = Vector4.zero;

            _content = UIFactory.CreateRect("StripContent", window);
            _content.anchorMin = new Vector2(0.5f, 1f);
            _content.anchorMax = new Vector2(0.5f, 1f);
            _content.pivot = new Vector2(0.5f, 1f);
            _content.sizeDelta = new Vector2(window.sizeDelta.x, _stripHeight * 2f);
            _content.anchoredPosition = Vector2.zero;

            int cellCount = _stripLength * 2;
            _cells = new Image[cellCount];
            for (int i = 0; i < cellCount; i++)
            {
                var image = UIFactory.CreateImage($"Cell{i:00}", _content, spriteFor(strip.SymbolAt(i % _stripLength)));
                var rect = image.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(_cellHeight * 1.05f, _cellHeight * 0.92f);
                rect.anchoredPosition = new Vector2(0f, -(i + 0.5f) * _cellHeight);
                _cells[i] = image;
            }
        }

        /// <summary>Places the reel on a stop with no animation (used on startup and on restore).</summary>
        public void SetInstant(int topStop)
        {
            _offset = Normalise(topStop * _cellHeight);
            ApplyOffset();
            SetHighlight(false);
        }

        /// <summary>
        /// Animates the column to a stop index. Duration and turn count control how
        /// long the reel keeps blurring before it locks in.
        /// </summary>
        public IEnumerator Spin(int topStop, float duration, float turns)
        {
            IsSpinning = true;
            SetHighlight(false);

            float targetOffset = Normalise(topStop * _cellHeight);
            float currentOffset = Normalise(_offset);
            float delta = targetOffset - currentOffset;
            if (delta < 0f) delta += _stripHeight;

            float totalDistance = turns * _stripHeight + delta;
            float startOffset = _offset;

            yield return Tween.Run(duration, t =>
            {
                _offset = startOffset + totalDistance * SpinCurve(t);
                ApplyOffset();
            });

            // Lock in with a short damped wobble so the reel reads as a physical object.
            float settled = startOffset + totalDistance;
            float wobbleDuration = 0.22f;
            yield return Tween.Run(wobbleDuration, t =>
            {
                float wobble = Easing.Wobble(t, 2f, 7f) * _cellHeight * 0.18f;
                _offset = settled + wobble;
                ApplyOffset();
            });

            _offset = settled;
            ApplyOffset();
            IsSpinning = false;
        }

        /// <summary>
        /// Speed profile of a real reel: a quick ramp up, a long constant blur, then a
        /// deceleration into the stop. A plain ease-in-out reads as too soft.
        /// </summary>
        private static float SpinCurve(float t)
        {
            const float rampEnd = 0.10f;
            const float coastEnd = 0.55f;

            if (t < rampEnd)
            {
                float u = t / rampEnd;
                return 0.055f * Easing.InQuad(u) + 0.02f * u;
            }

            if (t < coastEnd)
            {
                float u = (t - rampEnd) / (coastEnd - rampEnd);
                return 0.075f + u * 0.60f;
            }

            float v = (t - coastEnd) / (1f - coastEnd);
            return 0.675f + 0.325f * Easing.OutCubic(v);
        }

        /// <summary>Pulses the three symbols sitting on the payline after a win.</summary>
        public void SetHighlight(bool highlight)
        {
            int topIndex = Mathf.RoundToInt(Normalise(_offset) / _cellHeight) % _stripLength;
            int paylineCell = topIndex + GameSettings.PaylineRow;

            for (int i = 0; i < _cells.Length; i++)
            {
                if (_cells[i] == null) continue;
                bool onPayline = i == paylineCell || i == paylineCell + _stripLength;
                _cells[i].color = highlight && onPayline ? new Color(1f, 1f, 0.85f) : _idleTint;
            }
        }

        /// <summary>Plays a short scale pop on the payline symbols of a winning reel.</summary>
        public void PlayWinPulse(float duration)
        {
            int topIndex = Mathf.RoundToInt(Normalise(_offset) / _cellHeight) % _stripLength;
            int paylineCell = topIndex + GameSettings.PaylineRow;
            if (paylineCell >= _cells.Length || _cells[paylineCell] == null) return;
            CoroutineHost.Instance.Run(Tween.Pulse(_cells[paylineCell].transform, 1.22f, duration));
        }

        private float Normalise(float offset)
        {
            float wrapped = offset % _stripHeight;
            return wrapped < 0f ? wrapped + _stripHeight : wrapped;
        }

        private void ApplyOffset()
        {
            if (_content == null) return;
            _content.anchoredPosition = new Vector2(0f, -Normalise(_offset));
        }
    }
}
