
using System;
using Code.UI;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;

namespace Code.Disaster
{
    public class RiftModifiedTile
    {
        public int X;
        public int Y;
        public TileType OriginalType;
        public TopTileType OriginalTop;
    }

    public class VoidRift
    {
        public int Id;
        public float X;
        public float Y;
        public float Power;
        public int BirthYear;
        public int Duration;
        public bool IsActive;
        public bool VisualApplied;
        public float VisualScale = 1f;
        public int NextPulseTime;
        public List<RiftModifiedTile> ModifiedTiles = new List<RiftModifiedTile>();
        /// <summary>常驻定格帧句柄：裂隙持续期挂最大张开帧，消散时先行 Kill 再播收拢段。</summary>
        public Code.Core.IFxHandle AnchorVisual;
    }

    public static partial class DisasterManager
    {
        private static float _barrierIntegrity = 100f;
        private static float _barrierDecayRate = 0f;
        private static readonly List<VoidRift> _rifts = new List<VoidRift>();
        private static int _riftIdCounter = 0;
        private static bool _initialized = false;
        private static bool _barrierBrokenApplied = false;
        /// <summary>读档恢复后当年跳过一次年度衰减重算（一次性标记）：存档衰减率是上一年结算快照，当年不被当前单位重算覆盖。</summary>
        private static bool _deferDecayRecalcOnce = false;

        private const float RIFT_SPAWN_THRESHOLD = 80f;
        private const float RIFT_CRITICAL_THRESHOLD = 30f;
        private const int MAX_RIFTS = 10;

        public static void Init()
        {
            _barrierIntegrity = 100f;
            _barrierDecayRate = 0f;
            _barrierBrokenApplied = false;
            _deferDecayRecalcOnce = false;
            _rifts.Clear();
            _riftIdCounter = 0;
            _initialized = true;
            DSDebug.Verbose("灾变系统初始化完成，天地屏障完整度=100%");
        }


        public static float GetRiftSpawnThreshold() { return RIFT_SPAWN_THRESHOLD; }
        public static void OnAnnualTick()
        {
            if (!_initialized) Init();

            // 读档恢复的当年：跳过一次年度衰减重算，保留存档衰减率；下一年起按当前单位重新结算。
            if (_deferDecayRecalcOnce)
            {
                _deferDecayRecalcOnce = false;
            }
            else
            {
                CalculateBarrierDecay();
            }

            _barrierIntegrity = Mathf.Clamp(_barrierIntegrity - _barrierDecayRate, 0f, 100f);

            if (_barrierDecayRate < 0.5f && _barrierIntegrity < 100f)
            {
                _barrierIntegrity = Mathf.Clamp(_barrierIntegrity + 0.3f, 0f, 100f);
            }

            float activeRepair = CalculateActiveRepair();
            if (activeRepair > 0f && _barrierIntegrity < 100f)
            {
                _barrierIntegrity = Mathf.Clamp(_barrierIntegrity + activeRepair, 0f, 100f);
            }

            if (_barrierIntegrity <= 0f && _barrierDecayRate >= 0.5f)
            {
                ApplyWorldMadness();
            }

            if (Code.Core.GeneCultivationConfig.EnableVoidRifts)
            {
                if (_barrierIntegrity < RIFT_SPAWN_THRESHOLD && _rifts.Count < MAX_RIFTS)
                {
                    float spawnChance = (RIFT_SPAWN_THRESHOLD - _barrierIntegrity) / RIFT_SPAWN_THRESHOLD * 0.3f;
                    if (_barrierIntegrity < RIFT_CRITICAL_THRESHOLD)
                        spawnChance *= 2f;

                    if (Realm.RealmFeatures.HasTrueGodInWorld())
                    {
                        spawnChance *= 0.80f;
                    }

                    if (UnityEngine.Random.value < spawnChance)
                    {
                        SpawnRift();
                    }
                }

                ApplyRiftDamage();
            }

            UpdateRifts();
        }


        public static void TickRiftPulse()
        {
        }

