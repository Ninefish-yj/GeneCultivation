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
                // 行1.1：超能（v0.17.0）：觉醒定相的超能名（大众认知名，读 ds_prototype）
                var dsProto = Code.Realm.Prototype.PrototypeRegistry.GetForActor(actor);
                if (dsProto != null)
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_prototype"), dsProto.NameZh,
                        null, MetaType.None, -1L, false, null, null, null, false);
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
                // 行2：超能能量
                float qi = Data.CultivationData.GetEnergy(actor);
                float nextThreshold = GetNextRealmThreshold(tier);
                string qiText = string.Format("{0:F0} / {1:F0}", qi, nextThreshold);
                ShowStatRow(__instance, UILocalization.Get("unit_qi"), qiText,
                    null, MetaType.None, -1L, false, null, null, null, false);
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
                // 行5：境界专属技能（显示当前境界解锁的技能）
                string abilityText = Safe(() => BuildAbilityText(actor, tier));
                if (!string.IsNullOrEmpty(abilityText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_abilities"), abilityText,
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
                // === H-2修复：境界技能释放入口 ===
                // 仅超能者（tier>0）显示技能释放按钮
                // 包裹在try-catch中，防止在非OnGUI方法中调用GUI函数报错
                if (tier > 0)
                {
                    try
                    {
                        if (Event.current != null)
                        {
                            var abilities = Code.Realm.RealmAbilities.GetAbilitiesForActor(actor);
                            if (abilities != null && abilities.Count > 0)
                            {
                                GUILayout.Space(6);
                                GUILayout.Label(UILocalization.Get("unit_abilities") + ":", DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(11), FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                                foreach (var ab in abilities)
                                {
                                    bool onCooldown = Code.Realm.RealmAbilities.IsOnCooldown(actor, ab.Id);
                                    float remainingCd = Code.Realm.RealmAbilities.GetRemainingCooldown(actor, ab.Id);
                                    float energy = Data.CultivationData.GetEnergy(actor);
                                    bool canCast = !onCooldown && energy >= ab.EnergyCost && tier >= ab.RequiredTier;
                                    string btnLabel = onCooldown
                                        ? string.Format("{0} ({1}{2})", ab.Name, remainingCd, UILocalization.Get("skill_cooldown_unit"))
                                        : string.Format("{0} ({1}{2})", ab.Name, ab.EnergyCost, UILocalization.Get("skill_energy_unit"));
                                    GUI.enabled = canCast;
                                    if (GUILayout.Button(btnLabel, GUILayout.Height(24)))
                                    {
                                        bool success = Code.Realm.RealmAbilities.UseAbility(actor, ab.Id);
                                        if (success)
                                        {
                                            DSDebug.Verbose(string.Format("[GeneCultivation] {0} 释放技能: {1}", actor.getName(), ab.Name));
                                        }
                                    }
                                    GUI.enabled = true;
                                }
                            }
                        }
                    }
                    catch (Exception guiEx)
                    {
                        DSDebug.Verbose("[单位窗口] 技能GUI渲染跳过: " + guiEx.Message);
                    }
                }
                // v0.26.69：超神级「移入圣所」入口改到技能段之外——没有技能列表的 13 阶单位也能看到（之前藏 inside abilities 判断里）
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
        private const string ABILITY_COLOR_READY = "#FFFFFF";      // 就绪：白
        private const string ABILITY_COLOR_COOLDOWN = "#8A8A8A";   // 冷却：灰
        private const int ABILITY_TEXT_MAX_VISIBLE = 28;           // 可见字符上限，超过只留本阶

        /// <summary>构建境界技能显示文本：状态用颜色表示（就绪白/冷却灰），顿号分隔；
        /// 仍然过长时只显示当前境界新增的技能。</summary>
        private static string BuildAbilityText(Actor actor, int tier)
        {
            try
            {
                // 只获取当前境界及以下的技能（旧档兼容），过长时再收窄到本阶
                var abilities = Code.Realm.RealmAbilities.GetAbilitiesForTier(tier);

                string text = null;
                int visible = 0;

                System.Action<bool> build = onlyCurrentTier =>
                {
                    List<string> names = new List<string>();
                    int chars = 0;
                    foreach (var ab in abilities)
                    {
                        if (ab.RequiredTier > tier) continue;
                        if (onlyCurrentTier && ab.RequiredTier != tier) continue;
                        if (ab.Id == "ds_ability_reshape_land") continue;   // v0.27.3：隐藏效果，不列在技能栏

                        bool onCooldown = Code.Realm.RealmAbilities.IsOnCooldown(actor, ab.Id);
                        string name = ab.GetName();
                        names.Add("<color=" + (onCooldown ? ABILITY_COLOR_COOLDOWN : ABILITY_COLOR_READY) + ">"
                                  + name + "</color>");
                        chars += name.Length;
                    }
                    // 可见长度 = 名字字数 + 顿号（n-1 个）
                    visible = names.Count > 1 ? chars + (names.Count - 1) : chars;
                    text = string.Join("、", names.ToArray());
                };

                build(false);
                if (visible <= ABILITY_TEXT_MAX_VISIBLE) return text;

                build(true);      // 太长 → 只列本阶
                return text;
            }
            catch
            {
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
            string tierName = GetTierName(tier);
            return string.Format(UILocalization.Get("realm_format"), tier, tierName);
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
        /// <summary>获取下一境界超能能量门槛（统一调用RealmJudge，避免硬编码不一致）</summary>
        private static float GetNextRealmThreshold(int currentTier)
        {
            if (currentTier >= 13) return 0f; // 已满阶无下一阶门槛
            return Code.Realm.RealmJudge.GetQiThreshold(currentTier + 1);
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
    /// 在单位窗口添加基因图谱图标按钮
    /// Patch UnitWindow.OnEnable，使用PowerButtonCreator创建图标按钮
    /// </summary>
    [HarmonyPatch(typeof(UnitWindow), "OnEnable")]
    public static class UnitWindowGeneButtonPatch
    {
        private static GameObject _prototypeButton;
        [HarmonyPrefix]
        public static void Prefix(UnitWindow __instance)
        {
            try
            {
                if (UnitWindowIntegration.GetUnitActor(__instance) == null) return;
                // v0.25.24：基因悬浮按钮移除（页签常驻代替）
                // 每次OnEnable都检查按钮是否存在，如果不存在就重新创建
                if (_prototypeButton == null)
                {
                    CreatePrototypeButton(__instance);
                }
                // 根据单位是否活着显示/隐藏按钮（所有活着的单位都显示，包括凡人）
                UpdateButtonVisibility(__instance);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 单位窗口基因按钮Patch异常: " + e.Message);
            }
        }
        private static void CreatePrototypeButton(UnitWindow window)
        {
            try
            {
                Transform background = window.transform.Find("Background");
                if (background == null) return;
                // 超能按钮位置（基因按钮 y=84 上方 40 → y=44）
                float buttonX = 156f;
                float buttonY = 44f;
                float buttonSize = 32f;
                Sprite iconSprite = null;
                try { iconSprite = SpriteTextureLoader.getSprite("ui/Icons/skills/iconSkillDodge"); }
                catch { }
                if (iconSprite == null)
                {
                    try { iconSprite = SpriteTextureLoader.getSprite("ui/iconBook"); }
                    catch { }
                }
                GameObject buttonObj = new GameObject("PrototypeButton", typeof(RectTransform), typeof(Image), typeof(Button));
                buttonObj.transform.SetParent(background, false);
                RectTransform rectTransform = buttonObj.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2(buttonX, -buttonY);
                rectTransform.sizeDelta = new Vector2(buttonSize, buttonSize);
                rectTransform.localScale = Vector3.one;
                Image image = buttonObj.GetComponent<Image>();
                if (iconSprite != null) image.sprite = iconSprite;
                else image.color = new Color(0.5f, 0.5f, 0.5f, 0.8f);
                Button button = buttonObj.GetComponent<Button>();
                button.onClick.AddListener(() =>
                {
                    var unitActor = UnitWindowIntegration.GetUnitActor(window);
                    if (unitActor != null && unitActor.isAlive())
                    {
                        PrototypeWindow.Show(unitActor);
                    }
                });
                try
                {
                    var tipButton = buttonObj.AddComponent<TipButton>();
                    if (tipButton != null)
                    {
                        string tipText = UILocalization.CurrentLanguage == "en" ? "Prototype Tree" : UILocalization.Get("unit_prototype");
                        tipButton.textOnClick = tipText;
                    }
                }
                catch (System.Exception e) { DSDebug.Warning("[GeneCultivation] 超能按钮TipButton失败: " + e.Message); }
                // 添加拖动脚本（与基因按钮一致：可拖动，位置独立保存——键名前缀不同，互不覆盖）
                try
                {
                    var dragHandler = buttonObj.AddComponent<GeneButtonDragHandler>();
                    if (dragHandler != null)
                    {
                        dragHandler.PrefsPrefix = "DS_PrototypeButton";
                        dragHandler.DefaultPosition = new Vector2(buttonX, -buttonY);
                    }
                }
                catch (System.Exception e) { DSDebug.Warning("[GeneCultivation] 超能按钮拖动脚本失败: " + e.Message); }
                _prototypeButton = buttonObj;
                DSDebug.Verbose("[GeneCultivation] 单位窗口超能树按钮已创建");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 创建超能按钮失败: " + e.Message);
            }
        }
        private static void UpdateButtonVisibility(UnitWindow window)
        {
            try
            {
                bool shouldShow = false;
                if (UnitWindowIntegration.GetUnitActor(window) != null && UnitWindowIntegration.GetUnitActor(window).isAlive())
                {
                    shouldShow = true;
                }
                if (_prototypeButton != null) _prototypeButton.SetActive(shouldShow);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 更新按钮可见性失败: " + e.Message);
            }
        }
   }
}

