// ============================================================
// 文件: Effects/DomainEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 领域法阵展开。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>
        /// 领域展开：符文法阵环（旋转扩散 2 波）+ 中心光斑。范围技能释放时调用，尺寸=影响范围（半透明不挡视野）。
        /// v0.47.97：分级——低阶（≤5）只放简化环+中心光斑，高阶（≥6）才叠粒子+电弧+完整法阵。
        /// </summary>
        public static void DomainCircle(Vector2 pos, float radius, Color c, int pTier = 0)
        {
            try
            {
                EnsureArt();
                if (!CanFull(pos)) return;
                if (radius < 0.5f) radius = 0.5f;
            // v0.28.2：法阵强度（0=关 1=弱 2=标准）；弱档整体缩小 + 更淡，且视觉半径封顶 14 格防糊屏
            float circleStrength = Code.Core.GeneCultivationConfig.MagicCircleStrength;
            if (circleStrength <= 0.01f) return;
            if (radius > 14f) radius = 14f;
            float alpha = circleStrength >= 1.5f ? 1f : 0.55f;
                bool isHighTier = pTier >= 6;   // v0.47.97：高阶才用完整大场面
                // 中心光斑（快速扩散淡出；v0.26.18 ×2）
                CombatFxCore.Spawn(CombatFxArt.Burst, pos, 0.08f, 0.5f, FxLayer.Behind, 3)
                    .Color(new Color(c.r, c.g, c.b, 0.4f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(0.38f, radius * 0.112f);
                // v0.28.29：三层叠加法阵（外圈缓转 + 内层反旋 + 轴向拉伸），优先用外部贴图 ui/fx_circle.png
                Sprite circleSprite = CombatFxArt.CustomCircle != null ? CombatFxArt.CustomCircle : CombatFxArt.DivineCircle;
                float baseScale = radius * (circleStrength >= 1.5f ? 0.95f : 0.78f);
                // v0.28.48：法阵层数/形态按阶位（低阶只有细环，高阶才叠到三层 + 地面纹路）
                int layers = isHighTier ? 2 : 1;
                if (pTier > 0)
                {
                    try { ElementSigilFx.Show(pos, null, c, pTier, 1.1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                for (int layer = 0; layer < layers; layer++)
                {
                    var ring = CombatFxCore.Spawn(circleSprite, pos, 1f / 256f, 0.95f, layer == 0 ? FxLayer.Over : FxLayer.Ground, 26 - layer);
                    if (ring == null) continue;
                    float la = (layer == 0 ? 0.85f : 0.32f) * alpha;
                    ring.Color(new Color(c.r, c.g, c.b, la), new Color(c.r, c.g, c.b, 0f));
                    ring.Sized(baseScale * (1f + layer * 0.12f), baseScale * (1f + layer * 0.12f) * (1f - layer * 0.18f));
                    ring.Rot = layer * 12f;
                    ring.Spin = (layer == 1 ? -18f : 22f);
                }
                // v0.47.97：低阶不放电弧+粒子，避免小技能放太大场面
                if (!isHighTier)
                {
                    CombatFxSound.Play(CombatFxSound.Powerup, pos);
                    return;
                }
                // 环外金色电弧
                for (int i = 0; i < 5; i++)
                {
                    float aa = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    Vector2 bp2 = pos + new Vector2(Mathf.Cos(aa), Mathf.Sin(aa)) * baseScale * 0.42f;
                    var bolt = CombatFxCore.Spawn(CombatFxArt.ToonBolt, bp2, 0.09f, 0.26f, FxLayer.Top, 80);
                    if (bolt == null) continue;
                    bolt.Rot = aa * Mathf.Rad2Deg;
                    bolt.Color(new Color(1f, 0.95f, 0.7f, 0.9f), new Color(c.r, c.g, c.b, 0f));
                    bolt.Sized(baseScale * 0.30f, baseScale * 0.42f);
                }
                // v0.28.2 环上粒子：把"实心大圆"改成"细环 + 沿环流动的粒子"，减少挡视野
            int ringMotes = circleStrength >= 1.5f ? 12 : 8;
            for (int i = 0; i < ringMotes; i++)
            {
                float a = (Mathf.PI * 2f / ringMotes) * i;
                Vector2 start = pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius * 0.45f;
                Vector2 tangent = new Vector2(-Mathf.Sin(a), Mathf.Cos(a));
                var mote = CombatFxCore.Spawn(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                    start, 0.1f, 0.5f + UnityEngine.Random.Range(0f, 0.2f), FxLayer.Over, 28);
                if (mote == null) continue;
                mote.Color(new Color(c.r, c.g, c.b, 0.85f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(0.05f * alpha, 0.02f)
                    .Moving(tangent * (2.2f + radius * 0.12f), 0f, 2.5f, 0f);
            }
                CombatFxSound.Play(CombatFxSound.Powerup, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] DomainCircle: " + e.Message);
            }
        }
    }
}
