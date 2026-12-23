using Code.Combat.AI;
using Code.Combat.Fx.PixelFx;
using Code.Core;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 招式施放时的目标解析：玩家从技能栏施放时不会传目标，单位也可能还没有 attack_target，
    /// 之前直接退化成「身前固定 1.2 格空地」，于是敌人毫发无损、特效也朝空处飞。
    /// 这里补一层就近锁定：显式目标 → 单位当前攻击目标 → 射程内最近的敌方单位（优先正前方），
    /// 让落点、朝向、伤害中心三处读到同一个目标。
    /// 只读查询，不改单位的发泄目标状态，AI 决策不受影响。
    /// </summary>
    internal static class TechniqueAim
    {
        /// <summary>搜索半径下限（格）：再近的战技也要能摸到身边的敌人。</summary>
        private const float MinSearchTiles = 6f;

        /// <summary>相邻区块扫描半径（Finder.getUnitsFromChunk 的分块半径）。</summary>
        private const int ChunkRadius = 8;

        public static Actor Resolve(Actor pCaster, TechniqueDef pDef, Actor pExplicit)
        {
            if (pCaster == null) return null;
            if (IsValid(pCaster, pExplicit)) return pExplicit;

            Actor combatTarget = null;
            try { combatTarget = pCaster.attack_target as Actor; }
            catch (System.Exception) { combatTarget = null; }
            if (IsValid(pCaster, combatTarget)) return combatTarget;

            return NearestEnemy(pCaster, pDef);
        }

        private static bool IsValid(Actor pCaster, Actor pCandidate)
        {
            try { return pCandidate != null && pCandidate != pCaster && pCandidate.isAlive(); }
            catch (System.Exception) { return false; }
        }

        private static Actor NearestEnemy(Actor pCaster, TechniqueDef pDef)
        {
            try
            {
                if (World.world == null) return null;
                Vector2 self = pCaster.current_position;
                WorldTile tile = World.world.GetTileSimple((int)self.x, (int)self.y);
                if (tile == null) return null;

                float rangeTiles = SearchTiles(pDef);
                var nearby = WorldQuery.SnapshotNearby(tile, ChunkRadius, rangeTiles, false);
                if (nearby == null || nearby.Count == 0) return null;

                float face = pCaster.flip ? 1f : -1f;   // WorldBox：flip=true 面向 +x
                Actor bestFront = null;
                float bestFrontDist = float.MaxValue;
                Actor bestAny = null;
                float bestAnyDist = float.MaxValue;

                for (int i = 0; i < nearby.Count; i++)
                {
                    Actor a = nearby[i];
                    if (!IsValid(pCaster, a)) continue;
                    if (!CombatBrain.IsEnemy(pCaster, a)) continue;
                    float d = Vector2.Distance(self, a.current_position);
                    if (d > rangeTiles) continue;
                    if (d < bestAnyDist) { bestAnyDist = d; bestAny = a; }
                    // 正前方半空间（留 0.5 格容差，贴身的侧向敌人仍算可打）
                    if ((a.current_position.x - self.x) * face >= -0.5f && d < bestFrontDist)
                    {
                        bestFrontDist = d;
                        bestFront = a;
                    }
                }
                return bestFront ?? bestAny;
            }
            catch (System.Exception ex)
            {
                Safe.Report("TechniqueAim", ex);
                return null;
            }
        }

        /// <summary>射程（格）：定向飞行类按帧书最大射程换算，其余按招式半径放大，统一托底 6 格。</summary>
        private static float SearchTiles(TechniqueDef pDef)
        {
            float tiles = MinSearchTiles;
            if (pDef == null) return tiles;
            float radiusTiles = Mathf.Max(1.5f, pDef.Radius) * 3f;
            if (radiusTiles > tiles) tiles = radiusTiles;
            try
            {
                float aimPx = PxTechniqueDirection.MaxRangePxOf(pDef.Id);
                if (aimPx > 0f) tiles = Mathf.Max(tiles, aimPx / 32f);
            }
            catch (System.Exception) { }
            return tiles;
        }
    }
}
