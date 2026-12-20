using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 招式表。当前只落火源一篇：每条招式以某条火律为前置途径，境界达标才可用。
    /// 数据在 <see cref="TechniqueRoster"/>（纯行表，56 条），本类只负责映射成可施放的 <see cref="TechniqueDef"/>
    /// 并提供按途径检索与资格判定；结算与演出复用既有管线，不复制第二套。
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
                    r.StatusId, r.StatusDuration, r.Cooldown, r.Tier);
            }
            return all;
        }

        public static IReadOnlyList<TechniqueDef> All { get { return _all; } }

        private static readonly Dictionary<string, TechniqueDef> _byId = new Dictionary<string, TechniqueDef>(_all.Length);

        static TechniqueDb()
        {
            for (int i = 0; i < _all.Length; i++)
                if (_all[i] != null && !string.IsNullOrEmpty(_all[i].Id)) _byId[_all[i].Id] = _all[i];
        }

        public static TechniqueDef Get(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            TechniqueDef def;
            return _byId.TryGetValue(pId, out def) ? def : null;
        }

        /// <summary>该单位可列出的招式：前置途径须与当前持有途径一致；主超能则列出其全体下位超能的招式。境界不够的仍列出但不可用。</summary>
        public static void CollectForActor(Actor pActor, List<TechniqueDef> pOut)
        {
            if (pOut == null) return;
            pOut.Clear();
            AbilityCodexEntry entry = pActor != null ? AbilityCodexIdentity.Get(pActor) : null;
            CollectForEntry(entry, pOut);
        }

        /// <summary>纯逻辑核心（可单测）：主超能 = 自身 + AbilityHierarchy 全部下位超能（整系）的技巧；普通超能只列自身。</summary>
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
        }

        /// <summary>资格判定：持有前置途径（主超能为其任一全体下位途径），且境界达到门槛。</summary>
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
        /// 途径准入（走 AbilityHierarchy 上下位关系，同时兼容既有 RequireEntryId 直配）：
        /// 自身条目恒可；主超能（各系 root）额外涵盖其全体传递下位超能（火主 = 全部 135 条火系超能）。
        /// </summary>
        public static bool EntryAllowsTechnique(AbilityCodexEntry pEntry, string pRequireEntryId)
        {
            return TechniqueLibrary.EntryAllowsTechnique(pEntry, pRequireEntryId);
        }
    }
}