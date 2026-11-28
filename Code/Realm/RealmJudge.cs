// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public enum BreakthroughResult
    {
        Success,
        Fail_Mastery,      // 能力掌控度不足（替代印记，符合现代超能体系）
        Fail_GeneGraph,    // 基因图谱未全部解锁（基因图谱晋升系统）
        Fail_Qi,           // 超能能量不足
        Fail_Turbulence,   // 失控指数过高
        Fail_Enlightenment,// 深度觉醒经验不足（高阶）
        Fail_Risk,         // 突破风险失败
        Fail_AscensionLocked, // 成神被锁：成神条件未满足（≥12个基因、失控<50、深度觉醒经验≥500000）
        Fail_GeneCollapse,    // 基因崩溃：突破失败时基因序列彻底崩溃，单位死亡
        Fail_LifetimeBanned,  // 终身禁赛：同阶挑战逃跑过，终身不能再突破
        Fail_TierCap,        // 配置阶位上限：超出设置的最高突破阶位
        AlreadyMax,
        Invalid
    }

    public static partial class RealmJudge
    {
        /// <summary>根据ID查找Actor</summary>
        private static Actor FindActorById(long id)
        {
            try
            {
                if (World.world == null || World.world.units == null) return null;
                foreach (Actor actor in World.world.units.units_only_alive)
                {
                    if (actor != null && actor.getID() == id) return actor;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] FindActorById 异常: " + dsEx.Message); }
            return null;
        }
        // ============================================================
        //  13阶超能能量门槛（对应文档8.1节）
        // ============================================================
        // v0.19.16 高难度曲线：每阶能量需求4~5倍增长（原2.5~3倍），
        // 13阶超神需50亿（原1000万）；上限=当前阶门槛×10，12阶上限1500亿≥13阶门槛500亿 ✓
        private static readonly float[] _qiThresholds =
        {
            0f, 100f, 500f, 2500f, 12000f, 60000f, 300000f,
            1500000f, 7000000f, 30000000f, 120000000f, 450000000f,
            1500000000f, 5000000000f
        };

        public static float GetQiThreshold(int tier)
        {
            if (tier < 0 || tier > 13) return float.MaxValue;
            return _qiThresholds[tier];
        }

        // ============================================================
        //  先驱者记录（v0.47.19：状态与逻辑迁到 PioneerRegistry，此处保留公开签名作为门面）
        // ============================================================
        public static void ClearPioneersInternal() { PioneerRegistry.Clear(); }
        public static void MarkLoadedFromSave() { PioneerRegistry.MarkLoadedFromSave(); }
        public static void SetPioneerInternal(int tier, string name) { PioneerRegistry.Set(tier, name); }
        public static Dictionary<int, string> GetAllPioneersInternal() { return PioneerRegistry.GetAll(); }
        public static void ResetPioneers() { PioneerRegistry.Reset(); }

        /// <summary>v0.40.6：虫族突破用紫色（WorldTip 的颜色参数 / 世界日志 color_special_1）</summary>
        private static string ZergColor(Actor actor)
        {
            try { return Code.Compat.ZergCompat.IsZerg(actor) ? "#b388ff" : null; }
            catch (System.Exception) { return null; }
        }

        /// <summary>是否是先驱并记录（门面 → PioneerRegistry.TryRecord）</summary>
        private static bool CheckAndRecordPioneer(Actor actor, int tier) { return PioneerRegistry.TryRecord(actor, tier); }

        /// <summary>重置先驱记录（新世界/读档时调用）</summary>

        /// <summary>跳阶首位突破通知：越级突破使用特殊文案</summary>
        /// <param name="actor">突破的单位</param>
        /// <param name="tier">突破到的境界</param>
        /// <param name="fromTier">突破前的境界</param>
        public static void OnSkipTierPioneer(Actor actor, int tier, int fromTier)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                if (tier <= 0 || tier > 13) return;
                if (tier - fromTier <= 1) return; // 不是跳阶

                // 跳阶同样触发对应境界的事件（天劫、异象、全局效果等），与正常突破一致
                RealmEvents.OnBreakthrough(actor, tier);

                // 检查是否是该境界的首位突破者
                bool isFirst = CheckAndRecordPioneer(actor, tier);

                string tierName = UILocalization.GetTierName(tier);
                string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());

                if (isFirst)
                {
                    // 跳阶首位突破：使用越级突破特殊文案
                    DSNotificationManager.NotifyInfo(
                        DSEventTexts.GetSkipPioneerFullTitle(actorName, tier, fromTier), ZergColor(actor));

                    // 收束合并进主记录：标题=越级描述（含单位名），描述=收束语（传入单位名字替换"他"）
                    string skipEpilogue = UILocalization.Get("Divine_" + tier + "_epilogue");
                    if (string.IsNullOrEmpty(skipEpilogue) || skipEpilogue == "Divine_" + tier + "_epilogue") skipEpilogue = null;
                    string formattedSkipEpilogue = skipEpilogue != null ? string.Format(skipEpilogue, actorName) : null;
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        DSEventTexts.GetSkipPioneerHistoryDesc(actorName, tier, tierName, fromTier),
                        formattedSkipEpilogue,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, tier, actor, true);

                    // 播放突破音乐（如果安装了God's Gramophone模组）

                    DSDebug.Verbose($"[GeneCultivation] {actorName} 跳阶首位突破：{fromTier}阶 -> {tier}阶{tierName}");
                }
                else
                {
                    // 非首位跳阶：11阶以上才弹通知，10阶及以下只记录历史不弹通知
                    if (tier >= 11)
                    {
                        DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("notify_breakthrough"), actorName, tier, tierName), ZergColor(actor));
                    }

                    string fromTierName = UILocalization.GetTierName(fromTier);
                    // 历史记录标题：单位名 突破到X阶 境界名
                    string skipHistoryTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, tier, tierName);
                    // 历史记录描述：越级说明 + 收束语（如果有）
                    string skipDesc = string.Format(UILocalization.Get("skip_breakthrough_history_desc"), fromTier, fromTierName);
                    string skipEpilogue = UILocalization.Get("Divine_" + tier + "_epilogue");
                    if (string.IsNullOrEmpty(skipEpilogue) || skipEpilogue == "Divine_" + tier + "_epilogue") skipEpilogue = null;
                    string skipHistoryDesc = skipDesc;
                    if (!string.IsNullOrEmpty(skipEpilogue))
                    {
                        string formattedSkipEpilogue = string.Format(skipEpilogue, actorName);
                        skipHistoryDesc += "\n" + formattedSkipEpilogue;
                    }
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        skipHistoryTitle,
                        skipHistoryDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, tier, actor, true);

                    DSDebug.Verbose($"[GeneCultivation] {actorName} 跳阶突破：{fromTier}阶 -> {tier}阶{tierName}");
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"跳阶突破通知失败: {e.Message}");
            }
        }

        /// <summary>获取先驱者记录文件路径</summary>

        // ============================================================
        //  动态超神纪元系统：哪个真神主宰纪元，纪元就是他的
        //  新真神降世挑战当前主宰胜者主宰纪元（纪元名动态变更）
        //  主宰陨落纪元更迭（纪元数+1，进入新纪元等待新主宰）
        // ============================================================

        /// <summary>纪元主宰信息</summary>
        public class EraDominator
        {
            public string Name;        // 主宰名字
            public string ActorId;     // 主宰ActorID
            public float Energy;       // 降世时超能能量（用于实力比较）
            public int ElementCount;   // 掌握基因数
            public long AscendTime;    // 降世时间（世界年）
            public int ElementGroup;   // 觉醒第二基因的染色体（决定纪元效果）
        }

        // ============================================================
        // 境界计数缓存（v0.47.22：实现迁到 RealmTierCounter，此处保留公开签名）
        // ============================================================
        public static int GetTierCount(int tier) { return RealmTierCounter.GetCount(tier); }
        public static void RebuildTierCountCache() { RealmTierCounter.Rebuild(); }
        public static void MarkTierCacheDirty() { RealmTierCounter.MarkDirty(); }
    }
}