        private static float CalculateActiveRepair()
        {
            float repair = 0f;
            var ids = GetActiveCultivatorIds();
            foreach (long id in ids)
            {
                Actor actor = FindActorById(id);
                if (actor == null) continue;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier >= 8)
                    repair += 0.04f * (tier - 7);
            }
            return repair;
        }

        private static void ApplyWorldMadness()
        {
            if (World.world == null || World.world.units == null) return;

            var highTiers = new List<Actor>();
            var ids = GetActiveCultivatorIds();
            foreach (long id in ids)
            {
                Actor actor = FindActorById(id);
                if (actor == null || !actor.isAlive()) continue;
                if (CultivationData.GetRealmTier(actor) >= 8)
                    highTiers.Add(actor);
            }
            if (highTiers.Count < 2) return;

            Actor primeTarget = null;
            float worstTurb = -1f;
            foreach (Actor a in highTiers)
            {
                float turb = CultivationData.GetTurbulence(a);
                if (turb > worstTurb) { worstTurb = turb; primeTarget = a; }
            }

            foreach (Actor a in highTiers)
            {
                foreach (Actor b in highTiers)
                {
                    if (b == a) continue;
                    if (!a.isInAggroList(b))
                        a.addAggro(b);
                }
                if (primeTarget != null && primeTarget != a)
                    SetAttackTargetViaReflection(a, primeTarget);
            }

            DSDebug.Warning($"[GeneCultivation] 天地狂乱：{highTiers.Count}名高阶超能者陷入互相仇恨，失控最严重的{primeTarget?.getName()}被全员围杀，直至屏障恢复");
        }

