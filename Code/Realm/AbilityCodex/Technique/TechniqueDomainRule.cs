using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 全 136 超能领域 · 战斗释放口径的纯判定（只碰注册表 / 目录条目，不碰 Unity / Actor / TechniqueDef，供 TechniqueDomainCast 与单元测试共用）。
    ///
    /// 口径（2026-12-24 用户口径纠正：「应该是战斗的时候释放领域技吧」）：
    ///   · 领域技是战斗中主动释放的招式，不是到六阶就自动常驻开域；不再有自动扫描/常驻无限领域；
    ///   · 释放范围 = <see cref="AbilityDomainRegistry.All"/> 全 136 个超能条目（sprite_001…sprite_136），每条一个领域规格
    ///     <see cref="AbilityDomainSpec"/>：17 个条目沿用名册里经严格裁定为真领域的六阶域技行（<see cref="TechniqueDomainScope"/>），
    ///     其余 119 个条目用注册表合成的真领域技法 dm_sprite_XXX；大范围 AoE / Hex 控制阵不算领域（<see cref="TechniqueDomainScope.NonFieldSemanticIds"/>）；
    ///   · 资格 = 持有该领域前置途径（身份条目本身即该超能；主超能 sprite_136 优先用自身领域，其次涵盖下位）且境界 ≥ 规格门槛 Gate
    ///     （真域技行取该行 RequireRealmTier 6~9；合成领域 6）——复用 <see cref="TechniqueLibrary.CanUseEntry"/>；
    ///   · 战斗释放条件（<see cref="CanCastDomain"/>）：存活、持有可用领域技、冷却已好、同域未在场（不叠开）、
    ///     自身 2~7 格内有敌人（<see cref="EnemyMinDistance"/> ~ <see cref="EnemyMaxDistance"/>，格）。
    /// </summary>
    internal static class TechniqueDomainRule
    {
        /// <summary>领域技释放境界门槛（六阶 = A 级/灵域境）；与 TechniqueCaster.FieldRealmGate 同值。</summary>
        internal const int RealmGate = 6;

        /// <summary>战斗释放：最近敌人距离下限（格，太贴近不铺场）。</summary>
        internal const float EnemyMinDistance = 2f;

        /// <summary>战斗释放：最近敌人距离上限（格，超出中距离不铺场）。</summary>
        internal const float EnemyMaxDistance = 7f;

        private static readonly AbilityDomainSpec[] Domains = AbilityDomainRegistry.All;
        private static readonly TechniqueRow[] RosterDomains = BuildRosterDomains();

        private static TechniqueRow[] BuildRosterDomains()
        {
            // 名册里经严格裁定为「真领域」的六阶域技行（17 条 / 17 个超能；与 AbilityDomainRegistry 的 FromRoster 条目一一对应）。
            TechniqueRow[] all = TechniqueRoster.All;
            var list = new List<TechniqueRow>(24);
            for (int i = 0; i < all.Length; i++)
                if (all[i].Id != null && all[i].IsDomain) list.Add(all[i]);
            return list.ToArray();
        }

        /// <summary>域技认定（行表）：严格口径见 <see cref="TechniqueDomainScope"/>（Kind=Field + Pattern=Field + 门槛≥6 + Duration&gt;0 + 语义剔除表）。</summary>
        internal static bool IsDomain(TechniqueRow pRow)
        {
            return pRow.Id != null && pRow.IsDomain;
        }

        /// <summary>名册里全部真领域六阶域技行（17 条，名册顺序）。</summary>
        internal static IReadOnlyList<TechniqueRow> AllDomains { get { return RosterDomains; } }

        /// <summary>全 136 超能领域规格（按 sprite_001…sprite_136 顺序）。</summary>
        internal static IReadOnlyList<AbilityDomainSpec> AllSpecs { get { return Domains; } }

        /// <summary>按身份条目与境界解析该单位当前可释放的领域规格（一单位同时只开一域）；不合格返回 null。优先自身条目注册的领域（sprite_136 → 万火朝宗），其次按顺序取首个可用的下位领域。</summary>
        internal static AbilityDomainSpec ResolveSpec(AbilityCodexEntry pIdentity, int pRealmTier)
        {
            if (pIdentity == null || pRealmTier < RealmGate) return null;
            AbilityDomainSpec own = AbilityDomainRegistry.Get(pIdentity.Id);
            if (own != null && pRealmTier >= own.Gate) return own;
            for (int i = 0; i < Domains.Length; i++)
            {
                AbilityDomainSpec spec = Domains[i];
                if (TechniqueLibrary.CanUseEntry(pIdentity, pRealmTier, spec.EntryId, spec.Gate)) return spec;
            }
            return null;
        }

        /// <summary>纯数据重载（测试用）：按身份 id 查目录再解析。</summary>
        internal static AbilityDomainSpec ResolveSpec(string pIdentityId, int pRealmTier)
        {
            if (string.IsNullOrEmpty(pIdentityId)) return null;
            return ResolveSpec(AbilityCodexDb.Get(pIdentityId), pRealmTier);
        }

        /// <summary>解析出的领域技法 id（真域技行 tq_* 或合成领域 dm_sprite_XXX）；不合格返回 null。</summary>
        internal static string ResolveTechniqueId(AbilityCodexEntry pIdentity, int pRealmTier)
        {
            AbilityDomainSpec spec = ResolveSpec(pIdentity, pRealmTier);
            return spec != null ? spec.TechniqueId : null;
        }

        internal static string ResolveTechniqueId(string pIdentityId, int pRealmTier)
        {
            AbilityDomainSpec spec = ResolveSpec(pIdentityId, pRealmTier);
            return spec != null ? spec.TechniqueId : null;
        }

        /// <summary>解析出的真域技名册行（仅 FromRoster 条目；合成领域或不合格返回 default，其 Id == null）。</summary>
        internal static TechniqueRow ResolveRow(AbilityCodexEntry pIdentity, int pRealmTier)
        {
            AbilityDomainSpec spec = ResolveSpec(pIdentity, pRealmTier);
            if (spec == null || !spec.FromRoster) return default(TechniqueRow);
            return TechniqueRoster.Find(spec.TechniqueId);
        }

        internal static TechniqueRow ResolveRow(string pIdentityId, int pRealmTier)
        {
            if (string.IsNullOrEmpty(pIdentityId)) return default(TechniqueRow);
            return ResolveRow(AbilityCodexDb.Get(pIdentityId), pRealmTier);
        }

        /// <summary>该技巧 id 是否为 136 超能领域之一（含真域技行 tq_* 与合成领域 dm_sprite_XXX）；用于领域场存续/收域与 ds_domain 同步。</summary>
        internal static bool IsDomainTechniqueId(string pTechniqueId)
        {
            return AbilityDomainRegistry.ByTechniqueId(pTechniqueId) != null;
        }

        /// <summary>
        /// 战斗释放条件（纯判定，AI 与测试共用）：
        /// 存活 + 持有可用领域技 + 境界达标 + 冷却已好 + 同域未在场（不叠开）+ 最近敌人距离落在 [2,7] 格。
        /// </summary>
        internal static bool CanCastDomain(bool pAlive, bool pHasDomainDef, bool pRealmOk, bool pCooldownReady,
            bool pSameDomainActive, float pNearestEnemyDist)
        {
            if (!pAlive || !pHasDomainDef || !pRealmOk || !pCooldownReady || pSameDomainActive) return false;
            return pNearestEnemyDist >= EnemyMinDistance && pNearestEnemyDist <= EnemyMaxDistance;
        }
    }
}
