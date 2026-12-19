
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

        /// <summary>旧名保留：按当前阶位给出其对应的潜力品级名（1→F级 .. 9→SSS级）。</summary>
        public static string TierName(int pTier)
        {
            return AbilityQuality.QualityName(AbilityQuality.GradeOfTier(pTier));
        }

        /// <summary>条目的潜力品质名（走 proto_tier_1..9 本地化，缺省回落中文 F级..SSS级）。</summary>
        public static string QualityNameOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "—";
            string grade = AbilityQuality.GradeOf(pEntry, AbilityCodexDb.BySeries(pEntry.Series));
            string raw = Code.UI.UILocalization.Get(AbilityQuality.LocalizationKey(grade));
            if (string.IsNullOrEmpty(raw) || raw.StartsWith("proto_tier_")) return AbilityQuality.QualityName(grade);
            return raw;
        }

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

            // 潜力品质联动：不能越过链顶（潜力上限），高品级门槛更优、成功率更高。
            IReadOnlyList<AbilityCodexEntry> series = AbilityCodexDb.BySeries(current.Series);
            int ceiling = AbilityQuality.CeilingTier(current, series);
            if (targetTier > ceiling) return false;
            string grade = AbilityQuality.GradeOf(current, series);
            float gateDiscount = AbilityQuality.GateDiscountFactor(grade);

            if (Code.Data.CultivationData.GetRealmTier(pActor) < MinRealm[targetTier] * gateDiscount) return false;
            if (World.world != null && World.world.map_stats != null)
            {
                int years = World.world.map_stats.year - AbilityCodexIdentity.GetAwakenYear(pActor);
                if (years < MinYears[targetTier] * gateDiscount) return false;
            }

            float chance = 0.015f * ChanceMul[targetTier] * AbilityQuality.EvolutionChanceMul(current, series)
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
            catch (System.Exception e) { Code.Core.Safe.Report("AbilityCodexEvolutio", e); }
        }
    }
}
