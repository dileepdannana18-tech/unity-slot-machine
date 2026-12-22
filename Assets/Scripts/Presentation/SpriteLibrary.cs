using System.Collections.Generic;
using UnityEngine;

namespace SlotMachine.Presentation
{
    /// <summary>
    /// Loads the supplied art at runtime and turns textures into sprites.
    ///
    /// Sprites are created in code on purpose: it keeps the project free of serialized
    /// GUID references to the imported PNGs, so the project opens and runs even if a
    /// reviewer re-imports or moves the art, and it lets one texture sheet (the button
    /// states) be sliced into frames without an importer pass.
    /// </summary>
    public sealed class SpriteLibrary
    {
        private readonly Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
        private Sprite _white;

        public Sprite Load(string resourcePath)
        {
            if (_sprites.TryGetValue(resourcePath, out Sprite cached) && cached != null)
            {
                return cached;
            }

            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError($"[SpriteLibrary] Missing texture at Resources/{resourcePath}");
                return White;
            }

            var sprite = Sprite.Create(texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.name = resourcePath;
            _sprites[resourcePath] = sprite;
            return sprite;
        }

        /// <summary>
        /// Cuts one frame out of a texture. The button sheets are 4 states stacked
        /// vertically, each a square, and the yes/no sheet is a 2x3 grid.
        /// </summary>
        public Sprite LoadFrame(string resourcePath, int column, int row, int columns, int rows)
        {
            string key = $"{resourcePath}#{column},{row}";
            if (_sprites.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError($"[SpriteLibrary] Missing texture at Resources/{resourcePath}");
                return White;
            }

            float cellWidth = texture.width / (float)columns;
            float cellHeight = texture.height / (float)rows;
            // Rect origin is bottom-left, so row 0 is the top of the image.
            var rect = new Rect(column * cellWidth, texture.height - (row + 1) * cellHeight,
                cellWidth, cellHeight);

            var sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect);
            sprite.name = key;
            _sprites[key] = sprite;
            return sprite;
        }

        /// <summary>A 1x1 white sprite for solid fills and fades.</summary>
        public Sprite White
        {
            get
            {
                if (_white != null) return _white;
                var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var pixels = new Color32[16];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
                texture.SetPixels32(pixels);
                texture.Apply();
                _white = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
                return _white;
            }
        }
    }
}
