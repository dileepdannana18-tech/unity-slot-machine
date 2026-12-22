using System;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine.Presentation
{
    /// <summary>
    /// Everything around the cabinet: the credits / bet / last-win readout, the status
    /// line, the bet buttons, the exit button and the control hint.
    /// </summary>
    public sealed class HudView
    {
        private readonly RectTransform _root;
        private readonly Text _creditsValue;
        private readonly Text _betValue;
        private readonly Text _winValue;
        private readonly Text _message;
        private readonly Text _freeSpins;
        private readonly Text _hint;

        public RectTransform Root => _root;

        public event Action BetDownRequested;
        public event Action BetUpRequested;
        public event Action ExitRequested;

        public HudView(Transform parent, SpriteLibrary library)
        {
            _root = UIFactory.CreateRect("Hud", parent);
            UIFactory.Stretch(_root);

            // Title block, top left.
            var title = UIFactory.CreateText("Title", _root, "LUCKY SEVENS", UITheme.FontTitle,
                UITheme.TextGold, TextAnchor.MiddleLeft);
            UIFactory.Anchor(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), 520f, 56f, 60f, -48f);

            var subtitle = UIFactory.CreateText("Subtitle", _root, "slot machine demo", UITheme.FontSmall,
                UITheme.TextMuted, TextAnchor.MiddleLeft);
            UIFactory.Anchor(subtitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), 520f, 32f, 60f, -96f);

            // Readout panel on the right, using the supplied panel art.
            var panel = UIFactory.CreateImage("ReadoutPanel", _root, library.Load("Art/panel"));
            UIFactory.Anchor(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                520f, 219f, 650f, 250f);

            _creditsValue = AddStatRow(panel.rectTransform, "CREDITS", 62f, UITheme.TextGold);
            _betValue = AddStatRow(panel.rectTransform, "BET", 0f, UITheme.TextPrimary);
            _winValue = AddStatRow(panel.rectTransform, "LAST WIN", -62f, UITheme.TextWin);

            _message = UIFactory.CreateText("Message", _root, "Press SPIN to play", UITheme.FontBody,
                UITheme.TextPrimary, TextAnchor.MiddleCenter);
            UIFactory.Anchor(_message.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                520f, 90f, 650f, 40f);

            _freeSpins = UIFactory.CreateText("FreeSpins", _root, string.Empty, UITheme.FontBody,
                UITheme.TextGold, TextAnchor.MiddleCenter);
            UIFactory.Anchor(_freeSpins.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                520f, 60f, 650f, -270f);

            // Bet and exit buttons, bottom right.
            var betDown = UIFactory.CreateSpriteButton("BetDownButton", _root, library,
                "Art/button_prev", 4, () => BetDownRequested?.Invoke());
            UIFactory.Anchor(betDown.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), 116f, 116f, 500f, -110f);

            var betUp = UIFactory.CreateSpriteButton("BetUpButton", _root, library,
                "Art/button_next", 4, () => BetUpRequested?.Invoke());
            UIFactory.Anchor(betUp.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), 116f, 116f, 650f, -110f);

            var exit = UIFactory.CreateSpriteButton("ExitButton", _root, library,
                "Art/button_close", 4, () => ExitRequested?.Invoke());
            UIFactory.Anchor(exit.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), 116f, 116f, 800f, -110f);

            _hint = UIFactory.CreateText("Hint", _root,
                "Click the lever or press SPACE to spin   -   arrows change the bet", UITheme.FontSmall, UITheme.TextMuted,
                TextAnchor.MiddleCenter);
            UIFactory.Anchor(_hint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                900f, 40f, 0f, -500f);
        }

        private static Text AddStatRow(RectTransform panel, string label, float y, Color valueColor)
        {
            var labelText = UIFactory.CreateText(label + "Label", panel, label, UITheme.FontSmall,
                UITheme.TextMuted, TextAnchor.MiddleLeft);
            UIFactory.Anchor(labelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                210f, 40f, -95f, y);

            var valueText = UIFactory.CreateText(label + "Value", panel, "0", UITheme.FontBody,
                valueColor, TextAnchor.MiddleRight);
            UIFactory.Anchor(valueText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                210f, 44f, 95f, y);
            return valueText;
        }

        public void SetCredits(int credits) => _creditsValue.text = credits.ToString();

        public void SetBet(int bet) => _betValue.text = bet.ToString();

        public void SetLastWin(int win) => _winValue.text = win > 0 ? "+" + win : "0";

        public void SetMessage(string message, Color color)
        {
            _message.text = message;
            _message.color = color;
        }

        public void SetFreeSpins(int freeSpins)
        {
            _freeSpins.text = freeSpins > 0 ? $"FREE SPINS: {freeSpins}" : string.Empty;
        }

        public void SetHint(string hint) => _hint.text = hint;
    }
}