        private static void SetAttackTargetViaReflection(Actor attacker, Actor target)
        {
            try
            {
                var field = typeof(BaseSimObject).GetField("attack_target",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                if (field != null)
                    field.SetValue(attacker, target);
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("Disaster", e); }
        }

        private static void CalculateBarrierDecay()
        {
            float decay = 0f;
            var ids = GetActiveCultivatorIds();

            foreach (long id in ids)
            {
                Actor actor = FindActorById(id);
                if (actor == null) continue;
                int tier = CultivationData.GetRealmTier(actor);
                float turb = CultivationData.GetTurbulence(actor);

                if (tier >= 8)
                {
                    decay += (tier - 7) * 0.05f;
                    if (turb > 50f)
                        decay += (turb - 50f) * 0.01f;
                }

                if (tier >= 12 && turb > 70f)
                {
                    decay += (turb - 70f) * 0.05f;
                }
            }

            _barrierDecayRate = decay;
        }

        private static void SpawnRift()
        {
            if (World.world == null) return;

            float x = UnityEngine.Random.Range(0, Mathf.Max(1f, MapBox.width));
            float y = UnityEngine.Random.Range(0, Mathf.Max(1f, MapBox.height));
            float power = UnityEngine.Random.Range(10f, 30f) * (1f + (100f - _barrierIntegrity) / 100f);
            int duration = UnityEngine.Random.Range(3, 10);
            float visualScale = UnityEngine.Random.Range(0.9f, 2.6f);
            SpawnRiftAt(x, y, power, duration, visualScale);
        }

        /// <summary>
        /// 在指定世界坐标生成裂隙（维度空间「空间裂缝撕裂天幕」等外部奇观入口）：
        /// 与灾变自动裂隙同一套数据——地形撕裂 + 破开/常驻/收拢三段帧书 + 年度脉冲伤害，可见且会恢复。
        /// </summary>
        public static VoidRift SpawnRiftAt(float pX, float pY, float pPower, int pDuration, float pVisualScale)
        {
            if (World.world == null) return null;

            try
            {
                float x = Mathf.Clamp(pX, 1f, Mathf.Max(1f, MapBox.width - 2f));
                float y = Mathf.Clamp(pY, 1f, Mathf.Max(1f, MapBox.height - 2f));

                var rift = new VoidRift
                {
                    Id = ++_riftIdCounter,
                    X = x,
                    Y = y,
                    Power = Mathf.Max(1f, pPower),
                    BirthYear = GetCurrentYear(),
                    Duration = Mathf.Max(1, pDuration),
                    IsActive = true,
                    VisualScale = Mathf.Clamp(pVisualScale, 0.8f, 2.6f)
                };
                _rifts.Add(rift);

                Code.Core.Safe.Run("Disaster", () => { Code.Core.DSGlobalStats.IncrementDisasterCount(); });

                ApplyRiftVisualEffect(rift);

                try { FillRiftTerrain(rift); }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("Disaster", dsEx); }

                try { PlayRiftOpening(rift); }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("Disaster", dsEx); }

                DSDebug.Verbose(string.Format("[GeneCultivation] 虚空裂隙生成! 位置=({0:F0},{1:F0}) 强度={2:F1} 尺寸={3:F2} 持续={4}年",
                    rift.X, rift.Y, rift.Power, rift.VisualScale, rift.Duration));
                return rift;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("Disaster", e);
                return null;
            }
        }

        /// <summary>
        /// 读档恢复：把存档快照中的裂隙清单与地块原始记录一次性写回管理器（须在 <see cref="Init"/> 之后调用）。
        /// 只还原内存状态与地块原始标识，不再改写当前地形——存档时地形已是裂隙后状态；
        /// 地块原始类型 id 解析失败时留空，到期回滚时跳过该格，沿用 <see cref="RestoreRiftVisualEffect"/> 判空逻辑。
        /// </summary>
        public static void RestoreRifts(BarrierSaveCore.RiftSaveSnapshot pSnapshot)
        {
            _rifts.Clear();
            if (pSnapshot == null)
            {
                _riftIdCounter = 0;
                return;
            }

            foreach (var rec in pSnapshot.Rifts)
            {
                if (rec == null) continue;
                var rift = new VoidRift
                {
                    Id = rec.Id,
                    X = rec.X,
                    Y = rec.Y,
                    Power = rec.Power,
                    BirthYear = rec.BirthYear,
                    Duration = rec.Duration,
                    IsActive = rec.IsActive,
                    VisualScale = rec.VisualScale,
                    NextPulseTime = rec.NextPulseTime,
                    ModifiedTiles = new List<RiftModifiedTile>(),
                };

                foreach (var tile in rec.ModifiedTiles)
                {
                    if (tile == null) continue;
                    rift.ModifiedTiles.Add(new RiftModifiedTile
                    {
                        X = tile.X,
                        Y = tile.Y,
                        OriginalType = ResolveSavedTileType(tile.OriginalType),
                        OriginalTop = ResolveSavedTopTileType(tile.OriginalTop),
                    });
                }
                _rifts.Add(rift);
            }

            // 计数器优先取存档值；存档缺失（<=0）时由清单最大 Id 恢复，避免新裂隙 Id 与旧档撞号。
            _riftIdCounter = Mathf.Max(pSnapshot.RiftIdCounter, GetRecoveredRiftIdCounter());
        }

        private static int GetRecoveredRiftIdCounter()
        {
            int max = 0;
            foreach (var rift in _rifts)
            {
                if (rift != null && rift.Id > max) max = rift.Id;
            }
            return max;
        }

        private static TileType ResolveSavedTileType(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            try { return AssetManager.tiles.get(pId); }
            catch (System.Exception ex) { Code.Core.Safe.Report("Disaster", ex); return null; }
        }

        private static TopTileType ResolveSavedTopTileType(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            try { return AssetManager.top_tiles.get(pId); }
            catch (System.Exception ex) { Code.Core.Safe.Report("Disaster", ex); return null; }
        }

        public static int GetRiftIdCounter() { return _riftIdCounter; }

        private static void UpdateRifts()
        {
            int currentYear = GetCurrentYear();
            _rifts.RemoveAll(r =>
            {
                if (currentYear - r.BirthYear >= r.Duration)
                {
                    Code.Core.Safe.Run("Disaster", () => { PlayRiftClosing(r); });
                    int restoredTiles = RestoreRiftVisualEffect(r);
                    DSDebug.Verbose(string.Format("[GeneCultivation] 虚空裂隙#{0} 已消散，已恢复{1}个地块", r.Id, restoredTiles));
                    return true;
                }
                return false;
            });
        }

        private static int RestoreRiftVisualEffect(VoidRift rift)
        {
            if (rift == null || rift.ModifiedTiles == null || rift.ModifiedTiles.Count == 0) return 0;
            if (World.world == null) return 0;

            int restored = 0;
            TerraformOptions opt = null;
            Code.Core.Safe.Run("Disaster", () => { opt = AssetManager.terraform.get("nothing"); });
            if (opt == null) return 0;

            for (int i = 0; i < rift.ModifiedTiles.Count; i++)
            {
                RiftModifiedTile mt = rift.ModifiedTiles[i];
                if (mt == null || mt.OriginalType == null) continue;
                try
                {
                    WorldTile tile = World.world.GetTileSimple(mt.X, mt.Y);
                    if (tile == null) continue;
                    if (tile.hasBuilding()) continue;
                    if (tile.Type == mt.OriginalType && tile.top_type == mt.OriginalTop) continue;

                    MapAction.terraformTile(tile, mt.OriginalType, mt.OriginalTop, opt);
                    restored++;
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("Disaster", dsEx); }
            }

            rift.ModifiedTiles.Clear();
            return restored;
        }

        private static readonly List<(float X, float Y, float Power)> _activeRiftSnapshot =
            new List<(float, float, float)>(16);

        private static void ApplyRiftDamage()
        {
            if (World.world == null || World.world.units == null) return;

            int damagedCount = 0;
            int corruptedCount = 0;

            _activeRiftSnapshot.Clear();
            for (int i = 0; i < _rifts.Count; i++)
            {
                var r = _rifts[i];
                if (r == null || !r.IsActive) continue;
                _activeRiftSnapshot.Add((r.X, r.Y, r.Power));
            }

            if (_activeRiftSnapshot.Count > 0)
            {
                var units = World.world.units.units_only_alive;
                for (int ui = 0; ui < units.Count; ui++)
                {
                    Actor actor = units[ui];
                    if (actor == null || !actor.isAlive()) continue;
                    Vector2 p = actor.current_position;

                    for (int ri = 0; ri < _activeRiftSnapshot.Count; ri++)
                    {
                        var r = _activeRiftSnapshot[ri];
                        float dx = r.X - p.x;
                        float dy = r.Y - p.y;
                        float sq = dx * dx + dy * dy;
                        if (sq > 900f) continue;
                        float dist = Mathf.Sqrt(sq);

                        float damage = r.Power * (1f - dist / 30f) * 2f;

                        int tier = CultivationData.GetRealmTier(actor);

                        float geArmorBonus = Code.Core.GeneEnergyCalculator.GetArmorBonus(actor);
                        damage *= Mathf.Max(0.1f, 1f - geArmorBonus * 0.5f);
                        if (damage > 1f)
                        {
                            ApplyDamage(actor, damage);
                            damagedCount++;
                        }

                        if (dist < 15f && tier > 0)
                        {
                            DSStatusManager.AddVoidCorruption(actor);
                            corruptedCount++;
                            float currentTurb = CultivationData.GetTurbulence(actor);
                            CultivationData.SetTurbulence(actor, Mathf.Min(100f, currentTurb + 2f));
                        }

                        if (tier > 0)
                        {
                            Code.Core.Safe.Run("Disaster", () => { CultivationData.AddDisasterSurvived(actor); });
                        }

                        if (!actor.isAlive()) break;
                    }
                }
            }

            if (damagedCount > 0 || corruptedCount > 0)
            {
                DSDebug.Verbose($"[GeneCultivation] 虚空裂隙伤害: 伤害{damagedCount}个单位, 虚空侵蚀{corruptedCount}个超能者");
            }

            if (_barrierIntegrity <= 0f)
            {
                ApplyBarrierBrokenEffect();
            }
        }

    }
}
