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
    /// <summary>境界技能定义</summary>
    public class RealmAbility
    {
        public int RequiredTier;      // 需要的境界
        public string Id;              // 技能ID
        public string Name;            // 技能名称（中文）
        public string NameEn;          // 技能名称（英文）
        public string Description;     // 技能描述（中文）
        public string DescriptionEn;   // 技能描述（英文）
        public float Cooldown;         // 冷却时间（年）
        public float EnergyCost;       // 超能能量消耗
        public AbilityType Type;       // 技能类型

        /// <summary>获取当前语言的技能名称</summary>
        public string GetName() { return UILocalization.CurrentLanguage == "en" ? NameEn : Name; }
    }

    public enum AbilityType
    {
        Damage,      // 范围伤害
        Heal,        // 治疗
        Buff,        // 增益
        Debuff,      // 减益
        Utility,     // 功能型
        Ultimate     // 终极技能
    }

    public static class RealmAbilities
    {
        private static readonly Dictionary<int, List<RealmAbility>> _abilitiesByTier = new Dictionary<int, List<RealmAbility>>();
        private static readonly Dictionary<string, RealmAbility> _abilitiesById = new Dictionary<string, RealmAbility>();
        private static bool _initialized = false;

        // 技能冷却记录（actorId -> (abilityId -> lastUseTime)）
        // 冷却时间按秒计算（参考西幻世界，使用 World.world.getCurWorldTime()）
        internal static readonly Dictionary<long, Dictionary<string, float>> _cooldowns = new Dictionary<long, Dictionary<string, float>>();

        // 怒气值系统（终极技能需要积累怒气才能释放）
        // actorId -> 当前怒气值（0-100）
        internal static readonly Dictionary<long, float> _rageValues = new Dictionary<long, float>();
        private const float MAX_RAGE = 100f;
        private const float RAGE_PER_ATTACK = 5f;    // 普通攻击获得怒气
        private const float RAGE_PER_HIT = 3f;         // 被攻击获得怒气
        private const float RAGE_PER_KILL = 20f;       // 击杀获得怒气
        private const float RAGE_PER_SECOND = 1f;      // 每秒自动获得怒气

        /// <summary>初始化所有境界技能</summary>
        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            // 1阶 超能者 - 基础超能冲击
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 1,
                Id = "ds_ability_energy_bolt",
                Name = UILocalization.Get("ability_energy_bolt"),
                NameEn = "Energy Bolt",
                Description = UILocalization.Get("ability_energy_bolt_desc"),
                DescriptionEn = "Release a bolt of ability energy, dealing minor damage to enemies in front.",
                Cooldown = 2f,       // 冷却2秒（参考西幻世界，按秒计算）
                EnergyCost = 10f,    // 能量消耗降低
                Type = AbilityType.Damage
            });

            // 4阶 突变者 - 治愈之光
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 4,
                Id = "ds_ability_healing_light",
                Name = UILocalization.Get("ability_healing_light"),
                NameEn = "Healing Light",
                Description = UILocalization.Get("ability_healing_light_desc"),
                DescriptionEn = "Release healing energy, restoring health to self and nearby allies.",
                Cooldown = 5f,       // 冷却5秒
                EnergyCost = 30f,    // 能量消耗降低
                Type = AbilityType.Heal
            });

            // 9阶天灾级 - 龙卷风风暴
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 9,
                Id = "ds_ability_energy_storm",
                Name = UILocalization.Get("ability_energy_storm"),
                NameEn = "Energy Storm",
                Description = UILocalization.Get("ability_energy_storm_desc"),
                DescriptionEn = "Create an energy storm at a target location, dealing continuous damage to enemies in range.",
                Cooldown = 5f,       // 冷却5秒
                EnergyCost = 50f,    // 能量消耗降低
                Type = AbilityType.Damage
            });

            // 6阶 场域者 - 场域展开
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 6,
                Id = "ds_ability_domain_expand",
                Name = UILocalization.Get("ability_field_expand"),
                NameEn = "Domain Expand",
                Description = UILocalization.Get("ability_field_expand_desc"),
                DescriptionEn = "Expand a personal ability domain, greatly boosting all stats and suppressing enemies within.",
                Cooldown = 10f,      // 冷却10秒
                EnergyCost = 80f,    // 能量消耗降低
                Type = AbilityType.Ultimate
            });

            // 8阶 干涉者 - 规则压制
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 8,
                Id = "ds_ability_law_suppress",
                Name = UILocalization.Get("ability_rule_suppress"),
                NameEn = "Law Suppress",
                Description = UILocalization.Get("ability_rule_suppress_desc"),
                DescriptionEn = "Invoke law authority to suppress enemies in range, preventing them from using skills.",
                Cooldown = 10f,      // 冷却10秒
                EnergyCost = 100f,   // 能量消耗降低
                Type = AbilityType.Debuff
            });

            // 11阶 登神级 - 超神级降临（终极技能，需要满怒气）
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 11,
                Id = "ds_ability_sanctuary",
                Name = UILocalization.Get("ability_superbody_descend"),
                NameEn = "Sanctuary",
                Description = UILocalization.Get("ability_superbody_descend_desc"),
                DescriptionEn = "Descend a sanctuary, making allies invulnerable and continuously healing while purifying enemies.",
                Cooldown = 25f,      // 冷却25秒
                EnergyCost = 300f,   // 能量消耗降低
                Type = AbilityType.Ultimate
            });

            // 13阶超神级 - 维度打击（终极技能，需要满怒气）
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 13,
                Id = "ds_ability_dimensional_strike",
                Name = UILocalization.Get("ability_dimension_strike"),
                NameEn = "Dimensional Strike",
                Description = UILocalization.Get("ability_dimension_strike_desc"),
                DescriptionEn = "Deliver a devastating strike from dimensional space, dealing massive damage to all enemies on screen.",
                Cooldown = 30f,      // 冷却30秒
                EnergyCost = 400f,   // 能量消耗降低
                Type = AbilityType.Ultimate
            });

            // 12阶真神级 - 神罚（终极技能，需要满怒气）
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 12,
                Id = "ds_ability_divine_punishment",
                Name = UILocalization.Get("ability_divine_punishment"),
                NameEn = "Divine Punishment",
                Description = UILocalization.Get("ability_divine_punishment_desc"),
                DescriptionEn = "Descend divine punishment, destroying everything in a target area; only True Gods may wield this power.",
                Cooldown = 45f,      // 冷却45秒
                EnergyCost = 500f,   // 能量消耗降低
                Type = AbilityType.Ultimate
            });

                // v0.26.127：主动造陆——创造类超能概念（11 阶起）
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 11,
                Id = "ds_ability_reshape_land",
                Name = "辟壤·沧海成陆",
                NameEn = "Terraforming: Sea into Land",
                Description = "以超能重塑大地：把周围的海面、深坑与岩浆抬成可居陆地，范围随境界扩大（11 阶约 8 格，13 阶约 14 格）",
                DescriptionEn = "Reshape the land: raise sea, pits and lava around you into solid ground. Radius grows with tier (about 8 tiles at tier 11, 14 at tier 13).",
                Cooldown = 30f,
                EnergyCost = 300f,
                Type = AbilityType.Utility
            });
        DSDebug.Verbose("境界专属技能初始化完成，共" + _abilitiesById.Count + "个技能");
        }

        private static void RegisterAbility(RealmAbility ability)
        {
            if (!_abilitiesByTier.ContainsKey(ability.RequiredTier))
                _abilitiesByTier[ability.RequiredTier] = new List<RealmAbility>();

            _abilitiesByTier[ability.RequiredTier].Add(ability);
            _abilitiesById[ability.Id] = ability;
        }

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

            // 冷却时间按秒计算（参考西幻世界，使用 Time.time）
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

            // 设置冷却（按秒计算，参考西幻世界）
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
        private static void ExecuteAbilityEffect(Actor actor, RealmAbility ability, Actor target)
        {
            if (World.world == null || World.world.units == null) return;

            float tierMultiplier = 1f + CultivationData.GetRealmTier(actor) * 0.5f;
            int tier = CultivationData.GetRealmTier(actor);

            // 战斗表现层（v0.18.47）：技能释放演出——中心光斑/命中星/火花/音效，高境界追加轻击停
            try
            {
                // v0.28.68：按能力职能分派特效（治疗/护盾/召唤/领域/位移不再放爆炸）
                Code.Combat.Fx.CombatFx.Role fxRole = Code.Combat.Fx.CombatFx.Role.Attack;
                try
                {
                    string fid = ability.Id ?? "";
                    if (fid.Contains("heal") || fid.Contains("regen") || fid.Contains("restore")) fxRole = Code.Combat.Fx.CombatFx.Role.Heal;
                    else if (fid.Contains("buff") || fid.Contains("boost") || fid.Contains("haste") || fid.Contains("enchant")) fxRole = Code.Combat.Fx.CombatFx.Role.Buff;
                    else if (fid.Contains("shield") || fid.Contains("guard") || fid.Contains("barrier") || fid.Contains("armor")) fxRole = Code.Combat.Fx.CombatFx.Role.Shield;
                    else if (fid.Contains("summon") || fid.Contains("call") || fid.Contains("spawn")) fxRole = Code.Combat.Fx.CombatFx.Role.Summon;
                    else if (fid.Contains("domain") || fid.Contains("field") || fid.Contains("aura")) fxRole = Code.Combat.Fx.CombatFx.Role.Domain;
                    else if (fid.Contains("dash") || fid.Contains("blink") || fid.Contains("teleport") || fid.Contains("step")) fxRole = Code.Combat.Fx.CombatFx.Role.Mobility;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (fxRole == Code.Combat.Fx.CombatFx.Role.Attack)
                if (fxRole == Code.Combat.Fx.CombatFx.Role.Attack)
                {
                    Code.Combat.Fx.CombatFxDirector.SpellBurst(actor, actor.current_position + new Vector2(0f, 0.35f), tier);
                    // v0.28.71：光束类能力沿朝向打穿一条线上的所有单位
                    try
                    {
                        string bid = ability.Id ?? "";
                        if (bid.Contains("beam") || bid.Contains("ray") || bid.Contains("pierce") || bid.Contains("laser"))
                        {
                            Vector2 facing = actor.has_attack_target && actor.attack_target != null
                                ? (actor.attack_target.current_position - actor.current_position)
                                : Vector2.up;
                            Code.Combat.Fx.CombatFx.BeamPenetrate(actor, actor.current_position + new Vector2(0f, 0.35f), facing,
                                4f + tier * 1.1f, 0.55f, GetAbilityDamageRadius(bid) * 26f, tier);
                        }
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                else
                    // v0.28.70：演出锚点抬到身体中心（脚底 +0.35），修"攻击位置偏移"
                    Code.Combat.Fx.CombatFx.PlayForRole(fxRole, actor.current_position + new Vector2(0f, 0.35f),
                        Code.Combat.Fx.ElementTraceFx.ColorFor(actor, Color.white), tier, Code.Combat.Fx.ElementTraceFx.PrimaryElement(actor));
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 技能释放演出失败: " + dsEx.Message); }

            switch (ability.Type)
            {
                case AbilityType.Damage:
                    // 普通攻击技能
                    float damage = ability.EnergyCost * 1.5f * tierMultiplier;
                    // 基因表达层级技能伤害加成
                    float geneDamageBonus = Code.Realm.GeneExpressionSystem.GetSkillDamageBonus(actor);
                    if (geneDamageBonus > 0f) damage *= (1f + geneDamageBonus);
                    // GE公式（基因能量）技能伤害加成
                    float geDamageBonus = Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
                    if (geDamageBonus > 0f) damage *= (1f + geDamageBonus / 30f);
                    // 基因连锁系统技能伤害加成
                    float linkageSkillDamage = Code.GeneLinkageSystem.GetTotalSkillDamageBonus(actor);
                    if (linkageSkillDamage > 0f) damage *= (1f + linkageSkillDamage);
                    
                    if (ability.Id == "ds_ability_energy_storm")
                    {
                        // 能量风暴：找到最近的敌人作为目标，程序化风暴旋涡 + 范围伤害
                        Actor stormTarget = null;
                        float stormNearestDist = float.MaxValue;
                        foreach (var enemy in World.world.units.units_only_alive)
                        {
                            if (enemy == null || !enemy.isAlive()) continue;
                            if (enemy == actor) continue;
                            float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                            if (dist < stormNearestDist && dist < 20f)
                            {
                                stormNearestDist = dist;
                                stormTarget = enemy;
                            }
                        }
                        
                        Vector2 stormPos = stormTarget != null ? stormTarget.current_position : actor.current_position;
                        
                        // v0.21.46 全程序化：目标点风暴旋涡（月环形态+高速自转），替代原版 fx_storm/tornado 灾难
                        try
                        {
                            int seed = (int)(stormPos.x * 13 + stormPos.y * 29);
                            var stormFrames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, 15, 2, 6);
                            if (stormFrames != null && stormFrames.Length > 0)
                            {
                                float fw = stormFrames[0].rect.width; if (fw <= 0f) fw = 64f;
                                var sp = Code.Combat.Fx.CombatFxCore.Spawn(stormFrames,
                                    stormPos + new Vector2(0f, 0.17f), 1f / fw, 3.0f,
                                    Code.Combat.Fx.FxLayer.Behind, 6);
                                if (sp != null)
                                {
                                    sp.Sized(2.0f, 2.0f);
                                    sp.Spin = 200f;
                                    sp.Loop = true;
                                    sp.Color(new Color(0.55f, 0.6f, 1f, 0.6f), new Color(0.55f, 0.6f, 1f, 0f));
                                    sp.Fps = 10f;
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            Code.Core.DSDebug.Verbose($"[GeneCultivation] 能量风暴程序化演出失败: {e.Message}");
                        }
                        
                        // 使用统一AOE伤害管理器
                        int stormDamaged = Code.Combat.DSAoEDamageManager.ApplyAreaDamage(
                            attacker: actor,
                            centerPosition: stormPos,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage * 1.2f,
                            damageType: 1,
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 风暴，命中{stormDamaged}个敌人，基础伤害{damage:F0}");
                    }
                    else if (ability.Id == "ds_ability_energy_bolt")
                    {
                        // 超能冲击：播放帧动画特效 + 范围伤害
                        try { Code.Realm.DSSkillEffectManager.PlayEffect(actor, ability.Id, null); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExecuteAbilityEffect 异常: " + dsEx.Message); }
                        
                        // ★ 使用统一AOE伤害管理器（修复：只伤害敌人 + 性能优化）
                        // v0.21.15 能量弹=单点弹丸：伤害范围 5f→1.5f，与特效 0.35 小弹丸语义匹配
                        int damaged = Code.Combat.DSAoEDamageManager.ApplyAreaDamageAtCaster(
                            attacker: actor,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage,
                            damageType: 1,
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 能量冲击，命中{damaged}个敌人，基础伤害{damage:F0}");
                    }
                    else if (ability.Id == "ds_ability_divine_punishment")
                    {
                        // 神罚：DSSkillEffectManager 已播程序化天雷圣光特效，此处仅大范围AOE伤害
                        // v0.21.46 移除原版陨石灾难(Meteorite.spawnMeteoriteDisaster) + 原版闪电 fx_lightning_*
                        BigSceneFx(actor, 16f);   // v0.27.29 神罚大场面：冲击波+慢动作+震屏

                        // 大范围AOE伤害
                        int punished = Code.Combat.DSAoEDamageManager.ApplyAreaDamage(
                            attacker: actor,
                            centerPosition: actor.current_position,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage * 2.0f,
                            damageType: 1,
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 神罚，命中{punished}个敌人");
                    }
                    else if (ability.Id == "ds_ability_dimensional_strike")
                {
                    // v0.28.89：维度打击落点 = 陨石造陆（先砸坑，再把坑抬成陆地）
                    try { Code.Combat.Fx.CombatFx.MeteorFill(actor.current_position, CultivationData.GetRealmTier(actor), actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                        // v0.21.46 移除原版地震灾难(spawnSmallEarthquake)
                        BigSceneFx(actor, 22f);   // v0.27.29 维度打击大场面：冲击波+慢动作+震屏

                        // 中范围AOE伤害
                        int stricken = Code.Combat.DSAoEDamageManager.ApplyAreaDamage(
                            attacker: actor,
                            centerPosition: actor.current_position,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage * 1.5f,
                            damageType: 1,
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 维度打击，命中{stricken}个敌人");
                    }
                    else
                    {
                        // 其他Damage类型技能：范围伤害（使用统一AOE管理器）
                        int damaged = Code.Combat.DSAoEDamageManager.ApplyAreaDamageAtCaster(
                            attacker: actor,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage,
                            damageType: 0,  // 物理伤害
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 造成伤害，命中{damaged}个敌人，基础伤害{damage:F0}");
                    }
                    break;

                case AbilityType.Heal:
                    // 治疗
                    float healAmount = ability.EnergyCost * 0.5f * tierMultiplier;
                    // 基因表达层级技能治疗加成
                    float geneHealBonus = Code.Realm.GeneExpressionSystem.GetSkillHealBonus(actor);
                    if (geneHealBonus > 0f) healAmount *= (1f + geneHealBonus);
                    // GE公式（基因能量）技能治疗加成
                    float geHealBonus = Code.Core.GeneEnergyCalculator.GetHealthBonus(actor);
                    if (geHealBonus > 0f) healAmount *= (1f + geHealBonus / 50f);
                    // 神创基因治疗加成：独立百分比乘（不受/50稀释）
                    float divineHeal = Code.Core.GeneEnergyCalculator.GetDivineHealBonus(actor);
                    if (divineHeal > 0f) healAmount *= (1f + divineHeal);
                    
                    // ★ 使用统一AOE治疗管理器（修复：只治疗友军 + 性能优化 + 直接恢复生命值）
                    int healed = Code.Combat.DSAoEDamageManager.ApplyAreaHeal(
                        healer: actor,
                        centerPosition: actor.current_position,
                        radius: 10f,
                        healAmount: healAmount,
                        includeSelf: true);
                    DSDebug.Verbose($"[GeneCultivation] {ability.Name} 治疗{healed}个友军，治疗量{healAmount:F0}");
                    break;

                case AbilityType.Buff:
                    // 增益（添加strong/fast等特质模拟）
                    actor.addTrait("strong", false);
                    actor.addTrait("fast", false);
                    DSDebug.Verbose($"[GeneCultivation] {ability.Name} 增益效果已激活");
                    break;

                case AbilityType.Debuff:
                    // 减益（使用空间分区查询 + 敌友判断）
                    int debuffed = 0;
                    try
                    {
                        WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                        if (centerTile != null)
                        {
                            var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, 17f, false);
                            if (nearbyUnits != null)
                            {
                                foreach (var enemy in nearbyUnits)
                                {
                                    if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                                    // ★ 敌友判断：只减益敌人
                                    // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                                    float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                                    if (dist < 12f)
                                    {
                                        enemy.addTrait("weak", false);
                                        enemy.addTrait("slow", false);
                                        debuffed++;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception e) { DSDebug.Verbose($"[GeneCultivation] Debuff异常: {e.Message}"); }
                    DSDebug.Verbose($"[GeneCultivation] {ability.Name} 减益{debuffed}个敌人");
                    break;

                case AbilityType.Utility:
                // v0.26.127：造陆主动技能
                if (ability.Id == "ds_ability_reshape_land")
                {
                    ReshapeLand(actor);
                    break;
                }
                    // 功能型（汲取能量，使用空间分区查询 + 敌友判断）
                    float drained = 0f;
                    try
                    {
                        WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                        if (centerTile != null)
                        {
                            var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, 15f, false);
                            if (nearbyUnits != null)
                            {
                                foreach (var enemy in nearbyUnits)
                                {
                                    if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                                    // ★ 敌友判断：只从敌人汲取能量
                                    // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                                    float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                                    if (dist < 10f)
                                    {
                                        float enemyEnergy = CultivationData.GetEnergy(enemy);
                                        float drain = Mathf.Min(enemyEnergy, 100f * tierMultiplier);
                                        CultivationData.SetEnergy(enemy, enemyEnergy - drain);
                                        drained += drain;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception e) { DSDebug.Verbose($"[GeneCultivation] Utility异常: {e.Message}"); }
                    float currentEnergy = CultivationData.GetEnergy(actor);
                    CultivationData.SetEnergy(actor, currentEnergy + drained);
                    DSDebug.Verbose($"[GeneCultivation] {ability.Name} 汲取能量{drained:F0}");
                    break;

                case AbilityType.Ultimate:
                    // ★ 按境界设置不同技能范围（方案A）
                    // 10阶使徒级:20格, 11阶登神级:30格, 12阶真神级:50格, 13阶超神级:全屏
                    float ultRange = tier >= 13 ? 9999f : (tier >= 12 ? 50f : (tier >= 11 ? 30f : 20f));

                    // 终极技能（范围伤害+特殊效果）
                    float ultDamage = ability.EnergyCost * 2.5f * tierMultiplier;
                    // ★ 基因表达层级技能伤害加成
                    float ultGeneBonus = Code.Realm.GeneExpressionSystem.GetSkillDamageBonus(actor);
                    if (ultGeneBonus > 0f) ultDamage *= (1f + ultGeneBonus);
                    // ★ GE公式（基因能量）技能伤害加成
                    float ultGeBonus = Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
                    if (ultGeBonus > 0f) ultDamage *= (1f + ultGeBonus / 30f);
                    // ★ 基因连锁系统技能伤害加成
                    float ultLinkageBonus = Code.GeneLinkageSystem.GetTotalSkillDamageBonus(actor);
                    if (ultLinkageBonus > 0f) ultDamage *= (1f + ultLinkageBonus);

                    int ultDamaged = 0;
                    
                    // ★ 非全屏技能使用空间分区查询（性能优化），全屏技能（真神）遍历所有单位
                    if (ultRange < 9999f)
                    {
                        // 空间分区查询（性能优化）
                        try
                        {
                            WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                            if (centerTile != null)
                            {
                                int chunkRange = (int)(ultRange / 8f) + 2;
                                var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, chunkRange, ultRange + 5f, false);
                                if (nearbyUnits != null)
                                {
                                    foreach (var enemy in nearbyUnits)
                                    {
                                        if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                                        // ★ 敌友判断：只伤害敌人
                                        // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                                        float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                                        if (dist < ultRange)
                                        {
                                            // ★ 距离衰减：中心100%，边缘50%
                                            float finalDmg = ultDamage * (1f - dist / ultRange * 0.5f);
                                            enemy.getHit(finalDmg, false, AttackType.Other, actor, false, false, true);
                                            ultDamaged++;
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception e) { DSDebug.Verbose($"终极技能空间查询异常: {e.Message}"); }
                    }
                    else
                    {
                        // 真神全屏技能：遍历所有单位（释放频率低，可接受）
                        foreach (var enemy in World.world.units.units_only_alive)
                        {
                            if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                            // ★ 敌友判断：只伤害敌人
                            // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                            // 真神全屏无衰减
                            enemy.getHit(ultDamage, false, AttackType.Other, actor, false, false, true);
                            ultDamaged++;
                        }
                    }

                    // 终极技能附带特殊效果
                    if (ability.Id == "ds_ability_sanctuary")
                    {
                        // 真神：友军获得无敌（用blessed模拟），使用空间分区查询
                        try
                        {
                            WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                            if (centerTile != null)
                            {
                                var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, 25f, false);
                                if (nearbyUnits != null)
                                {
                                    foreach (var ally in nearbyUnits)
                                    {
                                        if (ally == null || !ally.isAlive()) continue;
                                        // 只增益友军
                                        if (actor.kingdom != null && ally.kingdom != null && actor.kingdom != ally.kingdom) continue;
                                        float dist = Vector2.Distance(actor.current_position, ally.current_position);
                                        if (dist < 20f)
                                        {
                                            // v0.45.41：降低圣域效果，避免10阶打13阶打不动
                                            // 原版blessed太强（伤害+50%/生命+50%），导致友军无敌
                                            // 改成只加少量生命恢复，不加blessed
                                            ally.addTrait("regenerating", false);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception e) { DSDebug.Verbose($"[GeneCultivation] 圣域友军增益异常: {e.Message}"); }
                        //  11阶登神级：凝聚基因化身独立作战
                        try { RealmMechanics.SummonElementAvatar(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExecuteAbilityEffect 异常: " + dsEx.Message); }
                    }
                    else if (ability.Id == "ds_ability_space_tear")
                    {
                        // 空间撕裂：制造虚空裂隙
                        Disaster.DisasterManager.SpawnDebugRift(actor.current_position.x, actor.current_position.y);
                    }
                    else if (ability.Id == "ds_ability_divine_punishment")
                    {
                        //  13阶神罚：屏幕震动 + 全局通知
                        TriggerDivinePunishmentEffects(actor);
                    }
                    
                    // ★ 地形破坏（v0.18.46：6阶起触发；半径/概率函数式上升——统一指数公式，替代分段硬编码）
                    if (tier >= 6)
                    {
                        try
                        {
                            // 根据技能类型选择破坏类型（境界越高，破坏类型越强）
                            Code.Combat.TerrainDestructionType terrainType = tier switch
                            {
                                >= 13 => Code.Combat.TerrainDestructionType.DivinePunishment,      // 超神：神罚型
                                >= 12 => Code.Combat.TerrainDestructionType.DimensionalStrike,     // 真神级：维度打击型
                                >= 11 => Code.Combat.TerrainDestructionType.EnergyStorm,            // 登神级：能量风暴型
                                _ => Code.Combat.TerrainDestructionType.Generic                      // 使徒/场域级：通用型
                            };
                            
                            // 破坏概率：函数式上升（v0.18.88 上调：6阶59% → 10阶75% → 13阶87%；中心地块由DSTerrainDestruction保证必破）
                            float terrainChance = 0.35f + tier * 0.04f;
                            
                            // v0.26.62：地形破坏半径与**技能伤害半径绑定**——
                            //     terrainRadius = max(伤害半径 × 3, 8)

                            // 仍保留地图短边 55% 的硬上限（防全图破坏与性能问题）。
                            float maxRadius = Mathf.Min(MapBox.width, MapBox.height) * 0.55f;
                            float terrainRadius = Mathf.Min(Code.Combat.CombatBalance.Of(tier).TerrainRadius, maxRadius);   // v0.28.82：按定义表
            // v0.28.64：低/中阶也有小范围破坏（下限 2 格），不再"低阶完全没有"
            terrainRadius = Mathf.Clamp(terrainRadius, 2f, maxRadius);
            terrainChance = Mathf.Max(terrainChance, 0.25f);
                            
            // v0.28.60：破坏形状跟随该能力特效形态（不再一律圆形）
            Code.Combat.DestructionShape shape = Code.Combat.DestructionShape.Circle;
            float shapeAngle = 0f;
            try
            {
                string aid = ability.Id ?? "";
                if (aid.Contains("beam") || aid.Contains("line") || aid.Contains("pierce") || aid.Contains("ray"))
                {
                    shape = Code.Combat.DestructionShape.Line;
                    Vector2 facing = actor.has_attack_target && actor.attack_target != null
                        ? (actor.attack_target.current_position - actor.current_position)
                        : Vector2.up;
                    shapeAngle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;
                }
                else if (aid.Contains("slash") || aid.Contains("arc") || aid.Contains("sweep") || aid.Contains("blade"))
                    shape = Code.Combat.DestructionShape.Arc;
                else if (aid.Contains("storm") || aid.Contains("rain") || aid.Contains("shard") || aid.Contains("nova") || aid.Contains("meteor"))
                    shape = Code.Combat.DestructionShape.Spokes;
                else if (aid.Contains("domain") || aid.Contains("field") || aid.Contains("ring") || aid.Contains("aura"))
                    shape = Code.Combat.DestructionShape.Ring;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            // v0.28.64：破坏遮罩 = 该招式的原素爆点纹理 → 地面破坏图案与特效形状一致
            UnityEngine.Sprite maskSprite = null;
            try { maskSprite = Code.Combat.Fx.ElementFxArt.Burst(Code.Combat.Fx.ElementTraceFx.PrimaryElement(actor) ?? ""); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            int destroyed = maskSprite != null
                ? Code.Combat.DSTerrainDestruction.DestroyTerrainMasked(maskSprite, actor.current_position, terrainRadius, terrainChance, terrainType, actor)
                : Code.Combat.DSTerrainDestruction.DestroyTerrain(actor.current_position, terrainRadius, terrainChance, terrainType, actor, shape, shapeAngle);

                            // 战斗表现层（v0.18.47）：地形破坏冲击波——地面环/粗冲击环/碎石/重音效，大范围追加击停
                            if (destroyed > 0)
                            {
                                try
                                {
                                    Code.Combat.Fx.CombatFxDirector.Shockwave(actor.current_position, terrainRadius);
                                }
                                catch (System.Exception dsFxEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 地形破坏演出失败: " + dsFxEx.Message); }
                            }
                            
                            if (destroyed > 0)
                            {
                                DSDebug.Verbose($"[GeneCultivation] {ability.Name} 地形破坏！{destroyed}个地块被摧毁");
                            }
                        }
                        catch (Exception e) { DSDebug.Verbose($"地形破坏异常: {e.Message}"); }

                        // ★ 原版天灾演出（v0.19.7：EffectsLibrary 原生 fx_ 特效——陨石雨/龙卷风/雷暴，
                        // 对齐"高境界大招=天灾级"的大众认知，复用原版灾难演出资源）
                        try { TriggerCataclysmFx(actor, tier); }
                        catch (System.Exception dsFxEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 天灾演出失败: " + dsFxEx.Message); }
                    }
                    
                    DSDebug.Verbose($"[GeneCultivation]  终极技能 {ability.Name} 释放！命中{ultDamaged}个敌人，伤害{ultDamage:F0}");
                    break;
            }
        }

        /// <summary>
        /// 6阶场域者：释放技能时自动展开个人场域
        /// 半径8格，自身全属性+20%（strong+fast），敌人全属性-10%（weak+slow）
        /// 持续10秒（用特质模拟，年度Tick中高境界会自动维持）
        /// </summary>
        private static void TriggerDomainExpansion(Actor actor)
        {
            try
            {
                if (World.world == null || World.world.units == null) return;

                // 自身增益
                if (!actor.hasTrait("strong")) actor.addTrait("strong", false);
                if (!actor.hasTrait("fast")) actor.addTrait("fast", false);

                // 场域视觉（v0.18.68 补）：A级场域此前觉醒展开时无任何视觉，只有通知——
                // 与"开辟专属超能场域"的超能逻辑不符。补播 5 秒跟随场域环 + 原版能量场域。
                try { Code.Realm.DSSkillEffectManager.PlayEffect(actor, "ds_ability_domain_expand", null); }
                catch (System.Exception dsEx) { DSDebug.Verbose($"场域特效异常: {dsEx.Message}"); }

                // 场域内敌人减益（半径8格，使用空间分区查询 + 敌友判断）
                int suppressed = 0;
                try
                {
                    WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                    if (centerTile != null)
                    {
                        var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 8, 13f, false);
                        if (nearbyUnits != null)
                        {
                            int actorTier = CultivationData.GetRealmTier(actor);
                            foreach (var enemy in nearbyUnits)
                            {
                                if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                                // ★ 敌友判断：只压制敌人
                                // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                                float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                                if (dist < 8f)
                                {
                                    int enemyTier = CultivationData.GetRealmTier(enemy);
                                    // 只压制低于场域者境界的敌人
                                    if (enemyTier < actorTier)
                                    {
                                        if (!enemy.hasTrait("weak")) enemy.addTrait("weak", false);
                                        if (!enemy.hasTrait("slow")) enemy.addTrait("slow", false);
                                        suppressed++;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception e) { DSDebug.Verbose($"场域展开减益异常: {e.Message}"); }

                // 场域展开通知（宏大叙事风格）—— 至少压制1个敌人才弹全局通知，0个不刷屏
                if (suppressed >= 1)
                {
                    // v0.18.96 不再全局播报（技能释放非世界事件，避免刷屏；保留日志可查）
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 场域展开！压制{suppressed}个敌人");
                }
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 场域展开！半径8格，压制{suppressed}个敌人");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"场域展开失败: {e.Message}");
            }
        }

        /// <summary>
        /// v0.21.46 天灾演出全程序化：陨石=火形态下落爆散、龙卷风=月环旋涡自转、
        /// 雷暴=雷形态快闪。零原版 fx_* 贴图，全部 CombatFxArt + CombatFxCore。
        /// 登神 11+：陨石雨；真神 12+：追加龙卷风；超神 13+：追加雷暴群。
        /// </summary>
        private static void TriggerCataclysmFx(Actor actor, int tier)
        {
            if (World.world == null || actor == null || !actor.isAlive()) return;
            var center = actor.current_position;
            var r = new System.Random((int)(actor.getID() % int.MaxValue) + tier * 131);
            try
            {
                // 陨石雨（登神起）：火形态下落爆散
                int meteors = 4 + (tier - 10) * 2;
                for (int i = 0; i < meteors; i++)
                {
                    Vector2 pos = center + new Vector2(r.Next(-9, 10), r.Next(-9, 10));
                    int seed = (int)(pos.x * 17 + pos.y * 31 + i * 7);
                    var frames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, 0, -1, 5);
                    if (frames == null || frames.Length == 0) continue;
                    float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;
                    var p = Code.Combat.Fx.CombatFxCore.Spawn(frames, pos, 1f / fw, 1.5f,
                        Code.Combat.Fx.FxLayer.Behind, 6);
                    if (p != null)
                    {
                        p.Sized(0.75f, 0.75f);
                        p.Color(new Color(1f, 0.55f, 0.2f, 0.85f), new Color(1f, 0.3f, 0.1f, 0f));
                        p.Fps = 12f;
                    }
                }
                // 龙卷风（真神起）：月环旋涡高速自转
                if (tier >= 12)
                {
                    Vector2 pos = center + new Vector2(r.Next(-3, 4), r.Next(-3, 4));
                    int seed = (int)(pos.x * 13 + pos.y * 29);
                    var frames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, 15, -1, 6);
                    if (frames != null && frames.Length > 0)
                    {
                        float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;
                        var p = Code.Combat.Fx.CombatFxCore.Spawn(frames, pos, 1f / fw, 3.0f,
                            Code.Combat.Fx.FxLayer.Behind, 6);
                        if (p != null)
                        {
                            p.Sized(0.7f, 1.4f);
                            p.Spin = 180f;
                            p.Color(new Color(0.6f, 0.85f, 1f, 0.7f), new Color(0.6f, 0.85f, 1f, 0f));
                            p.Fps = 10f;
                            p.Loop = true;
                        }
                    }
                }
                // 雷暴群（超神）：雷形态快闪
                if (tier >= 13)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        Vector2 pos = center + new Vector2(r.Next(-12, 13), r.Next(-12, 13));
                        int seed = (int)(pos.x * 19 + pos.y * 23 + i * 11);
                        var frames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, 2, -1, 7);
                        if (frames == null || frames.Length == 0) continue;
                        float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;
                        var p = Code.Combat.Fx.CombatFxCore.Spawn(frames, pos, 1f / fw, 0.8f,
                            Code.Combat.Fx.FxLayer.Over, 10);
                        if (p != null)
                        {
                            p.Sized(0.6f, 1.2f);
                            p.Color(new Color(1f, 0.95f, 0.4f, 0.95f), new Color(1f, 0.9f, 0.2f, 0f));
                            p.Fps = 20f;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[GeneCultivation] 天灾演出异常: {e.Message}");
            }
        }

        /// <summary>
        /// 13阶神罚特效：屏幕震动 + 全局通知 + 历史记录
        /// </summary>
        private static void TriggerDivinePunishmentEffects(Actor actor)
        {
            try
            {
                // 屏幕震动（通过相机震动组件）
                if (Camera.main != null)
                {
                    var shaker = Camera.main.gameObject.GetComponent<DivinePunishmentShaker>();
                    if (shaker == null)
                    {
                        shaker = Camera.main.gameObject.AddComponent<DivinePunishmentShaker>();
                    }
                    shaker.Shake(1.0f, 0.5f);
                }

                // 全局通知（宏大叙事风格）
                DSNotificationManager.NotifyMajor(UILocalization.Get("ability_truegod_storm_name"), string.Format(UILocalization.Get("ability_truegod_storm_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor)));

                // 历史记录（个人史诗风格）
                DSEventManager.RecordEvent(
                    DSEventType.Divine,
                    UILocalization.Get("ability_divine_punishment_name"),
                    string.Format(UILocalization.Get("ability_divine_punishment_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor)),
                    Code.Realm.TitleSuffixManager.GetBaseName(actor),
                    ActorDataAccessor.GetData(actor).id, 0, actor);
            }
            catch (Exception e)
            {
                DSDebug.Warning($"神罚特效失败: {e.Message}");
            }
        }

        /// <summary>神罚屏幕震动组件（释放后自动移除，防止Camera.main组件累积）</summary>
        private class DivinePunishmentShaker : MonoBehaviour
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

        /// <summary>根据ID获取技能</summary>
        public static RealmAbility GetAbilityById(string abilityId)
        {
            if (_abilitiesById.TryGetValue(abilityId, out RealmAbility ability))
                return ability;
            return null;
        }

        /// <summary>获取所有技能（v0.47.0：返回内部只读视图，不再每次 new Dictionary 复制——
        /// 年度结算里每单位调用一次，1000 单位就是 1000 个字典分配）</summary>
        public static IReadOnlyDictionary<string, RealmAbility> GetAllAbilities()
        {
            return _abilitiesById;
        }

        /// <summary>冷却清理（定期调用，清理过期的冷却记录）</summary>
        public static void OnAnnualTick()
        {
            // 清理过期的冷却记录（超过最大冷却时间+60秒的）
            float currentTime = Time.time;
            var toRemove = new List<long>();
            foreach (var kvp in _cooldowns)
            {
                bool allExpired = true;
                foreach (var cd in kvp.Value)
                {
                    RealmAbility ability = GetAbilityById(cd.Key);
                    // 冷却时间现在按秒计算，超过冷却时间+60秒的记录可以清理
                    if (ability != null && currentTime - cd.Value < ability.Cooldown + 60f)
                    {
                        allExpired = false;
                        break;
                    }
                }
                if (allExpired) toRemove.Add(kvp.Key);
            }
            foreach (long id in toRemove)
                _cooldowns.Remove(id);

            // 清理死亡单位的怒气值
            var rageToRemove = new List<long>();
            foreach (var kvp in _rageValues)
            {
                try
                {
                    Actor actor = World.world.units.get(kvp.Key);
                    if (actor == null || !actor.isAlive())
                    {
                        rageToRemove.Add(kvp.Key);
                    }
                }
                catch { rageToRemove.Add(kvp.Key); }
            }
            foreach (long id in rageToRemove)
                _rageValues.Remove(id);
        }

        /// <summary>
        /// 技能释放后，添加对应的状态效果到状态栏（有持续时间）
        /// 状态效果显示在单位窗口的状态栏（buff/debuff区域）
        /// 持续时间结束后状态效果自动消失
        /// </summary>
        public static void AddAbilityStatusEffect(Actor actor, string abilityId)
        {
            if (actor == null || !actor.isAlive()) return;

            try
            {
                var ability = GetAbilityById(abilityId);
                if (ability == null) return;

                // 状态效果持续时间 = 技能持续时间（暂时用冷却时间×10，即冷却1年=持续10秒）
                // 不同类型技能有不同的默认持续时间
                float duration = ability.Type switch
                {
                    AbilityType.Buff => 30f,      // 增益：30秒（0.5年）
                    AbilityType.Debuff => 20f,    // 减益：20秒
                    AbilityType.Heal => 10f,      // 治疗：10秒
                    AbilityType.Damage => 5f,     // 伤害：5秒（瞬间伤害后的短暂效果）
                    AbilityType.Utility => 15f,   // 功能：15秒
                    AbilityType.Ultimate => 60f,  // 终极：60秒（1年）
                    _ => 10f
                };

                // 技能ID即状态ID：DSStatusAsset.Init() 已把每个境界技能注册为真状态资产（v0.21.34 直连修复），
                // 因此 addStatusEffect(abilityId) 不再静默失败——技能 Buff 加成（GetDamageBonus 等）生效
                Code.Core.DSStatusManager.SafeAddStatusEffect(actor, abilityId, duration, true);

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 释放技能【{ability.Name}】，状态效果已添加到状态栏（持续{duration}秒）");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"添加技能状态效果失败: {e.Message}");
            }
        }
    }
}















