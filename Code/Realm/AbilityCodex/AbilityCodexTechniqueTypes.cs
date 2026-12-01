
namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 技巧层（使用方式平行分类）枚举。枚举序即槽位序；<see cref="None"/> 位不占用技巧槽。
    /// 注意：与 A 套流派 <c>CodexSchool</c>（本源/变式/奥义）是两套独立维度，互不替代。
    /// </summary>
    public enum TechniqueId
    {
        None = 0,
        Melee,
        Ranged,
        Field,
        Summon,
        Boon,
        Hex,
        Mobility,
        Oracle
    }

    /// <summary>
    /// 技巧 id 字符串 ↔ 枚举 ↔ 展示名 的纯逻辑映射。csv id 全小写；空/空白/未知一律回落 <see cref="TechniqueId.None"/>。
    /// </summary>
    public static class TechniqueIds
    {
        public static TechniqueId Parse(string pRaw)
        {
            if (string.IsNullOrWhiteSpace(pRaw)) return TechniqueId.None;
            switch (pRaw.Trim().ToLowerInvariant())
            {
                case "melee": return TechniqueId.Melee;
                case "ranged": return TechniqueId.Ranged;
                case "field": return TechniqueId.Field;
                case "summon": return TechniqueId.Summon;
                case "boon": return TechniqueId.Boon;
                case "hex": return TechniqueId.Hex;
                case "mobility": return TechniqueId.Mobility;
                case "oracle": return TechniqueId.Oracle;
                default: return TechniqueId.None;
            }
        }

        public static string ToIdString(TechniqueId pId)
        {
            switch (pId)
            {
                case TechniqueId.Melee: return "melee";
                case TechniqueId.Ranged: return "ranged";
                case TechniqueId.Field: return "field";
                case TechniqueId.Summon: return "summon";
                case TechniqueId.Boon: return "boon";
                case TechniqueId.Hex: return "hex";
                case TechniqueId.Mobility: return "mobility";
                case TechniqueId.Oracle: return "oracle";
                default: return string.Empty;
            }
        }

        public static string DisplayName(TechniqueId pId)
        {
            switch (pId)
            {
                case TechniqueId.Melee: return "锋刃近战";
                case TechniqueId.Ranged: return "遥射远攻";
                case TechniqueId.Field: return "领域阵地";
                case TechniqueId.Summon: return "召唤协战";
                case TechniqueId.Boon: return "辅佑增益";
                case TechniqueId.Hex: return "咒蚀控场";
                case TechniqueId.Mobility: return "身法位移";
                case TechniqueId.Oracle: return "洞微知机";
                default: return "未绑定";
            }
        }
    }
}
