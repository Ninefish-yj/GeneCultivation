using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>
        /// 招式起手蓄力光球短段演出：内核生长 + 外焰环慢旋 + 边缘摩特外溢。
        /// 只强化起手观感，不改变招式时序与命中节奏；pScale 按招式重量分级。
        /// </summary>
        public static void ChargeOrb(Actor actor, Vector2 pos, int tier, float pScale = 1f)
        {
            if (pScale <= 0f) pScale = 1f;
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            try
            {
                if (!CanFull(pos)) return;
                pos.y += FxAnchors.BodyCenterOffset;
                Color c = ElementTraceFx.ColorFor(actor, TierColor(tier));
                const float life = 0.32f;

                // 内核：白热光斑由小生长到满
                FxEase.SpawnEased(CombatFxArt.Burst, pos, 0.1f, life, FxLayer.Over, 28, c,
                    0.16f * pScale, 0.30f * pScale);

                // 外焰环：略大于内核，慢速自旋
                if (CombatFxArt.AtomRing != null)
                {
                    var ring = FxEase.SpawnEased(CombatFxArt.AtomRing, pos, 0.1f, life,
                        FxLayer.Behind, 20, new Color(c.r, c.g, c.b, 0.5f),
                        0.26f * pScale, 0.34f * pScale);
                    if (ring != null) ring.AngularAccel = pScale * 90f;
                }

                // 边缘摩特：径向低速外溢并轻上飘
                int motes = pScale >= 1.4f ? 3 : (pScale >= 1.1f ? 2 : 1);
                Sprite moteArt = CombatFxArt.AtomSpark != null
                    ? CombatFxArt.AtomSpark
                    : CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)];
                for (int i = 0; i < motes; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(1.5f, 3.5f);
                    var mote = CombatFxCore.Spawn(moteArt, pos, 0.1f, 0.26f, FxLayer.Top, 36);
                    if (mote == null) continue;
                    mote.Color(c, new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.05f * pScale, 0.02f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, 1.2f, 1.5f, 0f);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] ChargeOrb: " + e.Message);
            }
        }
    }
}
