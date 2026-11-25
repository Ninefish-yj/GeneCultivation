// ============================================================
// 文件: Code/Realm/OrphanKingdomService.cs
// 职责: 存量坏单位王国兜底修复（v0.59.44）
//   历史上调试面板曾直接把单位 kingdom 置空，存活单位留在世界里后，原版
//   prepareForMetaChecks 读 kingdom.wild、recalcActors 读 current_tile 链时
//   反复 NullReferenceException。源头已在 DebugPanel 修掉（#288）；本服务做
//   年度全图兜底，把旧档里王国为空的存活单位回退到种族对应的野生王国，
//   避免存量坏单位继续触发原版遍历崩溃。
// 说明: 只补王国归属，不改阵营敌对关系；tile 缺失的坏单位无法安全修复，
//       仅统计上报，不擅自杀单位。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;

namespace Code.Realm
{
    public static class OrphanKingdomService
    {
        /// <summary>年度扫描入口（由年度管线 StepTail 调用）。</summary>
        public static void OnAnnualTick()
        {
            if (World.world == null || World.world.units == null) return;

            List<Actor> list = World.world.units.getSimpleList();
            if (list == null || list.Count == 0) return;

            int fixedKingdom = 0;
            int orphanTile = 0;

            for (int i = 0; i < list.Count; i++)
            {
                Actor actor = list[i];
                if (actor == null || !actor.isAlive()) continue;

                // tile 链缺失：原版 recalcActors 会读 current_tile.region.island，
                // 这类单位来源未明，不擅自移除，只计数上报。
                if (actor.current_tile == null)
                {
                    orphanTile++;
                    continue;
                }

                if (actor.kingdom != null) continue;

                try
                {
                    if (actor.asset == null) continue;
                    var wild = World.world.kingdoms_wild.get(actor.asset.kingdom_id_wild);
                    if (wild != null)
                    {
                        actor.setKingdom(wild);
                        fixedKingdom++;
                    }
                }
                catch (Exception e)
                {
                    DSDebug.Verbose("[OrphanKingdom] 回退野生王国失败: " + e.Message);
                }
            }

            if (fixedKingdom > 0 || orphanTile > 0)
                DSDebug.Verbose($"[OrphanKingdom] 年度兜底: 回退野生王国 {fixedKingdom}，tile 缺失 {orphanTile}");
        }
    }
}
