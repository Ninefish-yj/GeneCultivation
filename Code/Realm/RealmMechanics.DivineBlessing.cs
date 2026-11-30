// ============================================================
// 文件: RealmMechanics.DivineBlessing.cs
// 职责: 神赐祝福——授予、查询、神名存储与清理
// ============================================================

using System;
using System.Collections.Generic;
using Code.UI;
using Code.Core;
using Code.Data;
using UnityEngine;
using ai;

namespace Code.Realm
{
    public static partial class RealmMechanics
    {
        // ============================================================
        //  神眷系统（13阶 超神级）
        // ============================================================

        /// <summary>神眷者数据记录</summary>
        private class DivineBlessingRecord
        {
            public long BlessedId;     // 神眷者单位ID
            public long GodId;         // 赐予神眷的真神ID
            public float GrantedTime;  // 赐予时间
        }

        /// <summary>活跃神眷者列表</summary>
        private static readonly List<DivineBlessingRecord> _divineBlessings = new List<DivineBlessingRecord>();

        /// <summary>全局神眷者上限（避免神眷泛滥）</summary>
        private const int MAX_DIVINE_BLESSINGS = 5;

        /// <summary>
        /// 13阶超神级：赐予神眷
        /// 指定一个单位获得"神眷者"状态：全属性+30%（strong/fast/genius/blessed），不朽。
        /// 可通过调试面板或单位窗口调用。
        /// </summary>
        public static bool GrantDivineBlessing(Actor god, Actor target)
        {
            if (god == null || !god.isAlive()) return false;
            if (target == null || !target.isAlive()) return false;

            int godTier = CultivationData.GetRealmTier(god);
            if (godTier < 13)
            {
                DSDebug.Warning($"[GeneCultivation] 神眷赐予失败：{god.getName()} 不是真神（需要13阶）");
                return false;
            }

            try
            {
                // 检查目标是否已是神眷者
                if (IsDivineBlessed(target))
                {
                    DSDebug.Verbose($"[GeneCultivation] {target.getName()} 已经是神眷者");
                    return false;
                }

                // 检查全局神眷上限
                if (_divineBlessings.Count >= MAX_DIVINE_BLESSINGS)
                {
                    DSNotificationManager.NotifyWarning(string.Format(UILocalization.Get("divine_blessing_full"), MAX_DIVINE_BLESSINGS));
                    return false;
                }

                // 赐予神眷特质（全属性+30%的近似体现）
                if (!target.hasTrait("strong")) target.addTrait("strong", false);
                if (!target.hasTrait("fast")) target.addTrait("fast", false);
                if (!target.hasTrait("genius")) try { target.addTrait("genius", false); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] GrantDivineBlessing 异常: " + dsEx.Message); }
                if (!target.hasTrait("blessed")) target.addTrait("blessed", false);
                if (!target.hasTrait("immortal")) target.addTrait("immortal", false);

                // 标记神眷状态
                CultivationData.SetCooldown(target, "divine_blessed", 1);

                // v0.18.31 持久化所属神（供神眷者单位窗显示"所属神"；神名优先）
                try
                {
                    string godName = GetStoredDivineName(god);
                    if (string.IsNullOrEmpty(godName)) godName = god.getName();
                    CultivationData.EnsureCustomDataInitialized(target);
                    ActorDataAccessor.GetData(target).custom_data_string["divine_blessed_by"] = godName;
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 神眷归属记录异常: " + dsEx.Message); }

                // 记录
                var record = new DivineBlessingRecord
                {
                    BlessedId = target.getID(),
                    GodId = god.getID(),
                    GrantedTime = World.world != null ? (float)World.world.getCurWorldTime() : 0f
                };
                _divineBlessings.Add(record);

                // 全局通知 + 历史记录（宏大叙事+个人史诗风格）
                // 2026-11-29：屏幕与纪事统一用同一标题，避免回看面板出现「神眷链接 / 神眷赐下」两种叫法
                DSNotificationManager.NotifyMajor(UILocalization.Get("divine_blessing_link_title"), string.Format(UILocalization.Get("realm_divine_blessing_link"), Code.Realm.TitleSuffixManager.GetBaseName(god), Code.Realm.TitleSuffixManager.GetBaseName(target)));
                DSEventManager.RecordEvent(
                    DSEventType.Divine,
                    UILocalization.Get("divine_blessing_link_title"),
                    string.Format(UILocalization.Get("realm_divine_blessing_grant"), Code.Realm.TitleSuffixManager.GetBaseName(god), Code.Realm.TitleSuffixManager.GetBaseName(target)),
                    Code.Realm.TitleSuffixManager.GetBaseName(target),
                    target.getID(), 0, target, true);

                DSDebug.Verbose($"[GeneCultivation] {god.getName()} 赐予 {target.getName()} 神眷！");
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 神眷赐予异常: {e.Message}");
                return false;
            }
        }

        /// <summary>检查单位是否为神眷者</summary>
        public static bool IsDivineBlessed(Actor actor)
        {
            if (actor == null) return false;
            return CultivationData.GetCooldown(actor, "divine_blessed") > 0;
        }

        /// <summary>读取单位已存的神名（v0.18.41 神位制：东方名+西方名一一对应；v0.18.45 起同一语言内同时显示东西双名"东 · 西"；旧档单键自动兼容）</summary>
        public static string GetStoredDivineName(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return "";
                string east, west;
                data.custom_data_string.TryGetValue("divine_name", out east);
                data.custom_data_string.TryGetValue("divine_name_west", out west);
                if (string.IsNullOrEmpty(east) && string.IsNullOrEmpty(west)) return "";
                if (string.IsNullOrEmpty(east)) return west;
                if (string.IsNullOrEmpty(west)) return east;
                return east + " · " + west;
            }
            catch { return ""; }
        }

