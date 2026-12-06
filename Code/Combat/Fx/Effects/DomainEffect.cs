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
                if (radius > 14f) radius = 14f;
                // 招式层（Domain/Summon）落点不再铺任何地面环/法阵贴图，也不挂环边 mote；
                // 法阵只归领域展开层（DomainFieldVisual，DomainVisual==true 的 AbilityField）。
                // 这里仅保留一记瞬时落点闪光，读作压场反馈，不是脚下开阵。
                CombatFxCore.Spawn(CombatFxArt.Burst, pos, 0.08f, 0.5f, FxLayer.Behind, 3)
                    .Color(new Color(c.r, c.g, c.b, 0.4f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(0.38f, radius * 0.112f);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] DomainCircle: " + e.Message);
            }
        }
    }
}
