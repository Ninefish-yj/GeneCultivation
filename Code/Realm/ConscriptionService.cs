// ============================================================
// 文件: Code/Realm/ConscriptionService.cs
// 职责: 高阶境界强制入伍（v0.59.41）
//   登神级(11阶+)无王国强者：优先编入最近的文明王国；无文明王国可投且文明资产
//   可用时自立王国。仅做王国归属，不主动向任何王国宣战——入伍本身不拉战争。
//   高阶强者之间的敌对交火由 HighTierAggroService 个体仇恨链与原版自然战争演化负责。
// 说明: 不改我方战斗 AI；敌我判定仍由原版 kingdom.isEnemy 链负责。
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;

namespace Code.Realm
{
    public static class ConscriptionService
    {
        /// <summary>文明王国总数上限：超过后只编入现有王国，不再新立国（防王国数量爆炸）</summary>
        private const int MaxCivKingdoms = 20;

        /// <summary>年度扫描入口（由年度管线 StepTail 调用，传入活跃超能者快照 ID）</summary>
        public static void OnAnnualTick(List<long> actorIds)
        {
            if (!GeneCultivationConfig.EnableConscription) return;
            if (World.world == null || World.world.kingdoms == null) return;
            if (actorIds == null || actorIds.Count == 0) return;

            List<Kingdom> civKingdoms = CollectCivKingdoms();

            foreach (long id in actorIds)
            {
                Actor actor = ActorLookup.ById(id);
                if (actor == null || !actor.isAlive()) continue;

                int tier = CultivationData.GetRealmTier(actor);
                if (tier < GeneCultivationConfig.ConscriptionTier) continue;

                // 已属文明王国：不重复入伍（野生王国/无王国才纳入）
                if (actor.hasKingdom() && actor.kingdom != null && actor.kingdom.isCiv()) continue;

                // 仅归属王国，不主动宣战；开战由个体仇恨链/原版战争演化负责。
                Conscript(actor, civKingdoms);
            }
        }

        /// <summary>收集当前全部文明王国</summary>
        private static List<Kingdom> CollectCivKingdoms()
        {
            var list = new List<Kingdom>();
            var all = World.world.kingdoms.list;
            if (all == null) return list;
            for (int i = 0; i < all.Count; i++)
            {
                Kingdom k = all[i];
                if (k != null && k.isCiv()) list.Add(k);
            }
            return list;
        }

        /// <summary>把强者编入王国；返回其归属王国，失败返回 null</summary>
        private static Kingdom Conscript(Actor actor, List<Kingdom> civKingdoms)
        {
            int tier = CultivationData.GetRealmTier(actor);

            // 1) 已有文明王国：编入距离最近的一个
            if (civKingdoms.Count > 0)
            {
                Kingdom nearest = FindNearest(actor, civKingdoms);
                if (nearest != null)
                {
                    actor.joinKingdom(nearest);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()}({tier}阶) 入伍王国 [{nearest.data.name}]");
                    return nearest;
                }
            }

            // 2) 无文明王国可投：自立王国（受王国总数上限与文明资产可用性保护）
            if (civKingdoms.Count >= MaxCivKingdoms) return null;
            if (!CanFoundCiv(actor)) return null;

            Kingdom founded = World.world.kingdoms.makeNewCivKingdom(actor, null, true);
            if (founded != null)
            {
                civKingdoms.Add(founded);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()}({tier}阶) 立国 [{founded.data.name}]");
            }
            return founded;
        }

        /// <summary>找距离单位最近的文明王国（平方距离比较，避免开方）</summary>
        private static Kingdom FindNearest(Actor actor, List<Kingdom> civKingdoms)
        {
            Kingdom best = null;
            float bestSqr = float.MaxValue;
            Vector2 p = actor.current_position;
            for (int i = 0; i < civKingdoms.Count; i++)
            {
                Kingdom k = civKingdoms[i];
                if (k == null) continue;
                Vector3 loc = k.location;
                float dx = loc.x - p.x;
                float dy = loc.y - p.y;
                float sqr = dx * dx + dy * dy;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = k;
                }
            }
            return best;
        }

        /// <summary>校验单位具备可立国的文明资产（否则原版 newCivKingdom 取不到王国资产会崩）</summary>
        private static bool CanFoundCiv(Actor actor)
        {
            if (actor.asset == null) return false;
            string civId = actor.asset.kingdom_id_civilization;
            if (string.IsNullOrEmpty(civId)) return false;
            return AssetManager.kingdoms != null && AssetManager.kingdoms.get(civId) != null;
        }
    }
}
