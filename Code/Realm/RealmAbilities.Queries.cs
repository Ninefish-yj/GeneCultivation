// ============================================================
// 文件: RealmAbilities.Queries.cs
// 职责: RealmAbilities 的 冷却/怒气/查询与造陆（v0.48.0 机械拆分）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using Code.Combat;

namespace Code.Realm
{
    public static partial class RealmAbilities
    {
        /// <summary>v0.27.29 大场面演出辅助：冲击波 + 慢动作 + 震屏（反射调原版 startShake，纯表现，失败静默）。</summary>
        private static void BigSceneFx(Actor actor, float shockRadius)
        {
            if (actor == null) return;
            BigSceneFxAt(actor.current_position, shockRadius);
        }

        /// <summary>v0.27.30 任意坐标版大场面：冲击波 + 慢动作 + 震屏（供天地异象/自然现象演出复用）。</summary>
        public static void BigSceneFxAt(Vector2 pos, float shockRadius)
        {
            try
            {
                Code.Combat.Fx.CombatFxDirector.Shockwave(pos, shockRadius);
                Code.Combat.Fx.CombatFxCinema.SlowMo(0.35f, 0.28f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try
            {
                var m = typeof(World).GetMethod("startShake",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance,
                    null, new[] { typeof(float), typeof(float), typeof(float), typeof(bool), typeof(bool) }, null);
                if (m != null) m.Invoke(World.world, new object[] { 0.55f, 0.02f, 9f, true, true });
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>获取指定境界可使用的所有技能</summary>
        public static List<RealmAbility> GetAbilitiesForTier(int tier)
        {
            var result = new List<RealmAbility>();
            for (int i = 1; i <= tier; i++)
            {
                if (_abilitiesByTier.ContainsKey(i))
                    result.AddRange(_abilitiesByTier[i]);
            }
            return result;
        }

        /// <summary>获取指定单位可使用的所有技能</summary>
        public static List<RealmAbility> GetAbilitiesForActor(Actor actor)
        {
            if (actor == null) return new List<RealmAbility>();
            int tier = CultivationData.GetRealmTier(actor);
            return GetAbilitiesForTier(tier);
        }

        /// <summary>检查技能是否在冷却中</summary>
        public static bool IsOnCooldown(Actor actor, string abilityId)
        {
            if (actor == null) return false;
            long actorId = ActorDataAccessor.GetData(actor).id;
            if (!_cooldowns.ContainsKey(actorId)) return false;
            if (!_cooldowns[actorId].ContainsKey(abilityId)) return false;

            // 冷却时间按秒计算（使用 Time.time）
            float currentTime = Time.time;
            float lastUseTime = _cooldowns[actorId][abilityId];
            RealmAbility ability = GetAbilityById(abilityId);
            if (ability == null) return false;

            // Cooldown 字段现在表示秒数，不是年数
            // 神创基因技能冷却缩减：独立百分比降低冷却
            float divineCd = Code.Core.GeneEnergyCalculator.GetDivineCdBonus(actor);
            float effectiveCooldown = ability.Cooldown * (1f - divineCd);
            // 基因个体效果·冷却缩减（v0.16.0）：CooldownReduction 基因×表达倍率聚合（上限50%）
            try
            {
                float geneCd = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(actor, Code.Realm.GeneEffectType.CooldownReduction, 0.5f);
                if (geneCd > 0f) effectiveCooldown *= (1f - geneCd);
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 基因冷却缩减失败: " + dsEx.Message); }
            return currentTime - lastUseTime < effectiveCooldown;
        }

        /// <summary>获取技能剩余冷却时间（秒）</summary>
        public static float GetRemainingCooldown(Actor actor, string abilityId)
        {
            if (actor == null) return 0f;
            long actorId = ActorDataAccessor.GetData(actor).id;
            if (!_cooldowns.ContainsKey(actorId)) return 0f;
            if (!_cooldowns[actorId].ContainsKey(abilityId)) return 0f;

            float currentTime = Time.time;
            float lastUseTime = _cooldowns[actorId][abilityId];
            RealmAbility ability = GetAbilityById(abilityId);
            if (ability == null) return 0f;

            // 神创基因技能冷却缩减：独立百分比降低冷却
            float divineCd = Code.Core.GeneEnergyCalculator.GetDivineCdBonus(actor);
            float effectiveCooldown = ability.Cooldown * (1f - divineCd);
            return Mathf.Max(0f, effectiveCooldown - (currentTime - lastUseTime));
        }

        /// <summary>使用技能</summary>
        public static bool UseAbility(Actor actor, string abilityId, Actor target = null)
        {
            if (actor == null || !actor.isAlive()) return false;

            //  8阶规则压制沉默检测：如果附近12格内有高于自身境界的8阶+干涉者，无法使用技能
            try
            {
                int actorTier = CultivationData.GetRealmTier(actor);
                if (actorTier < 8 && RealmFeatures.HasRuleSuppressorNearby(actor, 12f))
                {
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 被规则压制，无法使用技能！");
                    return false;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] UseAbility 异常: " + dsEx.Message); }

            // 技能释放后，添加状态效果到状态栏（有持续时间）
            // 注意：必须在所有检查通过后再添加，避免检查失败时状态已经加上

            RealmAbility ability = GetAbilityById(abilityId);
            if (ability == null) return false;

            int tier = CultivationData.GetRealmTier(actor);
            if (tier < ability.RequiredTier)
            {
                DSDebug.Warning($"[GeneCultivation] {actor.getName()} 境界不足，无法使用 {ability.Name}（需要{ability.RequiredTier}阶）");
                return false;
            }

            if (IsOnCooldown(actor, abilityId))
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 的 {ability.Name} 正在冷却中");
                return false;
            }

            //  精细掌控：技能能量消耗减免（5阶-25%，9阶额外-20%，13阶额外-30%）
            float actualCost = ability.EnergyCost * RealmFeatures.GetAbilityCostMultiplier(actor);
            float currentEnergy = CultivationData.GetEnergy(actor);
            if (currentEnergy < actualCost)
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超能能量不足，无法使用 {ability.Name}（需要{actualCost:F0}）");
                return false;
            }

            // 消耗能量（应用减免后的实际消耗）
            CultivationData.SetEnergy(actor, currentEnergy - actualCost);

            // 设置冷却（按秒计算）
            long actorId = ActorDataAccessor.GetData(actor).id;
            if (!_cooldowns.ContainsKey(actorId))
                _cooldowns[actorId] = new Dictionary<string, float>();
            _cooldowns[actorId][abilityId] = Time.time;

            // 终极技能（10阶+）释放后消耗怒气值
            if (ability.RequiredTier >= 10)
            {
                _rageValues[actorId] = 0f;
            }

            // 执行技能效果
            ExecuteAbilityEffect(actor, ability, target);

            //  技能成功释放后，添加限时状态效果到状态栏（Buff=30秒，Damage=5秒等）
            AddAbilityStatusEffect(actor, abilityId);

            //  6阶场域者：释放技能时自动展开个人场域（半径8格，自身+20%，敌人-10%）
            if (tier >= 6 && CultivationData.GetCooldown(actor, "domain_ready") > 0)
            {
                TriggerDomainExpansion(actor);
            }

            // 播放技能帧动画特效（如果有注册的动画）
            DSDebug.Verbose($"[技能释放] {actor.getName()}({tier}阶) 释放技能: {ability.Name} (ID={abilityId}), 能量消耗={actualCost:F0}, 剩余能量={currentEnergy - actualCost:F0}");
            try { DSSkillEffectManager.PlayEffect(actor, abilityId, target); }
            catch (System.Exception e) { DSDebug.Warning($"技能特效播放失败: {e.Message}"); }

            // 基因图谱战斗进度：记录超能使用次数
            try { CultivationData.AddGeneAbilityUse(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] UseAbility 异常: " + dsEx.Message); }

            DSDebug.Verbose($"[GeneCultivation] {actor.getName()}({tier}阶) 使用技能: {ability.Name} (ID={abilityId})");
            return true;
        }

        // ============================================================
        //  怒气值系统（终极技能需要积累怒气才能释放）
        // ============================================================

        /// <summary>获取单位的当前怒气值（0-100）</summary>
        public static float GetRage(Actor actor)
        {
            if (actor == null) return 0f;
            long actorId = ActorDataAccessor.GetData(actor).id;
            if (!_rageValues.ContainsKey(actorId)) return 0f;
            return _rageValues[actorId];
        }

        /// <summary>增加单位的怒气值（攻击/被攻击/击杀时调用）</summary>
        public static void AddRage(Actor actor, float amount)
        {
            if (actor == null || amount <= 0f) return;
            long actorId = ActorDataAccessor.GetData(actor).id;
            if (!_rageValues.ContainsKey(actorId))
                _rageValues[actorId] = 0f;
            _rageValues[actorId] = Mathf.Min(MAX_RAGE, _rageValues[actorId] + amount);
        }

                        /// <summary>执行技能效果</summary>
        /// <summary>
        /// v0.26.62：技能 AOE 伤害半径（单一来源）。
        /// 地形破坏半径 = 该值 × 3（下限 8 格），保证"范围随技能走"，不会出现伤害 12 格、地形碎 152 格。
        /// </summary>
        public static float GetAbilityDamageRadius(string pAbilityId)   // v0.26.80：特效尺寸也用它，公开
        {
            switch (pAbilityId)
            {
                case "ds_ability_energy_bolt": return 1.5f;          // 单点弹丸
                case "ds_ability_energy_storm": return 8f;           // 能量风暴
                case "ds_ability_divine_punishment": return 12f;     // 神罚
                case "ds_ability_dimensional_strike": return 24f;    // 维度打击
                default: return 15f;                                 // 其他伤害型
            }
        }
        /// <summary>
        /// v0.26.127：造陆——把以 actor 为中心 radius 格内的液体/岩浆/坑抬成陆地。
        /// 只在"创造类"概念下生效（11 阶起，能量由技能系统扣除）。
        /// </summary>
        private static float _lastReshapeTick;
        /// <summary>
        /// v0.27.4：造陆改为**按秒静默处理**——每 1 秒扫一遍高阶单位，站在液体/坑上就静默抬成陆地。
        /// 只做 tier>=11 且脚下是液体/坑的判定，成本极低。
        /// </summary>
        private static int _reshapeCursor;   // v0.28.14：游标切片，避免每秒遍历全部超能者
        private const int ReshapeSliceSize = 200;

        public static void TickLandReshape()
        {
            try
            {
                if (World.world == null) return;
                float now = UnityEngine.Time.unscaledTime;
                if (now - _lastReshapeTick < 1f) return;
                _lastReshapeTick = now;

                var ids = AnnualTickManager.GetActiveCultivatorIds();
                if (ids == null || ids.Count == 0) return;
                // v0.28.14：游标切片——每次最多 200 个，从上次位置继续，千单位时单帧成本恒定
                int total = ids.Count;
                if (_reshapeCursor >= total) _reshapeCursor = 0;
                int end = Mathf.Min(total, _reshapeCursor + ReshapeSliceSize);
                for (int i = _reshapeCursor; i < end; i++)
                {
                    try
                    {
                        Actor a = SystemManagerExtensions.FindActorById(ids[i]);
                        if (a == null || !a.isAlive()) continue;
                        if (CultivationData.GetRealmTier(a) < 11) continue;
                        var tile = World.world.GetTileSimple((int)a.current_position.x, (int)a.current_position.y);
                        if (tile == null || tile.Type == null) continue;
                        bool liquid = tile.Type.liquid;
                        bool pit = tile.Type.id != null && tile.Type.id.Contains("pit");
                        bool inDim = Code.Dimension.DimensionRealmManager.IsInDimension(a);
                        if (!liquid && !pit && !inDim) continue;
                        UseAbility(a, "ds_ability_reshape_land");
                    }
                    catch (Exception) { }
                }
                _reshapeCursor = end;
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[造陆] 秒级处理失败: " + e.Message); }
        }
        private static void ReshapeLand(Actor actor)
        {
            if (actor == null || World.world == null) return;
            ReshapeLandAt(actor.current_position, 4);
        }

        /// <summary>v0.27.30 任意坐标版造陆：把 pos 周围 radius 格内的液体/岩浆/坑抬成陆地（天地异象/陨石落点复用）。</summary>
        /// <summary>v0.28.87：大范围造陆——半径按阶位给（不再是固定 4 格的小水坑），
        /// 逐格把液体/深坑 terraform 成陆地，先铺水面再压土，避免"只改了一格"的观感。</summary>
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
                            MapAction.terraformMain(tile, land, true);
                            if (tile.top_type != null) MapAction.removeGreens(tile);
                            changed++;
                        }
                        catch (Exception) { }
                    }
                }
                if (changed > 0 && Code.Core.GeneCultivationConfig.EnableRichFx)
                {
                    // 大面积成陆的演出：地面纹路 + 缓升尘光（不播报）
                    try { Code.Combat.Fx.CombatFx.SigilDomain(pos, "earth", new Color(0.85f, 0.72f, 0.45f), 12, radius * 1.1f, 1.6f); } catch (Exception) { }
                }
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[造陆] 失败: " + e.Message); }
        }
    }
}
