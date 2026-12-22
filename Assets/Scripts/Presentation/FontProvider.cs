using UnityEngine;

namespace SlotMachine.Presentation
{
    /// <summary>
    /// Resolves the UI font. The project ships a bold TTF in Resources so the look is
    /// identical in the editor and in a WebGL build, with a graceful fall back to
    /// Unity's built-in font if the file is ever removed.
    /// </summary>
    public static class FontProvider
    {
        private const string FontResourcePath = "Fonts/SlotGame-Bold";
        private static Font _font;

        public static Font Font
        {
            get
            {
                if (_font != null) return _font;

                _font = Resources.Load<Font>(FontResourcePath);
                if (_font != null) return _font;

                Debug.LogWarning($"[FontProvider] Resources/{FontResourcePath} not found, falling back.");
                _font = TryBuiltinFont("LegacyRuntime.ttf") ?? TryBuiltinFont("Arial.ttf");
                if (_font == null)
                {
                    _font = Font.CreateDynamicFontFromOSFont("Arial", 24);
                }
                return _font;
            }
        }

        private static Font TryBuiltinFont(string name)
        {
            try
            {
                return Resources.GetBuiltinResource<Font>(name);
            }
            catch
            {
                return null;
            }
        }
    }
}
