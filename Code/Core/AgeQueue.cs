// ============================================================
// 文件: Code/Core/AgeQueue.cs
// 职责: 单位年龄结算队列（去重集合 + 环形排空，带毫秒预算）。
// 说明: v0.47.23 从 AnnualTickManager 抽出；原类保留同名公开方法作为门面。
// ============================================================

using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Core
{
    public static class AgeQueue
    {
        private const int MaxAgeQueue = 8192;
        private static readonly HashSet<Actor> _ageQueueSet = new HashSet<Actor>();
        private static readonly List<Actor> _ageQueue = new List<Actor>(256);

        /// <summary>当前积压数量</summary>
        internal static int Count { get { return _ageQueue.Count; } }

        public static void QueueAgeTick(Actor actor)
        {
            if (actor == null) return;
            if (!_ageQueueSet.Add(actor)) return;
            if (_ageQueue.Count >= MaxAgeQueue)
            {
                // 极端倍速下积压：整批丢弃比无限增长安全（下一年的 updateAge 会再次入队）
                _ageQueue.Clear();
                _ageQueueSet.Clear();
                return;
            }
            _ageQueue.Add(actor);
        }

        /// <summary>按时间预算消费年龄事件（由 AnnualTickDriver 每帧调用）</summary>

        public static void DrainAgeQueue(float pMsBudget, int pMaxItems = 512)
        {
            if (_ageQueue.Count == 0) return;
            float start = Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(0.1f, pMsBudget) * 0.001f;
            int done = 0;
            while (_ageQueue.Count > 0 && done < pMaxItems)
            {
                if (done > 0 && Time.realtimeSinceStartup - start >= budgetSec) break;
                int last = _ageQueue.Count - 1;
                Actor actor = _ageQueue[last];
                _ageQueue.RemoveAt(last);
                _ageQueueSet.Remove(actor);
                done++;
                try { OnActorAgeUpdated(actor); }
                catch (Exception e) { DSDebug.Verbose("[GeneCultivation] 年龄事件处理异常: " + e.Message); }
            }
        }

        /// <summary>
        /// 年龄驱动的年度Tick入口（由Harmony Patch Actor.updateAge Postfix调用）。
        /// 每个单位年龄增长时触发，检查该单位是否过了一年。
        /// 禁令4：不在Update中遍历任何单位，全部结算由年龄事件驱动。
        /// 返回true表示触发了年度结算，false表示未触发。
        /// </summary>

        public static bool OnActorAgeUpdated(Actor actor)        {
            if (actor == null || !actor.isAlive()) return false;
            if (World.world == null) return false;

            // 获取当前年龄整数（getAge()返回游戏内年龄，每年+1）
            int ageNow = Mathf.FloorToInt((float)actor.getAge());
            if (ageNow < 1) return false; // 1岁以下不结算

            // 读取该单位上一次结算年份
            int ageLast = CultivationData.GetLastSettledYear(actor);
            if (ageLast == 0) ageLast = ageNow; // 首次触发，初始化

            if (ageNow <= ageLast) return false; // 年龄未增长，不结算

            // 全局年度结算（每年只执行一次：凡人觉醒、活跃超能者修炼/突破、灾变、维度投影；内部按世界年防重）
            // 注意：不再执行单位级结算，因为全局结算已对所有活跃超能者执行SettleSingleCultivator
            // 之前的重复结算导致每个超能者每年被结算两次，能量积累速度是预期的两倍
            AnnualTickManager.ExecuteGlobalAnnualSettlement();

            // 更新该单位的上一次结算年份（用于调试和追踪）
            CultivationData.SetLastSettledYear(actor, ageNow);
            return true;
        }

        /// <summary>重置年度检测状态（读档、新世界创建时调用）</summary>
    }
}
