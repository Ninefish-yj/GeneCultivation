
using System.Collections.Generic;
using Code.Combat.Fx;
using Code.Data;
using UnityEngine;

namespace Code.Realm
{
    /// <summary>
    /// 领域系统注册表（#443 #447）：旧受击驱动的常驻活跃集合、全局 Pulse 与两套常驻光环均已下线，
    /// 领域逻辑与视觉收敛到 <see cref="AbilityCodex.AbilityField"/> 实例（节拍见 DomainFieldPulse）。
    /// 本类仅保留：压制判定算法、按境界分级的半径纯函数、地形法则清场入口。
    /// </summary>
    public static class DSDomainSystem
    {
        public const float PulseIntervalSeconds = 2.5f;
        public const int BaseRadiusTiles = 12;

        private static readonly HashSet<long> s_seen = new HashSet<long>();

        public static void ClearActive()
        {
            DomainTerrainLaw.Clear();
        }

        public static bool IsSuppressed(Actor caster)
        {
            if (caster == null || World.world == null) return false;

            int casterTier = CultivationData.GetRealmTier(caster);
            if (casterTier < 6) return true;

            int radius = GetRadiusTiles(caster);
            WorldTile center = World.world.GetTileSimple((int)caster.current_position.x, (int)caster.current_position.y);
            if (center == null) return false;

            int chunkScan = (radius + 15) / 16 + 1;
            var list = Code.Core.WorldQuery.SnapshotNearby(center, chunkScan, radius, false);
            if (list == null) return false;

            long casterId = caster.getID();
            s_seen.Clear();

            foreach (Actor u in list)
            {
                if (u == null || !u.isAlive()) continue;
                long uid = u.getID();
                if (uid == casterId) continue;
                if (!s_seen.Add(uid)) continue;

                try
                {
                    if (!(caster.kingdom?.isEnemy(u.kingdom) ?? true)) continue;
                }
                catch { continue; }

                int uTier = CultivationData.GetRealmTier(u);
                if (uTier >= casterTier) return true;
            }
            return false;
        }

        public static int GetRadiusTiles(Actor caster)
        {
            if (caster == null) return BaseRadiusTiles;
            int tier = CultivationData.GetRealmTier(caster);
            int radius = BaseRadiusTiles;

            if (tier >= 9) radius += 5;
            if (tier >= 11) radius += 5;
            if (tier >= 12) radius += 5;
            if (tier >= 13) radius += 10;

            return radius;
        }

        /// <summary>
        /// 移动锁判定（#443 #446，口径收敛于 #496）：只有真正展开的领域（<see cref="AbilityField.DomainVisual"/>）
        /// 才参与移动锁与视觉；普通 Field 招式（范围持续场域）不再锁步、不再铺领域法阵。
        /// </summary>
        public static bool IsMoveLocked(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive() || World.world == null) return false;

            var fields = AbilityCodex.AbilitySystemManager.FieldsView;
            if (fields == null || fields.Count == 0) return false;

            Vector2 pos = pActor.current_position;
            for (int i = 0; i < fields.Count; i++)
            {
                AbilityCodex.AbilityField field = fields[i];
                if (field == null || field.Ctx == null || !field.DomainVisual) continue;

                Actor owner = field.Ctx.Caster;
                if (owner == null || owner == pActor || !owner.isAlive()) continue;
                if (CultivationData.GetRealmTier(owner) < 8) continue;

                string el = ElementTraceFx.PrimaryElement(owner);
                float chance;
                if (el == "metal") chance = 0.60f;
                else if (el == "spirit") chance = 0.45f;
                else if (el == "space") chance = 0.35f;
                else continue;

                bool hostile;
                try { hostile = owner.kingdom == null || pActor.kingdom == null || owner.kingdom.isEnemy(pActor.kingdom); }
                catch { hostile = true; }
                if (!hostile) continue;

                float radius = field.Radius;
                if ((owner.current_position - pos).sqrMagnitude > radius * radius) continue;
                if (UnityEngine.Random.value < chance) return true;
            }
            return false;
        }
    }
}
