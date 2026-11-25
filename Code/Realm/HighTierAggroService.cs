// ============================================================
// 文件: Code/Realm/HighTierAggroService.cs
// 职责: 高阶境界强制仇恨（v0.59.44）
//   登神级(11阶+)强者即便未入伍/野生，原版按物种派系判为非敌，行为树不会
//   选中彼此、不发起普攻，观感即"几个超神打了百多年一个不掉血"。
//   本服务年度扫描，把半径内的高阶超能者互相加入原版仇恨列表(addAggro)，
//   行为树随后从仇恨列表选最近目标 startFightingWith 追击普攻；
//   与 #282 强制入伍互补：入伍只做王国归属、不主动宣战，本服务走个体仇恨列表，
//   使入伍/野生高阶强者之间也能被行为树选中交火。
// 说明: 只补仇恨目标，不改我方招式 AI；招式演出仍由 CombatBrain 普攻驱动。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;

namespace Code.Realm
{
    public static class HighTierAggroService
    {
        /// <summary>单次扫描参与配对的高阶单位上限（防 O(n²) 在超高人口下失控）。</summary>
        private const int MaxPairUnits = 64;

        /// <summary>年度扫描入口（由年度管线 StepTail 调用，传入活跃超能者快照 ID）。</summary>
        public static void OnAnnualTick(List<long> actorIds)
        {
            if (!GeneCultivationConfig.EnableHighTierAggro) return;
            if (World.world == null) return;
            if (actorIds == null || actorIds.Count == 0) return;

            List<Actor> high = CollectHighTier(actorIds);
            if (high.Count < 2) return;

            float rangeSqr = GeneCultivationConfig.HighTierAggroRange * GeneCultivationConfig.HighTierAggroRange;

            for (int i = 0; i < high.Count; i++)
            {
                Actor a = high[i];
                if (a == null || !a.isAlive()) continue;
                Vector2 pa = a.current_position;

                for (int j = i + 1; j < high.Count; j++)
                {
                    Actor b = high[j];
                    if (b == null || !b.isAlive()) continue;
                    if (a == b) continue;

                    // 同王国友方不加仇恨
                    if (IsSameSide(a, b)) continue;

                    float dx = b.current_position.x - pa.x;
                    float dy = b.current_position.y - pa.y;
                    if (dx * dx + dy * dy > rangeSqr) continue;

                    if (!a.isInAggroList(b)) a.addAggro(b);
                    if (!b.isInAggroList(a)) b.addAggro(a);
                }
            }
        }

        /// <summary>收集存活、达到门槛的高阶单位（截断到配对上限）。</summary>
        private static List<Actor> CollectHighTier(List<long> actorIds)
        {
            var list = new List<Actor>();
            for (int i = 0; i < actorIds.Count && list.Count < MaxPairUnits; i++)
            {
                Actor actor = ActorLookup.ById(actorIds[i]);
                if (actor == null || !actor.isAlive()) continue;
                if (CultivationData.GetRealmTier(actor) < GeneCultivationConfig.HighTierAggroTier) continue;
                list.Add(actor);
            }
            return list;
        }

        /// <summary>同王国友方判定：双方同属一个王国即视为同阵营，不加仇恨。</summary>
        private static bool IsSameSide(Actor a, Actor b)
        {
            try
            {
                return a.kingdom != null && ReferenceEquals(a.kingdom, b.kingdom);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
