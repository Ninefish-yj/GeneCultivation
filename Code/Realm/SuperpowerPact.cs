
using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm.Genome;
using Code.Realm.Prototype;
using UnityEngine;

namespace Code.Realm
{
    public static class SuperpowerPact
    {
        private static readonly int[] Fib = { 0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55, 89, 144, 233, 377, 610 };

        public const int MaxTier = 13;

        public static int FibAt(int n)
        {
            if (n < 1) return 0;
            if (n >= Fib.Length) return Fib[Fib.Length - 1];
            return Fib[n];
        }

        public static int GetQualityMultiplier(Actor actor)
        {
            try
            {
                var entry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(actor);
                if (entry == null) return 1;
                // 战力乘区按该单位这条超能的「当前阶位」（自进化原地 +1 后随单位持久化）；品质只影响成长斜率与封顶，不直接放大当前战力。
                int tier = Code.Realm.AbilityCodex.AbilityCodexIdentity.GetTier(actor);
                return Mathf.Clamp(tier, Code.Realm.AbilityCodex.AbilityQuality.MinTier, Code.Realm.AbilityCodex.AbilityQuality.MaxTier);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("SuperpowerPact", __safeEx); return 1; }
        }

        public static int GetLocusTotal(Actor actor)
        {
            try
            {
                var chromosomes = GenomeData.GetChromosomes(actor);
                if (chromosomes == null) return 0;
                int total = 0;
                for (int c = 0; c < chromosomes.Count; c++)
                {
                    var chrom = chromosomes[c];
                    if (chrom == null || chrom.Loci == null) continue;
                    for (int i = 0; i < chrom.Loci.Count; i++)
                    {
                        var slot = chrom.Loci[i];
                        if (slot.IsEmpty) continue;
                        total += 1;
                    }
                }
                return total;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("SuperpowerPact", __safeEx); return 0; }
        }

        public static int GetPower(Actor actor)
        {
            if (actor == null) return 0;
            return GetLocusTotal(actor) * GetQualityMultiplier(actor);
        }

        public static int GetPowerTier(int power)
        {
            for (int n = MaxTier; n >= 1; n--)
            {
                if (power >= FibAt(n)) return n;
            }
            return 0;
        }

        public static int GetControlRequirement(int tier)
        {
            if (tier <= 1) return 0;
            return FibAt(Mathf.Min(tier + 2, Fib.Length - 1));
        }

        public static float GetControl(Actor actor)
        {
            try { return CultivationData.GetPactControl(actor); } catch (System.Exception __safeEx) { Code.Core.Safe.Report("SuperpowerPact", __safeEx); return 0f; }
        }

        public static void AddControl(Actor actor, float amount)
        {
            Code.Core.Safe.Run("SuperpowerPact", () => { CultivationData.AddPactControl(actor, amount); });
        }

        public static bool CheckGate(Actor actor, int targetTier)
        {
            if (actor == null) return false;
            int need = GetControlRequirement(targetTier);
            if (need <= 0) return true;
            return GetControl(actor) >= need;
        }

        public static void SettleAnnual(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                float c = GetControl(actor);
                float gain = 1f + 0.5f * Mathf.Log(1f + Mathf.Max(0f, c));
                AddControl(actor, gain);

                int tier = CultivationData.GetRealmTier(actor);
                int need = GetControlRequirement(tier);
                float gap = need - GetControl(actor);
                if (gap > 1f)
                {
                    int amount = Mathf.Max(1, Mathf.CeilToInt(gap * 0.5f));
                    EnergyTurbulenceCalculator.AddExternalTurbulence(actor, amount);
                    DSDebug.Verbose("[GeneCultivation] 超能协定失衡 " + actor.getName() +
                        " tier=" + tier + " C=" + GetControl(actor).ToString("F1") +
                        " need=" + need + " → 失控+" + amount);
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("SuperpowerPact", e); }
        }

        public static string Describe(Actor actor)
        {
            if (actor == null) return "pact: null";
            int tier = CultivationData.GetRealmTier(actor);
            int power = GetPower(actor);
            return "pact tier=" + tier + " P=" + power + " bucket=" + GetPowerTier(power) +
                   " C=" + GetControl(actor).ToString("F1") + " need=" + GetControlRequirement(tier) +
                   " q=" + GetQualityMultiplier(actor) + " loci=" + GetLocusTotal(actor);
        }
    }
}
