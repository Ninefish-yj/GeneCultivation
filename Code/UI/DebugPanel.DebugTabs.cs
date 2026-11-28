// ============================================================
// 文件: DebugPanel.DebugTabs.cs
// 职责: 单位调试页、单位选中/查询工具与强制修改开关
//       （全局快照与导出已拆至 DebugPanel.DebugTabs.Global.cs，v1.0.3）
// ============================================================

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
        // ============================================================
        //  Tab3: 单位调试
        // ============================================================
        private void DrawActorDebug()
        {
            GUILayout.Label(UILocalization.Get("debug_actor_info"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            // 游戏内选中单位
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

            // 单位列表（滚动选择）
            if (_actorListDirty) RefreshActorList();
            if (_actorListCache.Count > 0)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                _actorListScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_actorListScroll, GUILayout.Height(180f), GUILayout.ExpandHeight(false)),
                    new Rect(_windowRect.x + 4f, _windowRect.y + 24f, _windowRect.width - 8f, _windowRect.height - 32f));   // v0.26.95：触控滚动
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

            // ===== 信仰与信徒 =====
            DrawStatusRow("Faith", CultivationData.GetFaith(actor).ToString("F0"), Color.yellow);
            float piety = CultivationData.GetPiety(actor);
            var pietyTier = Code.Realm.VanillaIntegration.TierOfPiety(piety);
            DrawStatusRow("Piety", $"{piety:F0} · {DebugPietyTierName(pietyTier)}", Color.cyan);
            DrawStatusRow("Martyrs / Apostates", $"{CultivationData.GetMartyrs(actor)} / {CultivationData.GetApostates(actor)}", Color.white);
            DrawStatusRow("DivineFlaw", CultivationData.GetDivineFlaw(actor) > 0 ? CultivationData.GetDivineFlaw(actor) + "y" : "-",
                CultivationData.GetDivineFlaw(actor) > 0 ? Color.red : Color.gray);
            string deity = "";
            try { deity = Code.Realm.ReligionDeityResolver.ResolveDeityName(actor.religion, out _); } catch { }
            if (!string.IsNullOrEmpty(deity)) DrawStatusRow("Deity", deity, Color.yellow);

            // 名下信徒六档分布（只统计、不推进虔诚度；非神/无宗教则无信徒）
            if (actor.religion != null)
            {
                var believers = Code.Realm.VanillaIntegration.CountBelievers(actor, false);
                if (believers.Total > 0)
                    DrawStatusRow("信徒六档", $"伪{believers.False}/泛{believers.Lay}/真{believers.Sincere}/虔{believers.Devout}/狂{believers.Zealot}/圣{believers.Saint}（共{believers.Total}）", Color.yellow);
                else
                    DrawStatusRow("信徒六档", "无信徒", Color.gray);
            }

            // ===== 怒气 / 瞬移冷却 =====
            float rage = Code.Combat.RageSystem.Current(actor, Time.realtimeSinceStartup);
            DrawStatusRow("Rage", $"{rage:F0}/100", rage >= 100f ? Color.red : new Color(1f, 0.65f, 0.2f));
            float shiftCd = Code.Realm.AbilityCodex.AbilityShift.RemainingCooldown(actor);
            DrawStatusRow("ShiftCD", shiftCd > 0f ? $"{shiftCd:F2}s" : "-", Color.gray);

            // ===== 代价账本（万物有价）=====
            if (Code.Realm.AbilityCodex.AbilityCostLedger.TryGetLedger(actor, out var ledger))
            {
                bool deep = ledger.TierFlesh >= 2 || ledger.TierMind >= 2 || ledger.TierSense >= 2;
                DrawStatusRow("CostLedger",
                    $"血 {ledger.DebtFlesh:F0}(档{ledger.TierFlesh})  心 {ledger.DebtMind:F0}(档{ledger.TierMind})  感 {ledger.DebtSense:F0}(档{ledger.TierSense})",
                    deep ? Color.red : Color.white);
            }

            // ===== 信仰 / 怒气 调试操作 =====
            GUILayout.Space(8f);
            GUILayout.Label("信仰 / 怒气调试", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("满虔诚", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetPiety(actor, 100f);
                SetStatus("Piety = 100");
            }
            if (GUILayout.Button("虔诚清零", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetPiety(actor, 0f);
                SetStatus("Piety = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("满怒气", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetRage(actor, 100f, Time.realtimeSinceStartup);
                SetStatus("Rage = 100");
            }
            if (GUILayout.Button("怒气清零", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetRage(actor, 0f, Time.realtimeSinceStartup);
                SetStatus("Rage = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("信仰 +1000", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.AddFaith(actor, 1000f);
                SetStatus("Faith +1000");
            }
            if (GUILayout.Button("信仰清零", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetFaith(actor, 0f);
                SetStatus("Faith = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清该单位领域光环", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Combat.Fx.DomainAuraFx.ClearForActor(actor); SetStatus("已清该单位领域光环"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 清单位光环异常: " + e.Message); }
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
                var result = RealmJudge.DoBreakthrough(actor);
                SetStatus("Breakthrough: " + result);
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_enlighten"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                var result = RealmJudge.DoEnlightenmentBreakthrough(actor);
                SetStatus("Enlighten: " + result);
            }
            GUILayout.EndHorizontal();

            // 1~13 全阶设档（每行 5 个；含 11/12/13 登神阶）。设阶后回读实际阶位，
            // 名额门禁/满员时会被回退旧境界，状态条据此反馈是否真的达成。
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
                        SetStatus(string.Format("设阶未达成（名额/门禁），当前 {0} {1}", actual, UILocalization.GetTierName(actual)));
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
                // v0.26.9：旧 gene_life_sublimation 已于 v0.26.0 作废（GetById 返回 null），
                // 改解锁现役「超能本源 α」——否则按钮只是往 ds_elem_unlocked 里塞一个死 id
                CultivationData.UnlockElement(actor, "gene_super_source");
                SetStatus(UILocalization.CurrentLanguage == "en" ? "Source gene unlocked" : "本源基因已解锁");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_export"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                ExportRawData(actor);
                SetStatus("Exported to log");
            }
            GUILayout.EndHorizontal();

            // ===== 归属状态（只读）=====
            GUILayout.Space(8f);
            DrawStatusRow("维度空间", CultivationData.IsInDimensionSpace(actor) ? "在空间内" : "-", Color.cyan);
            DrawStatusRow("圣所", CultivationData.IsSanctuaryActive(actor) ? "在圣所" : "-", Color.yellow);
            DrawStatusRow("神域", CultivationData.IsInDivineRealm(actor) ? "在神域" : "-", Color.magenta);

            // ===== 进阶 / 维度 / 教派 调试操作 =====
            GUILayout.Space(8f);
            GUILayout.Label("进阶 / 维度 / 教派", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("深度觉醒+100", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetEnlightenmentExp(actor, CultivationData.GetEnlightenmentExp(actor) + 100f);
                SetStatus("DeepAwaken +100");
            }
            if (GUILayout.Button("深度觉醒清零", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetEnlightenmentExp(actor, 0f);
                SetStatus("DeepAwaken = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("掌控清零", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetMastery(actor, 0f);
                SetStatus("Mastery = 0");
            }
            if (GUILayout.Button("失控临界99", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                CultivationData.SetTurbulence(actor, 99f);
                SetStatus("Turb = 99");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("纳入/移出维度", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    bool ok = Code.Dimension.DimensionRealmManager.ToggleDimension(actor);
                    SetStatus(ok ? "维度空间状态已切换" : "维度操作失败");
                }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 维度切换异常: " + e.Message); }
            }
            if (GUILayout.Button("维度升级", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    bool ok = Code.Dimension.DimensionRealmManager.UpgradeRealm(actor);
                    SetStatus(ok ? "维度已升级" : "维度升级失败（能量不足）");
                }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 维度升级异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("创立组织", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    var sect = Code.Sect.SectManager.FoundSect(actor, Code.Sect.SectManager.GenerateRandomSectName());
                    SetStatus(sect != null ? $"已创立组织: {sect.Name}" : "创教失败（需1阶以上且无教派）");
                }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 创立组织异常: " + e.Message); }
            }
            if (GUILayout.Button("移出修炼者表", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                AnnualTickManager.UnregisterCultivator(actor);
                SetStatus("已移出活跃修炼者表");
            }
            GUILayout.EndHorizontal();

            // ===== 特质 / 状态 / 装备 调试操作 =====
            GUILayout.Space(8f);
            GUILayout.Label("特质 / 状态 / 装备", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("赐不朽", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Traits.TraitManager.GrantImmortal(actor); SetStatus("已赐原生不朽特质"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 赐不朽异常: " + e.Message); }
            }
            if (GUILayout.Button("卸下副手武器", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Combat.OffhandWeaponSystem.ClearOffhand(actor); SetStatus("副手武器已卸下"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 卸副手异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清环境状态", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.HighTierFlight.ClearEnvironmentStatuses(actor); SetStatus("溺水/燃烧类环境状态已清"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 清环境状态异常: " + e.Message); }
            }
            if (GUILayout.Button("挂深度觉醒", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSStatusManager.AddDeepAwakening(actor); SetStatus("已挂深度觉醒状态"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 挂深度觉醒异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("挂能力失控", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSStatusManager.AddOutOfControl(actor); SetStatus("已挂能力失控状态"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 挂失控异常: " + e.Message); }
            }
            if (GUILayout.Button("挂虚空侵蚀", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSStatusManager.AddVoidCorruption(actor); SetStatus("已挂虚空侵蚀状态"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 挂虚空侵蚀异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("挂根基受损", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSStatusManager.AddFoundationDamaged(actor); SetStatus("已挂根基受损状态"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 挂根基受损异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            // ===== 临时变形（换原版单位外形，到期/还原回原 asset）=====
            GUILayout.Space(8f);
            GUILayout.Label("临时变形", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            DrawStatusRow("Morph", Code.Realm.Prototype.TemporaryMorph.IsMorphed(actor) ? "变身中" : "原形",
                Code.Realm.Prototype.TemporaryMorph.IsMorphed(actor) ? Color.magenta : Color.gray);

            GUILayout.BeginHorizontal();
            GUILayout.Label("单位ID", GUILayout.Width(56f));
            _morphAssetId = GUILayout.TextField(_morphAssetId, GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13)));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("变身", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    bool ok = Code.Realm.Prototype.TemporaryMorph.Morph(actor, _morphAssetId);
                    SetStatus(ok ? $"已变形为 {_morphAssetId}" : "变形失败（单位ID不存在或已是该形态）");
                }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 变身异常: " + e.Message); }
            }
            if (GUILayout.Button("还原原形", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.Prototype.TemporaryMorph.Revert(actor); SetStatus("已还原原形"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 还原异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();
        }

        // ============================================================
        //  Tab4: 全局数据
        // ============================================================

        // ============================================================
        //  辅助方法
        // ============================================================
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
            catch (Exception e) { DSDebug.Warning("FindActorNameById Error: " + e.Message); }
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
            catch (Exception e) { DSDebug.Warning("RefreshActorList Error: " + e.Message); }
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
            catch (Exception e) { DSDebug.Warning("UnlockAllGenes Error: " + e.Message); }
            return cnt;
        }

        private void ForceSetTier(Actor actor, int tier)
        {
            if (actor == null) return;
            try
            {
                // 设阶前先记是否凡人：SetRealmTier 写入后 IsAscended 即变 true，
                // 若事后再判断会漏掉补能量/觉醒登记。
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
            catch (Exception e) { DSDebug.Warning("ForceSetTier Error: " + e.Message); }
        }
        /// <summary>信徒六档档位名（中/英双语，按当前语言取；与单位窗信徒行同口径）。</summary>
        private static string DebugPietyTierName(Code.Realm.VanillaIntegration.BelieverTier tier)
        {
            bool isEnglish = UILocalization.CurrentLanguage == "en";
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
            GUILayout.Label(label, DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(11), FontStyle.Normal, true), GUILayout.MinWidth(160f), GUILayout.ExpandWidth(true));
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
            catch { }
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
            {
                DSDebug.Error($"ForceAwaken Error: {e.Message}");
            }
            return awakened;
        }

        private void SetStatus(string msg)
        {
            _statusMessage = msg;
            _statusTimer = 3f;
        }
    }
}
