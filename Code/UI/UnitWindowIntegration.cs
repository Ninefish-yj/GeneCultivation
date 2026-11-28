// ============================================================
using System;
using Code.UI;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Code.Data;
using Code.Core;
using Code.Dimension;
using Code.Realm;

namespace Code.UI
{
    /// <summary>
    /// 在单位窗口显示超能相关信息（Postfix：排在原生行之后，不影响其他模组）
    /// </summary>
    [HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
    public static class UnitWindowIntegration
    {
        private static float _lastExLog;   // v0.37.3: 异常日志限流
        /// <summary>获取单位窗口对应的Actor（兼容不同游戏版本：优先反射字段，失败反射方法）</summary>
        internal static Actor GetUnitActor(UnitWindow window)
        {
            if (window == null) return null;
            // 0.51.x：actor 是 internal 属性（actor => SelectedUnit.unit）
            try
            {
                var actorProp = typeof(UnitWindow).GetProperty("actor",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (actorProp != null)
                {
                    var actor = actorProp.GetValue(window, null) as Actor;
                    if (actor != null) return actor;
                }
            }
            catch { }
            // 兼容旧版本：actor 字段
            try
            {
                var actorField = typeof(UnitWindow).GetField("actor",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (actorField != null)
                {
                    var actor = actorField.GetValue(window) as Actor;
                    if (actor != null) return actor;
                }
            }
            catch { }
            // 兼容其他版本：GetActor() 方法
            try
            {
                var getActor = typeof(UnitWindow).GetMethod("GetActor",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (getActor != null) return getActor.Invoke(window, null) as Actor;
            }
            catch { }
            return null;
        }
 
        [HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            try
            {
                // v0.18.72：原版 showStatsRows 每次刷新都会调用（切单位/重开窗），
                // 先清掉上一批自建统计行，避免模组信息（境界/超能/基因…）重复堆积几排
                try { UnitOwnStatsRows.ClearOwnRows(); } catch { }

                Actor actor = null;
                try
                {
                    var actorField = typeof(UnitWindow).GetField("actor",
                        System.Reflection.BindingFlags.Public |
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Instance);
                    if (actorField != null)
                    {
                        actor = actorField.GetValue(__instance) as Actor;
                    }
                }
                catch { }
                if (actor == null) actor = GetUnitActor(__instance);
                if (actor == null || !actor.isAlive())
                {
                    return;
                }
            // v0.28.71：只要求 asset 有效；没有修炼数据是正常的（凡人/未觉醒），不能整块面板消失
            if (actor.asset == null) return;
                int tier = Data.CultivationData.GetRealmTier(actor);
                // 行1：超能境界（凡人显示"凡人"）
                string realmText = Safe(() => BuildRealmText(actor, tier));
                ShowStatRow(__instance, UILocalization.Get("unit_realm"), realmText,
                    null, MetaType.None, -1L, false, null, null, null, false);
                // 行1.1：超能（按当前条目的段位显示段名；进化换条目后随条目换代，与技能树/图鉴一致）
                var codexEntry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(actor);
                if (codexEntry != null)
                {
                    string stageName = Code.Realm.AbilityCodex.AbilityCodexStages.NameOf(actor);
                    ShowStatRow(__instance, UILocalization.Get("unit_prototype"),
                        string.IsNullOrEmpty(stageName) ? codexEntry.Name : stageName,
                        null, MetaType.None, -1L, false, null, null, null, false);
                    // 行1.1.1：怒气（普通攻击积累，满怒自动释放图鉴超能）
                    float rage = Code.Combat.RageSystem.Current(actor, Time.realtimeSinceStartup);
                    ShowStatRow(__instance, UILocalization.Get("unit_rage"),
                        Mathf.RoundToInt(rage) + " / " + Mathf.RoundToInt(Code.Combat.RageSystem.MaxRage),
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                else
                {
                    // 行1.1：尚未觉醒——把"基因 → 可觉醒超能"的因果摆到第一屏（v0.59.35）。
                    // 玩家先看到"我会变成什么"，而不是先看到一堆属性加成；
                    // 这也是与"刷词条堆数值"的武道模组最直观的分界。
                    string peek = Safe(() => Code.Realm.AbilityCodex.AbilityCodexAffinity.PeekForActor(actor, 3));
                    if (!string.IsNullOrEmpty(peek))
                    {
                        ShowStatRow(__instance, UILocalization.Get("unit_awaken_preview"), peek,
                            null, MetaType.None, -1L, false, null, null, null, false);
                    }
                }
                // 行1.2：登神级种族（11阶以上脱离原种族成为独立种族，种族名=前缀称号+之裔；真神用神名）
                if (Code.Realm.TranscendentSpeciesSystem.IsTranscendent(actor))
                {
                    string title = Code.Realm.TitleSuffixManager.GetDisplayTitle(actor);
                    string speciesName = !string.IsNullOrEmpty(title) ? title + UILocalization.Get("unit_descendant_suffix") : UILocalization.Get("unit_species_transcendent");
                    ShowStatRow(__instance, UILocalization.Get("unit_species"), speciesName,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 行1.15：神名/所属神（v0.18.31 真神显示神名，神眷者显示所属神，与历史记录一致）
                string godLine = Safe(() => BuildGodNameLine(actor, tier));
                if (!string.IsNullOrEmpty(godLine))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_god_name"), godLine,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 行1.3：信仰（登神级以上；信仰能量系统的唯一读数，条不承载它）
                // 六档信徒：伪 < 泛 < 真 < 虔 < 狂 < 圣；殉道/叛道是一次性事件，只在发生时 +1
                if (tier >= 11)
                {
                    float faith = Data.CultivationData.GetFaith(actor);
                    float need = Code.Core.GeneCultivationConfig.GodhoodFaithThreshold;
                    string faithText = (tier == 11 && need > 0f)
                        ? string.Format("{0:F0} / {1:F0}", faith, need)
                        : string.Format("{0:F0}", faith);
                    int martyrs = Data.CultivationData.GetMartyrs(actor);
                    if (martyrs > 0)
                        faithText += "  " + string.Format(UILocalization.Get("unit_martyr"), martyrs);
                    int apostates = Data.CultivationData.GetApostates(actor);
                    if (apostates > 0)
                        faithText += "  " + string.Format(UILocalization.Get("unit_apostate"), apostates);
                    ShowStatRow(__instance, UILocalization.Get("unit_faith"), faithText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 行1.35：信徒虔诚度与档位（在教的低阶单位；神自己走上面的信仰行，不重复列信徒档位）
                string pietyText = Safe(() => BuildPietyText(actor, tier));
                if (!string.IsNullOrEmpty(pietyText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_piety"), pietyText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 行1.36：信仰对象（所信神明；凡人创教回退宗教名，取不到不挂行）
                string deityText = Safe(() => BuildDeityText(actor, tier));
                if (!string.IsNullOrEmpty(deityText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_deity"), deityText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 超能能量不再单独列行：同一份数值已由条区（AbilityEnergyBarRegistry）承载，
                // 条上文本就是"当前值/下一境界门槛"，详情窗里再列一行属于重复。
                // 行3：失控指数
                float turb = Data.CultivationData.GetTurbulence(actor);
                string turbStatus = turb >= 70 ? UILocalization.Get("turb_critical") : turb >= 50 ? UILocalization.Get("turb_warning") : UILocalization.Get("turb_stable");
                string turbText = string.Format("{0:F1}/100 {1}", turb, turbStatus);
                ShowStatRow(__instance, UILocalization.Get("unit_turbulence"), turbText,
                    null, MetaType.None, -1L, false, null, null, null, false);
                // 行3.5：能力掌控度（现代超能体系，替代印记系统）
                if (tier < 13)
                {
                    float mastery = Data.CultivationData.GetMastery(actor);
                    string masteryStatus = mastery >= 100 ? UILocalization.Get("mastery_complete") : mastery >= 70 ? UILocalization.Get("mastery_high") : mastery >= 30 ? UILocalization.Get("mastery_medium") : UILocalization.Get("mastery_low");
                    string masteryText = string.Format("{0:F1}/100 {1}", mastery, masteryStatus);
                    ShowStatRow(__instance, UILocalization.Get("unit_mastery"), masteryText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 行3.8：基因图谱（点击打开基因图谱弹窗，凡人显示未觉醒）
                if (tier <= 13)
                {
                    string geneText = Safe(() => BuildGeneGraphText(actor, tier));
                    if (!string.IsNullOrEmpty(geneText))
                    {
                        ShowStatRow(__instance, UILocalization.Get("unit_gene_graph"), geneText,
                            null, MetaType.None, -1L, false, null, null, null, false);
                    }
                }
                // 行4：状态效果（深度觉醒、能力失控等，这些会同时显示在游戏原生状态栏中）
                string statusText = Safe(() => BuildStatusText(actor));
                if (!string.IsNullOrEmpty(statusText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_ability_status"), statusText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 行5.5：组织信息（所属组织 + 职位）
                string sectText = Safe(() => BuildSectText(actor));
                if (!string.IsNullOrEmpty(sectText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_sect"), sectText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 行5.8：深度觉醒经验
                if (tier > 0 && tier < 13)
                {
                    float enlightExp = Data.CultivationData.GetEnlightenmentExp(actor);
                    // v0.37.4: 低阶没有门槛时也要显示目标 —— 显示"当前 / 最近里程碑（X 阶）"
                    int msTier;
                    float enlightNeeded = Data.CultivationData.NextEnlightenmentMilestone(tier + 1, out msTier);
                    string enlightText = string.Format("{0:F0} / {1:F0}（{2} 阶）", enlightExp, enlightNeeded, msTier);
                    ShowStatRow(__instance, UILocalization.Get("unit_enlightenment_exp"), enlightText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // 行6：称号信息（如果有）
                string titleText = Safe(() => BuildTitleText(actor, tier));
                if (!string.IsNullOrEmpty(titleText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_title"), titleText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                // v0.25.24：基因图谱按钮移除——基因页签常驻按钮行，与其他 tab 一致，无需入口按钮
                // 超能统一由图鉴面板展示，单位窗口不再提供旧境界技能按钮
                // v0.26.69：超神级「移入圣所」入口与技能段解耦——未绑定超能的 13 阶单位也能看到
                if (tier >= 13)
                {
                    try
                    {
                        if (Event.current != null)
                        {
                            GUILayout.Space(6);
                            if (GUILayout.Button(UILocalization.Get("unit_move_to_sanctuary"), DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(12), FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true)))
                            {
                                Code.Realm.TrueGodManager.TrueGodData moved = Code.Realm.TrueGodManager.MoveGodToSanctuary(actor);
                                if (moved != null)
                                {
                                    Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Get("unit_move_to_sanctuary_ok"));
                                }
                                else
                                {
                                    Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Get("unit_move_to_sanctuary_fail"));
                                }
                            }
                        }
                    }
                    catch (Exception moveEx)
                    {
                        DSDebug.Verbose("[单位窗口] 移入圣所按钮跳过: " + moveEx.Message);
                    }
                }
                // 建筑按钮已移到神力栏，单位窗口里不再显示
            }
            catch (Exception e)
            {
                // v0.37.3: 之前只打 Message，定位不到具体行。带上异常类型与栈首帧，10 秒限流。
                try
                {
                    float now = UnityEngine.Time.realtimeSinceStartup;
                    if (now - _lastExLog > 10f)
                    {
                        _lastExLog = now;
                        string stack = e.StackTrace ?? "";
                        int nl = stack.IndexOf('\n');
                        string first = nl > 0 ? stack.Substring(0, nl) : stack;
                        DSDebug.Warning("[GeneCultivation] 单位窗口集成异常: " + e.GetType().Name + " @ " + first.Trim());
                    }
                }
                catch (Exception) { }
            }
        }
        /// <summary>
        /// 显示一行模组统计行。
        /// v0.18.67：不再反射原版 showStatRow（那会追加进 stats_rows，与原版 showRows
        /// 协程遍历竞态，手机端触发 Collection was modified）。改走 UnitOwnStatsRows
        /// 自建行——独立于 stats_rows，视觉与原版行一致。
        /// 多余参数（meta/tooltip）保留仅为兼容原调用点，实际不使用。
        /// </summary>
        /// <summary>v0.37.3: 任何"取文案"的函数都可能因为缺数据抛 NRE；统一兜住，坏一行不影响整块面板。</summary>
        private static string Safe(Func<string> pBuild)
        {
            try { return pBuild(); }
            catch (Exception) { return null; }
        }

        private static void ShowStatRow(UnitWindow window, string label, object value, string value2, MetaType meta, long id, bool hasTooltip, string tipName, string tipDesc, TooltipDataGetter getter, bool showIfDefault)
        {
            // v0.28.56：窗口/标签为空直接跳过（外部单位缺字段时不再抛 NRE）
            if (window == null || string.IsNullOrEmpty(label)) return;
            try
            {
                UnitOwnStatsRows.AddRow(window, label, value == null ? "" : value.ToString());
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 自建统计行失败: " + e.Message);
            }
        }
        /// <summary>构建基因图谱显示文本（显示当前境界的基因节点解锁情况）</summary>
        private static string BuildGeneGraphText(Actor actor, int tier)
        {
            try
            {
                // 凡人显示"未觉醒"
                if (tier <= 0) return UILocalization.Get("unit_not_awakened");
                var nodes = Code.Realm.GeneGraphManager.GetNodesByTier(tier);
                if (nodes == null || nodes.Count == 0) return "";
                bool isEnglish = UILocalization.CurrentLanguage == "en";
                List<string> nodeTexts = new List<string>();
                int unlockedCount = 0;
                // 表达层级符号与颜色（与基因图谱层级体系一致：0沉默 1低 2中 3高 4过表达 5突变）
                string[] levelSymbols = { "", "+", "++", "+++", "\u2605", "\u25C6" };
                string[] levelColors = { "#808080", "#99CC99", "#66CC66", "#33CC33", "#CC9933", "#E64D4D" };
                foreach (var node in nodes)
                {
                    bool unlocked = Data.CultivationData.IsGeneUnlocked(actor, node.Id);
                    if (unlocked) unlockedCount++;
                    string nodeName = isEnglish ? node.NameEn : node.NameZh;
                    if (!unlocked)
                    {
                        nodeTexts.Add(string.Format("<color=#808080>{0}</color>", nodeName));
                        continue;
                    }
                    int exprLevel = Data.CultivationData.GetGeneExpressionLevel(actor, node.Id);
                    string color = levelColors[exprLevel];
                    nodeTexts.Add(string.Format("<color={0}>{1}{2}</color>", color, nodeName, levelSymbols[exprLevel]));
                }
                string progress = string.Format("{0}/{1}", unlockedCount, nodes.Count);
                // 显示所有已解锁基因的总数
                int totalUnlocked = Data.CultivationData.GetUnlockedGenes(actor).Count;
                int totalGenes = Code.ElementDef.Count;
                string totalProgress = string.Format("总基因: {0}/{1}", totalUnlocked, totalGenes);
                // 图例：层级符号说明（中英文）
                string legend = isEnglish
                    ? "<color=#99CC99>+Low</color> <color=#66CC66>++Med</color> <color=#33CC33>+++High</color> <color=#CC9933>\u2605Over</color> <color=#E64D4D>\u25C6Mutant</color>"
                    : "<color=#99CC99>+低</color> <color=#66CC66>++中</color> <color=#33CC33>+++高</color> <color=#CC9933>\u2605过表达</color> <color=#E64D4D>\u25C6突变</color>";
                return totalProgress + "  |  本境界: " + progress + "  " + string.Join(" ", nodeTexts.ToArray()) + "  |  " + legend;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] BuildGeneGraphText异常: " + e.Message);
                return "";
            }
        }
        /// <summary>构建状态效果文本</summary>
        private static string BuildStatusText(Actor actor)
        {
            try
            {
            List<string> statuses = new List<string>();
            float enlightDur = Data.CultivationData.GetEnlightenmentDuration(actor);
            if (enlightDur > 0f)
            {
                statuses.Add(string.Format(UILocalization.Get("status_enlightenment_fmt"), enlightDur));
            }
            float turb = Data.CultivationData.GetTurbulence(actor);
            if (turb >= 70f)
            {
                statuses.Add(UILocalization.Get("status_outofcontrol"));
            }
            if (Code.Dimension.DimensionRealmManager.IsInDimension(actor))
            {
                statuses.Add(UILocalization.Get("status_projection"));
            }
            return string.Join(" ", statuses.ToArray());
            }
            catch
            {
                return "";
            }
        }
        /// <summary>构建境界显示文本</summary>
        private static string BuildRealmText(Actor actor, int tier)
        {
            // v0.46.12：只显示境界名称，去掉"X阶"前缀
            return GetTierName(tier);
        }
        /// <summary>构建神名/所属神文本（v0.18.31）：真神显示神名，神眷者显示所属神，其余为空</summary>
        private static string BuildGodNameLine(Actor actor, int tier)
        {
            try
            {
                if (tier >= 13)
                {
                    string divineName = Code.Realm.RealmMechanics.GetStoredDivineName(actor);
                    return string.IsNullOrEmpty(divineName) ? "" : divineName;
                }
                if (Code.Realm.RealmMechanics.IsDivineBlessed(actor))
                {
                    string god = Code.Realm.RealmMechanics.GetBlessedByGod(actor);
                    return string.IsNullOrEmpty(god)
                        ? UILocalization.Get("unit_god_blessed_unknown")
                        : string.Format(UILocalization.Get("unit_god_blessed_by"), god);
                }
                return "";
            }
            catch { return ""; }
        }
        // tier到特质ID的映射（与TraitManager中的特质ID一致）

        public static string GetTierName(int tier)
        {
            // 直接使用UILocalization.GetTierName（硬编码境界名称），避免双语文件key缺失导致显示ID
            return UILocalization.GetTierName(tier);
        }
        /// <summary>构建组织信息文本（所属组织 + 职位 + 贡献）</summary>
        private static string BuildSectText(Actor actor)
        {
            // v0.26.28：异能组织系统关闭时单位窗不显示组织行
            try
            {
                string sectId = Data.CultivationData.GetSectId(actor);
                if (string.IsNullOrEmpty(sectId)) return "";
                var sect = Sect.SectManager.GetSect(sectId);
                if (sect == null) return "";
                int rank = Data.CultivationData.GetSectRank(actor);
                string rankName = rank switch
                {
                    1 => UILocalization.Get("sect_rank_probation"),
                    2 => UILocalization.Get("sect_rank_member"),
                    3 => UILocalization.Get("sect_rank_senior"),
                    4 => UILocalization.Get("sect_rank_captain"),
                    5 => UILocalization.Get("sect_rank_commander"),
                    6 => UILocalization.Get("sect_rank_leader"),
                    7 => UILocalization.Get("sect_rank_deputy"),
                    8 => UILocalization.Get("sect_rank_guardian"),
                    9 => UILocalization.Get("sect_rank_advisor"),
                    10 => UILocalization.Get("sect_rank_heritor"),
                    11 => UILocalization.Get("sect_rank_founder"),
                    _ => UILocalization.Get("sect_rank_member")
                };
                float contribution = Data.CultivationData.GetSectContribution(actor);
                string baseText = string.Format(UILocalization.Get("sect_format"), sect.Name, rankName, UILocalization.Get("unit_contribution"), contribution);
                // 单位面板空间有限，不显示修炼加成（超能图鉴/基因图谱中显示）
                return baseText;
            }
            catch
            {
                return "";
            }
        }

        /// <summary>信徒虔诚度档位文本；未入教或高阶神自己返回空串（神走信仰行，不重复列信徒档位）。</summary>
        private static string BuildPietyText(Actor actor, int tier)
        {
            try
            {
                if (actor == null || actor.religion == null) return "";
                if (tier >= 11) return ""; // 登神级及以上是神，不按信徒列档位
                float piety = Data.CultivationData.GetPiety(actor);
                var believerTier = VanillaIntegration.TierOfPiety(piety);
                return string.Format("{0} {1:F0}", PietyTierName(believerTier), piety);
            }
            catch
            {
                return "";
            }
        }

        /// <summary>信仰对象文本：神明名优先，凡人创教回退宗教名；未入教、高阶神自己或对象取不到时返回空串。</summary>
        private static string BuildDeityText(Actor actor, int tier)
        {
            try
            {
                if (actor == null || actor.religion == null) return "";
                if (tier >= 11) return "";
                string deity = Code.Realm.ReligionDeityResolver.ResolveDeityName(actor.religion, out _);
                return !string.IsNullOrEmpty(deity) ? deity : actor.religion.name;
            }
            catch
            {
                return "";
            }
        }

        /// <summary>六档信徒档位名（中/英双语，按当前语言取；与基因层级同口径，档位名不进本地化 JSON）。</summary>
        private static string PietyTierName(VanillaIntegration.BelieverTier tier)
        {
            bool isEnglish = UILocalization.CurrentLanguage == "en";
            switch (tier)
            {
                case VanillaIntegration.BelieverTier.Saint:   return isEnglish ? "Saint"          : "圣徒";
                case VanillaIntegration.BelieverTier.Zealot: return isEnglish ? "Zealot"        : "狂信徒";
                case VanillaIntegration.BelieverTier.Devout: return isEnglish ? "Devout"       : "虔信徒";
                case VanillaIntegration.BelieverTier.True:   return isEnglish ? "True Believer" : "真信徒";
                case VanillaIntegration.BelieverTier.Lay:    return isEnglish ? "Lay Believer"  : "泛信徒";
                default:                                      return isEnglish ? "Nominal"      : "伪信徒";
            }
        }
        /// <summary>构建称号信息文本（当前称号 + 境界后缀）</summary>
        private static string BuildTitleText(Actor actor, int tier)
        {
            try
            {
                string suffix = "";
                if (string.IsNullOrEmpty(suffix)) return "";
                return suffix;
            }
            catch
            {
                return "";
            }
        }
    }

    /// <summary>
    /// 在单位窗口添加「超能树」图标按钮（独立全屏窗口 AbilityTreeWindow 的入口）
    /// </summary>
    [HarmonyPatch(typeof(UnitWindow), "OnEnable")]
    public static class UnitWindowTreeButtonPatch
    {
        private static GameObject _treeButton;

        [HarmonyPrefix]
        public static void Prefix(UnitWindow __instance)
        {
            try
            {
                if (UnitWindowIntegration.GetUnitActor(__instance) == null) return;
                if (_treeButton == null) CreateTreeButton(__instance);
                UpdateButtonVisibility(__instance);
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 超能树按钮 Patch 异常: " + e.Message);
            }
        }

        private static void CreateTreeButton(UnitWindow window)
        {
            try
            {
                Transform background = window.transform.Find("Background");
                if (background == null) return;

                const float buttonX = 156f;
                const float buttonY = 44f;
                const float buttonSize = 32f;

                Sprite iconSprite = null;
                try { iconSprite = SpriteTextureLoader.getSprite("ui/Icons/skills/iconSkillDodge"); } catch { }
                if (iconSprite == null)
                {
                    try { iconSprite = SpriteTextureLoader.getSprite("ui/iconBook"); } catch { }
                }

                var buttonObj = new GameObject("AbilityTreeButton",
                    typeof(RectTransform), typeof(Image), typeof(Button));
                buttonObj.transform.SetParent(background, false);
                var rectTransform = buttonObj.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2(buttonX, -buttonY);
                rectTransform.sizeDelta = new Vector2(buttonSize, buttonSize);
                rectTransform.localScale = Vector3.one;

                var image = buttonObj.GetComponent<Image>();
                if (iconSprite != null) image.sprite = iconSprite;
                else image.color = new Color(0.5f, 0.5f, 0.5f, 0.8f);

                var button = buttonObj.GetComponent<Button>();
                button.onClick.AddListener(() =>
                {
                    var unitActor = UnitWindowIntegration.GetUnitActor(window);
                    if (unitActor != null && unitActor.isAlive())
                    {
                        AbilityTreeWindow.Show(unitActor);
                    }
                });

                try
                {
                    var tipButton = buttonObj.AddComponent<TipButton>();
                    if (tipButton != null)
                    {
                        tipButton.textOnClick = UILocalization.CurrentLanguage == "en"
                            ? "Ability Tree" : UILocalization.Get("unit_prototype");
                    }
                }
                catch (Exception e) { DSDebug.Verbose("[GeneCultivation] 超能树按钮 TipButton 失败: " + e.Message); }

                // 挂载拖拽处理器：按钮可在单位窗内拖动摆放，位置按前缀独立持久化（沿用历史前缀，兼容旧存档已保存位置）
                try
                {
                    var dragHandler = buttonObj.AddComponent<DraggableUguiButton>();
                    if (dragHandler != null)
                    {
                        dragHandler.PrefsPrefix = "DS_PrototypeButton";
                        dragHandler.DefaultPosition = new Vector2(buttonX, -buttonY);
                    }
                }
                catch (Exception e) { DSDebug.Verbose("[GeneCultivation] 超能树按钮拖拽脚本失败: " + e.Message); }

                _treeButton = buttonObj;
                DSDebug.Verbose("[GeneCultivation] 单位窗口超能树按钮已创建");
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 创建超能树按钮失败: " + e.Message);
            }
        }

        private static void UpdateButtonVisibility(UnitWindow window)
        {
            try
            {
                bool shouldShow = false;
                var actor = UnitWindowIntegration.GetUnitActor(window);
                if (actor != null && actor.isAlive()) shouldShow = true;
                if (_treeButton != null) _treeButton.SetActive(shouldShow);
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 超能树按钮可见性失败: " + e.Message);
            }
        }
    }
}

