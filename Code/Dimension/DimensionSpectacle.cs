using System;
using Code.Core;
using Code.Data;
using Code.Disaster;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>
    /// 维度空间在主世界的可见演出与实体后果（内容层）：
    /// 地形反应（草木疯长）、主世界裂隙（交给 DisasterManager 真实地形 + 常驻裂隙帧）、
    /// 虚空入侵者实体落点（真实敌对单位，会攻击主世界文明/空间之主与居民）。
    /// 纯画面（极光/神光/虚空之眼/降临/爆点）通过 FxBridge 交给 Combat 表现层，保持 World→Combat 无 using。
    /// 可见性分级：雏形（11 阶）只有主人身边一小圈微光、不惊动旁人；投影（12 阶）起在天幕显形并有地形/单位反应；
    /// 固化小世界（13 阶）反应半径更大（12 格）。奇观锚点取空间之主（或首位居民）在主世界的位置。
    /// </summary>
    public static class DimensionSpectacle
    {
        private static readonly string[] InvaderAssets = { "bandit", "demon", "skeleton", "zombie", "cold_one", "evil_mage" };

        // ===================== 阶段开辟 / 升档 / 承继 / 崩解 =====================

        /// <summary>11 阶雏形开辟：极小、不显于外，只在主人身边亮起一圈微光（不惊动主世界）。</summary>
        public static void PlayStageOpen(Actor pOwner, DimensionSpaceStage pStage)
        {
            if (pOwner == null) return;
            try
            {
                Vector2 pos = pOwner.current_position;
                InvokeFx(FxBridge.DimensionUpgradeFx, pos);
                if (pStage < DimensionSpaceStage.Projection) return;
                InvokeFx(FxBridge.DimensionStageOpenFx, pos);
                int radius = DimensionRealmRules.AuraRadius(pStage);
                BloomTerrain(pos, radius);
                ReactNearbyUnits(pos, radius);
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        /// <summary>固化小世界承继：新主身影通明、极光如瀑，域界余波扫过四周。</summary>
        public static void PlayInherit(Actor pNewOwner, DimensionSpaceStage pStage)
        {
            if (pNewOwner == null) return;
            try
            {
                Vector2 pos = pNewOwner.current_position;
                InvokeFx(FxBridge.DimensionStageOpenFx, pos);
                int radius = DimensionRealmRules.AuraRadius(pStage);
                BloomTerrain(pos, radius);
                ReactNearbyUnits(pos, radius);
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        /// <summary>空间崩解 / 无主遗迹：黯淡极光（有锚点位置才播）。</summary>
        public static void PlayCollapse(Vector2? pPos)
        {
            if (!pPos.HasValue) return;
            InvokeFx(FxBridge.DimensionStageDeclineFx, pPos.Value);
        }

        /// <summary>天幕稀薄（世界级异象）：在整张地图中心上方浮出紫色裂纹与虚空之眼。</summary>
        public static void PlayVeilThin(Vector2 pCenter)
        {
            InvokeFx(FxBridge.DimensionRiftOmenFx, pCenter);
        }

        // ===================== 前兆 =====================

        public static void PlayRiftOmen(Vector2 pPos, DimensionSpaceStage pStage = DimensionSpaceStage.Projection)
        {
            InvokeFx(FxBridge.DimensionRiftOmenFx, pPos);
        }

        public static void PlayInvasionOmen(Vector2 pPos, DimensionSpaceStage pStage = DimensionSpaceStage.Projection)
        {
            InvokeFx(FxBridge.DimensionInvasionOmenFx, pPos);
        }

        // ===================== 空间裂缝撕裂天幕 =====================

        /// <summary>在主世界坐标处撕开真实虚空裂隙：地形崩塌 + 常驻裂隙帧 + 持续伤害，与灾变系统同一套数据。</summary>
        public static bool OpenRiftAt(Vector2 pPos, int pLevel)
        {
            try
            {
                float power = 30f + pLevel * 4f;
                int duration = 4 + Math.Min(4, pLevel / 2);
                float scale = 1.2f + Math.Min(1.4f, pLevel * 0.12f);
                var rift = DisasterManager.SpawnRiftAt(pPos.x, pPos.y, power, duration, scale);
                return rift != null;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("DimensionSpectacle", e);
                return false;
            }
        }

        // ===================== 能量潮汐 =====================

        public static void PlayTide(Vector2 pPos)
        {
            InvokeFx(FxBridge.DimensionTideFx, pPos);
            BloomTerrain(pPos, 6);
        }

        // ===================== 操作反馈 =====================

        public static void PlayUpgrade(Actor pActor, int pNewLevel)
        {
            if (pActor == null) return;
            try { InvokeFx(FxBridge.DimensionUpgradeFx, pActor.current_position); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        public static void PlayCharge(Actor pActor)
        {
            if (pActor == null) return;
            try { InvokeFx(FxBridge.DimensionUpgradeFx, pActor.current_position); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        public static void PlayResidentJoin(Actor pAt)
        {
            if (pAt == null) return;
            try { InvokeFx(FxBridge.DimensionUpgradeFx, pAt.current_position); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        public static void PlayLifeform(Actor pActor)
        {
            if (pActor == null) return;
            try { InvokeFx(FxBridge.DimensionLifeformFx, pActor.current_position); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        public static void PlayBonusTuned(long pOwnerId)
        {
            if (pOwnerId <= 0) return;
            try
            {
                var owner = ActorLookup.ById(pOwnerId);
                if (owner != null) InvokeFx(FxBridge.DimensionUpgradeFx, owner.current_position);
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        // ===================== 虚空入侵 =====================

        /// <summary>
        /// 刷出真实敌对单位（wild 王国、对空间之主/居民带仇恨）。
        /// 击退结局：当场击溃；失守结局：留在主世界继续打劫，附近文明会被动卷入战斗。
        /// 返回实际刷出的数量。
        /// </summary>
        public static int SpawnInvaders(Vector2 pPos, int pCount, Actor pTarget, bool pRepelled)
        {
            int spawned = 0;
            try
            {
                if (World.world == null || World.world.units == null) return 0;
                string assetId = PickInvaderAsset();
                if (string.IsNullOrEmpty(assetId)) return 0;

                for (int i = 0; i < pCount; i++)
                {
                    WorldTile tile = FindAdjacentTile(pPos, i);
                    if (tile == null) continue;

                    Actor invader = null;
                    try
                    {
                        invader = World.world.units.spawnNewUnit(assetId, tile, false, false, 0.6f, null);
                    }
                    catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
                    if (invader == null) continue;
                    spawned++;

                    try
                    {
                        if (invader.kingdom == null)
                        {
                            Kingdom wild = World.world.kingdoms_wild.get(invader.asset.kingdom_id_wild);
                            if (wild != null) invader.setKingdom(wild);
                        }
                    }
                    catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }

                    try
                    {
                        var data = ActorDataAccessor.GetData(invader);
                        if (data == null)
                        {
                            data = new ActorData();
                            ActorDataAccessor.SetData(invader, data);
                        }
                        if (data.custom_data_float == null)
                            data.custom_data_float = new CustomDataContainer<float>();
                        data.custom_data_float["ds_dimension_invader"] = 1f;
                    }
                    catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }

                    if (pTarget != null && pTarget.isAlive())
                    {
                        Code.Core.Safe.Run("DimensionSpectacle", () => invader.addAggro(pTarget));
                    }

                    Vector2 spawnPos = tile.pos;
                    InvokeFx(FxBridge.DimensionInvaderFx, spawnPos);
                    if (pRepelled)
                    {
                        InvokeFx(FxBridge.DimensionInvaderBurstFx, spawnPos);
                        DealDamage(invader, invader.getHealth() + 999f);
                    }
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
            return spawned;
        }

        // ===================== 地形 / 单位反应 =====================

        private static void BloomTerrain(Vector2 pCenter, int pRadius)
        {
            try
            {
                if (World.world == null) return;
                TopTileType forest = null;
                try { forest = AssetManager.top_tiles.get("forest"); }
                catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }

                int cx = Mathf.RoundToInt(pCenter.x);
                int cy = Mathf.RoundToInt(pCenter.y);
                int r2 = pRadius * pRadius;
                for (int dx = -pRadius; dx <= pRadius; dx++)
                {
                    for (int dy = -pRadius; dy <= pRadius; dy++)
                    {
                        if (dx * dx + dy * dy > r2) continue;
                        WorldTile tile = World.world.GetTileSimple(cx + dx, cy + dy);
                        if (tile == null || tile.is_liquid) continue;
                        float roll = UnityEngine.Random.value;
                        if (roll < 0.30f && forest != null)
                        {
                            MapAction.growGreens(tile, forest);
                        }
                        else if (roll < 0.45f)
                        {
                            MapAction.increaseTile(tile, false, "flash");
                        }
                    }
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        /// <summary>空间升档 / 小世界承继的余波：范围内修者感到威压并得一线顿悟（失控 −8、超能能量 +3%）。</summary>
        private static void ReactNearbyUnits(Vector2 pCenter, int pRadius)
        {
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var units)) return;
                float r2 = pRadius * pRadius;
                for (int i = 0; i < units.Count; i++)
                {
                    Actor actor = units[i];
                    if (actor == null || !actor.isAlive()) continue;
                    Vector2 pos;
                    try { pos = actor.current_position; } catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); continue; }
                    float dx = pos.x - pCenter.x;
                    float dy = pos.y - pCenter.y;
                    if (dx * dx + dy * dy > r2) continue;
                    try
                    {
                        if (CultivationData.GetRealmTier(actor) <= 0) continue;
                        float turb = CultivationData.GetTurbulence(actor);
                        if (turb > 0f) CultivationData.SetTurbulence(actor, Mathf.Max(0f, turb - 8f));
                        float energy = CultivationData.GetEnergy(actor);
                        if (energy > 0f) CultivationData.SetEnergy(actor, energy * 1.03f);
                    }
                    catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }

        // ===================== 内部辅助 =====================

        private static void InvokeFx(Action<Vector2> pFx, Vector2 pPos)
        {
            if (pFx == null) return;
            Code.Core.Safe.Run("DimensionSpectacle", () => pFx(pPos));
        }

        private static string PickInvaderAsset()
        {
            for (int i = 0; i < InvaderAssets.Length; i++)
            {
                try
                {
                    if (AssetManager.actor_library.has(InvaderAssets[i])) return InvaderAssets[i];
                }
                catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
            }
            return null;
        }

        private static WorldTile FindAdjacentTile(Vector2 pPos, int pIndex)
        {
            try
            {
                int bx = Mathf.RoundToInt(pPos.x);
                int by = Mathf.RoundToInt(pPos.y);
                for (int i = 0; i < 14; i++)
                {
                    int dx = UnityEngine.Random.Range(-3, 4);
                    int dy = UnityEngine.Random.Range(-3, 4);
                    if (i == 0 && pIndex == 0) { dx = 0; dy = 0; }
                    WorldTile t = World.world.GetTileSimple(bx + dx, by + dy);
                    if (t != null && !t.is_liquid) return t;
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
            return null;
        }

        private static void DealDamage(Actor pActor, float pDamage)
        {
            if (pActor == null || !pActor.isAlive() || pDamage <= 0f) return;
            try
            {
                int hpLoss = (int)Math.Floor(pDamage);
                if (hpLoss <= 0) return;
                pActor.changeHealth(-hpLoss);
                if (!pActor.hasHealth())
                {
                    if (pActor.batch != null && pActor.batch.c_check_deaths != null)
                    {
                        if (!pActor.batch.c_check_deaths.Contains(pActor)) pActor.batch.c_check_deaths.Add(pActor);
                    }
                    pActor.checkCallbacksOnDeath();
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionSpectacle", e); }
        }
    }
}