// ============================================================
// 图鉴超能进化：同系内由低阶向高阶晋升（1→9 阶，F~SSS）。
// v0.50.0 起取代旧 PrototypeEvolution 的分类进化链。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexEvolution
    {
        private static readonly int[] MinRealm = { 0, 0, 3, 5, 7, 9, 11, 12, 13, 13 };
        private static readonly int[] MinYears = { 0, 0, 2, 5, 10, 20, 30, 45, 65, 90 };
        private static readonly float[] ChanceMul = { 0f, 0f, 1f, 0.6f, 0.35f, 0.15f, 0.06f, 0.025f, 0.01f, 0.004f };
        public const int MaxTier = 9;

        public static int GetTier(Actor pActor)
        {
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            return entry == null ? 0 : entry.Tier;
        }

        public static string TierName(int pTier)
        {
            switch (pTier)
            {
                case 1: return "F级";
                case 2: return "E级";
                case 3: return "D级";
                case 4: return "C级";
                case 5: return "B级";
                case 6: return "A级";
                case 7: return "S级";
                case 8: return "SS级";
                case 9: return "SSS级";
                default: return "—";
            }
        }

        /// <summary>同系下一条阶位 +1 的图鉴条目；已满阶返回 null。</summary>
        public static AbilityCodexEntry GetEvolveTarget(AbilityCodexEntry pEntry)
        {
            if (pEntry == null || pEntry.Tier >= MaxTier) return null;
            IReadOnlyList<AbilityCodexEntry> series = AbilityCodexDb.BySeries(pEntry.Series);
            for (int i = 0; i < series.Count; i++)
            {
                AbilityCodexEntry candidate = series[i];
                if (candidate != null && candidate.Tier == pEntry.Tier + 1) return candidate;
            }
            return null;
        }

        public static bool TryEvolve(Actor pActor, out AbilityCodexEntry pResult)
        {
            pResult = null;
            AbilityCodexEntry current = AbilityCodexIdentity.Get(pActor);
            if (current == null) return false;

            int targetTier = current.Tier + 1;
            if (targetTier > MaxTier) return false;

            AbilityCodexEntry target = GetEvolveTarget(current);
            if (target == null) return false;

            if (Code.Data.CultivationData.GetRealmTier(pActor) < MinRealm[targetTier]) return false;
            if (World.world != null && World.world.map_stats != null)
            {
                int years = World.world.map_stats.year - AbilityCodexIdentity.GetAwakenYear(pActor);
                if (years < MinYears[targetTier]) return false;
            }

            float chance = 0.015f * ChanceMul[targetTier]
                * (1f + AbilityCodexIdentity.GetEvolveCount(pActor) * 0.15f);
            if (UnityEngine.Random.value > chance) return false;

            AbilityCodexIdentity.EnsureBase(pActor);
            AbilityCodexIdentity.Set(pActor, target);
            AbilityCodexIdentity.RecordOrigin(pActor, true);
            pResult = target;
            Code.Core.DSDebug.Verbose("[GeneCultivation] " + pActor.getName() + " 超能进化=" + current.Name
                + " → " + target.Name + "（" + AbilityCodexStages.StageOf(pActor) + "段："
                + AbilityCodexStages.NameOf(pActor) + "）");
            return true;
        }

        /// <summary>年度扫掠：只做概率判定与身份替换，不参与特效与战斗结算。</summary>
        public static void AnnualSweep()
        {
            try
            {
                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;

                int limit = UnityEngine.Mathf.Min(alive.Count, 20000);
                for (int i = 0; i < limit; i++)
                {
                    Actor actor = alive[i];
                    if (actor == null || !actor.isAlive()) continue;
                    if (!AbilityCodexIdentity.Has(actor)) continue;
                    if (Code.Data.CultivationData.GetRealmTier(actor) < 3) continue;
                    AbilityCodexEntry evolved;
                    TryEvolve(actor, out evolved);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[GeneCultivation] 超能进化扫掠异常: " + e.Message); }
        }
    }
}
