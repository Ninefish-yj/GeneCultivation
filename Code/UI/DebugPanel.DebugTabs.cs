
using System;
using System.Collections.Generic;
using System.Text;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;

namespace Code.UI
{
    public partial class DebugPanel
    {
        private void DrawActorDebug()
        {
            GUILayout.Label(UILocalization.Get("debug_actor_info"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            Actor gameSelected = GetSelectedActor();
            if (gameSelected != null)
            {
                GUILayout.BeginHorizontal();
                DrawStatusRow(UILocalization.Get("debug_actor_sel"), Code.Realm.TitleSuffixManager.GetBaseName(gameSelected) + " (ID:" + gameSelected.id + ")", Color.cyan);
                if (GUILayout.Button(UILocalization.Get("debug_actor_take"), GUILayout.Width(DSGUIStylePool.BtnWidth(60f)), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
                {
                    _debugActor = gameSelected;
                    SetStatus(gameSelected.getName());
                }
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("debug_actor_list"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_refresh"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                RefreshActorList();
                SetStatus(string.Format(UILocalization.Get("debug_actor_count"), _actorListCache.Count));
            }
            GUILayout.EndHorizontal();

            if (_actorListDirty) RefreshActorList();
            if (_actorListCache.Count > 0)
            {
                GUILayout.BeginVertical(DSGUIStylePool.Box());
                _actorListScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_actorListScroll, GUILayout.Height(180f), GUILayout.ExpandHeight(false)),
                    new Rect(_windowRect.x + 4f, _windowRect.y + 24f, _windowRect.width - 8f, _windowRect.height - 32f));
                for (int i = 0; i < _actorListCache.Count; i++)
                {
                    Actor a = _actorListCache[i];
                    if (a == null || !a.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(a);
                    string tierName = tier > 0 ? UILocalization.GetTierName(tier) : "-";
                    GUI.color = (a == _debugActor) ? new Color(0.4f, 0.7f, 1f) : new Color(0.8f, 0.8f, 0.8f);
                    if (GUILayout.Button(string.Format("{0}  |  {1}  |  {2:F0}", Code.Realm.TitleSuffixManager.GetBaseName(a), tierName, CultivationData.GetEnergy(a)), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
                    {
                        _debugActor = a;
                        SetStatus(a.getName());
                    }
                    GUI.color = Color.white;
                }
                Code.UI.DSUIScroll.End();
                GUILayout.EndVertical();
            }

            GUILayout.Space(10f);
            if (_debugActor == null || !_debugActor.isAlive())
            {
                GUILayout.Label(UILocalization.Get("debug_actor_none"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
                return;
            }

            Actor actor = _debugActor;
            int curTier = CultivationData.GetRealmTier(actor);
            int geneCount = CultivationData.GetUnlockedElements(actor) != null ? CultivationData.GetUnlockedElements(actor).Count : 0;

            DrawStatusRow("Name", actor.getName() + " (ID:" + actor.id + ")", Color.white);
            DrawStatusRow("Awakened", CultivationData.IsAwakened(actor) ? "Yes" : "No", Color.white);
            DrawStatusRow("Tier", curTier > 0 ? curTier + " - " + UILocalization.GetTierName(curTier) : "Mortal", Color.cyan);
            DrawStatusRow("Qi", CultivationData.GetEnergy(actor).ToString("F0"), Color.yellow);
            DrawStatusRow("Turbulence", CultivationData.GetTurbulence(actor).ToString("F1"), CultivationData.GetTurbulence(actor) >= 70f ? Color.red : Color.green);
            DrawStatusRow("Mastery", CultivationData.GetMastery(actor).ToString("F1") + "/100", Color.cyan);
            DrawStatusRow("DeepAwaken", CultivationData.GetEnlightenmentExp(actor).ToString("F0"), new Color(0.7f, 0.55f, 1f));
            DrawStatusRow("Genes", geneCount.ToString(), Color.white);
            bool canRegulate = Code.Realm.Genome.GeneRegulationSystem.CanRegulate(actor);
            DrawStatusRow("GeneReg",
                canRegulate
                    ? string.Format(UILocalization.Tr("可调控 进度 {0:F0}/{1:F0} 待调控 {2} 格", "Regulatable {0:F0}/{1:F0}, pending {2}"),
                        Code.Realm.Genome.GeneRegulationSystem.GetProgress(actor),
                        Code.Realm.Genome.GeneRegulationSystem.GetStepRequirement(actor),
                        Code.Realm.Genome.GeneRegulationSystem.GetPendingStepCount(actor))
                    : UILocalization.Tr("未解锁（需入道且达第 5 阶）", "Locked (requires Tier 5)"),
                canRegulate ? new Color(0.5f, 0.85f, 1f) : Color.gray);

            DrawStatusRow("Faith", CultivationData.GetFaith(actor).ToString("F0"), Color.yellow);
            float piety = CultivationData.GetPiety(actor);
            var pietyTier = Code.Realm.VanillaIntegration.TierOfPiety(piety);
            DrawStatusRow("Piety", $"{piety:F0} · {DebugPietyTierName(pietyTier)}", Color.cyan);
            DrawStatusRow("Martyrs / Apostates", $"{CultivationData.GetMartyrs(actor)} / {CultivationData.GetApostates(actor)}", Color.white);
            DrawStatusRow("DivineFlaw", CultivationData.GetDivineFlaw(actor) > 0 ? CultivationData.GetDivineFlaw(actor) + "y" : "-",
                CultivationData.GetDivineFlaw(actor) > 0 ? Color.red : Color.gray);
            string deity = "";
            try { deity = Code.Realm.ReligionDeityResolver.ResolveDeityName(actor.religion, out _); } catch (System.Exception __safeEx) { Code.Core.Safe.Report("DebugPanel", __safeEx); }
            if (!string.IsNullOrEmpty(deity)) DrawStatusRow("Deity", deity, Color.yellow);

            if (actor.religion != null)
            {
                var believers = Code.Realm.VanillaIntegration.CountBelievers(actor, false);
                if (believers.Total > 0)
                    DrawStatusRow(UILocalization.Tr("信徒六档", "Believer Tiers"), UILocalization.IsEnglishUI ? $"Nominal {believers.False}/Lay {believers.Lay}/True {believers.Sincere}/Devout {believers.Devout}/Zealot {believers.Zealot}/Saint {believers.Saint} (total {believers.Total})" : $"伪{believers.False}/泛{believers.Lay}/真{believers.Sincere}/虔{believers.Devout}/狂{believers.Zealot}/圣{believers.Saint}（共{believers.Total}）", Color.yellow);
                else
                    DrawStatusRow(UILocalization.Tr("信徒六档", "Believer Tiers"), UILocalization.Tr("无信徒", "No believers"), Color.gray);
            }

            float rage = Code.Combat.RageSystem.Current(actor, Time.realtimeSinceStartup);
            DrawStatusRow("Rage", $"{rage:F0}/100", rage >= 100f ? Color.red : new Color(1f, 0.65f, 0.2f));
            float shiftCd = Code.Realm.AbilityCodex.AbilityShift.RemainingCooldown(actor);
            DrawStatusRow("ShiftCD", shiftCd > 0f ? $"{shiftCd:F2}s" : "-", Color.gray);

            if (Code.Realm.AbilityCodex.AbilityCostLedger.TryGetLedger(actor, out var ledger))
            {
                bool deep = ledger.TierFlesh >= 2 || ledger.TierMind >= 2 || ledger.TierSense >= 2;
                DrawStatusRow("CostLedger",
                    UILocalization.Tr($"血 {ledger.DebtFlesh:F0}(档{ledger.TierFlesh})  心 {ledger.DebtMind:F0}(档{ledger.TierMind})  感 {ledger.DebtSense:F0}(档{ledger.TierSense})", $"Flesh {ledger.DebtFlesh:F0}(T{ledger.TierFlesh})  Mind {ledger.DebtMind:F0}(T{ledger.TierMind})  Sense {ledger.DebtSense:F0}(T{ledger.TierSense})"),
                    deep ? Color.red : Color.white);
            }

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Tr("信仰 / 怒气调试", "Faith / Rage Debug"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("满虔诚", "Piety 100"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetPiety(actor, 100f);
                SetStatus("Piety = 100");
            }
            if (GUILayout.Button(UILocalization.Tr("虔诚清零", "Piety 0"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetPiety(actor, 0f);
                SetStatus("Piety = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("满怒气", "Rage 100"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetRage(actor, 100f, Time.realtimeSinceStartup);
                SetStatus("Rage = 100");
            }
            if (GUILayout.Button(UILocalization.Tr("怒气清零", "Rage 0"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetRage(actor, 0f, Time.realtimeSinceStartup);
                SetStatus("Rage = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("信仰 +1000", "Faith +1000"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.AddFaith(actor, 1000f);
                SetStatus("Faith +1000");
            }
            if (GUILayout.Button(UILocalization.Tr("信仰清零", "Faith 0"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetFaith(actor, 0f);
                SetStatus("Faith = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_awaken"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                bool ok = CultivationData.IsAscended(actor) || RealmJudge.AwakenMortal(actor);
                if (ok) AnnualTickManager.RegisterCultivator(actor);
                SetStatus(ok ? "Awaken OK" : "Awaken Fail");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_break"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                var result = RealmJudge.ForceBreakthrough(actor);
                SetStatus(UILocalization.Tr("强制突破: ", "Forced breakthrough: ") + result);
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_enlighten"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                var result = RealmJudge.DoEnlightenmentBreakthrough(actor);
                SetStatus("Enlighten: " + result);
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("基因调控 推一格", "Gene Regulate Step"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                bool ok = Code.Realm.Genome.GeneRegulationSystem.ForceRegulateStep(actor);
                SetStatus(ok
                    ? string.Format(UILocalization.Tr("已推进一格（待调控剩 {0} 格）", "Advanced one step ({0} pending)"), Code.Realm.Genome.GeneRegulationSystem.GetPendingStepCount(actor))
                    : UILocalization.Tr("推进失败（无可用基因或已全满）", "Failed (no gene available or all maxed)"));
            }
            if (GUILayout.Button(UILocalization.Tr("调控进度 蓄满1格", "Fill Regulation Progress"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                Code.Realm.Genome.GeneRegulationSystem.AddProgress(actor, Code.Realm.Genome.GeneRegulationSystem.GetStepRequirement(actor));
                SetStatus(string.Format(UILocalization.Tr("调控进度 {0:F0}/{1:F0}", "Regulation progress {0:F0}/{1:F0}"), Code.Realm.Genome.GeneRegulationSystem.GetProgress(actor), Code.Realm.Genome.GeneRegulationSystem.GetStepRequirement(actor)));
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            for (int t = 1; t <= 13; t++)
            {
                int tier = t;
                if (GUILayout.Button(string.Format(UILocalization.Get("debug_actor_set_tier"), tier), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
                {
                    ForceSetTier(actor, tier);
                    int actual = CultivationData.GetRealmTier(actor);
                    if (actual == tier)
                        SetStatus(string.Format("Tier -> {0} {1}", tier, UILocalization.GetTierName(tier)));
                    else
                        SetStatus(string.Format(UILocalization.Tr("设阶未达成（名额/门禁），当前 {0} {1}", "Tier not applied (cap/gate); current {0} {1}"), actual, UILocalization.GetTierName(actual)));
                }
                if (t % 5 == 0 && t < 13)
                {
                    GUILayout.EndHorizontal();
                    GUILayout.BeginHorizontal();
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_qi_100m"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetEnergy(actor, CultivationData.GetEnergy(actor) + 100000000f);
                SetStatus("Qi +1e8");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_qi_fill"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                float next = RealmJudge.GetQiThreshold(curTier + 1);
                CultivationData.SetEnergy(actor, next);
                SetStatus("Qi -> " + next);
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_qi_zero"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetEnergy(actor, 0f);
                SetStatus("Qi = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_turb20"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetTurbulence(actor, CultivationData.GetTurbulence(actor) + 20f);
                SetStatus("Turb +20");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_turb0"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetTurbulence(actor, 0f);
                SetStatus("Turb = 0");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_mastery"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetMastery(actor, 100f);
                SetStatus("Mastery = 100");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_unlock_all"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                int cnt = UnlockAllGenes(actor);
                SetStatus("Unlocked " + cnt + " elements");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_unlock_truth"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.UnlockElement(actor, "gene_super_source");
                SetStatus(UILocalization.IsEnglishUI ? "Source gene unlocked" : "本源基因已解锁");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_export"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                ExportRawData(actor);
                SetStatus("Exported to log");
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            DrawStatusRow(UILocalization.Tr("维度空间", "Dimension Realm"), CultivationData.IsInDimensionSpace(actor) ? UILocalization.Tr("在空间内", "Inside") : "-", Color.cyan);
            DrawStatusRow(UILocalization.Tr("圣所", "Sanctuary"), CultivationData.IsSanctuaryActive(actor) ? UILocalization.Tr("在圣所", "Active") : "-", Color.yellow);
            DrawStatusRow(UILocalization.Tr("神域", "Divine Realm"), CultivationData.IsInDivineRealm(actor) ? UILocalization.Tr("在神域", "Inside") : "-", Color.magenta);

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Tr("进阶 / 维度 / 教派", "Advancement / Dimension / Sects"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("深度觉醒+100", "DeepAwaken +100"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetEnlightenmentExp(actor, CultivationData.GetEnlightenmentExp(actor) + 100f);
                SetStatus("DeepAwaken +100");
            }
            if (GUILayout.Button(UILocalization.Tr("深度觉醒清零", "DeepAwaken 0"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetEnlightenmentExp(actor, 0f);
                SetStatus("DeepAwaken = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("掌控清零", "Mastery 0"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetMastery(actor, 0f);
                SetStatus("Mastery = 0");
            }
            if (GUILayout.Button(UILocalization.Tr("失控临界99", "Turbulence 99"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetTurbulence(actor, 99f);
                SetStatus("Turb = 99");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("纳入/移出维度", "Toggle Dimension"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    bool ok = Code.Dimension.DimensionRealmManager.ToggleDimension(actor);
                    SetStatus(ok ? UILocalization.Tr("维度空间状态已切换", "Dimension state toggled") : UILocalization.Tr("维度操作失败", "Dimension operation failed"));
                }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button(UILocalization.Tr("维度升级", "Upgrade Dimension"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    bool ok = Code.Dimension.DimensionRealmManager.UpgradeRealm(actor);
                    SetStatus(ok ? UILocalization.Tr("维度已升级", "Dimension upgraded") : UILocalization.Tr("维度升级失败（能量不足）", "Upgrade failed (not enough energy)"));
                }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("创立组织", "Found Sect"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    var sect = Code.Sect.SectManager.FoundSect(actor, Code.Sect.SectManager.GenerateRandomSectName());
                    SetStatus(sect != null ? UILocalization.Tr("已创立组织: ", "Sect founded: ") + sect.Name : UILocalization.Tr("创教失败（需1阶以上且无教派）", "Failed (requires Tier 1+ and no sect)"));
                }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button(UILocalization.Tr("移出修炼者表", "Unregister Cultivator"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                AnnualTickManager.UnregisterCultivator(actor);
                SetStatus(UILocalization.Tr("已移出活跃修炼者表", "Removed from active cultivators"));
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Tr("特质 / 状态 / 装备", "Traits / Status / Gear"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("赐不朽", "Grant Immortal"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Traits.TraitManager.GrantImmortal(actor); SetStatus(UILocalization.Tr("已赐原生不朽特质", "Native immortal trait granted")); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button(UILocalization.Tr("卸下副手武器", "Clear Offhand"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Combat.OffhandWeaponSystem.ClearOffhand(actor); SetStatus(UILocalization.Tr("副手武器已卸下", "Offhand weapon cleared")); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("清环境状态", "Clear Env Status"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.HighTierFlight.ClearEnvironmentStatuses(actor); SetStatus(UILocalization.Tr("溺水/燃烧类环境状态已清", "Drowning/burning statuses cleared")); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button(UILocalization.Tr("挂深度觉醒", "Add Deep Awakening"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSStatusManager.AddDeepAwakening(actor); SetStatus(UILocalization.Tr("已挂深度觉醒状态", "Deep Awakening applied")); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("挂能力失控", "Add Out of Control"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSStatusManager.AddOutOfControl(actor); SetStatus(UILocalization.Tr("已挂能力失控状态", "Out of Control applied")); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button(UILocalization.Tr("挂虚空侵蚀", "Add Void Corruption"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSStatusManager.AddVoidCorruption(actor); SetStatus(UILocalization.Tr("已挂虚空侵蚀状态", "Void Corruption applied")); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("挂根基受损", "Add Foundation Damage"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSStatusManager.AddFoundationDamaged(actor); SetStatus(UILocalization.Tr("已挂根基受损状态", "Foundation Damage applied")); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Tr("临时变形", "Temporary Morph"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            DrawStatusRow("Morph", Code.Realm.Prototype.TemporaryMorph.IsMorphed(actor) ? UILocalization.Tr("变身中", "Morphed") : UILocalization.Tr("原形", "Original"),
                Code.Realm.Prototype.TemporaryMorph.IsMorphed(actor) ? Color.magenta : Color.gray);

            GUILayout.BeginHorizontal();
            var morphIdStyle = DSGUIStylePool.Label(11, FontStyle.Normal, true);
            GUILayout.Label(UILocalization.Tr("单位ID", "Unit ID"), morphIdStyle, GUILayout.Width(UIScale.FitTextW(morphIdStyle, UILocalization.Tr("单位ID", "Unit ID"), 56f, 12f)));
            _morphAssetId = GUILayout.TextField(_morphAssetId, GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13)));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Tr("变身", "Morph"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    bool ok = Code.Realm.Prototype.TemporaryMorph.Morph(actor, _morphAssetId);
                    SetStatus(ok ? UILocalization.Tr("已变形为 ", "Morphed into ") + _morphAssetId : UILocalization.Tr("变形失败（单位ID不存在或已是该形态）", "Morph failed (invalid ID or already in that form)"));
                }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button(UILocalization.Tr("还原原形", "Revert"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.Prototype.TemporaryMorph.Revert(actor); SetStatus(UILocalization.Tr("已还原原形", "Reverted to original")); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();
        }


        private string FindActorNameById(long id)
        {
            try
            {
                var units = World.world?.units?.units_only_alive;
                if (units != null)
                {
                    foreach (var a in units)
                    {
                        if (a != null && a.isAlive() && a.getID() == id) return a.getName();
                    }
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            return UILocalization.Get("debug_sect_fallen");
        }

        private void RefreshActorList()
        {
            _actorListCache.Clear();
            _actorListDirty = false;
            try
            {
                var units = World.world?.units?.units_only_alive;
                if (units == null) return;
                foreach (var a in units)
                {
                    if (a == null || !a.isAlive()) continue;
                    if (!CultivationData.IsAscended(a)) continue;
                    _actorListCache.Add(a);
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
        }

        private int UnlockAllGenes(Actor actor)
        {
            int cnt = 0;
            if (actor == null) return 0;
            try
            {
                var all = ElementDef.AllElements;
                if (all == null) return 0;
                foreach (var el in all)
                {
                    if (!CultivationData.IsElementUnlocked(actor, el.Id))
                    {
                        CultivationData.UnlockElement(actor, el.Id);
                        cnt++;
                    }
                }
                GeneLinkageSystem.CheckAllLinkages(actor);
            }
            catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            return cnt;
        }

        private void ForceSetTier(Actor actor, int tier)
        {
            if (actor == null) return;
            try
            {
                bool wasMortal = !CultivationData.IsAscended(actor);
                CultivationData.SetRealmTier(actor, tier, allowBigJump: true);
                TraitManager.SetRealmTrait(actor, tier);
                if (wasMortal)
                {
                    CultivationData.SetEnergy(actor, RealmJudge.GetQiThreshold(tier));
                    CultivationData.SetAwakened(actor, true);
                    AnnualTickManager.RegisterCultivator(actor);
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
        }
        private static string DebugPietyTierName(Code.Realm.VanillaIntegration.BelieverTier tier)
        {
            bool isEnglish = UILocalization.IsEnglishUI;
            switch (tier)
            {
                case Code.Realm.VanillaIntegration.BelieverTier.Saint:   return isEnglish ? "Saint" : "圣徒";
                case Code.Realm.VanillaIntegration.BelieverTier.Zealot: return isEnglish ? "Zealot" : "狂信徒";
                case Code.Realm.VanillaIntegration.BelieverTier.Devout:  return isEnglish ? "Devout" : "虔信徒";
                case Code.Realm.VanillaIntegration.BelieverTier.True:    return isEnglish ? "True Believer" : "真信徒";
                case Code.Realm.VanillaIntegration.BelieverTier.Lay:     return isEnglish ? "Lay Believer" : "泛信徒";
                default:                                                  return isEnglish ? "Nominal" : "伪信徒";
            }
        }

        private void DrawStatusRow(string label, string value, Color valueColor)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, DSGUIStylePool.Label(11, FontStyle.Normal, true), GUILayout.MinWidth(160f), GUILayout.ExpandWidth(true));
            GUI.color = valueColor;
            GUILayout.Label(value, GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            GUI.color = Color.white;
            GUILayout.EndHorizontal();
        }

        private Actor GetSelectedActor()
        {
            try
            {
                if (MapBox.instance != null)
                {
                    var selectedField = typeof(MapBox).GetField("selected_actor",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (selectedField != null)
                    {
                        Actor actor = selectedField.GetValue(MapBox.instance) as Actor;
                        if (actor != null && actor.isAlive()) return actor;
                    }
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DebugPanel", __safeEx); }
            return null;
        }

        private int ForceAwaken(int count)
        {
            if (World.world == null || World.world.units == null) return 0;

            int awakened = 0;
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var aliveUnits)) return 0;

                foreach (var actor in aliveUnits)
                {
                    if (awakened >= count) break;
                    if (actor == null || !actor.isAlive()) continue;
                    if (!RealmJudge.CanAwaken(actor)) continue;
                    if (CultivationData.IsAscended(actor)) continue;

                    if (RealmJudge.AwakenMortal(actor))
                    {
                        AnnualTickManager.RegisterCultivator(actor);
                        awakened++;
                    }
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DebugPanel", e); }
            return awakened;
        }

        private void SetStatus(string msg)
        {
            _statusMessage = msg;
            _statusTimer = 3f;
        }
    }
}
