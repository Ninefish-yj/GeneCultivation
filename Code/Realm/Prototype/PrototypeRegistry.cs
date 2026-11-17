// ============================================================
// 超能注册表（v0.18.0 全量架构）
// 大众认知超能 = 大类（元素系/自然系/精神系…）→ 小类（火/水/风…）→ 超能（火焰操控…）
// 底层机制 = 30 个效果标签组合（PrototypeTags），一次实现、全超能复用。
// 数据按大类拆分在 PrototypeData_*.cs（单一职责：每文件一类数据），本文件负责聚合。
// 旧档兼容：v0.17.0 的 10 个超能 id（fire/water/…）原样保留。
// ============================================================

using System.Collections.Generic;
using System;

namespace Code.Realm.Prototype
{
    /// <summary>超能定义（数据驱动）</summary>
    public sealed class PrototypeDef
    {
        public string Id;                // 超能ID（写入 custom_data_string["ds_prototype"]，全局唯一）
        public string NameZh;            // 中文名（大众认知名）
        public string DescZh;            // 效果描述（真实机制：由标签组合表达的实战效果）
        public string Category;          // 大类（元素系/自然系/精神系/时空系/光明系/黑暗系/生命系/死亡系/强化系/星辰系/血族系/神话系）
        public string SubCategory;       // 小类（火/水/风…按大类内细分）
        public PrototypeTag MainTag;     // 主标签（觉醒时优先表现）
        public PrototypeTag SubTag;      // 副标签
        public int ChromosomePreference; // 【已废弃】染色体偏好——保留字段兼容旧调用，不再使用
        public int Tier;                 // 品质档位（1炼气~9渡劫，v0.18.61 显式档位；进化链=同家族内下一更高档）

        public PrototypeDef(string id, string nameZh, string descZh, string category, string subCategory,
            PrototypeTag mainTag, PrototypeTag subTag, int chromosomePref, int tier = 1)
        {
            Id = id; NameZh = nameZh; DescZh = descZh;
            Category = category; SubCategory = subCategory;
            MainTag = mainTag; SubTag = subTag;
            ChromosomePreference = chromosomePref;
            Tier = tier;
        }

        // ---- v0.26.0：超能 = 1 本质基因 + 1 机制基因 ----
        // 为了不改动 398 条 PrototypeData 数据，基因组合由既有 MainTag/SubTag 经 GeneComboBus 推导；
        // 标签引擎仍读 MainTag/SubTag（行为不变），基因组合用于展示/组合查询/后续扩展。

        /// <summary>本质基因 id（由 MainTag 推导；如 Burn → gene_ess_fire）</summary>
        public string EssGeneId => GeneComboBus.EssenceGeneOf(MainTag);

        /// <summary>机制基因 id（由 SubTag 推导；如 Chain → gene_mech_chain）</summary>
        public string MechGeneId => GeneComboBus.MechanismGeneOf(SubTag);
    }

    /// <summary>
    /// 超能注册表（单一职责：聚合全部超能数据 + 提供查询）
    /// 数据源：PrototypeData_*.cs 12 个大类文件。
    /// </summary>
    public static class PrototypeRegistry
    {
        /// <summary>全部超能（聚合，觉醒定相/树 UI 都从这里取）</summary>
        public static readonly List<PrototypeDef> All = new List<PrototypeDef>();

        /// <summary>兼容别名：旧代码引用的 Elements = 全量超能</summary>
        public static IList<PrototypeDef> Elements => All;

        /// <summary>分类索引：大类 → 小类 → 超能列表（供超能树层级浏览）</summary>
        public static readonly Dictionary<string, Dictionary<string, List<PrototypeDef>>> Categories =
            new Dictionary<string, Dictionary<string, List<PrototypeDef>>>();

        private static readonly Dictionary<string, PrototypeDef> _byId = new Dictionary<string, PrototypeDef>();

