// ============================================================
// 文件: Effects/TerrainEffect.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 地形破坏、元素灾难与陨石填充。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void ApplyTerrain(Vector2 pPos, int pTier, string pElement, Actor pCaster, float pScale = 1f)
        {
            // v0.47.0：高倍速下地形演出整体跳过（每次命中都要全图遮罩采样 + 多趟格子遍历，
            // 是命中链上最重的一块；高倍速玩家看的是世界演化而不是地面焦痕）
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            try
            {
                int t = Mathf.Clamp(pTier, 1, 13);
                // v0.28.76：节流——同一格 1.5s 内只破坏一次，且 40% 概率直接跳过（否则每击都算遮罩会拖垮粒子预算）
                int cellKey = Mathf.RoundToInt(pPos.x) * 73856093 ^ Mathf.RoundToInt(pPos.y) * 19349663;
                float nowT = Time.realtimeSinceStartup;
                float lastT;
                if (DSTerrainDestruction.TerrainCooldown.TryGetValue(cellKey, out lastT) && nowT - lastT < 0.6f) return;
                if (UnityEngine.Random.value < 0.1f) return;  // v0.44.2：从40%降到10%——玩家反馈"地形破坏太差了"
                DSTerrainDestruction.TerrainCooldown[cellKey] = nowT;
                // 逐阶半径（格）：1 阶只有焦痕，13 阶才有大坑
                // v0.28.82：半径与特效尺寸统一来自 CombatBalance 定义表
                float radius = CombatBalance.Of(t).TerrainRadius * Mathf.Max(0.5f, pScale) * 1.5f;  // v0.44.2：放大1.5倍
                float chance = 0.50f + t * 0.04f;  // v0.44.2：提高破坏概率——1阶50%，高阶必破坏
                // v0.44.3：火系元素打出去直接变岩浆
                var destroyType = pElement == "fire" ? TerrainDestructionType.FireLava : TerrainDestructionType.Generic;
                Sprite mask = ElementFxArt.Burst(pElement ?? "");
                if (mask != null)
                    DSTerrainDestruction.DestroyTerrainMasked(mask, pPos, radius, chance, destroyType, pCaster);
                else
                    DSTerrainDestruction.DestroyTerrain(pPos, radius, chance, destroyType, pCaster);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>v0.29.5：按原素借用不同原版天灾——火→陨石（真实 Meteorite），雷/光→闪电，土→陨石，风/水→闪电（近似）
        /// 天灾本身会改地形/点燃/伤害，属于"世界状态"，在 2D 与 3D 视角都有效。</summary>
        public static void VanillaDisasterByElement(Vector2 pPos, int pTier, string pElement, Actor pCaster)
        {
            try
            {
                if (World.world == null) return;
                // v0.30.2：天灾**必须落在目标身上**，绝不落在施法者脚下（否则就是"自己砸自己"）
                Vector2 at = pPos;
                Actor atk = pCaster;
                if (atk != null)
                {
                    Actor tgt = atk.attack_target as Actor;
                    if (tgt == null || !tgt.isAlive()) return;        // 没有真实目标就不放天灾
                    bool hostile = atk.kingdom != null && tgt.kingdom != null && atk.kingdom.isEnemy(tgt.kingdom);
                    if (!hostile) return;                              // 只对敌对目标放
                    at = tgt.current_position;
                }
                WorldTile tile = World.world.GetTileSimple((int)at.x, (int)at.y);
                if (tile == null) return;
                string el = pElement ?? "";
                if (el == "fire" || el == "earth" || el == "metal")
                {
                    Meteorite.spawnMeteoriteDisaster(tile, null);      // 不传施法者：避免伤害归属与自我命中
                    return;
                }
                VanillaDisaster(at, pTier, el);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void VanillaDisaster(Vector2 pPos, int pTier, string pElement)
        {
            try
            {
                if (World.world == null) return;
                bool thunder = pElement == "thunder" || pElement == "light";
                if (!thunder && pTier < 11) return;   // 非雷系只在 11 阶+ 借用
                WorldTile tile = World.world.GetTileSimple((int)pPos.x, (int)pPos.y);
                if (tile == null) return;
                // v0.41.2：用户要求去掉原版闪电（MapBox.spawnLightning*）
                // if (pTier >= 12) MapBox.spawnLightningBig(tile, 0.9f);
                // else MapBox.spawnLightningMedium(tile, 0.7f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>这里先复用原版陨石的伤害与火焰，再把冲击圈的液体/深坑抬成陆地，
        /// 于是观感是"一块陆地被砸出来"。</summary>
        public static void MeteorFill(Vector2 pPos, int pTier, Actor pCaster)
        {
            try
            {
                if (World.world == null) return;
                WorldTile tile = World.world.GetTileSimple((int)pPos.x, (int)pPos.y);
                if (tile == null) return;

                // ① 原版陨石冲击（坑 + 火 + 烟）
                try
                {
                    TerraformOptions opt = AssetManager.terraform.get("meteorite");
                    if (opt != null) MapAction.damageWorld(tile, 3 + pTier / 3, opt, pCaster);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // ② 把冲击圈抬成陆地（这就是"造陆"的部分）
                int radius = Mathf.Clamp(3 + pTier / 2, 4, 12);
                Code.Realm.RealmAbilities.ReshapeLandAt(pPos, radius);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
