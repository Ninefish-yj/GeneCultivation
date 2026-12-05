using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void DomainCircle(Vector2 pos, float radius, Color c, int pTier = 0, AbilityCodexEntry pCodex = null)
        {
            try
            {
                if (!CanFull(pos)) return;
                if (radius < 0.5f) radius = 0.5f;
            float circleStrength = Code.Core.GeneCultivationConfig.MagicCircleStrength;
            if (circleStrength <= 0.01f) return;
            if (radius > 14f) radius = 14f;
            float alpha = circleStrength >= 1.5f ? 1f : 0.55f;
                bool isHighTier = pTier >= 6;
                CombatFxCore.Spawn(CombatFxArt.Burst, pos, 0.08f, 0.5f, FxLayer.Behind, 3)
                    .Color(new Color(c.r, c.g, c.b, 0.4f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(0.38f, radius * 0.112f);
                Sprite circleSprite = CombatFxArt.CustomCircle != null ? CombatFxArt.CustomCircle : CombatFxArt.DetailedRuneMandal;
                float baseScale = radius * (circleStrength >= 1.5f ? 0.95f : 0.78f);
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

                // #453 双层铭文环：条目非空时按中文名/Id 尾段编号解析，挂独立 Root 字环；
                // 无对应铭文或缺字位图则不产出。旧编排层由招式决策上下文下传条目。
                if (pCodex != null)
                {
                    try
                    {
                        if (Code.Data.InscriptionRegistry.TryResolve(pCodex.Name, pCodex.Id, out var inscription))
                            Code.Combat.Fx.Inscription.InscriptionRingFx.Spawn(pos, inscription, c, radius, 1.1f);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] 铭文环挂载: " + e.Message); }
                }

                if (!isHighTier) return;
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
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] DomainCircle: " + e.Message);
            }
        }
    }
}
