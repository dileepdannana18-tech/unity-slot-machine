using UnityEngine;

namespace SlotMachine.Presentation
{
    /// <summary>Colours and sizes shared by every widget, in one place.</summary>
    public static class UITheme
    {
        public static readonly Color TextPrimary = new Color(0.98f, 0.94f, 0.78f);
        public static readonly Color TextGold = new Color(1f, 0.80f, 0.25f);
        public static readonly Color TextMuted = new Color(0.78f, 0.78f, 0.88f);
        public static readonly Color TextWin = new Color(0.45f, 1f, 0.55f);
        public static readonly Color TextLose = new Color(0.95f, 0.55f, 0.55f);
        public static readonly Color PanelShadow = new Color(0f, 0f, 0f, 0.55f);

        public const int FontSmall = 22;
        public const int FontBody = 28;
        public const int FontTitle = 40;
        public const int FontHuge = 76;

        /// <summary>Reference resolution the whole layout is authored against.</summary>
        public static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);

        /// <summary>Scale applied to the supplied 816x624 cabinet art.</summary>
        public const float CabinetScale = 1.25f;

        public const float CabinetArtWidth = 816f;
        public const float CabinetArtHeight = 624f;
    }
}
