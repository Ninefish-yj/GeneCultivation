using System;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 技巧/超能结算计划（纯逻辑，无 UnityEngine / Actor 依赖）：
    /// 把一条「效果类型 + 阶位 + 倍率 + 半径 + 状态 + 持续时间」换算成实际要落到
    /// DSAoEDamageManager / 状态系统 / 地形破坏 上的那份数值，供 <see cref="AbilityKit"/> 执行与无头单测共用同一公式。
    /// 任何一条 529 技巧都必须产出非空 payload（伤害 / 恢复 / 状态 / 地形 / 净化至少一项）。
    /// </summary>
    public sealed class AbilityResolutionPlan
    {
        public readonly AbilityEffectKind Kind;
        public readonly AbilityFxPattern Pattern;
        public readonly AbilitySeries Series;
        public readonly string Element;
        public readonly float Radius;
        /// <summary>本次实际打出去的伤害基数（已含效果类型系数，如 Dot 0.35 / Terrain 0.4 / Heal 0）。</summary>
        public readonly float Damage;
        /// <summary>本次实际治疗量（Heal / Utility / 兜底）。</summary>
        public readonly float Heal;
        /// <summary>解析后的状态 id（ds_rooted 已按系别派生），无状态为 null。</summary>
        public readonly string StatusId;
        public readonly float StatusDuration;
        public readonly bool StatusIsSelf;
        public readonly bool StatusIsArea;
        public readonly bool Cleanse;
        public readonly bool Terrain;
        public readonly string TerrainElement;
        public readonly float TerrainRadius;
        public readonly float TerrainChance;
        public readonly bool Summon;

        private AbilityResolutionPlan(AbilityEffectKind pKind, AbilityFxPattern pPattern, AbilitySeries pSeries,
            float pRadius, float pDamage, float pHeal, string pStatusId, float pStatusDuration,
            bool pStatusIsSelf, bool pStatusIsArea, bool pCleanse, bool pTerrain, float pTerrainRadius,
            float pTerrainChance, bool pSummon, string pElementOverride = null)
        {
            Kind = pKind; Pattern = pPattern; Series = pSeries;
            Element = string.IsNullOrEmpty(pElementOverride) ? ElementOf(pSeries) : pElementOverride;
            Radius = pRadius; Damage = pDamage; Heal = pHeal;
            StatusId = pStatusId; StatusDuration = pStatusDuration;
            StatusIsSelf = pStatusIsSelf; StatusIsArea = pStatusIsArea;
            Cleanse = pCleanse; Terrain = pTerrain;
            TerrainElement = pTerrain ? Element : null;
            TerrainRadius = pTerrainRadius; TerrainChance = pTerrainChance;
            Summon = pSummon;
        }

        /// <summary>本次结算是否真的会产生至少一项效果（伤害/治疗/状态/地形/净化/召唤）。</summary>
        public bool HasPayload
        {
            get
            {
                return Damage > 0f || Heal > 0f || !string.IsNullOrEmpty(StatusId)
                    || Terrain || Cleanse || Summon;
            }
        }

        /// <summary>
        /// 无单位上下文的条目结算兜底：按条目初始阶位 Tier。带单位施放必须走 <see cref="BuildAtTier"/>
        /// 传该单位这条超能的当前阶位（自进化后的实际阶位）。
        /// </summary>
        public static AbilityResolutionPlan Build(AbilityCodexEntry pEntry, float pCasterDamageBonus = 0f)
        {
            if (pEntry == null) return null;
            return BuildAtTier(pEntry, pEntry.Tier, pCasterDamageBonus);
        }

        /// <summary>超能条目 → 结算计划（按给定当前阶位，如单位持久化的当前阶位）；<paramref name="pCasterDamageBonus"/> 取施法者 stats["damage"]（无则 0）。</summary>
        public static AbilityResolutionPlan BuildAtTier(AbilityCodexEntry pEntry, int pTier, float pCasterDamageBonus = 0f)
        {
            if (pEntry == null) return null;
            int tier = pTier > 0 ? pTier : pEntry.Tier;
            return BuildCore(pEntry.EffectKind, pEntry.Pattern, pEntry.Series, tier, pEntry.Power,
                pEntry.Radius, pEntry.Duration, pEntry.StatusId, pEntry.StatusDuration, pCasterDamageBonus,
                ElementOf(pEntry));
        }

        /// <summary>技巧名册行 → 结算计划（系列按 RequireEntryId 对应超能条目，不同技巧各带各的系别）；pTierOverride&gt;0 时按单位当前阶位覆盖行自带阶位。</summary>
        public static AbilityResolutionPlan ForRow(TechniqueRow pRow, float pCasterDamageBonus = 0f, int pTierOverride = 0)
        {
            if (string.IsNullOrEmpty(pRow.Id)) return null;
            AbilitySeries series = ResolveSeries(pRow.RequireEntryId);
            AbilityCodexEntry entry = AbilityCodexDb.Get(pRow.RequireEntryId);
            int tier = pTierOverride > 0 ? pTierOverride : pRow.Tier;
            return BuildCore(pRow.EffectKind, pRow.Pattern, series, tier, pRow.Power,
                pRow.Radius, pRow.Duration, pRow.StatusId, pRow.StatusDuration, pCasterDamageBonus,
                entry != null ? ElementOf(entry) : null);
        }

        private static AbilityResolutionPlan BuildCore(AbilityEffectKind pKind, AbilityFxPattern pPattern,
            AbilitySeries pSeries, int pTier, float pPower, float pRadius, float pDuration,
            string pRawStatus, float pRawStatusDuration, float pCasterDamageBonus, string pElementOverride = null)
        {
            float radius = Clamp(pRadius, 1.2f, 7f);
            float baseDamage = DamageOf(pSeries, pTier, pPower, pCasterDamageBonus);
            string status = RootedStatusResolver.Derive(pSeries, SafeStatus(pRawStatus));
            float duration = Clamp(pRawStatusDuration, 0.5f, 12f);
            if (duration <= 0f) duration = Clamp(pDuration, 1f, 12f);

            float damage = 0f, heal = 0f;
            bool self = false, area = false, cleanse = false, terrain = false, summon = false;
            float terrainRadius = 0f, terrainChance = 0f;

            switch (pKind)
            {
                case AbilityEffectKind.Damage:
                    damage = baseDamage; area = !string.IsNullOrEmpty(status);
                    break;
                case AbilityEffectKind.Dot:
                    damage = baseDamage * 0.35f; area = !string.IsNullOrEmpty(status);
                    break;
                case AbilityEffectKind.Heal:
                    heal = baseDamage * 0.8f;
                    if (status == "shield" || status == "rage" || status == "dodge") { self = true; area = false; }
                    else status = null;
                    break;
                case AbilityEffectKind.Shield:
                    status = status ?? "shield";
                    self = true;
                    duration = Max(2f, pDuration);
                    break;
                case AbilityEffectKind.Buff:
                    status = status ?? "rage";
                    self = true;
                    duration = Max(2f, duration);
                    break;
                case AbilityEffectKind.Debuff:
                    status = status ?? "weakened";
                    area = true;
                    damage = baseDamage * 0.25f;
                    break;
                case AbilityEffectKind.Control:
                    status = status ?? "stunned";
                    area = true;
                    damage = baseDamage * 0.2f;
                    break;
                case AbilityEffectKind.Summon:
                    damage = baseDamage * 0.6f;
                    area = !string.IsNullOrEmpty(status);
                    summon = true;
                    break;
                case AbilityEffectKind.Move:
                    status = status ?? "slowness";
                    area = true;
                    damage = baseDamage * 0.2f;
                    break;
                case AbilityEffectKind.Terrain:
                    area = !string.IsNullOrEmpty(status);
                    damage = baseDamage * 0.4f;
                    terrain = true;
                    terrainRadius = radius;
                    terrainChance = 0.50f + Clamp(pTier, 1, 13) * 0.04f;
                    break;
                case AbilityEffectKind.Utility:
                    cleanse = true;
                    heal = baseDamage * 0.4f;
                    break;
                default:
                    if (!string.IsNullOrEmpty(status))
                    {
                        if (status == "shield" || status == "rage" || status == "dodge") self = true;
                        else area = true;
                    }
                    heal = baseDamage * 0.4f;
                    break;
            }
            if (!string.IsNullOrEmpty(status) && !self) area = true;
            return new AbilityResolutionPlan(pKind, pPattern, pSeries, radius, damage, heal, status, duration,
                self, area, cleanse, terrain, terrainRadius, terrainChance, summon, pElementOverride);
        }

        /// <summary>伤害公式单一事实源：当前强度只按当前阶位结算（与品质解耦）；无单位上下文时按条目初始阶位。</summary>
        public static float DamageOf(AbilityCodexEntry pEntry, float pCasterDamageBonus = 0f)
        {
            if (pEntry == null) return 1f;
            return DamageOf(pEntry.Series, pEntry.Tier, pEntry.Power, pCasterDamageBonus);
        }

        /// <summary>按单位当前阶位结算伤害基数。</summary>
        public static float DamageOfAtTier(AbilityCodexEntry pEntry, int pTier, float pCasterDamageBonus = 0f)
        {
            if (pEntry == null) return 1f;
            int tier = pTier > 0 ? pTier : pEntry.Tier;
            return DamageOf(pEntry.Series, tier, pEntry.Power, pCasterDamageBonus);
        }

        public static float DamageOf(AbilitySeries pSeries, int pTier, float pPower, float pCasterDamageBonus)
        {
            float mult = Max(0.2f, pPower);
            float damage = (72f + pTier * 34f) * mult;
            damage += pCasterDamageBonus * 0.9f * mult;
            return Max(1f, damage);
        }

        /// <summary>技巧系列归属：按 RequireEntryId 指向的超能条目取 Series（不再硬编码 Element）；查不到时兜底 Element。</summary>
        public static AbilitySeries ResolveSeries(string pRequireEntryId)
        {
            if (string.IsNullOrEmpty(pRequireEntryId)) return AbilitySeries.Element;
            AbilityCodexEntry entry = AbilityCodexDb.Get(pRequireEntryId);
            return entry != null ? entry.Series : AbilitySeries.Element;
        }

        /// <summary>条目本源元素（按分支归口）：元素系火分支 → fire，水分支 → water，雷分支 → thunder，其余落 <see cref="ElementOf(AbilitySeries)"/>。</summary>
        public static string ElementOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "spirit";
            string branch = AbilityCodexBranches.BranchIdOf(pEntry);
            if (branch == "water") return "water";
            if (branch == "thunder") return "thunder";
            return ElementOf(pEntry.Series);
        }

        /// <summary>仅火系领域会在持续期间点燃地面，其他领域仍按招式自身的状态结算。</summary>
        public static bool IgnitesField(AbilityCodexEntry pEntry)
        {
            return ElementOf(pEntry) == "fire";
        }

        public static string ElementOf(AbilitySeries pSeries)
        {
            switch (pSeries)
            {
                case AbilitySeries.Element: return "fire";
                case AbilitySeries.Beast: return "wood";
                case AbilitySeries.Body: return "metal";
                case AbilitySeries.Perception: return "spirit";
                case AbilitySeries.Mind: return "spirit";
                case AbilitySeries.Space: return "space";
                case AbilitySeries.Time: return "space";
                case AbilitySeries.Life: return "wood";
                case AbilitySeries.Death: return "blood";
                case AbilitySeries.Fate: return "light";
                case AbilitySeries.Machine: return "machine";
                default: return "spirit";
            }
        }

        public static string SafeStatus(string pStatusId)
        {
            if (string.IsNullOrEmpty(pStatusId)) return null;
            switch (pStatusId)
            {
                case "burning":
                case "poisoned":
                case "frozen":
                case "stunned":
                case "slowness":
                case "shield":
                case "rage":
                case "dodge":
                case "weakened":
                case "slow":
                case "ds_rooted":
                    return pStatusId;
                default:
                    return null;
            }
        }

        private static float Clamp(float pValue, float pMin, float pMax)
        {
            if (float.IsNaN(pValue)) return pMin;
            if (pValue < pMin) return pMin;
            if (pValue > pMax) return pMax;
            return pValue;
        }

        private static float Max(float pA, float pB) { return pA > pB ? pA : pB; }
    }
}