        static PrototypeRegistry()
        {
            RegisterAll(PrototypeData_Elemental.List);
            RegisterAll(PrototypeData_Nature.List);
            RegisterAll(PrototypeData_Psychic.List);
            RegisterAll(PrototypeData_SpaceTime.List);
            RegisterAll(PrototypeData_Light.List);
            RegisterAll(PrototypeData_Dark.List);
            RegisterAll(PrototypeData_Life.List);
            RegisterAll(PrototypeData_Death.List);
            RegisterAll(PrototypeData_Celestial.List);
            RegisterAll(PrototypeData_Machine.List);
            RegisterAll(PrototypeData_Blood.List);
            RegisterAll(PrototypeData_Myth.List);
            RegisterAll(PrototypeData_Beast.List);      // v0.18.99 兽化系
            RegisterAll(PrototypeData_Fate.List);      // v0.18.99 命运系
            RegisterAll(PrototypeData_Summon.List);    // v0.18.99 召唤系
            RegisterAll(PrototypeData_Fortify.List);   // v0.18.99 强化系细分
        }

        private static void RegisterAll(List<PrototypeDef> list)
        {
            if (list == null) return;
            foreach (var def in list)
            {
                if (def == null || string.IsNullOrEmpty(def.Id)) continue;
                if (_byId.ContainsKey(def.Id)) continue;   // 防重复（旧档兼容：重名以先注册为准）
                _byId[def.Id] = def;
                All.Add(def);
                // 分类索引
                if (string.IsNullOrEmpty(def.Category)) continue;
                if (!Categories.TryGetValue(def.Category, out var subs))
                {
                    subs = new Dictionary<string, List<PrototypeDef>>();
                    Categories[def.Category] = subs;
                }
                string sub = string.IsNullOrEmpty(def.SubCategory) ? "通用" : def.SubCategory;
                if (!subs.TryGetValue(sub, out var subList))
                {
                    subList = new List<PrototypeDef>();
                    subs[sub] = subList;
                }
                subList.Add(def);
            }
        }

        /// <summary>按超能ID取定义（不存在返回 null）</summary>
        public static PrototypeDef Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            _byId.TryGetValue(id, out var def);
            return def;
        }

        /// <summary>单位当前超能定义（读取 custom_data 中的 ds_prototype，无则 null）</summary>
        public static PrototypeDef GetForActor(Actor actor)
        {
            if (actor == null) return null;
            var data = Code.Data.ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return null;
            if (data.custom_data_string.TryGetValue("ds_prototype", out string id) && !string.IsNullOrEmpty(id))
                return Get(id);
            return null;
        }

        /// <summary>单位是否已定相超能（补发判定用）</summary>
        public static bool HasPrototype(Actor actor)
        {
            if (actor == null) return false;
            var data = Code.Data.ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return false;
            return data.custom_data_string.TryGetValue("ds_prototype", out string id) && !string.IsNullOrEmpty(id);
        }

        /// <summary>v0.45.10：给单位切换超能（点击异能树叶子节点）</summary>
        public static void SetForActor(Actor actor, string prototypeId)
        {
            if (actor == null) return;
            var data = Code.Data.ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return;
            if (string.IsNullOrEmpty(prototypeId))
                data.custom_data_string.Remove("ds_prototype");
            else
                data.custom_data_string["ds_prototype"] = prototypeId;
            Version++;   // v0.48.6：通知表现层缓存失效（元素/光环），避免切换超能后仍放旧特效
        }

        /// <summary>v0.48.6：原型变更版本号；只增不减，FX 侧缓存用它做廉价失效判断。</summary>
        public static int Version { get; private set; }

        /// <summary>大类名称列表（树 UI 第一层）</summary>
        public static List<string> GetCategoryNames()
        {
            return new List<string>(Categories.Keys);
        }

        /// <summary>按大类取全部超能（树 UI 展开用）</summary>
        public static List<PrototypeDef> GetByCategory(string category)
        {
            var result = new List<PrototypeDef>();
            if (string.IsNullOrEmpty(category)) return result;
            if (Categories.TryGetValue(category, out var subs))
            {
                foreach (var subList in subs.Values)
                    result.AddRange(subList);
            }
            return result;
        }
    }
}
