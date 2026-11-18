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
    /// <summary>被虚空裂隙修改的地块记录（用于裂隙消散后恢复原始地形）</summary>
    public class RiftModifiedTile
    {
        public int X;
        public int Y;
        public object OriginalType; // 原始地块类型枚举值
    }

    /// <summary>虚空裂隙数据</summary>
    public class VoidRift
    {
        public int Id;
        public float X;
        public float Y;
        public float Power;       // 裂隙强度
        public int BirthYear;     // 生成年份
        public int Duration;      // 持续年数
        public bool IsActive;
        public bool VisualApplied; // 视觉效果是否已应用
        public float VisualScale = 1f; // v0.27.34 裂隙视觉尺寸（随机大小）
        public int NextPulseTime; // 下次脉冲时间（年）
        public List<RiftModifiedTile> ModifiedTiles = new List<RiftModifiedTile>(); // 被修改的地块记录
    }

    public static partial class DisasterManager
    {
        // 天地屏障完整度（全局，0~100）
        private static float _barrierIntegrity = 100f;
        private static float _barrierDecayRate = 0f;
        private static readonly List<VoidRift> _rifts = new List<VoidRift>();
        private static int _riftIdCounter = 0;
        private static bool _initialized = false;
        private static bool _barrierBrokenApplied = false; // 破碎瞬间的炸弹特效+全图伤害只触发一次

        // 阈值
        private const float RIFT_SPAWN_THRESHOLD = 80f;   // 屏障低于80%开始生成裂隙
        private const float RIFT_CRITICAL_THRESHOLD = 30f; // 屏障低于30%裂隙频繁生成
        private const int MAX_RIFTS = 10;                   // 最大同时存在裂隙数

        /// <summary>初始化灾变系统</summary>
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

        /// <summary>年度结算：更新屏障完整度，管理虚空裂隙</summary>

        /// <summary>裂隙生成阈值（屏障完整度低于该值时开始生成裂隙）</summary>
        public static float GetRiftSpawnThreshold() { return RIFT_SPAWN_THRESHOLD; }
        public static void OnAnnualTick()
        {
            if (!_initialized) Init();

            // 1. 计算屏障衰减率
            CalculateBarrierDecay();

            // 2. 应用衰减
            _barrierIntegrity = Mathf.Clamp(_barrierIntegrity - _barrierDecayRate, 0f, 100f);

            // 3. 屏障自然恢复（如果没有高阶超能者失控指数压力）
            if (_barrierDecayRate < 0.5f && _barrierIntegrity < 100f)
            {
                _barrierIntegrity = Mathf.Clamp(_barrierIntegrity + 0.3f, 0f, 100f);
            }

            // 3.5 高阶超能者自动修复屏障（8阶+，境界越高修复越多：0.1×(境界-7)/人/年）
            float activeRepair = CalculateActiveRepair();
            if (activeRepair > 0f && _barrierIntegrity < 100f)
            {
                _barrierIntegrity = Mathf.Clamp(_barrierIntegrity + activeRepair, 0f, 100f);
            }

            // 3.6 天地狂乱：屏障破碎且衰减无法被压制（自然恢复不触发）时，高阶超能者互相仇恨残杀，直到屏障能增长
            if (_barrierIntegrity <= 0f && _barrierDecayRate >= 0.5f)
            {
                ApplyWorldMadness();
            }

            // 4. 虚空裂隙生成（受NML配置开关控制）
            if (Code.Core.GeneCultivationConfig.EnableVoidRifts)
            {
                if (_barrierIntegrity < RIFT_SPAWN_THRESHOLD && _rifts.Count < MAX_RIFTS)
                {
                    float spawnChance = (RIFT_SPAWN_THRESHOLD - _barrierIntegrity) / RIFT_SPAWN_THRESHOLD * 0.3f;
                    if (_barrierIntegrity < RIFT_CRITICAL_THRESHOLD)
                        spawnChance *= 2f;

                    //  13阶超神级全局影响：全球灾变发生概率-20%
                    if (Realm.RealmFeatures.HasTrueGodInWorld())
                    {
                        spawnChance *= 0.80f;
                    }

                    if (UnityEngine.Random.value < spawnChance)
                    {
                        SpawnRift();
                    }
                }

                // 6. 裂隙伤害（对附近单位）
                ApplyRiftDamage();
            }

            // 5. 更新现有裂隙（移到if外面，确保即使关闭了虚空裂隙功能，已有的裂隙也会被更新和移除）
            UpdateRifts();
        }

        /// <summary>v0.27.34 虚空涌动脉冲：对单个裂隙重放虚空旋涡+紫黑能量喷涌（随机大小，持续到裂隙消散）。</summary>
        private static void PlayRiftVoid(VoidRift rift)
        {
            if (rift == null || World.world == null) return;
            Vector2 pos = new Vector2(rift.X, rift.Y);
            float scale = Mathf.Max(0.8f, rift.VisualScale) * UnityEngine.Random.Range(0.9f, 1.25f);   // 随机大小+每次抖动

            // 虚空旋涡：纯黑核心+紫边（吞噬感），自转升腾，持续重放
            var vortexFrames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames((int)(rift.X * 17 + rift.Y * 31) + 7, Code.Combat.Fx.GlyphShape.Moon, Code.Combat.Fx.GlyphShape.ShadowArc, 5);
            if (vortexFrames != null && vortexFrames.Length > 0)
            {
                float fw = vortexFrames[0].rect.width; if (fw <= 0f) fw = 64f;
                var vortex = Code.Combat.Fx.CombatFxCore.Spawn(vortexFrames,
                    pos + new Vector2(0f, 0.15f), 1f / fw, 1.5f,
                    Code.Combat.Fx.FxLayer.Over, 8);
                if (vortex != null)
                {
                    vortex.Sized(scale * 4.6f, scale * 7.4f);   // v0.28.95：空间裂缝放大（之前太小看不见）
                    vortex.Spin = 260f;
                    vortex.Color(new Color(0.05f, 0f, 0.1f, 0.95f), new Color(0.35f, 0.1f, 0.55f, 0.6f), new Color(0f, 0f, 0f, 0f));
                    vortex.Fps = 12f;
                }
            }

            // 紫黑能量喷涌：从裂缝口向上涌（黑+紫，虚空噬灭感）
            for (int k = 0; k < 4; k++)
            {
                var plume = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.SoulFlame,
                    pos + new Vector2((UnityEngine.Random.value - 0.5f) * scale, 0f),
                    1f / 31f, 1.5f, Code.Combat.Fx.FxLayer.Over, 10);
                if (plume != null)
                {
                    plume.Sized(scale * 1.2f, scale * 0.35f);
                    plume.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 1.4f, 2.6f * scale), 0f, 0.6f, 0f);
                    plume.Color(new Color(0.25f, 0.05f, 0.4f, 0.85f), new Color(0.05f, 0f, 0.1f, 0f));
                    plume.Spin = (UnityEngine.Random.value - 0.5f) * 120f;
                }
            }
        }

        /// <summary>v0.27.34 持续虚空涌动：每 1.2s 对所有存活裂隙重放虚空演出（特效持续=裂隙持续，世界暂停不重放）。</summary>
        private static float _lastPulseTick = 0f;
        public static void TickRiftPulse()
        {
            try
            {
                if (World.world == null || World.world.isPaused()) return;
                if (_rifts == null || _rifts.Count == 0) return;
                float now = UnityEngine.Time.unscaledTime;
                if (now - _lastPulseTick < 1.2f) return;
                _lastPulseTick = now;
                for (int i = 0; i < _rifts.Count; i++)
                {
                    VoidRift rift = _rifts[i];
                    if (rift == null || !rift.IsActive) continue;
                    PlayRiftVoid(rift);
                }
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[虚空涌动] " + dsEx.Message);
            }
        }

        /// <summary>计算高阶超能者自动修复量（8阶+，境界越高修复越多：0.04×(境界-7)/人/年）</summary>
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

        /// <summary>
        /// 天地狂乱：屏障破碎且衰减率≥0.5（自然恢复被压制）时，所有8阶+超能者互相建立仇恨，
        /// 失控最高者成为众矢之的（所有人锁定攻击它），由原版AI驱动自相残杀，直到屏障能增长
        /// </summary>
        private static void ApplyWorldMadness()
        {
            if (World.world == null || World.world.units == null) return;

            // 收集存活的8阶+超能者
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

            // 失控最高的单位成为众矢之的
            Actor primeTarget = null;
            float worstTurb = -1f;
            foreach (Actor a in highTiers)
            {
                float turb = CultivationData.GetTurbulence(a);
                if (turb > worstTurb) { worstTurb = turb; primeTarget = a; }
            }

            // 互相建立仇恨 + 锁定攻击目标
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

        /// <summary>反射设置攻击目标（attack_target字段运行时非public，避免FieldAccess异常）</summary>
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

        /// <summary>计算屏障衰减率（基于高阶超能者数量和失控指数）</summary>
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

                // 高阶超能者对屏障的压力（8阶以上开始有显著影响）
                if (tier >= 8)
                {
                    decay += (tier - 7) * 0.05f;
                    // 失控指数加剧屏障衰减
                    if (turb > 50f)
                        decay += (turb - 50f) * 0.01f;
                }

                // 奇点以上超能者如果失控指数失控，大幅削弱屏障
                if (tier >= 12 && turb > 70f)
                {
                    decay += (turb - 70f) * 0.05f;
                }
            }

            _barrierDecayRate = decay;
        }

        /// <summary>v0.21.46 全程序化虚空能量爆发：替代原版 fx_cast_ground_purple / fx_cast_top_purple。
        /// 地面暗紫涟漪环 + 上升虚空旋涡，零素材零原版 fx_*。</summary>
        private static void PlayVoidBurst(Vector2 position, float scale = 1f)
        {
            try
            {
                if (World.world == null) return;
                float worldW = scale * 0.5f;   // 目标世界宽（原 scale×0.25，程序化放大2倍更醒目）
                int seed = (int)(position.x * 17 + position.y * 31);

                // 地面涟漪环（暗紫，贴地扩散）
                var ringFrames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, Code.Combat.Fx.GlyphShape.Ripple, null, 4);
                if (ringFrames != null && ringFrames.Length > 0)
                {
                    float fw = ringFrames[0].rect.width; if (fw <= 0f) fw = 64f;
                    var ring = Code.Combat.Fx.CombatFxCore.Spawn(ringFrames,
                        position + new Vector2(0f, 0.02f), 1f / fw, 2.5f,
                        Code.Combat.Fx.FxLayer.Behind, 4);
                    if (ring != null)
                    {
                        ring.Sized(worldW * 1.5f, worldW * 0.6f);
                        ring.Color(new Color(0.45f, 0.2f, 0.7f, 0.7f), new Color(0.3f, 0.1f, 0.5f, 0f));
                        ring.Fps = 8f;
                    }
                }

                // 上升虚空旋涡（深紫，自转升腾）
                var vortexFrames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed + 7, Code.Combat.Fx.GlyphShape.Moon, Code.Combat.Fx.GlyphShape.ShadowArc, 5);
                if (vortexFrames != null && vortexFrames.Length > 0)
                {
                    float fw = vortexFrames[0].rect.width; if (fw <= 0f) fw = 64f;
                    var vortex = Code.Combat.Fx.CombatFxCore.Spawn(vortexFrames,
                        position + new Vector2(0f, 0.17f), 1f / fw, 2.0f,
                        Code.Combat.Fx.FxLayer.Over, 6);
                    if (vortex != null)
                    {
                        vortex.Sized(worldW, worldW * 1.8f);
                        vortex.Spin = 150f;
                        vortex.Color(new Color(0.55f, 0.25f, 0.8f, 0.8f), new Color(0.4f, 0.15f, 0.6f, 0f));
                        vortex.Fps = 10f;
                    }
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"[灾变特效] 虚空爆发失败: {e.Message}");
            }
        }

        private static void SpawnRift()
        {
            if (World.world == null) return;

            // 在地图随机位置生成（M-12修复：动态获取地图大小，不再硬编码100f）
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
                VisualScale = UnityEngine.Random.Range(0.9f, 2.6f)   // v0.27.34 随机大小（大裂隙/小裂隙）
            };
            _rifts.Add(rift);

            //  全局统计钩子：灾变计数+1
            try { Code.Core.DSGlobalStats.IncrementDisasterCount(); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SpawnRift 异常: " + dsEx.Message); }

            // 应用裂隙视觉效果
            ApplyRiftVisualEffect(rift);

            // v0.27.31 真正的空间裂隙：落点地形撕裂成裂隙/深坑（消散后自动恢复）
            try { FillRiftTerrain(rift); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 裂隙地形撕裂异常: " + dsEx.Message); }

            // v0.27.34 生成瞬间虚空涌动（此后由 TickRiftPulse 每秒持续重放，特效持续=裂隙持续）
            try { PlayRiftVoid(rift); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 裂隙虚空涌动异常: " + dsEx.Message); }

            DSDebug.Verbose(string.Format("[GeneCultivation] 虚空裂隙生成! 位置=({0:F0},{1:F0}) 强度={2:F1} 尺寸={3:F2} 屏障={4:F1}%",
                x, y, rift.Power, rift.VisualScale, _barrierIntegrity));
        }

        /// <summary>更新现有裂隙（过期移除，恢复被修改的地块）</summary>
        private static void UpdateRifts()
        {
            int currentYear = GetCurrentYear();
            _rifts.RemoveAll(r =>
            {
                if (currentYear - r.BirthYear >= r.Duration)
                {
                    // 裂隙消散：恢复被修改的原始地块类型
                    RestoreRiftVisualEffect(r);
                    DSDebug.Verbose(string.Format("[GeneCultivation] 虚空裂隙#{0} 已消散，已恢复{1}个地块", r.Id, r.ModifiedTiles.Count));
                    return true;
                }
                return false;
            });
        }

        /// <summary>恢复裂隙修改的地块为原始类型</summary>
        private static void RestoreRiftVisualEffect(VoidRift rift)
        {
            if (rift == null) return;

            try
            {
                if (rift.ModifiedTiles == null || rift.ModifiedTiles.Count == 0) return;

                if (World.world == null) return;

                // 获取map引用
                object map = null;
                var mapProp = World.world.GetType().GetProperty("map",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (mapProp != null)
                {
                    map = mapProp.GetValue(World.world);
                }
                else
                {
                    var mapField = World.world.GetType().GetField("map",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                    if (mapField != null)
                    {
                        map = mapField.GetValue(World.world);
                    }
                }

                if (map == null) return;

                var getTileMethod = map.GetType().GetMethod("GetTile",
                    new Type[] { typeof(int), typeof(int) });
                if (getTileMethod == null) return;

                int restored = 0;
                foreach (var mt in rift.ModifiedTiles)
                {
                    try
                    {
                        var tile = getTileMethod.Invoke(map, new object[] { mt.X, mt.Y });
                        if (tile == null) continue;

                        var typeField = tile.GetType().GetField("type",
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                        if (typeField != null && mt.OriginalType != null)
                        {
                            typeField.SetValue(tile, mt.OriginalType);
                            restored++;
                        }
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] RestoreRiftVisualEffect 异常: " + dsEx.Message); }
                }

                rift.ModifiedTiles.Clear();
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] RestoreRiftVisualEffect异常: {e.Message}");
            }
        }

        /// <summary>裂隙对附近单位造成伤害（所有单位，不仅仅是超能者）</summary>
        // v0.47.4：改为「单位外层 / 裂隙内层」的单趟遍历，并用平方距离先筛。
        // 原来是 裂隙×单位 的嵌套（O(R×N)）且每对都算一次 sqrt + 读属性；
        // 现在每个单位只取一次坐标，30 格外的裂隙在开方前就被平方比较筛掉。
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
                        if (sq > 900f) continue;          // 30 格平方，先粗筛
                        float dist = Mathf.Sqrt(sq);

                        // 裂隙影响范围30格（扩大范围，增强效果）
                        float damage = r.Power * (1f - dist / 30f) * 2f; // 伤害翻倍

                        // 获取境界（用于后面的虚空侵蚀状态和统计判断）
                        int tier = CultivationData.GetRealmTier(actor);

                        // 接入GE公式（基因能量统一公式）：基因能量越高，对虚空裂隙伤害的抗性越高
                        float geArmorBonus = Code.Core.GeneEnergyCalculator.GetArmorBonus(actor);
                        damage *= Mathf.Max(0.1f, 1f - geArmorBonus * 0.5f);

                        if (damage > 1f)
                        {
                            ApplyDamage(actor, damage);
                            damagedCount++;
                        }

                        // 裂隙附近的单位自动获得虚空侵蚀状态（15格以内）
                        if (dist < 15f && tier > 0)
                        {
                            DSStatusManager.AddVoidCorruption(actor);
                            corruptedCount++;
                            // 虚空侵蚀增加失控指数
                            float currentTurb = CultivationData.GetTurbulence(actor);
                            CultivationData.SetTurbulence(actor, Mathf.Min(100f, currentTurb + 2f));
                        }

                        //  统计钩子：裂隙影响范围内（30格）的超能者记录经历灾变
                        if (tier > 0)
                        {
                            try { CultivationData.AddDisasterSurvived(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplyRiftDamage 异常: " + dsEx.Message); }
                        }

                        if (!actor.isAlive()) break;   // 已被裂隙打死，不再吃剩余裂隙
                    }
                }
            }

            if (damagedCount > 0 || corruptedCount > 0)
            {
                DSDebug.Verbose($"[GeneCultivation] 虚空裂隙伤害: 伤害{damagedCount}个单位, 虚空侵蚀{corruptedCount}个超能者");
            }

            // 天地屏障破碎后的全局效果
            if (_barrierIntegrity <= 0f)
            {
                ApplyBarrierBrokenEffect();
            }
        }

    }
}
