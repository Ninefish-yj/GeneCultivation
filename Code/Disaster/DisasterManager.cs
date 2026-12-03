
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
        public Code.Core.IFxHandle AnchorVisual;
        public int AnchorGen;
    }

    public static partial class DisasterManager
    {
        private static float _barrierIntegrity = 100f;
        private static float _barrierDecayRate = 0f;
        private static readonly List<VoidRift> _rifts = new List<VoidRift>();
        private static int _riftIdCounter = 0;
        private static bool _initialized = false;
        private static bool _barrierBrokenApplied = false;

        private const float RIFT_SPAWN_THRESHOLD = 80f;
        private const float RIFT_CRITICAL_THRESHOLD = 30f;
        private const int MAX_RIFTS = 10;

        public static void Init()
        {
            _barrierIntegrity = 100f;
            _barrierDecayRate = 0f;
            _barrierBrokenApplied = false;
            _rifts.Clear();
            _riftIdCounter = 0;
            _initialized = true;
            DSDebug.Verbose("灾变系统初始化完成，天地屏障完整度=100%");
        }


        public static float GetRiftSpawnThreshold() { return RIFT_SPAWN_THRESHOLD; }
        public static void OnAnnualTick()
        {
            if (!_initialized) Init();

            CalculateBarrierDecay();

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


        private static void PlayRiftOpening(VoidRift rift)
        {
            if (rift == null || World.world == null) return;
            RiftLook look = new RiftLook(rift.X, rift.Y, Mathf.Max(0.8f, rift.VisualScale));
            rift.AnchorVisual = FxBridge.RiftOpening != null ? FxBridge.RiftOpening(look) : null;
            // 记录开场句柄代际；句柄为空时代际置 0，收口时不触发 Kill。
            rift.AnchorGen = rift.AnchorVisual != null ? rift.AnchorVisual.Generation : 0;
        }

        private static void PlayRiftClosing(VoidRift rift)
        {
            if (rift == null) return;
            try
            {
                // 代际防串：仅当当前句柄代际与开场记录一致才收口；代际不符说明槽位已被复用为新特效，
                // 不得误杀。代际只经 IFxHandle 接口成员读取，不强转 Fx 内部类型。
                if (rift.AnchorVisual != null && rift.AnchorVisual.Generation == rift.AnchorGen)
                {
                    rift.AnchorVisual.Kill();
                }
                rift.AnchorVisual = null;
            }
            catch (System.Exception) {              }
            if (World.world == null) return;
            RiftLook look = new RiftLook(rift.X, rift.Y, Mathf.Max(0.8f, rift.VisualScale));
            if (FxBridge.RiftClosing != null) FxBridge.RiftClosing(look);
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
            {
                DSDebug.Warning($"[GeneCultivation] 设置攻击目标失败: {e.Message}");
            }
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

        private static void PlayVoidBurst(Vector2 position, float scale = 1f)
        {
            if (World.world == null) return;
            if (FxBridge.VoidBurst != null) FxBridge.VoidBurst(position, scale);
        }

        private static void SpawnRift()
        {
            if (World.world == null) return;

            float x = UnityEngine.Random.Range(0, Mathf.Max(1f, MapBox.width));
            float y = UnityEngine.Random.Range(0, Mathf.Max(1f, MapBox.height));

            var rift = new VoidRift
            {
                Id = ++_riftIdCounter,
                X = x,
                Y = y,
                Power = UnityEngine.Random.Range(10f, 30f) * (1f + (100f - _barrierIntegrity) / 100f),
                BirthYear = GetCurrentYear(),
                Duration = UnityEngine.Random.Range(3, 10),
                IsActive = true,
                VisualScale = UnityEngine.Random.Range(0.9f, 2.6f)
            };
            _rifts.Add(rift);

            try { Code.Core.DSGlobalStats.IncrementDisasterCount(); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SpawnRift 异常: " + dsEx.Message); }

            ApplyRiftVisualEffect(rift);

            try { FillRiftTerrain(rift); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 裂隙地形撕裂异常: " + dsEx.Message); }

            try { PlayRiftOpening(rift); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 裂隙虚空涌动异常: " + dsEx.Message); }

            DSDebug.Verbose(string.Format("[GeneCultivation] 虚空裂隙生成! 位置=({0:F0},{1:F0}) 强度={2:F1} 尺寸={3:F2} 屏障={4:F1}%",
                x, y, rift.Power, rift.VisualScale, _barrierIntegrity));
        }

        private static void UpdateRifts()
        {
            int currentYear = GetCurrentYear();
            _rifts.RemoveAll(r =>
            {
                if (currentYear - r.BirthYear >= r.Duration)
                {
                    try { PlayRiftClosing(r); } catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[裂隙收拢] " + dsEx.Message); }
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
            try { opt = AssetManager.terraform.get("nothing"); } catch { }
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
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] RestoreRiftVisualEffect 异常: " + dsEx.Message); }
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
                            try { CultivationData.AddDisasterSurvived(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplyRiftDamage 异常: " + dsEx.Message); }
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
