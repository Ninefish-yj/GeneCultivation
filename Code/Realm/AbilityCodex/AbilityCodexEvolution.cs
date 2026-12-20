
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

        /// <summary>旧名保留：按当前阶位给出其对应的品质名（1→F级 .. 9→SSS级）。</summary>
        public static string TierName(int pTier)
        {
            return AbilityQuality.QualityName(AbilityQuality.GradeOfTier(pTier));
        }

        /// <summary>条目的潜力品质名（走 proto_tier_1..9 本地化，缺省回落中文 F级..SSS级）。</summary>
        public static string QualityNameOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "—";
            string grade = AbilityQuality.GradeOf(pEntry, AbilityCodexDb.ByChain(pEntry.ChainKey));
            string key = AbilityQuality.LocalizationKey(grade);
            string raw = Code.UI.UILocalization.Get(key);
            if (string.IsNullOrEmpty(raw) || raw == key || raw.StartsWith("proto_tier_")) return AbilityQuality.QualityName(grade);
            return raw;
        }

        public static AbilityCodexEntry GetEvolveTarget(AbilityCodexEntry pEntry)
        {
            if (pEntry == null || pEntry.Tier >= MaxTier) return null;
            // 只认同传承链（ChainId）的 Tier+1，避免同系多链串链。
            return AbilityQuality.NextInChain(pEntry, AbilityCodexDb.ByChain(pEntry.ChainKey));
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

            // 潜力品质联动：不能越过链顶（潜力上限），高品质门槛更优、成功率更高。
            IReadOnlyList<AbilityCodexEntry> series = AbilityCodexDb.ByChain(current.ChainKey);
            int ceiling = AbilityQuality.CeilingTier(current, series);
            if (targetTier > ceiling) return false;
            string storedGrade = AbilityCodexIdentity.GetQuality(pActor);
            string grade = AbilityQuality.GradeOf(current, series, storedGrade);
            float gateDiscount = AbilityQuality.GateDiscountFactor(grade);

            if (Code.Data.CultivationData.GetRealmTier(pActor) < MinRealm[targetTier] * gateDiscount) return false;
            if (World.world != null && World.world.map_stats != null)
            {
                int years = World.world.map_stats.year - AbilityCodexIdentity.GetAwakenYear(pActor);
                if (years < MinYears[targetTier] * gateDiscount) return false;
            }

            float chance = 0.015f * ChanceMul[targetTier] * AbilityQuality.EvolutionChanceMul(current, series, storedGrade)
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