        /// <summary>读取单位已存神名的本地化单名（v0.26.83：文本/称号场景按游戏语言只显示一侧——中文显示东名、英文显示西名；面板双名显示仍用 GetStoredDivineName）</summary>
        public static string GetLocalizedDivineName(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return "";
                string east, west;
                data.custom_data_string.TryGetValue("divine_name", out east);
                data.custom_data_string.TryGetValue("divine_name_west", out west);
                bool en = Code.UI.UILocalization.CurrentLanguage == "en";
                string preferred = en ? west : east;
                string fallback = en ? east : west;
                if (!string.IsNullOrEmpty(preferred)) return preferred;
                return fallback ?? "";
            }
            catch { return ""; }
        }

        /// <summary>读取单位已存神名的完整对（东名+西名，供展示与兼容；无则空串）（v0.18.41）</summary>
        public static void GetStoredDivineNamePair(Actor actor, out string east, out string west)
        {
            east = west = "";
            try
            {
                if (actor == null) return;
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return;
                data.custom_data_string.TryGetValue("divine_name", out east);
                data.custom_data_string.TryGetValue("divine_name_west", out west);
            }
            catch { }
        }

        /// <summary>读取神眷者所属神（神名；旧存档未记录则空串）（v0.18.31）</summary>
        public static string GetBlessedByGod(Actor actor)
        {
            try
            {
                if (actor == null || !IsDivineBlessed(actor)) return "";
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return "";
                string god;
                if (data.custom_data_string.TryGetValue("divine_blessed_by", out god)) return god ?? "";
                return "";
            }
            catch { return ""; }
        }

        /// <summary>
        /// 年度清理：检查神眷者是否存活，死亡则移除记录
        /// </summary>
        public static void CleanupDivineBlessings()
        {
            if (_divineBlessings.Count == 0) return;

            try
            {
                _divineBlessings.RemoveAll(record =>
                {
                    Actor blessed = SystemManagerExtensions.FindActorById(record.BlessedId);
                    return blessed == null || !blessed.isAlive();
                });
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 神眷清理异常: {e.Message}");
            }
        }

    }
}
