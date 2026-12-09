
using System;
using UnityEngine;
using Code.Core;

namespace Code.Realm
{
    public static class RealmWorldFx
    {
        public static void BigSceneFxAt(Vector2 pos, float shockRadius, bool shake = true)
        {
            try
            {
                Code.Combat.Fx.CombatFxDirector.Shockwave(pos, shockRadius);
                Code.Combat.Fx.CombatFxCinema.SlowMo(0.35f, 0.28f);
            }
            catch (Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
            if (!shake) return;
            try
            {
                Code.Combat.Fx.FxShakeGate.Request(0.55f, 0.02f, 9f, true, true);
            }
            catch (Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
        }

        // 地形抬升只在显式落点显化（13 阶维度打击 MeteorFill、陨石事件落点）；
        // 不再由年度结算被动扫描单位周边自动填海造陆，避免大能路过就把水域/深坑抽干。
        public static void ReshapeLandAt(Vector2 pos, int radius)
        {
            try
            {
                if (World.world == null) return;
                TileType land = Code.Dimension.DimensionWorldManager.ResolveLandTileForAbility();
                if (land == null) return;
                int cx = (int)pos.x, cy = (int)pos.y;
                int changed = 0;
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (dx * dx + dy * dy > radius * radius) continue;
                        WorldTile tile = World.world.GetTileSimple(cx + dx, cy + dy);
                        if (tile == null || tile.Type == null) continue;
                        try
                        {
                            bool liquidish = tile.Type.liquid;
                            bool tooLow = tile.Type.id != null && (tile.Type.id.Contains("pit") || tile.Type.id.Contains("ocean") || tile.Type.id.Contains("deep"));
                            if (!liquidish && !tooLow) continue;
                            MapAction.terraformMain(tile, land, AssetManager.terraform.get("nothing"));
                            if (tile.top_type != null) MapAction.removeGreens(tile);
                            changed++;
                        }
                        catch (Exception) { }
                    }
                }
                if (changed > 0 && GeneCultivationConfig.EnableRichFx)
                {
                    // 造陆落点只出瞬时冲击环提示，不铺持续元素域阵/字环；领域字环仅由领域展开主动挂出。
                    try { Code.Combat.Fx.CombatFxDirector.Shockwave(pos, radius * 1.1f); } catch (Exception) { }
                }
            }
            catch (Exception e) { DSDebug.Verbose("[造陆] 失败: " + e.Message); }
        }
    }
}
