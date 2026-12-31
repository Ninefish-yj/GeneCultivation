
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Realm.Prototype
{
    public static class SummonEngine
    {
        public const int MAX_ACTIVE = 4;

        private const float LIFETIME = 8f;

        private sealed class SummonedUnit
        {
            public Actor Actor;
            public float Remaining;
        }

        private static readonly List<SummonedUnit> _active = new List<SummonedUnit>();

        private static string PickAsset(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "wolf";
            switch (pEntry.Series)
            {
                // 注：火系/水系技巧的现役映射在 SummonAssetTable，PickAsset 只作系别兜底。
                case AbilitySeries.Beast: return RandomUnit("wolf", "bear");
                case AbilitySeries.Body: return "bear";
                case AbilitySeries.Perception:
                case AbilitySeries.Mind: return RandomUnit("bee", "ghost");
                case AbilitySeries.Space:
                case AbilitySeries.Time: return "ghost";
                case AbilitySeries.Life: return RandomUnit("bee", "crab");
                case AbilitySeries.Death: return RandomUnit("skeleton", "ghost");
                case AbilitySeries.Fate: return RandomUnit("ghost", "bee");
                case AbilitySeries.Machine: return "crab";
                case AbilitySeries.Concept: return RandomUnit("ghost", "bee");
                default: return RandomUnit("bee", "crab");
            }
        }

        private static string RandomUnit(string a, string b)
        {
            return UnityEngine.Random.value < 0.5f ? a : b;
        }

        public static void TrySummon(Actor owner, Actor target, AbilityCodexEntry pEntry, int count = 1, Vector2? atPos = null, string overrideAssetId = null)
        {
            if (owner == null || pEntry == null) return;
            if (!owner.isAlive()) return;
            if (World.world == null || World.world.units == null) return;
            count = Mathf.Max(1, count);

            Vector2 anchor = target != null ? target.current_position
                : atPos.HasValue ? atPos.Value
                : owner.current_position;

            for (int i = 0; i < count; i++)
            {
                if (_active.Count >= MAX_ACTIVE) return;
                if (!SpawnOne(owner, target, anchor, pEntry, overrideAssetId)) return;
            }
        }

        private static bool SpawnOne(Actor owner, Actor target, Vector2 anchor, AbilityCodexEntry pEntry, string overrideAssetId = null)
        {
            WorldTile tile = FindAdjacentTile(anchor);
            if (tile == null) return false;

            try
            {
                string asset = PickAsset(pEntry);
                // 优先技巧/条目级映射（SummonAssetTable）：库内存在才采用，缺失仍走上面的系别兜底。
                string tableAsset;
                if (SummonAssetTable.TryGet(pEntry.Id, out tableAsset) && AssetManager.actor_library.has(tableAsset))
                    asset = tableAsset;
                if (!string.IsNullOrEmpty(overrideAssetId) && AssetManager.actor_library.has(overrideAssetId))
                    asset = overrideAssetId;
                Actor summoned = World.world.units.spawnNewUnit(asset, tile, false, false, 0.6f, null);
                if (summoned == null) return false;

                if (summoned.kingdom == null)
                {
                    try
                    {
                        Kingdom wildKingdom = World.world.kingdoms_wild.get(summoned.asset.kingdom_id_wild);
                        if (wildKingdom != null)
                        {
                            summoned.setKingdom(wildKingdom);
                        }
                    }
                    catch (System.Exception ksEx)
                    { Code.Core.Safe.Report("SummonEngine", ksEx); }
                }

                var sumData = Code.Data.ActorDataAccessor.GetData(summoned);
                if (sumData == null) { sumData = new ActorData(); Code.Data.ActorDataAccessor.SetData(summoned, sumData); }
                if (sumData.custom_data_float == null)
                    sumData.custom_data_float = new CustomDataContainer<float>();
                sumData.custom_data_float["ds_summoned"] = 1f;
                _active.Add(new SummonedUnit { Actor = summoned, Remaining = LIFETIME });

                if (target != null)
                {
                    Code.Core.Safe.Run("SummonEngine", () => { summoned.addAggro(target); });
                }
                return true;
            }
            catch (System.Exception dsEx)
            {
                Code.Core.Safe.Report("SummonEngine", dsEx);
                return false;
            }
        }

        public static void Tick(float dt)
        {
            if (World.world == null)
            {
                if (_active.Count > 0) _active.Clear();
                return;
            }
            if (_active.Count == 0) return;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var s = _active[i];
                if (s.Actor == null || !s.Actor.isAlive())
                {
                    _active.RemoveAt(i);
                    continue;
                }
                s.Remaining -= dt;
                if (s.Remaining <= 0f)
                {
                    Code.Core.Safe.Run("SummonEngine", () => { s.Actor.removeByMetamorphosis(); });
                    _active.RemoveAt(i);
                }
            }
        }

        public static void ClearAll()
        {
            _active.Clear();
        }

        private static WorldTile FindAdjacentTile(Vector2 pos)
        {
            try
            {
                for (int i = 0; i < 12; i++)
                {
                    int dx = UnityEngine.Random.Range(-2, 3);
                    int dy = UnityEngine.Random.Range(-2, 3);
                    if (dx == 0 && dy == 0) continue;
                    WorldTile t = World.world.GetTileSimple((int)(pos.x + dx), (int)(pos.y + dy));
                    if (t != null && !t.is_liquid) return t;
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("SummonEngine", e); }
            return null;
        }
    }
}
