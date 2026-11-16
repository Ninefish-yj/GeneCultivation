// ============================================================
// 文件: AnnualTickManager.Types.cs
// 职责: 年度统计快照与 updateAge 补丁
// ============================================================

using System;
using Code;
using Code.UI;
using Code.Core;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;
using HarmonyLib;
using Code.Dimension;
using Code.Sect;
using Code.Combat.Fx;

namespace Code.Core
{

    /// <summary>修行统计快照</summary>
    public class CultivationStats
    {
        public int TotalCultivators;
        public int MortalRealm;
        public int CultivatorRealm;
        public int SanctuaryCount;
        public int Demigod;
        public int TrueGod;
        public float TotalTurbulence;
        public float AverageTurbulence;
    }

    /// <summary>
    /// Harmony Patch: Actor.updateAge Postfix
    /// 每个单位年龄增长时触发年度Tick（替代原来的getCurWorldTime/365帧检测）。
    /// getAge()每年+1，比世界时间换算更可靠。
    /// </summary>
    [HarmonyPatch(typeof(Actor), "updateAge")]
    public static class ActorUpdateAgePatch
    {
        private static int _patchCallCount = 0;
        private static int _patchExceptionCount = 0; // 异常限频，防止日志爆炸
        static void Postfix(object __instance)
        {
            try
            {
                // v0.47.4：只计次数——用于判断"每单位每年"的钩子在高倍速下到底被调了多少次
                PerfMeter.Count(PerfMeter.Section.AgeHook);
                _patchCallCount++;
                // 前10次调用输出日志，确认Patch生效
                if (_patchCallCount <= 10)
                {
                    DSDebug.Verbose($"[GeneCultivation] updateAge Patch触发 #{_patchCallCount}");
                }

                Actor actor = __instance as Actor;
                if (actor != null)
                {
                    // v0.47.6：热路径只入队（O(1)，无 getAge / custom_data 读取）；
                    // 判定与全局结算触发由 AnnualTickDriver 的 DrainAgeQueue 按预算消费。
                    AnnualTickManager.QueueAgeTick(actor);
                }
            }
            catch (System.Exception e)
            {
                // 静默失败，不影响游戏原生逻辑
                if (_patchExceptionCount < 20)
                {
                    _patchExceptionCount++;
                DSDebug.Warning("[GeneCultivation] updateAge Patch异常: " + e.Message);
                }
            }
        }
    }
}
