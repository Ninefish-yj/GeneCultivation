using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拾烬·Gather Ash（px-tech-shijin）：Boon·Buff，余烬不熄·三阶，自身增益。
    /// 现象：地上的灰烬被吸起来往上飘，落回身上时贴着皮变成一层暗红薄光。
    /// 四拍：起手（地面散布一层暗灰颗粒带）→ 主体（灰粒成片离地，快慢不一、轻微左右摆，
    ///      越往上越稀，自下而上飘起）→ 回落（灰粒落回贴体位置，贴成一条窄而长的暗红残光）
    ///      → 余韵（残光转暗，灰屑落回地面）。
    /// 全程不画人体/头肩/四肢轮廓，残光窄长不成一坨剪影；不做左右对称两点高亮。
    /// 造型全自绘：只调 <see cref="PxBrushAsh"/> 灰系原语与 PxPainter 通用手法。
    /// 112×100、原点 (56,84)、2.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechShijin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-shijin", "拾烬·Gather Ash", 112, 100, 56, 84, 2.2f, 30, "ground");

        private const float BandEnd = 0.22f;
        private const float RiseEnd = 1.20f;
        private const float SettleEnd = 1.65f;
        private const float Gone = 2.20f;

        private struct Mote
        {
            public float X0, Ty, Delay, Rise, Fall, Size, Ph, Drift;
        }

        private struct Speck
        {
            public float X, Y, Shade, Size;
        }

        private readonly uint[] _ash;
        private readonly uint[] _coat;
        private readonly uint _ember, _deep;
        private readonly Mote[] _motes;
        private readonly Speck[] _band;
        private float _t;

        public PxTechShijin(uint[] palette = null, int seed = 7)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#F2EAE0"), PxColor.Hex("#D8CBAE"), PxColor.Hex("#B0A088"),
                PxColor.Hex("#8A6A50"), PxColor.Hex("#6A2A10"), PxColor.Hex("#221008")
            }, 6);
            _coat = new[]
            {
                PxColor.Hex("#F2EAE0"), PxColor.Hex("#B0A088"), PxColor.Hex("#8A6A50"),
                PxColor.Hex("#6A2A10"), PxColor.Hex("#221008")
            };
            _ember = PxColor.Hex("#C04818");
            _deep = PxColor.Hex("#6A2A10");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 地面灰带：起手就铺在脚边，全程留一层薄底
            _band = new Speck[56];
            for (int i = 0; i < _band.Length; i++)
            {
                _band[i] = new Speck
                {
                    X = r.Range(-27f, 27f),
                    Y = r.Range(-1.8f, -0.3f),
                    Shade = r.Next(),
                    Size = r.Range(0.8f, 1.4f)
                };
            }

            // 离地飘起的灰粒：落点散在灰带上，上升快慢错开、带左右摆，到顶后回落贴体
            _motes = new Mote[78];
            for (int i = 0; i < _motes.Length; i++)
            {
                _motes[i] = new Mote
                {
                    X0 = r.Range(-27f, 27f),
                    Ty = -7f - 23f * r.Next(),
                    Delay = BandEnd + 0.75f * r.Next(),
                    Rise = 0.34f + 0.30f * r.Next(),
                    Fall = 0.30f + 0.20f * r.Next(),
                    Size = r.Range(1.2f, 1.8f),
                    Ph = r.Range(0f, PxMath.TAU),
                    Drift = r.Range(0.6f, 1.4f)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：地面灰带（吸起后变薄，余韵回一薄层）。不画人体轮廓。</summary>
        public void DrawBack(PxPainter p)
        {
            float bandK = 1f - 0.45f * PxMath.Smooth(BandEnd, RiseEnd, _t);
            bandK = Math.Max(bandK, 0.40f * (1f - PxMath.Smooth(SettleEnd, Gone, _t)));
            PxBrushAsh.Patch(p, 0f, -0.5f, 27f, 1.7f, 417, _ash, 0.55f * bandK);
            foreach (var s in _band)
            {
                uint c = s.Shade > 0.6f ? _ash[1] : s.Shade > 0.3f ? _ash[2] : _ash[3];
                p.Blend(s.X, s.Y, c, 0.70f * bandK);
            }
        }

        /// <summary>前层：离地飘升的灰流、回落贴体的窄长暗红残光、尾段落灰。</summary>
        public void Draw(PxPainter p)
        {
            // —— 主体：灰粒成片离地，快慢不一、左右摆，越高越稀；到顶后回落贴体 ——
            foreach (var m in _motes)
            {
                float tA = m.Delay;
                float tB = tA + m.Rise;
                float tC = tB + m.Fall;
                if (_t < tA || _t > tC) continue;

                float x, y, k;
                if (_t < tB)
                {
                    float u = PxMath.Clamp((_t - tA) / m.Rise);
                    float e = PxMath.OutQuad(u);
                    y = m.Ty * e;
                    x = m.X0 + (float)Math.Sin(_t * 3.2f + m.Ph) * m.Drift * u;
                    k = (1f - 0.45f * (-y / 30f)) * (1f - 0.15f * u);
                }
                else
                {
                    float v = PxMath.Clamp((_t - tB) / m.Fall);
                    y = m.Ty * (1f - v) + (-6f) * v;
                    x = m.X0 * (1f - v);
                    k = 1f - v;
                }
                PxBrushAsh.Grain(p, x, y, k, m.Size, _ash, m.Ph);
            }

            // —— 回落：贴成一小段打碎的暗红残光，矮而碎、不立成竖条、无头肩轮廓 ——
            if (_t > RiseEnd)
            {
                float env = PxMath.Smooth(RiseEnd, SettleEnd, _t)
                          * (1f - PxMath.Smooth(1.85f, Gone, _t));
                if (env > 0.02f)
                {
                    PxBrushAsh.Column(p, 0f, -1f, 13f, 2.4f, 17, _coat, 0.55f * env,
                        0.24f, 1f, 0.30f);
                    // 残光上两点错开高度的暗红火芯，低矮偏下，不做左右对称、不居顶
                    float blink = 0.55f + 0.45f * (float)Math.Sin(_t * 5.2f);
                    PxBrushAsh.UnderGlow(p, -1.0f, -8f, env * blink, _ember);
                    PxBrushAsh.UnderGlow(p, 1.1f, -4f, env * (1f - blink * 0.5f), _deep);
                }
            }
        }
    }
}
