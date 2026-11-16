// ============================================================
// 文件: RealmAbilityTable.cs
// 职责: 境界技能数据表（纯逻辑，无 Unity 依赖）
// 说明: 运行时优先读取 GameResources/Data/realm_abilities.tsv；
//       文件缺失或格式错误时回退到内置默认表，行为与原硬编码一致。
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Code.Realm
{
    public enum AbilityType
    {
        Damage,      // 范围伤害
        Heal,        // 治疗
        Buff,        // 增益
        Debuff,      // 减益
        Utility,     // 功能型
        Ultimate     // 终极技能
    }

    /// <summary>一条境界技能的数据定义（与 RealmAbility 运行期对象解耦）</summary>
    public sealed class RealmAbilityDef
    {
        public int RequiredTier;
        public string Id;
        public string NameKey;     // 本地化键；为空时用 NameZh
        public string NameZh;      // 中文直填（无本地化键时）
        public string NameEn;
        public string DescKey;     // 本地化键；为空时用 DescZh
        public string DescZh;
        public string DescEn;
        public float Cooldown;
        public float EnergyCost;
        public AbilityType Type;
    }

    /// <summary>
    /// 境界技能数据表：TSV 解析、校验与默认值。
    /// 列顺序：Id Tier Cooldown Cost Type NameKey NameZh NameEn DescKey DescZh DescEn
    /// </summary>
    public static class RealmAbilityTable
    {
        public const string RelativePath = "GameResources/Data/realm_abilities.tsv";

        private const int ColumnCount = 11;
        private const string Header =
            "# Id\tTier\tCooldown\tCost\tType\tNameKey\tNameZh\tNameEn\tDescKey\tDescZh\tDescEn";

        /// <summary>内置默认表（与 TSV 缺省文件内容一致，由单元测试守护）</summary>
        public static RealmAbilityDef[] Defaults()
        {
            return new[]
            {
                Def(1, "ds_ability_energy_bolt", 2f, 10f, AbilityType.Damage,
                    "ability_energy_bolt", "", "Energy Bolt",
                    "ability_energy_bolt_desc", "",
                    "Release a bolt of ability energy, dealing minor damage to enemies in front."),
                Def(4, "ds_ability_healing_light", 5f, 30f, AbilityType.Heal,
                    "ability_healing_light", "", "Healing Light",
                    "ability_healing_light_desc", "",
                    "Release healing energy, restoring health to self and nearby allies."),
                Def(9, "ds_ability_energy_storm", 5f, 50f, AbilityType.Damage,
                    "ability_energy_storm", "", "Energy Storm",
                    "ability_energy_storm_desc", "",
                    "Create an energy storm at a target location, dealing continuous damage to enemies in range."),
                Def(6, "ds_ability_domain_expand", 10f, 80f, AbilityType.Ultimate,
                    "ability_field_expand", "", "Domain Expand",
                    "ability_field_expand_desc", "",
                    "Expand a personal ability domain, greatly boosting all stats and suppressing enemies within."),
                Def(8, "ds_ability_law_suppress", 10f, 100f, AbilityType.Debuff,
                    "ability_rule_suppress", "", "Law Suppress",
                    "ability_rule_suppress_desc", "",
                    "Invoke law authority to suppress enemies in range, preventing them from using skills."),
                Def(11, "ds_ability_sanctuary", 25f, 300f, AbilityType.Ultimate,
                    "ability_superbody_descend", "", "Sanctuary",
                    "ability_superbody_descend_desc", "",
                    "Descend a sanctuary, making allies invulnerable and continuously healing while purifying enemies."),
                Def(13, "ds_ability_dimensional_strike", 30f, 400f, AbilityType.Ultimate,
                    "ability_dimension_strike", "", "Dimensional Strike",
                    "ability_dimension_strike_desc", "",
                    "Deliver a devastating strike from dimensional space, dealing massive damage to all enemies on screen."),
                Def(12, "ds_ability_divine_punishment", 45f, 500f, AbilityType.Ultimate,
                    "ability_divine_punishment", "", "Divine Punishment",
                    "ability_divine_punishment_desc", "",
                    "Descend divine punishment, destroying everything in a target area; only True Gods may wield this power."),
                Def(11, "ds_ability_reshape_land", 30f, 300f, AbilityType.Utility,
                    "", "辟壤·沧海成陆", "Terraforming: Sea into Land",
                    "", "以超能重塑大地：把周围的海面、深坑与岩浆抬成可居陆地，范围随境界扩大（11 阶约 8 格，13 阶约 14 格）",
                    "Reshape the land: raise sea, pits and lava around you into solid ground. Radius grows with tier (about 8 tiles at tier 11, 14 at tier 13).")
            };
        }

        private static RealmAbilityDef Def(int tier, string id, float cooldown, float cost, AbilityType type,
            string nameKey, string nameZh, string nameEn, string descKey, string descZh, string descEn)
        {
            return new RealmAbilityDef
            {
                RequiredTier = tier,
                Id = id,
                Cooldown = cooldown,
                EnergyCost = cost,
                Type = type,
                NameKey = nameKey,
                NameZh = nameZh,
                NameEn = nameEn,
                DescKey = descKey,
                DescZh = descZh,
                DescEn = descEn
            };
        }

        /// <summary>解析 TSV；格式错误抛 FormatException（调用方负责回退）</summary>
        public static RealmAbilityDef[] Parse(string text)
        {
            if (text == null) throw new FormatException("技能表内容为空");
            var result = new List<RealmAbilityDef>();
            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (line.TrimStart().StartsWith("#", StringComparison.Ordinal)) continue;

                string[] cols = line.Split('\t');
                if (cols.Length != ColumnCount)
                    throw new FormatException($"第 {i + 1} 行列数应为 {ColumnCount}，实际 {cols.Length}");

                int tier;
                float cooldown;
                float cost;
                if (!int.TryParse(cols[1].Trim(), out tier))
                    throw new FormatException($"第 {i + 1} 行境界不是整数: {cols[1]}");
                if (!float.TryParse(cols[2].Trim(), System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out cooldown))
                    throw new FormatException($"第 {i + 1} 行冷却不是数字: {cols[2]}");
                if (!float.TryParse(cols[3].Trim(), System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out cost))
                    throw new FormatException($"第 {i + 1} 行消耗不是数字: {cols[3]}");

                AbilityType type;
                if (!Enum.TryParse(cols[4].Trim(), true, out type) || !Enum.IsDefined(typeof(AbilityType), type))
                    throw new FormatException($"第 {i + 1} 行技能类型无效: {cols[4]}");

                result.Add(new RealmAbilityDef
                {
                    Id = cols[0].Trim(),
                    RequiredTier = tier,
                    Cooldown = cooldown,
                    EnergyCost = cost,
                    Type = type,
                    NameKey = cols[5].Trim(),
                    NameZh = cols[6].Trim(),
                    NameEn = cols[7].Trim(),
                    DescKey = cols[8].Trim(),
                    DescZh = cols[9].Trim(),
                    DescEn = cols[10].Trim()
                });
            }
            return result.ToArray();
        }

        /// <summary>校验数据表；失败时返回 false 并给出原因</summary>
        public static bool Validate(IList<RealmAbilityDef> defs, out string error)
        {
            error = null;
            if (defs == null || defs.Count == 0)
            {
                error = "技能表为空";
                return false;
            }

            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < defs.Count; i++)
            {
                RealmAbilityDef d = defs[i];
                if (d == null) { error = $"第 {i + 1} 条为空"; return false; }
                if (string.IsNullOrWhiteSpace(d.Id)) { error = $"第 {i + 1} 条缺少 Id"; return false; }
                if (!ids.Add(d.Id)) { error = $"Id 重复: {d.Id}"; return false; }
                if (d.RequiredTier < 1 || d.RequiredTier > 13) { error = $"{d.Id} 的境界必须在 1..13"; return false; }
                if (d.Cooldown < 0f) { error = $"{d.Id} 的冷却不能为负"; return false; }
                if (d.EnergyCost < 0f) { error = $"{d.Id} 的消耗不能为负"; return false; }
                if (!Enum.IsDefined(typeof(AbilityType), d.Type)) { error = $"{d.Id} 的类型无效"; return false; }
                if (string.IsNullOrWhiteSpace(d.NameKey) && string.IsNullOrWhiteSpace(d.NameZh))
                {
                    error = $"{d.Id} 缺少名称";
                    return false;
                }
                if (string.IsNullOrWhiteSpace(d.NameEn)) { error = $"{d.Id} 缺少英文名"; return false; }
                if (string.IsNullOrWhiteSpace(d.DescKey) && string.IsNullOrWhiteSpace(d.DescZh))
                {
                    error = $"{d.Id} 缺少描述";
                    return false;
                }
                if (string.IsNullOrWhiteSpace(d.DescEn)) { error = $"{d.Id} 缺少英文描述"; return false; }
            }
            return true;
        }

        /// <summary>序列化为 TSV（用于导出/测试比对）</summary>
        public static string ToTsv(IList<RealmAbilityDef> defs)
        {
            var sb = new StringBuilder();
            sb.AppendLine(Header);
            if (defs != null)
            {
                foreach (RealmAbilityDef d in defs)
                {
                    if (d == null) continue;
                    sb.Append(Clean(d.Id)).Append('\t')
                      .Append(d.RequiredTier).Append('\t')
                      .Append(d.Cooldown.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('\t')
                      .Append(d.EnergyCost.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('\t')
                      .Append(d.Type).Append('\t')
                      .Append(Clean(d.NameKey)).Append('\t')
                      .Append(Clean(d.NameZh)).Append('\t')
                      .Append(Clean(d.NameEn)).Append('\t')
                      .Append(Clean(d.DescKey)).Append('\t')
                      .Append(Clean(d.DescZh)).Append('\t')
                      .Append(Clean(d.DescEn)).AppendLine();
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 优先读取模组目录下的数据表；缺失/异常/校验失败时回退默认表。
        /// </summary>
        public static RealmAbilityDef[] LoadOrFallback(string modRoot, out bool loadedFromFile)
        {
            loadedFromFile = false;
            if (!string.IsNullOrEmpty(modRoot))
            {
                try
                {
                    string path = Path.Combine(modRoot, RelativePath.Replace('/', Path.DirectorySeparatorChar));
                    if (File.Exists(path))
                    {
                        RealmAbilityDef[] parsed = Parse(File.ReadAllText(path, Encoding.UTF8));
                        string error;
                        if (Validate(parsed, out error))
                        {
                            loadedFromFile = true;
                            return parsed;
                        }
                    }
                }
                catch
                {
                    // 任何 IO/格式问题都回退默认表，保证技能系统可用
                }
            }
            return Defaults();
        }

        private static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }
    }
}
