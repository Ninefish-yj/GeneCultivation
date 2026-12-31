using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 九域箴言小篆点阵（像素层用）：真字形离线二值位图，不重绘、不造字。
    /// 字形底本：崇羲篆體（中央研究院 Academia Sinica；王心怡、謝清俊、莊德明、季旭昇）；
    /// 许可 CC-BY-ND-3.0-TW（https://creativecommons.org/licenses/by-nd/3.0/tw/ ）——须署名，不改字形；
    /// 仅烘焙二值点阵，不含字体本体/轮廓曲线。署名与条款见 README「第三方资源与署名」与 LICENSE 第三部分。
    /// 点阵本体在 PxSealGlyphs.Data.cs（由 verification/scripts/gen_seal_glyphs.py 从归档
    /// seal_atlas/glyphs/*.png 采样生成）；本文件只放字表、解码与绘制。
    /// 两档点阵：小 12×14（现役落印用）、大 15×18（备用）。
    /// 现役接线：被动余韵拍的「律名落印」层（law-seal / PxLawSeal）按律调用（火/水九律已接，雷九律字表与落印就绪） —— 落点脚前地面 1 枚 2 字小篆（小档 12×14），
    /// 2026-12-27 撤掉旧 18 字位环带/浮字/余影后不再铺环。
    /// </summary>
    internal static partial class PxSealGlyphs
    {
        public const int SmallW = 12;
        public const int SmallH = 14;
        public const int BigW = 15;
        public const int BigH = 18;

        /// <summary>
        /// 九域 12 字文本：域称(4) + 上句(4) + 下句(4)，按名册 001~009 九律顺序排列；
        /// 与 verification/domain_motto/domain_motto_disc.py 的 DOMAINS 表逐字一致。
        /// </summary>
        public static readonly string[] DomainTexts =
        {
            "余温之域一触生温温在火先",
            "续薪之域薪尽火传不知其尽",
            "焦风之域风过无草石亦生烟",
            "销骨之域骨作薪炭血作炬火",
            "原火之域一火不熄终成千里",
            "心炉之域火在胸中不在掌上",
            "焚天之域天亦可焚何论草木",
            "不熄之域灰中有火熄而复明",
            "归位之域焚尽此身方归其位"
        };

        /// <summary>
        /// 水之九律律名 9 条（引露/汇流/渗蚀/潜针/漫潮/沉渊/倾天/回澜/归墟），按名册 137~145 顺序。
        /// 水律无域称箴言文本，律名落印（law-seal）只用律名 2 字。
        /// 9 条律名 18 字（去重后新采 16 字）全部可从归档字库采到，无缺字。
        /// </summary>
        public static readonly string[] WaterTexts =
        {
            "引露", "汇流", "渗蚀", "潜针", "漫潮", "沉渊", "倾天", "回澜", "归墟"
        };

        /// <summary>
        /// 雷之九律律名 9 条（引电/蓄雷/驰霆/穿骨/霆原/心雷/殛天/余电/归元），按名册 291~299 顺序；
        /// 落印（law-seal）取律名 2 字。18 字中 8 字（电蓄雷驰霆穿殛元）为本批归档新采，余字沿用 75 字表，无缺字。
        /// </summary>
        public static readonly string[] ThunderTexts =
        {
            "引电", "蓄雷", "驰霆", "穿骨", "霆原", "心雷", "殛天", "余电", "归元"
        };

        private static readonly bool[][] _small;
        private static readonly bool[][] _big;

        static PxSealGlyphs()
        {
            _small = new bool[AlphabetData.Length][];
            _big = new bool[AlphabetData.Length][];
            for (int i = 0; i < AlphabetData.Length; i++)
            {
                _small[i] = Decode(SmallHex[i], SmallW, SmallH);
                _big[i] = Decode(BigHex[i], BigW, BigH);
            }
        }

        /// <summary>字表字数（83 = 火之九律 59 + 水之九律归档新采 16 + 雷之九律归档新采 8）。</summary>
        public static int Count { get { return AlphabetData.Length; } }

        /// <summary>取某字的点阵下标；不在字表返回 -1。</summary>
        public static int IndexOf(char pCh)
        {
            return AlphabetData.IndexOf(pCh);
        }

        /// <summary>把一串字转成点阵下标；字表里没有的字记 -1（绘制时跳过，不造字；现役 83 字表下 27 条律名文本全部可解）。</summary>
        public static int[] Indices(string pText)
        {
            if (string.IsNullOrEmpty(pText)) return new int[0];
            var idx = new int[pText.Length];
            for (int i = 0; i < pText.Length; i++) idx[i] = AlphabetData.IndexOf(pText[i]);
            return idx;
        }

        /// <summary>该点阵下标对应的字（越界返回 '\0'）。</summary>
        public static char CharAt(int pGlyph)
        {
            return pGlyph >= 0 && pGlyph < AlphabetData.Length ? AlphabetData[pGlyph] : '\0';
        }

        /// <summary>
        /// 画一枚小篆：(pX, pY) 是字心；pBig 走大档 15×18，否则小档 12×14。
        /// 颜色只能传调用方色板里的色（不在这里造新色）；pAlpha 走 PxPainter 的 Bayer 抖动淡出。
        /// </summary>
        public static void Draw(PxPainter p, int pGlyph, bool pBig, float pX, float pY, uint pCol, float pAlpha)
        {
            if (p == null || pGlyph < 0 || pGlyph >= AlphabetData.Length || pAlpha <= 0f) return;
            bool[] bits = pBig ? _big[pGlyph] : _small[pGlyph];
            int w = pBig ? BigW : SmallW;
            int h = pBig ? BigH : SmallH;
            int x0 = (int)Math.Round(pX - w * 0.5f);
            int y0 = (int)Math.Round(pY - h * 0.5f);
            for (int r = 0; r < h; r++)
            {
                int row = r * w;
                float py = y0 + r;
                for (int c = 0; c < w; c++)
                    if (bits[row + c]) p.Dot(x0 + c, py, pCol, pAlpha);
            }
        }

        /// <summary>十六进制行 → 点阵：每行 ceil(w/4) 个十六进制位，MSB 在左；末位补零。</summary>
        private static bool[] Decode(string pHex, int pW, int pH)
        {
            var bits = new bool[pW * pH];
            int digits = (pW + 3) / 4;
            for (int r = 0; r < pH; r++)
            {
                for (int c = 0; c < pW; c++)
                {
                    int nib = HexValue(pHex[r * digits + (c >> 2)]);
                    bits[r * pW + c] = ((nib >> (3 - (c & 3))) & 1) != 0;
                }
            }
            return bits;
        }

        private static int HexValue(char pCh)
        {
            if (pCh >= '0' && pCh <= '9') return pCh - '0';
            if (pCh >= 'A' && pCh <= 'F') return pCh - 'A' + 10;
            if (pCh >= 'a' && pCh <= 'f') return pCh - 'a' + 10;
            return 0;
        }
    }
}