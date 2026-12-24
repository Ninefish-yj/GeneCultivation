using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void ApplyTerrain(Vector2 pPos, int pTier, string pElement, Actor pCaster, float pScale = 1f)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            float radius = CombatBalance.Of(t).TerrainRadius * Mathf.Max(0.5f, pScale) * 1.5f;
            ApplyTerrainAt(pPos, radius, pTier, pElement, pCaster);
        }

        /// <summary>按技巧自身半径直接破坏地形（不再借用境界半径 × 固定 scale 稀释）；火系元素 → FireLava，其余 → Generic。</summary>
        public static void ApplyTerrainAt(Vector2 pPos, float pRadius, int pTier, string pElement, Actor pCaster)
        {
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            try
            {
                int t = Mathf.Clamp(pTier, 1, 13);
                float radius = Mathf.Max(0.5f, pRadius);
                float chance = 0.50f + t * 0.04f;
                var destroyType = pElement == "fire" ? TerrainDestructionType.FireLava : TerrainDestructionType.Generic;
                DSTerrainDestruction.DestroyTerrain(pPos, radius, chance, destroyType, pCaster);
            }
            catch (System.Exception e) { Code.Core.Safe.Report("TerrainEffect", e); }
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
                catch (System.Exception e) { Code.Core.Safe.Report("TerrainEffect", e); }

                int radius = Mathf.Clamp(3 + pTier / 2, 4, 12);
                Code.Realm.RealmWorldFx.ReshapeLandAt(pPos, radius);
            }
            catch (System.Exception e) { Code.Core.Safe.Report("TerrainEffect", e); }
        }
    }
}
