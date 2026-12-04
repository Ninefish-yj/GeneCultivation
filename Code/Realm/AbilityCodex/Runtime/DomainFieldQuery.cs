
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 领域场域界内扫描门面（#443 地基）：统一按 Field 当前锚点 + 半径收集敌对存活单位，
    /// 供驻留节拍、移动锁判定、视觉遍历共用，避免各处各自扫描、口径漂移。
    /// </summary>
    internal static class DomainFieldQuery
    {
        private static readonly List<Actor> s_buf = new List<Actor>();

        /// <summary>收集当前界内敌对存活单位；返回门面复用缓冲，调用方不得跨节拍持有。</summary>
        internal static List<Actor> EnumerateEnemies(AbilityField pField)
        {
            s_buf.Clear();
            FillEnemies(pField, s_buf);
            return s_buf;
        }

        /// <summary>收集当前界内敌对存活单位，结果写入调用方缓冲（清空后填充）。</summary>
        internal static void EnumerateEnemies(AbilityField pField, List<Actor> pBuf)
        {
            if (pBuf == null) return;
            pBuf.Clear();
            FillEnemies(pField, pBuf);
        }

        private static void FillEnemies(AbilityField pField, List<Actor> pBuf)
        {
            if (pField == null || pField.Ctx == null || pField.Ctx.Caster == null || World.world == null) return;
            Actor caster = pField.Ctx.Caster;
            Vector2 center = pField.CurrentAnchor();
            float radius = pField.Radius;
            if (radius <= 0f) return;

            WorldTile tile = World.world.GetTileSimple((int)center.x, (int)center.y);
            if (tile == null) return;

            int chunkScan = ((int)radius + 15) / 16 + 1;
            var nearby = WorldQuery.SnapshotNearby(tile, chunkScan, radius + 5f, false);
            if (nearby == null) return;

            long casterId = caster.getID();
            foreach (Actor u in nearby)
            {
                if (u == null || !u.isAlive() || ActorDataAccessor.GetData(u) == null) continue;
                if (u.getID() == casterId) continue;
                if (!IsEnemy(caster, u)) continue;
                if ((u.current_position - center).sqrMagnitude > radius * radius) continue;
                pBuf.Add(u);
            }
        }

        private static bool IsEnemy(Actor a, Actor b)
        {
            if (a == null || b == null) return false;
            if (a.kingdom != null && b.kingdom != null) return a.kingdom.isEnemy(b.kingdom);
            if (a.kingdom == null && b.kingdom == null) return false;
            return true;
        }
    }
}
