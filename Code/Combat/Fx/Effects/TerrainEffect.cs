using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void ApplyTerrain(Vector2 pPos, int pTier, string pElement, Actor pCaster, float pScale = 1f)
        {
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            try
            {
                int t = Mathf.Clamp(pTier, 1, 13);
                int cellKey = Mathf.RoundToInt(pPos.x) * 73856093 ^ Mathf.RoundToInt(pPos.y) * 19349663;
                float nowT = Time.realtimeSinceStartup;
                float lastT;
                if (DSTerrainDestruction.TerrainCooldown.TryGetValue(cellKey, out lastT) && nowT - lastT < 0.6f) return;
                if (UnityEngine.Random.value < 0.1f) return;
                DSTerrainDestruction.TerrainCooldown[cellKey] = nowT;
                float radius = CombatBalance.Of(t).TerrainRadius * Mathf.Max(0.5f, pScale) * 1.5f;
                float chance = 0.50f + t * 0.04f;
                var destroyType = pElement == "fire" ? TerrainDestructionType.FireLava : TerrainDestructionType.Generic;
                Sprite mask = ElementFxArt.Burst(pElement ?? "");
                if (mask != null)
                    DSTerrainDestruction.DestroyTerrainMasked(mask, pPos, radius, chance, destroyType, pCaster);
                else
                    DSTerrainDestruction.DestroyTerrain(pPos, radius, chance, destroyType, pCaster);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void VanillaDisasterByElement(Vector2 pPos, int pTier, string pElement, Actor pCaster)
        {
            try
            {
                if (World.world == null) return;
                Vector2 at = pPos;
                Actor atk = pCaster;
                if (atk != null)
                {
                    Actor tgt = atk.attack_target as Actor;
                    if (tgt == null || !tgt.isAlive()) return;
                    bool hostile = atk.kingdom != null && tgt.kingdom != null && atk.kingdom.isEnemy(tgt.kingdom);
                    if (!hostile) return;
                    at = tgt.current_position;
                }
                WorldTile tile = World.world.GetTileSimple((int)at.x, (int)at.y);
                if (tile == null) return;
                string el = pElement ?? "";
                if (el == "fire" || el == "earth" || el == "metal")
                {
                    Meteorite.spawnMeteoriteDisaster(tile, null);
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
                if (!thunder && pTier < 11) return;
                WorldTile tile = World.world.GetTileSimple((int)pPos.x, (int)pPos.y);
                if (tile == null) return;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void MeteorFill(Vector2 pPos, int pTier, Actor pCaster)
        {
            try
            {
                if (World.world == null) return;
                WorldTile tile = World.world.GetTileSimple((int)pPos.x, (int)pPos.y);
                if (tile == null) return;

                try
                {
                    TerraformOptions opt = AssetManager.terraform.get("meteorite");
                    if (opt != null) MapAction.damageWorld(tile, 3 + pTier / 3, opt, pCaster);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                int radius = Mathf.Clamp(3 + pTier / 2, 4, 12);
                Code.Realm.RealmWorldFx.ReshapeLandAt(pPos, radius);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
