// ============================================================
// 文件: CombatFxArt.Atlas.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 静态图元图集——所有 BuildSprite 共用少量 1024² 纹理，减少 draw call
// 说明: 按 FilterMode 分页（Bilinear / Point 不混用），2px 透明内边距防采样串色；
//       生成期间只写入像素，Init 结束时统一 Apply；运行时惰性图元立即 Apply。
// ============================================================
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

        /// <summary>把一张已着色的像素图写入图集，返回引用该区域的 Sprite。</summary>
        private static Sprite PackSprite(Color32[] px, int w, int h, float ppu, FilterMode filter)
        {
            AtlasPage page = AcquirePage(filter, w, h, out int ox, out int oy);
            page.Tex.SetPixels32(ox, oy, w, h, px);
            page.Dirty = true;
            // FullRect：Tight 网格会裁剪透明边，旋转时出现残缺图元
            return Sprite.Create(page.Tex, new Rect(ox, oy, w, h),
                new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
        }

        /// <summary>货架式打包：优先当前行，放不下换行，整页放不下再开新页。</summary>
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

        /// <summary>上传所有待提交的图集页（Init 结束调用一次；运行时惰性图元逐次调用）。</summary>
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
