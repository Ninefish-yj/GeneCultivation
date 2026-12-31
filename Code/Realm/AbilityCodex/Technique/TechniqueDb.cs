using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 招式表。每条招式以某条已持有途径为前置途径，境界达标才可用。
    /// 数据在 <see cref="TechniqueRoster"/>（纯行表，现役 1444 条一般技巧名册），本类只负责映射成可施放的 <see cref="TechniqueDef"/>
    /// 并提供按途径检索与资格判定；结算与演出复用既有管线，不复制第二套。
    /// 另：435 条领域技全部由 <see cref="AbilityDomainRegistry"/> 合成领域技法 dm_sprite_XXX，只进 Get 索引（不进 All 名册），
    /// 随 <see cref="CollectForEntry"/> 列给对应持有者，走 TechniqueCaster.Cast 战斗释放。
    /// </summary>
    public static class TechniqueDb
    {
        private static readonly TechniqueDef[] _all = Map();

        private static TechniqueDef[] Map()
        {
            TechniqueRow[] rows = TechniqueRoster.All;
            TechniqueDef[] all = new TechniqueDef[rows.Length];
            for (int i = 0; i < rows.Length; i++)
            {
                TechniqueRow r = rows[i];
                all[i] = new TechniqueDef(
                    r.Id, r.NameZh, r.NameEn, r.DescZh,
                    r.Kind, r.RequireEntryId, r.RequireRealmTier,
                    r.CostKind, r.CostValue,
                    r.EffectKind, r.Pattern,
                    r.Art, r.SecondaryArt, r.Rgb,
                    r.Power, r.Radius, r.Duration,
                    r.StatusId, r.StatusDuration, r.Cooldown, r.Tier, r.RageCost);
            }
            return all;
        }

        public static IReadOnlyList<TechniqueDef> All { get { return _all; } }

        private static readonly Dictionary<string, TechniqueDef> _byId = new Dictionary<string, TechniqueDef>(_all.Length);

        static TechniqueDb()
        {
            for (int i = 0; i < _all.Length; i++)
                if (_all[i] != null && !string.IsNullOrEmpty(_all[i].Id)) _byId[_all[i].Id] = _all[i];
            // 全 435 条领域技：由 AbilityDomainRegistry 合成 dm_sprite_XXX 领域招式，
            // 只进 Get 索引（不进名册 All，不占技巧栏、不改 1444 条名册口径），供玩家技巧栏/技巧库与 AI 战斗释放领域技（TechniqueCaster.Cast → 场域留场结算）。
            TechniqueDef[] synthetic = AbilityDomainDefs.BuildSyntheticDefs();
            for (int i = 0; i < synthetic.Length; i++)
                if (synthetic[i] != null && !string.IsNullOrEmpty(synthetic[i].Id)) _byId[synthetic[i].Id] = synthetic[i];
        }

        public static TechniqueDef Get(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            TechniqueDef def;
            return _byId.TryGetValue(pId, out def) ? def : null;
        }

        /// <summary>域技认定（435 条注册表合成领域技白名单）：唯一入口 <see cref="TechniqueDomainScope.IsDomain"/>。</summary>
        public static bool IsDomain(TechniqueDef pDef)
        {
            return pDef != null && TechniqueDomainScope.IsDomain(pDef);
        }

        /// <summary>该单位可列出的招式：前置途径须与当前持有途径一致；主超能则列出其统辖的全体本系超能的招式。境界不够的仍列出但不可用。</summary>
        public static void CollectForActor(Actor pActor, List<TechniqueDef> pOut)
        {
            if (pOut == null) return;
            pOut.Clear();
            AbilityCodexEntry entry = pActor != null ? AbilityCodexIdentity.Get(pActor) : null;
            CollectForEntry(entry, pOut);
        }

        /// <summary>纯逻辑核心（可单测）：主超能 = 自身 + AbilityHierarchy 统辖的全体本系超能（整支）的技巧；普通超能只列自身。</summary>
        public static void CollectForEntry(AbilityCodexEntry pEntry, List<TechniqueDef> pOut)
        {
            if (pOut == null) return;
            pOut.Clear();
            if (pEntry == null || string.IsNullOrEmpty(pEntry.Id)) return;
            for (int i = 0; i < _all.Length; i++)
            {
                TechniqueDef def = _all[i];
                if (def == null) continue;
                if (!EntryAllowsTechnique(pEntry, def.RequireEntryId)) continue;
                pOut.Add(def);
            }
            // 注册表覆盖到的超能条目补上自己的合成领域技法（dm_sprite_XXX），玩家技巧栏/技巧库与 AI 才能战斗释放。
            AbilityDomainSpec own = AbilityDomainRegistry.Get(pEntry.Id);
            if (own != null)
            {
                TechniqueDef ownDef = Get(own.TechniqueId);
                if (ownDef != null) pOut.Add(ownDef);
            }
        }

        /// <summary>资格判定：持有前置途径（主超能为其统辖的任一途径），且境界达到门槛。</summary>
        public static bool CanUse(Actor pActor, TechniqueDef pDef)
        {
            if (pActor == null || pDef == null || !pActor.isAlive()) return false;
            int tier = CultivationData.GetRealmTier(pActor);
            return CanUseEntry(AbilityCodexIdentity.Get(pActor), tier, pDef);
        }

        /// <summary>纯逻辑核心（可单测）：条目是否放得开该招式（含境界门槛）。</summary>
        public static bool CanUseEntry(AbilityCodexEntry pEntry, int pRealmTier, TechniqueDef pDef)
        {
            if (pEntry == null || pDef == null) return false;
            return TechniqueLibrary.CanUseEntry(pEntry, pRealmTier, pDef.RequireEntryId, pDef.RequireRealmTier);
        }

        /// <summary>
        /// 途径准入（走 AbilityHierarchy 主超能统辖关系，同时兼容既有 RequireEntryId 直配）：
        /// 自身条目恒可；主超能（各支 root）额外涵盖其统辖的全体本支超能（火主 = 全部 135 条火系超能）。
        /// </summary>
        public static bool EntryAllowsTechnique(AbilityCodexEntry pEntry, string pRequireEntryId)
        {
            return TechniqueLibrary.EntryAllowsTechnique(pEntry, pRequireEntryId);
        }
    }
}