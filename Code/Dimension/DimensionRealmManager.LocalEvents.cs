using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        private sealed partial class LiveWorld
        {
            private HashSet<int> Occupied()
            {
                var result = new HashSet<int>();
                foreach (var a in SceneUnits())
                    if (a.health > 0) result.Add(a.x + a.y * Grid.Width);
                return result;
            }

            private bool CanChange(int x, int y, HashSet<int> occupied)
            {
                var r = Space.Region;
                int cell = x + y * Grid.Width;
                return Grid.CanStand(x, y) && !Blocked(cell) && !occupied.Contains(cell)
                    && (x != r.GateX || y != r.GateY) && (x != r.AnchorX || y != r.AnchorY);
            }

            internal bool OpenLocalRift(int x, int y)
            {
                var occupied = Occupied();
                bool opened = false;
                for (int dy = -2; dy <= 2; dy++)
                    for (int dx = -2; dx <= 2; dx++)
                    {
                        if (Math.Abs(dx) + Math.Abs(dy) > 2 || !CanChange(x + dx, y + dy, occupied)) continue;
                        Ecology.Set(x + dx, y + dy, DimensionTerrainPalette.DefaultVoidTileId);
                        opened = true;
                    }
                return opened;
            }

            internal void Bloom(int x, int y)
            {
                var occupied = Occupied();
                for (int dy = -2; dy <= 2; dy++)
                    for (int dx = -2; dx <= 2; dx++)
                        if (CanChange(x + dx, y + dy, occupied))
                            Ecology.Set(x + dx, y + dy, DimensionSceneBrush.SeedGrass(Grid.Get(x + dx, y + dy)));
            }

            internal void HitVisitors(int x, int y)
            {
                foreach (var view in Visitors)
                {
                    if (Math.Abs(view.x - x) > 8 || Math.Abs(view.y - y) > 8) continue;
                    var actor = _sources[-view.id];
                    if (Away(actor) && actor.isAlive()) DealDamage(actor, actor.getHealth() * 0.10f);
                }
            }

            internal int Invade(int x, int y, int count, bool repelled)
            {
                var occupied = Occupied();
                int spawned = 0;
                for (int radius = 0; radius <= 8 && spawned < count; radius++)
                    for (int dy = -radius; dy <= radius && spawned < count; dy++)
                        for (int dx = -radius; dx <= radius && spawned < count; dx++)
                        {
                            if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != radius ||
                                !CanChange(x + dx, y + dy, occupied)) continue;
                            // 击退时入侵者已在本轮消灭，只有失守后的幸存者进本地图存档。
                            if (!repelled)
                            {
                                var asset = AssetManager.actor_library.get(DimensionSpectacle.PickInvaderAsset());
                                DimensionSceneSpawn.AddInvader(Map, asset, x + dx, y + dy);
                            }
                            spawned++;
                        }
                return spawned;
            }
        }
    }
}
