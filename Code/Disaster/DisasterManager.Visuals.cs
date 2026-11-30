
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
    public static partial class DisasterManager
    {

        private static void FillRiftTerrain(VoidRift rift)
        {
            try
            {
                if (rift == null || World.world == null) return;
                TileType riftTile = ResolveRiftTile();
                if (riftTile == null) return;

                int cx = (int)rift.X;
                int cy = (int)rift.Y;
                int radius = Mathf.Clamp((int)(rift.Power / 15f * Mathf.Max(0.8f, rift.VisualScale)), 2, 6);
                int changed = 0;
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (dx * dx + dy * dy > radius * radius) continue;
                        int tx = cx + dx, ty = cy + dy;
                        if (tx < 0 || ty < 0 || tx >= MapBox.width || ty >= MapBox.height) continue;
                        WorldTile tile = World.world.GetTileSimple(tx, ty);
                        if (tile == null || tile.Type == null) continue;
                        try
                        {
                            TileType original = tile.Type as TileType;
                            if (original == null) continue;
                            if (original == riftTile) continue;
                            TopTileType originalTop = tile.top_type;
                            MapAction.terraformMain(tile, riftTile, AssetManager.terraform.get("nothing"));
                            if (tile.top_type != null) MapAction.removeGreens(tile);
                            rift.ModifiedTiles.Add(new RiftModifiedTile { X = tx, Y = ty, OriginalType = original, OriginalTop = originalTop });
                            changed++;
                        }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                }
                if (changed > 0)
                {
                    DSDebug.Verbose($"[GeneCultivation] 虚空裂隙#{rift.Id} 撕裂地形 {changed} 格（半径{radius}，裂隙地形={riftTile.id}）");
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] FillRiftTerrain异常: {e.Message}");
            }
        }

        private static TileType ResolveRiftTile()
        {
            try
            {
                TileType canyon = null;
                TileType fallback = null;
                foreach (TileType tt in AssetManager.tiles.list)
                {
                    if (tt == null) continue;
                    string id = tt.id ?? "";
                    if (id.IndexOf("void", StringComparison.OrdinalIgnoreCase) >= 0) return tt;
                    if (canyon == null && id.IndexOf("canyon", StringComparison.OrdinalIgnoreCase) >= 0) canyon = tt;
                    if (fallback == null && id.IndexOf("pit", StringComparison.OrdinalIgnoreCase) >= 0) fallback = tt;
                }
                if (canyon != null) return canyon;
                return fallback;
            }
            catch (Exception) { return null; }
        }

        private static void ApplyRiftVisualEffect(VoidRift rift)
        {
            if (rift == null) return;

            try
            {
                if (World.world == null) return;

                Vector2 center = new Vector2(rift.X, rift.Y);
                float effectScale = Mathf.Clamp(rift.Power / 80f, 0.2f, 0.8f);


                rift.VisualApplied = true;
                rift.NextPulseTime = GetCurrentYear() + 1;

                DSDebug.Verbose($"[GeneCultivation] 虚空裂隙 #{rift.Id} 生成特效已播放 (中心:{rift.X:F0},{rift.Y:F0}, 强度:{rift.Power:F1}, 缩放:{effectScale:F2})");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] ApplyRiftVisualEffect异常: {e.Message}");
            }
        }


        private static void ApplyBarrierBrokenVisualEffect()
        {
            try
            {
                if (Camera.main != null && Code.Core.FxBridge.ShakeOn)
                {
                    var shaker = Camera.main.gameObject.GetComponent<ScreenShaker>();
                    if (shaker == null)
                    {
                        shaker = Camera.main.gameObject.AddComponent<ScreenShaker>();
                    }
                    shaker.Shake(1.0f, 0.5f);
                }

                if (World.world != null && MapBox.width > 0 && MapBox.height > 0)
                {
                    int eruptionCount = UnityEngine.Random.Range(10, 16);
                    for (int i = 0; i < eruptionCount; i++)
                    {
                        Vector2 randomPos = new Vector2(
                            UnityEngine.Random.Range(5f, MapBox.width - 5f),
                            UnityEngine.Random.Range(5f, MapBox.height - 5f)
                        );
                        float scale = UnityEngine.Random.Range(0.6f, 1.5f);
                        PlayVoidBurst(randomPos, scale);
                    }
                    DSDebug.Verbose($"[GeneCultivation] 天地屏障破碎：全图{eruptionCount}处虚空能量爆发！");
                }


                DSDebug.Verbose(" 天地屏障已破碎！虚空裂隙大量涌现，全局超能者失控指数暴涨！");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] ApplyBarrierBrokenVisualEffect异常: {e.Message}");
            }
        }

        private class ScreenShaker : MonoBehaviour
        {
            private float _shakeDuration = 0f;
            private float _shakeIntensity = 0f;
            private Vector3 _originalPosition;

            public void Shake(float duration, float intensity)
            {
                _shakeDuration = duration;
                _shakeIntensity = intensity;
                _originalPosition = transform.position;
            }

            private void Update()
            {
                if (_shakeDuration > 0)
                {
                    transform.position = _originalPosition + UnityEngine.Random.insideUnitSphere * _shakeIntensity;
                    _shakeDuration -= Time.deltaTime;
                    if (_shakeDuration <= 0)
                    {
                        transform.position = _originalPosition;
                        Destroy(this);
                    }
                }
            }
        }

        private static void ApplyBarrierBrokenEffect()
        {
            if (World.world == null || World.world.units == null) return;

            if (!_barrierBrokenApplied)
            {
                _barrierBrokenApplied = true;
                TriggerRiftEruption();

                int casualtyCount = 0;
                foreach (var actor in World.world.units.units_only_alive)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    float dmg = UnityEngine.Random.Range(120f, 260f);
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier >= 8) dmg *= 0.5f;
                    if (tier >= 12) dmg *= 0.3f;
                    ApplyDamage(actor, dmg);
                    casualtyCount++;
                }
                DSDebug.Verbose($"[GeneCultivation] 天地屏障破碎！虚空裂隙爆发，全图湮灭伤害波及{casualtyCount}个单位");

                int affectedCount = ApplyTurbulenceSurge();

                if (affectedCount > 0)
                {
                    DSNotificationManager.NotifyMajor(
                        string.Format(UILocalization.Get("disaster_barrier_broken_global"), affectedCount), "");
                }
                return;
            }

            ApplyBarrierBrokenVisualEffect();
            ApplyTurbulenceSurge();
        }

        private static int ApplyTurbulenceSurge()
        {
            int affectedCount = 0;
            foreach (var actor in World.world.units.units_only_alive)
            {
                if (actor == null || !actor.isAlive()) continue;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0) continue;

                float currentTurb = CultivationData.GetTurbulence(actor);
                float turbGain = 3f * (1f + tier * 0.1f);
                CultivationData.SetTurbulence(actor, Mathf.Min(100f, currentTurb + turbGain));

                if (currentTurb + turbGain >= 70f)
                {
                    DSStatusManager.AddOutOfControl(actor);
                }

                affectedCount++;
            }
            return affectedCount;
        }

        private static void TriggerRiftEruption()
        {
            try
            {
                if (World.world == null) return;

                foreach (var rift in _rifts)
                {
                    if (!rift.IsActive) continue;
                    Vector2 pos = new Vector2(rift.X, rift.Y);
                    PlayVoidBurst(pos, 0.5f);
                }

                foreach (var rift in _rifts)
                {
                    if (!rift.IsActive) continue;
                    rift.VisualApplied = false;
                    float originalPower = rift.Power;
                    rift.Power *= 1.5f;
                    ApplyRiftVisualEffect(rift);
                    rift.Power = originalPower;
                }

                if (_rifts.Count == 0 && MapBox.width > 0 && MapBox.height > 0)
                {
                    Vector2 center = new Vector2(MapBox.width / 2f, MapBox.height / 2f);
                    PlayVoidBurst(center, 0.8f);
                }

                DSDebug.Verbose($"[GeneCultivation] 天地屏障破碎：虚空裂隙爆发（{_rifts.Count}道裂隙喷涌）");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] TriggerRiftEruption异常: {e.Message}");
            }
        }

        public static void ForceRepairBarrier(float amount)
        {
            bool wasBroken = (_barrierIntegrity <= 0f);
            _barrierIntegrity = Mathf.Clamp(_barrierIntegrity + amount, 0f, 100f);

            if (wasBroken && _barrierIntegrity > 0f)
            {
                _barrierBrokenApplied = false;
                DSDebug.Verbose("[GeneCultivation] 天地屏障已强制修复，破碎爆发标记已重置");
            }

            DSDebug.Verbose($"[GeneCultivation] 强制修复天地屏障 +{amount:F1}%，当前={_barrierIntegrity:F1}%");
        }

        public static void SpawnDebugRift(float x, float y)
        {
            if (!_initialized) Init();

            var rift = new VoidRift
            {
                Id = ++_riftIdCounter,
                X = x,
                Y = y,
                Power = UnityEngine.Random.Range(20f, 50f),
                BirthYear = GetCurrentYear(),
                Duration = UnityEngine.Random.Range(5, 15),
                IsActive = true,
                VisualScale = UnityEngine.Random.Range(0.9f, 2.6f)
            };
            _rifts.Add(rift);

            ApplyRiftVisualEffect(rift);

            try { FillRiftTerrain(rift); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 空间撕裂地形异常: " + dsEx.Message); }

            try { PlayRiftOpening(rift); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 空间撕裂虚空涌动异常: " + dsEx.Message); }

            DSDebug.Verbose($"[GeneCultivation] 虚空裂隙生成(技能触发)! 位置=({x:F0},{y:F0}) 强度={rift.Power:F1} 尺寸={rift.VisualScale:F2}");
        }


        public static float GetBarrierIntegrity() { return _barrierIntegrity; }
        public static void SetBarrierIntegrity(float value) { _barrierIntegrity = Mathf.Clamp(value, 0f, 100f); }

        public static void ForceBreakBarrier()
        {
            if (World.world == null) return;
            _barrierIntegrity = 0f;
            _barrierBrokenApplied = false;
            try
            {
                ApplyBarrierBrokenEffect();
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ForceBreakBarrier效果异常: " + dsEx.Message); }
            try
            {
                ApplyBarrierBrokenVisualEffect();
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ForceBreakBarrier视觉异常: " + dsEx.Message); }
        }
        public static bool IsBarrierBrokenApplied() { return _barrierBrokenApplied; }
        public static void SetBarrierBrokenApplied(bool value) { _barrierBrokenApplied = value; }
        public static float GetBarrierDecayRate() { return _barrierDecayRate; }
        public static List<VoidRift> GetActiveRifts() { return new List<VoidRift>(_rifts); }
        public static int GetRiftCount() { return _rifts.Count; }

        public static string GetBarrierStatus()
        {
            if (_barrierIntegrity >= 80f) return UILocalization.Get("disaster_barrier_stable");
            if (_barrierIntegrity >= 60f) return UILocalization.Get("disaster_barrier_cracked");
            if (_barrierIntegrity >= 30f) return UILocalization.Get("disaster_barrier_breaking");
            if (_barrierIntegrity > 0f) return UILocalization.Get("disaster_barrier_critical");
            return UILocalization.Get("disaster_barrier_broken_state");
        }


        private static List<long> GetActiveCultivatorIds()
        {
            var field = typeof(AnnualTickManager).GetField("_activeCultivatorIds",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            if (field != null)
                return field.GetValue(null) as List<long> ?? new List<long>();
            return new List<long>();
        }

        private static void ApplyDamage(Actor actor, float damage)
        {
            if (actor == null || Code.Data.ActorDataAccessor.GetData(actor) == null)
                return;
            if (!actor.isAlive())
                return;
            if (damage <= 0f)
                return;

            try
            {
                int hpLoss = (int)Math.Floor(damage);
                if (hpLoss > 0)
                {
                    actor.changeHealth(-hpLoss);
                }

                if (!actor.hasHealth() && Code.Data.ActorDataAccessor.GetData(actor) != null)
                {
                    if (actor.batch != null && actor.batch.c_check_deaths != null)
                    {
                        if (!actor.batch.c_check_deaths.Contains(actor))
                            actor.batch.c_check_deaths.Add(actor);
                    }
                    actor.checkCallbacksOnDeath();
                }
            }
            catch
            {
            }
        }

        private static Actor FindActorById(long id) { return Code.Data.ActorLookup.ById(id); }

        private static int GetCurrentYear()
        {
            if (World.world == null) return 0;
            return (int)(World.world.getCurWorldTime() / 365.0);
        }
    }
}
