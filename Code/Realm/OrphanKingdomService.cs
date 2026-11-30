
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;

namespace Code.Realm
{
    public static class OrphanKingdomService
    {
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
