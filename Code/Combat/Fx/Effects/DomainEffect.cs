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
                // #496：移动招式（Domain/Summon）不再铺法阵图元与双层铭文字环——
                // 法阵只归领域展开层（DomainFieldVisual，DomainVisual==true 的 AbilityField）。
                // 这里只留一圈贴地冲击环，读作"落点压场"，不是"脚下开阵"。
                Sprite circleSprite = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 0
                    ? CombatFxArt.Shocks[0]
                    : (CombatFxArt.AtomRing != null ? CombatFxArt.AtomRing : CombatFxArt.CustomCircle);
                if (circleSprite == null) return;
                float baseScale = radius * (circleStrength >= 1.5f ? 0.95f : 0.78f);
                int layers = 1;
                // #496：招式层不落元素印记（原 ElementSigilFx），只留一圈冲击环。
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

                // #496：招式层不挂铭文环（原 #453 的双层小篆/卢恩字环）。铭文只随领域展开层出现。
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
