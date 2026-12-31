using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 领域技唯一认定入口（2026-12-27 定稿口径：435 条领域技白名单，数据源唯一为 <see cref="AbilityDomainRegistry.All"/>）。
    ///
    /// 现役 435 条领域技全部由注册表合成（dm_sprite_XXX，字段全齐）；名册 1444 条一般技巧一律 false。
    ///
    /// 静态初始化无环：<see cref="AbilityDomainRegistry"/> 只放字面量数据，不反向调用本类；白名单按首次使用惰性构建。
    /// </summary>
    public static class TechniqueDomainScope
    {
        /// <summary>领域技释放境界门槛（六阶 = A 级/灵域境）。</summary>
        public const int RealmGate = 6;

        private static HashSet<string> _domainIds;

        private static HashSet<string> DomainIds
        {
            get
            {
                if (_domainIds == null)
                {
                    _domainIds = new HashSet<string>(AbilityDomainRegistry.All.Length, StringComparer.Ordinal);
                    for (int i = 0; i < AbilityDomainRegistry.All.Length; i++)
                        _domainIds.Add(AbilityDomainRegistry.All[i].TechniqueId);
                }
                return _domainIds;
            }
        }

        /// <summary>该技巧 id 是否为领域技（435 条白名单包含即 true）。</summary>
        public static bool IsDomain(string pId)
        {
            return !string.IsNullOrEmpty(pId) && DomainIds.Contains(pId);
        }

        /// <summary>重载：转调 <see cref="IsDomain(string)"/>。</summary>
        public static bool IsDomain(TechniqueDef pDef)
        {
            return pDef != null && IsDomain(pDef.Id);
        }
    }
}
