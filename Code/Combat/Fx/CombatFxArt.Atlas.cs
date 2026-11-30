using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private const int AtlasSize = 1024;
        private const int AtlasPadding = 2;

        private sealed class AtlasPage
        {
            internal Texture2D Tex;
            internal int X;
            internal int Y;
            internal int RowH;
            internal bool Dirty;
        }

        private static readonly Dictionary<FilterMode, List<AtlasPage>> _atlasPages =
            new Dictionary<FilterMode, List<AtlasPage>>();

        private static Sprite PackSprite(Color32[] px, int w, int h, float ppu, FilterMode filter)
        {
            AtlasPage page = AcquirePage(filter, w, h, out int ox, out int oy);
            page.Tex.SetPixels32(ox, oy, w, h, px);
            page.Dirty = true;
            return Sprite.Create(page.Tex, new Rect(ox, oy, w, h),
                new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
        }

        private static AtlasPage AcquirePage(FilterMode filter, int w, int h, out int ox, out int oy)
        {
            if (!_atlasPages.TryGetValue(filter, out List<AtlasPage> pages))
            {
                pages = new List<AtlasPage>();
                _atlasPages[filter] = pages;
            }

            int pw = w + AtlasPadding * 2;
            int ph = h + AtlasPadding * 2;
            for (int i = 0; i < pages.Count; i++)
            {
                AtlasPage p = pages[i];
                if (p.X + pw > AtlasSize)
                {
                    p.X = 0;
                    p.Y += p.RowH;
                    p.RowH = 0;
                }
                if (p.Y + ph <= AtlasSize)
                {
                    ox = p.X + AtlasPadding;
                    oy = p.Y + AtlasPadding;
                    p.X += pw;
                    if (ph > p.RowH) p.RowH = ph;
                    return p;
                }
            }

            var np = new AtlasPage
            {
                Tex = new Texture2D(AtlasSize, AtlasSize, TextureFormat.RGBA32, false)
                {
                    filterMode = filter,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                }
            };
            pages.Add(np);
            ox = AtlasPadding;
            oy = AtlasPadding;
            np.X = pw;
            np.RowH = ph;
            return np;
        }

        private static void FlushAtlas()
        {
            foreach (KeyValuePair<FilterMode, List<AtlasPage>> kv in _atlasPages)
            {
                List<AtlasPage> pages = kv.Value;
                for (int i = 0; i < pages.Count; i++)
                {
                    AtlasPage p = pages[i];
                    if (!p.Dirty) continue;
                    p.Tex.Apply(false, false);
                    p.Dirty = false;
                }
            }
        }
    }
}
