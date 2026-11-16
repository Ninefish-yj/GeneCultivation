// ============================================================
// 文件: DisasterManager.Part1.cs
// 职责: DisasterManager 机械拆分第 1 部分（v0.48.0）
// ============================================================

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
        // ============================================================
        //  视觉效果系统
        // ============================================================

        /// <summary>
        /// v0.27.31 真正的空间裂隙：裂隙落点地形真的裂开（优先原版 canyon/裂隙地形，兜底 pit 深坑），
        /// 记录 ModifiedTiles 供裂隙消散后自动恢复。
        /// </summary>
        private static void FillRiftTerrain(VoidRift rift)
        {
            try
            {
                if (rift == null || World.world == null) return;
                TileType riftTile = ResolveRiftTile();
                if (riftTile == null) return;

                int cx = (int)rift.X;
                int cy = (int)rift.Y;
                // v0.27.34 随机大小：撕裂半径随裂隙尺寸随机（2~6 格），不再都是小坑
                int radius = Mathf.Clamp((int)(rift.Power / 15f * Mathf.Max(0.8f, rift.VisualScale)), 2, 6);
                int changed = 0;
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (dx * dx + dy * dy > radius * radius) continue;
                        int tx = cx + dx, ty = cy + dy;
                        if (tx < 0 || ty < 0 || tx >= MapBox.width || ty >= MapBox.height) continue;   // v0.47.88：越界保护
                        WorldTile tile = World.world.GetTileSimple(tx, ty);
                        if (tile == null || tile.Type == null) continue;
                        try
                        {
                            object original = tile.Type;   // 存原始地形引用，消散时反射还原
                            if (original == riftTile) continue;
                            MapAction.terraformMain(tile, riftTile, true);
                            if (tile.top_type != null) MapAction.removeGreens(tile);
                            rift.ModifiedTiles.Add(new RiftModifiedTile { X = cx + dx, Y = cy + dy, OriginalType = original });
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

        /// <summary>解析裂隙地形：遍历 tile 库，void（虚空地块）优先、canyon 次之、pit 兜底；找不到返回 null（退回纯粒子演出）。</summary>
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
                    if (id.IndexOf("void", StringComparison.OrdinalIgnoreCase) >= 0) return tt;   // 裂隙后面是虚空
                    if (canyon == null && id.IndexOf("canyon", StringComparison.OrdinalIgnoreCase) >= 0) canyon = tt;
                    if (fallback == null && id.IndexOf("pit", StringComparison.OrdinalIgnoreCase) >= 0) fallback = tt;
                }
                if (canyon != null) return canyon;
                return fallback;
            }
            catch (Exception) { return null; }
        }

        /// <summary>应用裂隙视觉效果（以裂隙坐标为中心的环形扩散 + 持续脉冲）</summary>
        private static void ApplyRiftVisualEffect(VoidRift rift)
        {
            if (rift == null) return;

            try
            {
                if (World.world == null) return;

                Vector2 center = new Vector2(rift.X, rift.Y);
                float effectScale = Mathf.Clamp(rift.Power / 80f, 0.2f, 0.8f);

                //  只播放虚空裂隙帧动画特效（不播放其他原版特效，避免覆盖）

                //  标记裂隙需要持续脉冲效果（在Update中驱动）
                rift.VisualApplied = true;
                rift.NextPulseTime = GetCurrentYear() + 1; // 1年后第一次脉冲

                DSDebug.Verbose($"[GeneCultivation] 虚空裂隙 #{rift.Id} 生成特效已播放 (中心:{rift.X:F0},{rift.Y:F0}, 强度:{rift.Power:F1}, 缩放:{effectScale:F2})");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] ApplyRiftVisualEffect异常: {e.Message}");
            }
        }


        /// <summary>应用天地屏障破碎全局视觉效果（屏幕震动+全图虚空能量爆发）</summary>
        private static void ApplyBarrierBrokenVisualEffect()
        {
            try
            {
                // 1. 全局屏幕震动效果（通过相机震动）
                if (Camera.main != null)
                {
                    var shaker = Camera.main.gameObject.GetComponent<ScreenShaker>();
                    if (shaker == null)
                    {
                        shaker = Camera.main.gameObject.AddComponent<ScreenShaker>();
                    }
                    shaker.Shake(1.0f, 0.5f); // 更强的震动
                }

                // 2. 全图随机位置播放虚空能量爆发特效（10-15个，营造全球灾变感）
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

                // 2.5 v0.27.33 屏幕破碎：全屏裂纹（屏障像玻璃一样碎裂）+ 中心白紫爆点，Cine 层最上
                PlayScreenCrack();

                // 3. 全局提示消息
                DSDebug.Verbose(" 天地屏障已破碎！虚空裂隙大量涌现，全局超能者失控指数暴涨！");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] ApplyBarrierBrokenVisualEffect异常: {e.Message}");
            }
        }

        /// <summary>v0.27.33 屏幕破碎：天地屏障像玻璃一样碎裂——全屏交叉裂纹 + 中心白紫爆点（Cine 层最上层）。</summary>
        private static void PlayScreenCrack()
        {
            try
            {
                if (Camera.main == null || World.world == null) return;
                if (Code.Combat.Fx.CombatFxArt.Crack == null)
                {
                    Code.Combat.Fx.CombatFxArt.EnsureInit();
                    if (Code.Combat.Fx.CombatFxArt.Crack == null) return;
                }

                float viewH = Camera.main.orthographicSize * 2f;                 // 视口高（世界单位）
                float viewW = viewH * Camera.main.aspect;                         // 视口宽
                Vector2 camCenter;
                try
                {
                    Vector3 c = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 10f));
                    camCenter = new Vector2(c.x, c.y);
                }
                catch (System.Exception) { camCenter = new Vector2(MapBox.width * 0.5f, MapBox.height * 0.5f); }

                Color crackWhite = new Color(0.92f, 0.9f, 1f, 0.95f);   // 屏障碎光（冷白）
                Color crackViolet = new Color(0.5f, 0.2f, 0.85f, 0.85f); // 裂纹紫

                // 主裂纹（覆盖全屏）+ 次裂纹（旋转 60°/120° 交叉，玻璃碎裂感）
                for (int i = 0; i < 3; i++)
                {
                    var crack = Code.Combat.Fx.CombatFxCore.Spawn(new[] { Code.Combat.Fx.CombatFxArt.Crack },
                        camCenter, 1f / 41f, 0.5f, Code.Combat.Fx.FxLayer.Cine, 30010 + i);
                    if (crack != null)
                    {
                        crack.Sized(viewW * 1.15f, viewH * 1.15f);
                        crack.Rot = i * 60f;
                        crack.Color(crackWhite, crackViolet, new Color(0.3f, 0.1f, 0.5f, 0f));
                        crack.Spin = 0f;
                    }
                }

                // 中心爆点：屏障碎开瞬间的白紫闪光
                var burst = Code.Combat.Fx.CombatFxCore.Spawn(new[] { Code.Combat.Fx.CombatFxArt.MegaBurst },
                    camCenter, 1f / 128f, 0.35f, Code.Combat.Fx.FxLayer.Cine, 30020);
                if (burst != null)
                {
                    burst.Sized(viewW * 0.35f, viewW * 0.35f);
                    burst.Color(new Color(1f, 1f, 1f, 0.95f), crackWhite, crackViolet, new Color(0.3f, 0.1f, 0.5f, 0f));
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] PlayScreenCrack异常: {e.Message}");
            }
        }

        /// <summary>屏幕震动组件（用于天地屏障破碎效果）</summary>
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
                        Destroy(this); // 震动结束后自动移除组件，防止Camera.main上组件累积（L-4修复）
                    }
                }
            }
        }

        /// <summary>天地屏障破碎后的全局效果</summary>
        private static void ApplyBarrierBrokenEffect()
        {
            if (World.world == null || World.world.units == null) return;

            // 破碎瞬间（仅一次）：虚空裂隙爆发特效（空间撕裂+紫色虚空能量）+ 全图湮灭伤害 + 全局通知
            if (!_barrierBrokenApplied)
            {
                _barrierBrokenApplied = true;
                TriggerRiftEruption();

                // 全图湮灭伤害：灭世级，高阶超能者按境界减伤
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

                // 全图失控指数暴涨（破碎瞬间，仅一次）
                int affectedCount = ApplyTurbulenceSurge();

                // 全局通知（灾变级大事件，只显示标题）
                if (affectedCount > 0)
                {
                    DSNotificationManager.NotifyMajor(
                        string.Format(UILocalization.Get("disaster_barrier_broken_global"), affectedCount), "");
                }
                return;
            }

            // 屏障持续为0期间：继续施加全局视觉效果 + 失控指数增长（不通知、不刷日志）
            ApplyBarrierBrokenVisualEffect();
            ApplyTurbulenceSurge();
        }

        /// <summary>屏障破碎后所有超能者失控指数暴涨（返回受影响数量）</summary>
        private static int ApplyTurbulenceSurge()
        {
            int affectedCount = 0;
            foreach (var actor in World.world.units.units_only_alive)
            {
                if (actor == null || !actor.isAlive()) continue;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0) continue;

                // 屏障破碎后，所有超能者失控指数增长加速
                float currentTurb = CultivationData.GetTurbulence(actor);
                float turbGain = 3f * (1f + tier * 0.1f); // 高阶超能者受影响更大
                CultivationData.SetTurbulence(actor, Mathf.Min(100f, currentTurb + turbGain));

                // 失控指数超过70自动触发能力失控
                if (currentTurb + turbGain >= 70f)
                {
                    DSStatusManager.AddOutOfControl(actor);
                }

                affectedCount++;
            }
            return affectedCount;
        }

        /// <summary>破碎瞬间触发虚空裂隙爆发特效（符合灾害设定：不是炸弹，是空间撕裂+虚空能量涌出）</summary>
        private static void TriggerRiftEruption()
        {
            try
            {
                if (World.world == null) return;

                // 1. 每个裂隙位置生成紫色虚空能量爆发特效（原版施法特效，契合虚空/空间撕裂气质）
                foreach (var rift in _rifts)
                {
                    if (!rift.IsActive) continue;
                    Vector2 pos = new Vector2(rift.X, rift.Y);
                    PlayVoidBurst(pos, 0.5f);
                }

                // 2. 裂隙地块湮灭强化：重置视觉标记后重新应用（半径翻倍，虚空地块向外扩散）
                foreach (var rift in _rifts)
                {
                    if (!rift.IsActive) continue;
                    rift.VisualApplied = false;
                    float originalPower = rift.Power;
                    rift.Power *= 1.5f; // 破碎瞬间裂隙暴涨
                    ApplyRiftVisualEffect(rift);
                    rift.Power = originalPower;
                }

                // 3. 无裂隙时至少在地图中心来一发虚空能量爆发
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

        /// <summary>玩家强制修复天地屏障（调试/建筑用）</summary>
        public static void ForceRepairBarrier(float amount)
        {
            bool wasBroken = (_barrierIntegrity <= 0f);
            _barrierIntegrity = Mathf.Clamp(_barrierIntegrity + amount, 0f, 100f);

            // 屏障从0恢复到>0时，重置破碎标记
            if (wasBroken && _barrierIntegrity > 0f)
            {
                _barrierBrokenApplied = false;
                DSDebug.Verbose("[GeneCultivation] 天地屏障已强制修复，破碎爆发标记已重置");
            }

            DSDebug.Verbose($"[GeneCultivation] 强制修复天地屏障 +{amount:F1}%，当前={_barrierIntegrity:F1}%");
        }

        /// <summary>在指定位置生成虚空裂隙（调试/技能用）</summary>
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
                VisualScale = UnityEngine.Random.Range(0.9f, 2.6f)   // v0.27.34 随机大小
            };
            _rifts.Add(rift);

            // 应用裂隙视觉效果（修复：调试面板生成裂隙时也播放特效）
            ApplyRiftVisualEffect(rift);

            // v0.27.31 真正的空间裂隙：落点地形撕裂成裂隙/深坑（消散后自动恢复）
            try { FillRiftTerrain(rift); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 空间撕裂地形异常: " + dsEx.Message); }

            // v0.27.34 生成瞬间虚空涌动（此后由 TickRiftPulse 每秒持续重放）
            try { PlayRiftVoid(rift); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 空间撕裂虚空涌动异常: " + dsEx.Message); }

            DSDebug.Verbose($"[GeneCultivation] 虚空裂隙生成(技能触发)! 位置=({x:F0},{y:F0}) 强度={rift.Power:F1} 尺寸={rift.VisualScale:F2}");
        }

        // ============================================================
        //  公共查询接口
        // ============================================================

        public static float GetBarrierIntegrity() { return _barrierIntegrity; }
        public static void SetBarrierIntegrity(float value) { _barrierIntegrity = Mathf.Clamp(value, 0f, 100f); }

        /// <summary>v0.27.35 一键测试：屏障归零并立即触发完整破碎链（裂隙爆发+湮灭+失控暴涨+屏幕破碎），可反复测试。</summary>
        public static void ForceBreakBarrier()
        {
            if (World.world == null) return;
            _barrierIntegrity = 0f;
            _barrierBrokenApplied = false;   // 允许重放首碎特效
            try
            {
                ApplyBarrierBrokenEffect();       // 首碎：裂隙爆发+全图湮灭+失控暴涨+全局通知
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ForceBreakBarrier效果异常: " + dsEx.Message); }
            try
            {
                ApplyBarrierBrokenVisualEffect(); // 屏幕破碎+强震屏+全图虚空爆发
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

        // ============================================================
        //  工具方法
        // ============================================================

        private static List<long> GetActiveCultivatorIds()
        {
            var field = typeof(AnnualTickManager).GetField("_activeCultivatorIds",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            if (field != null)
                return field.GetValue(null) as List<long> ?? new List<long>();
            return new List<long>();
        }

        /// <summary>造成伤害（直接扣血+处理死亡，不用反射）</summary>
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

                // 处理死亡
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
                // 静默失败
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
