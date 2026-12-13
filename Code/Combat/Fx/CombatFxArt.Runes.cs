using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 场域上浮符文：程序化点阵烘焙的抽象笔画符，不摹写真实篆字/卢恩字形，也不引用外部字形素材。
    /// 外层篆意竖符（Seal）取竖长回折之意；内层卢恩角符（Rune）取一竖带角支之意。
    /// </summary>
    internal static partial class CombatFxArt
    {
        private static Sprite[] _sealGlyphs;
        internal static Sprite[] SealGlyphs { get { EnsureInit(); return _sealGlyphs; } }

        private static Sprite[] _runeGlyphs;
        internal static Sprite[] RuneGlyphs { get { EnsureInit(); return _runeGlyphs; } }

        /// <summary>笔画段：x1,y1,x2,y2。</summary>
        private static Vector4[] Segs(float x1, float y1, float x2, float y2)
            => new[] { new Vector4(x1, y1, x2, y2) };

        private static Sprite MakeSeal(Vector4[] pSegs)
        {
            return Make(13, 19, (x, y) => GlyphAlpha(x, y, pSegs, 1.25f), DesignPpu(19, 13));
        }

        private static Sprite MakeRune(Vector4[] pSegs)
        {
            return Make(13, 13, (x, y) => GlyphAlpha(x, y, pSegs, 1.2f), DesignPpu(13, 13));
        }

        private static float GlyphAlpha(int x, int y, Vector4[] pSegs, float pThick)
        {
            float a = 0f;
            for (int i = 0; i < pSegs.Length; i++)
            {
                Vector4 s = pSegs[i];
                a = Mathf.Max(a, SegGlow(x, y, s.x, s.y, s.z, s.w, pThick));
            }
            return Mathf.Clamp01(a);
        }

        private static void BakeRunes()
        {
            // 篆意竖符：竖轴为主，配回折横笔，三笔型区分变体。
            _sealGlyphs = new[]
            {
                MakeSeal(new[]
                {
                    new Vector4(6, 1, 6, 17), new Vector4(2, 3, 10, 3),
                    new Vector4(2, 15, 10, 15), new Vector4(3, 9, 9, 9)
                }),
                MakeSeal(new[]
                {
                    new Vector4(6, 1, 6, 17), new Vector4(6, 6, 2, 6),
                    new Vector4(6, 12, 10, 12), new Vector4(6, 4, 10, 4)
                }),
                MakeSeal(new[]
                {
                    new Vector4(2, 2, 2, 16), new Vector4(10, 2, 10, 16),
                    new Vector4(2, 2, 10, 2), new Vector4(2, 16, 10, 16),
                    new Vector4(6, 6, 6, 13)
                })
            };

            // 卢恩角符：一竖加一到两道角支，三笔型区分变体。
            _runeGlyphs = new[]
            {
                MakeRune(new[]
                {
                    new Vector4(6, 1, 6, 11), new Vector4(6, 3, 10, 6),
                    new Vector4(6, 7, 10, 9)
                }),
                MakeRune(new[]
                {
                    new Vector4(6, 1, 6, 11), new Vector4(6, 3, 10, 3),
                    new Vector4(6, 8, 10, 8)
                }),
                MakeRune(new[]
                {
                    new Vector4(6, 1, 6, 11), new Vector4(6, 3, 2, 6),
                    new Vector4(6, 6, 10, 6)
                })
            };
        }
    }
}
