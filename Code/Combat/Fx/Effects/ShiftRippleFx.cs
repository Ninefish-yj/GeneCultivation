// ============================================================
// 文件: ShiftRippleFx.cs
// 职责: 位移演出——起点塌缩环 + 落点断口涟漪。
//
// 为什么不用帧书：位移是高频动作（同屏十几个单位各自冲锋/闪现），
//   一本外部帧书动辄几十 MB，落点涟漪却只活 0.3~0.5 秒；
//   而且涟漪的形状要求很"几何"（同心环 + 硬缺口 + 径向刻线），
//   程序化图元反而比手工素材更稳定、更省。
//   所以这条链路只读 CombatFxArt.ShiftRings（极坐标现画），
//   颜色仍由粒子 Grad 控制，空间系与其它系只是配色不同。
//
// 层次（落点，由下到上）：
//   1. 贴地扁外环 —— 压扁 0.42，扩到 2.1 格，读作"地面被踩出去的一圈"
//   2. 主断口环   —— 0.30 → 1.55 格，慢转 26°/s，三层里最亮
//   3. 内断口环   —— 反向快转，0.24 → 1.10 格，补第二层扩散
//   4. 折空裂缝   —— 沿位移方向撕一刀，0.7 → 1.5 格，0.26 s 淡掉
//   5. 中心残核   —— 白点收到 0.1 格，0.2 s 内熄灭
// 起点只有 1/3/5 的"向内收"版本：读作"人被抽走了"。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class ShiftRippleFx
    {
        /// <summary>空间系冷青（#D8F0F0）——断口边缘的高光色，与图鉴本色混着用。</summary>
        private static readonly Color CoolEdge = new Color(0.930f, 1.000f, 1.000f, 1f);

        /// <summary>同帧最多播几组（一群人同时闪走时不能逐组叠满）。</summary>
        private const int MaxPerFrame = 6;

        /// <summary>存活粒子超过这个数就只播主环，附加层全砍。</summary>
        private const int RichLiveCap = 700;

        private static int _frame = -1;
        private static int _count;

        // ---------------- 对外 ----------------

        /// <summary>一次位移：起点塌缩 + 落点扩散。pSpace 决定配色偏冷青还是偏图鉴本色。</summary>
        internal static void Play(Vector2 pFrom, Vector2 pTo, Color pTint, bool pSpace)
        {
            if (!Accept(pFrom, pTo)) return;
            Departure(pFrom, pTint, pSpace);
            Landing(pTo, pTint, pSpace, pFrom);
        }

        /// <summary>位阶互换：两边各播一次落点（没有"起点"，两个人都是被挪过去的）。</summary>
        internal static void PlaySwap(Vector2 pA, Vector2 pB, Color pTint)
        {
            if (!Accept(pA, pB)) return;
            Landing(pA, pTint, true, pB);
            Landing(pB, pTint, true, pA);
        }

        /// <summary>整片重排（大挪移）里的单个单位：只给一圈轻环，不带动附加层。</summary>
        internal static void PlayLight(Vector2 pAt, Color pTint)
        {
            if (!CombatFxCore.OnScreen(pAt, 6f)) return;
            Sprite[] rings = CombatFxArt.ShiftRings;
            if (rings == null || rings.Length == 0) return;
            Ring(rings[1], pAt, Mix(pTint, CoolEdge, 0.55f), 0.45f, 1.90f, 0.32f, 5, 0.55f, -46f);
        }

        // ---------------- 门控 ----------------

        private static bool Accept(Vector2 pA, Vector2 pB)
        {
            if (!CombatFxCore.OnScreen(pA, 8f) && !CombatFxCore.OnScreen(pB, 8f)) return false;
            int f = Time.frameCount;
            if (f != _frame) { _frame = f; _count = 0; }
            if (_count >= MaxPerFrame) return false;
            _count++;
            return true;
        }

        private static bool Rich
        {
            get
            {
                return (int)Code.Core.PerfGovernor.Current <= (int)Code.Core.PerfGovernor.Tier.Balanced
                       && CombatFxCore.Live < RichLiveCap;
            }
        }

        // ---------------- 起点：收 ----------------

        private static void Departure(Vector2 pAt, Color pTint, bool pSpace)
        {
            Sprite[] rings = CombatFxArt.ShiftRings;
            if (rings == null || rings.Length < 2) return;

            Color edge = pSpace ? Mix(pTint, CoolEdge, 0.70f) : Mix(pTint, CoolEdge, 0.30f);

            // 外环快速收进来，内环收得更急——两层的末速度差出"被吸住"的错觉
            // 尺寸按"1 格 ≈ 16px"的实机观感定：小于 0.6 格的环在屏幕上只有几个像素，等于没播
            Ring(rings[0], pAt, edge, 2.60f, 0.55f, 0.30f, 7, 0.72f, -78f, 1f, true);
            Ring(rings[1], pAt, edge, 1.80f, 0.20f, 0.24f, 7, 0.55f, 110f, 1f, true);

            // 中心一点白核被压灭
            Sprite dot = Dot;
            if (dot != null)
            {
                CombatFxParticle p = CombatFxCore.Spawn(dot, pAt, 1f / 100f, 0.16f, FxLayer.Ground, 8);
                if (p != null)
                    p.Sized(0.90f, 0.12f).Color(Color.white, new Color(edge.r, edge.g, edge.b, 0f));
            }

            if (!Rich) return;
            // 三颗碎光被朝中心吸：方向指回 pAt，带阻力减速
            Sprite spark = CombatFxArt.AtomSpark;
            if (spark == null) return;
            for (int i = 0; i < 3; i++)
            {
                float ang = Random.Range(0f, Mathf.PI * 2f);
                Vector2 at = pAt + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * Random.Range(0.7f, 1.1f);
                CombatFxParticle p = CombatFxCore.Spawn(spark, at, 1f / 100f, 0.24f, FxLayer.Over, 8);
                if (p == null) continue;
                Vector2 v = (pAt - at) * 6f;
                p.Sized(0.14f, 0.05f).Moving(v, 0f, 5.5f)
                 .Color(new Color(edge.r, edge.g, edge.b, 0.9f), new Color(edge.r, edge.g, edge.b, 0f));
            }
        }

        // ---------------- 落点：散 ----------------

        private static void Landing(Vector2 pAt, Color pTint, bool pSpace, Vector2 pFrom)
        {
            Sprite[] rings = CombatFxArt.ShiftRings;
            if (rings == null || rings.Length < 3) return;

            Color edge = pSpace ? Mix(pTint, CoolEdge, 0.70f) : Mix(pTint, CoolEdge, 0.30f);
            Color cool = Mix(CoolEdge, pTint, 0.20f);
            bool rich = Rich;

            // 1. 贴地扁外环（最先、最淡、走得最远）
            Ring(rings[2], pAt, Mix(pTint, CoolEdge, 0.35f), 1.40f, 5.00f, 0.70f, 4, 0.30f, 14f, 0.42f);

            // 2. 主断口环（3.6 格：比单位大一圈，不压住人）
            Ring(rings[0], pAt, edge, 0.90f, 3.60f, 0.54f, 6, 0.95f, 26f, 1f, true);

            // 3. 内断口环（反向转，读作"第二个圈从里面顶出来"）
            Ring(rings[1], pAt, cool, 0.60f, 2.40f, 0.38f, 6, 0.80f, -52f, 1f, true);

            // 3.5 顶层加色一闪：Ground 层走普通混合，白环压在草地上只有"半档"亮度，
            //     补一层 additive 短环，落点才有"亮起来"的那一刻（0.16 s，不遮人）
            try
            {
                CombatFxParticle q = CombatFxCore.Spawn(rings[0], pAt, 1f / 100f, 0.16f, FxLayer.Top, 7);
                if (q != null)
                {
                    q.Sized(0.70f, 2.60f);
                    q.Rot = Random.Range(0f, 360f);
                    q.Spin = 40f;
                    q.Color(new Color(cool.r, cool.g, cool.b, 0.85f), new Color(cool.r, cool.g, cool.b, 0f));
                }
            }
            catch (System.Exception) { }

            // 4. 折空裂缝：沿位移方向撕一刀，让落点有"从哪来"的方向感
            if (rich)
            {
                Sprite seam = CombatFxArt.AtomFoldSeam;
                if (seam != null)
                {
                    CombatFxParticle p = CombatFxCore.Spawn(seam, pAt, 1f / 100f, 0.26f, FxLayer.Ground, 6);
                    if (p != null)
                    {
                        Vector2 d = pAt - pFrom;
                        p.Rot = d.sqrMagnitude > 0.001f
                            ? Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f
                            : Random.Range(0f, 360f);
                        p.Sized(1.60f, 3.30f);
                        p.YRatio = 0.85f;
                        p.Color(new Color(cool.r, cool.g, cool.b, 0.55f), new Color(cool.r, cool.g, cool.b, 0f));
                    }
                }
            }

            // 5. 中心残核
            Sprite dot = Dot;
            if (dot != null)
            {
                CombatFxParticle p = CombatFxCore.Spawn(dot, pAt, 1f / 100f, 0.20f, FxLayer.Over, 8);
                if (p != null)
                    p.Sized(1.10f, 0.22f).Color(Color.white, new Color(cool.r, cool.g, cool.b, 0f));
            }

            if (!rich) return;
            // 沿环切线甩出四颗碎光：方向贴地、带阻力，像被挤出去的空间碎屑
            Sprite spark = CombatFxArt.AtomSpark;
            if (spark == null) return;
            for (int i = 0; i < 4; i++)
            {
                float ang = Random.Range(0f, Mathf.PI * 2f);
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Vector2 at = pAt + dir * 0.35f;
                CombatFxParticle p = CombatFxCore.Spawn(spark, at, 1f / 100f, 0.30f, FxLayer.Over, 8);
                if (p == null) continue;
                p.Sized(0.16f, 0.04f).Moving(dir * Random.Range(2.6f, 4.2f), 0f, 4.5f)
                 .Color(new Color(cool.r, cool.g, cool.b, 0.85f), new Color(cool.r, cool.g, cool.b, 0f));
            }
        }

        // ---------------- 工具 ----------------

        private static Sprite Dot
        {
            get
            {
                Sprite[] dust = CombatFxArt.Dust;
                return dust != null && dust.Length > 1 ? dust[1] : null;
            }
        }

        /// <param name="pHold">中段保持亮度再淡出。位移环用 true——
        /// 两停靠点线性衰减会让环在"还在扩散"时就已经暗掉，实机上几乎看不见。</param>
        private static void Ring(Sprite pSpr, Vector2 pAt, Color pC,
            float pFrom, float pTo, float pLife, int pOrder, float pAlpha,
            float pSpin = 0f, float pYRatio = 1f, bool pHold = false)
        {
            if (pSpr == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(pSpr, pAt, 1f / 100f, pLife, FxLayer.Ground, pOrder);
            if (p == null) return;
            p.Sized(pFrom, pTo);
            p.YRatio = pYRatio;
            p.Rot = Random.Range(0f, 360f);
            p.Spin = pSpin;
            Color on = new Color(pC.r, pC.g, pC.b, pAlpha);
            Color off = new Color(pC.r, pC.g, pC.b, 0f);
            if (pHold) p.Color(on, on, on, off);   // 四停靠点：前 2/3 保持，最后 1/3 淡出
            else p.Color(on, off);
        }

        private static Color Mix(Color a, Color b, float t)
        {
            return new Color(Mathf.Lerp(a.r, b.r, t), Mathf.Lerp(a.g, b.g, t), Mathf.Lerp(a.b, b.b, t), 1f);
        }
    }
}
