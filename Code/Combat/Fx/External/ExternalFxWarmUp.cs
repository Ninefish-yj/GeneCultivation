// ============================================================
// 文件: ExternalFxWarmUp.cs
// 归属: Code.Combat.Fx.External
// 职责: 进场预载——把"这张图上真会出现的超能帧书"排进 ExternalFxLibrary 的预载队列。
// 背景: v0.59.40 起 1188 条段规格不再全走程序化，改由 ExternalFxMatcher 匹配现有帧书；
//       若等到第一次施法才读盘，24 张 PNG 的主线程读取会在手机上砸出 30~100ms 卡顿。
//       这里在换世界时扫一遍存活单位的图鉴条目，把用得上的帧书提前排进队列
//       （每帧只装 1 套，见 ExternalFxLibrary.TickWarmUp）。
// 边界: 只读图鉴/规格表，不改任何战斗数据；扫描量与预载量都有硬上限。
// ============================================================
using System;
using System.Collections.Generic;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    internal static class ExternalFxWarmUp
    {
        /// <summary>最多扫多少个存活单位（一次性开销，别在大图上扫全量）。</summary>
        private const int MaxUnitsScan = 120;

        /// <summary>最多预载几本超能帧书（与领域帧书共享 8 套常驻预算，这里只占 3 本）。</summary>
        private const int MaxBooks = 3;

        private static readonly HashSet<string> _seen = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>换世界时调用：按当前存活单位的超能，排入最可能用到的帧书。</summary>
        internal static void QueueWorld()
        {
            try
            {
                _seen.Clear();
                if (World.world == null || World.world.units == null) return;
                var units = World.world.units.units_only_alive;
                if (units == null) return;

                int scanned = 0;
                for (int i = 0; i < units.Count && scanned < MaxUnitsScan && _seen.Count < MaxBooks; i++)
                {
                    Actor a = units[i];
                    if (a == null || !a.isAlive()) continue;
                    scanned++;

                    AbilityCodexEntry entry = AbilityCodexIdentity.Get(a);
                    if (entry == null) continue;

                    for (int stage = 1; stage <= 3 && _seen.Count < MaxBooks; stage++)
                    {
                        CodexStageFx fx = AbilityCodexFxSpecs.Of(entry.Id, stage);
                        if (fx == null) continue;
                        string id = string.IsNullOrEmpty(fx.FrameBook) ? ExternalFxMatcher.Resolve(fx, entry) : fx.FrameBook;
                        if (string.IsNullOrEmpty(id) || !_seen.Add(id)) continue;
                        ExternalFxLibrary.QueueWarmUp(id);
                    }
                }
                if (_seen.Count > 0)
                    Code.Core.DSDebug.Verbose("[特效预载] 已排队 " + _seen.Count + " 本超能帧书");
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[特效预载] " + e.Message);
            }
        }
    }
}
