namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能自进化（纯逻辑判定 + 单位写回）：
    /// 口径：每条超能永久独立，进化 = 同一超能自身「当前阶位 + 1」（原地升阶，不换条目、不改名）；
    /// 上限 = 该超能自身品质对应的封顶阶位（<see cref="AbilityQuality.CeilingTier"/>：F=1..SSS=9、九律=10、主宰=11）。
    /// 阶位逐单位持久化于 <see cref="AbilityCodexIdentity.KeyTier"/>；旧档缺键时回落条目初始阶位 Tier。
    /// 门槛/成功率沿用既有 realm/years/chance 表（按目标阶位取档；九律/主宰越过 9 阶后沿用第 9 档表值）。
    /// </summary>
    public static class AbilityCodexEvolution
    {
        private static readonly int[] MinRealm = { 0, 0, 3, 5, 7, 9, 11, 12, 13, 13 };
        private static readonly int[] MinYears = { 0, 0, 2, 5, 10, 20, 30, 45, 65, 90 };
        private static readonly float[] ChanceMul = { 0f, 0f, 1f, 0.6f, 0.35f, 0.15f, 0.06f, 0.025f, 0.01f, 0.004f };
        private const int TableMaxTier = 9;
        public const int MaxTier = AbilityQuality.MaxTier;

        public static int GetTier(Actor pActor)
        {
            if (pActor == null) return 0;
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            return entry == null ? 0 : AbilityCodexIdentity.GetTier(pActor);
        }

        public static int GetCeilingTier(Actor pActor)
        {
            AbilityCodexEntry entry = pActor != null ? AbilityCodexIdentity.Get(pActor) : null;
            if (entry == null) return 0;
            return AbilityQuality.CeilingTier(entry, AbilityCodexIdentity.GetQuality(pActor));
        }

        /// <summary>该单位这条超能是否还能自进化（当前阶位 &lt; 品质封顶）。</summary>
        public static bool CanEvolve(Actor pActor)
        {
            AbilityCodexEntry entry = pActor != null ? AbilityCodexIdentity.Get(pActor) : null;
            if (entry == null) return false;
            return AbilityQuality.RemainingSteps(entry, AbilityCodexIdentity.GetQuality(pActor),
                AbilityCodexIdentity.GetTier(pActor)) > 0;
        }

        /// <summary>旧名保留：按当前阶位给出其对应的品质名（1→F级 .. 9→SSS级，10→九律，11→主宰）。</summary>
        public static string TierName(int pTier)
        {
            return AbilityQuality.QualityName(AbilityQuality.GradeOfTier(pTier));
        }

        /// <summary>条目的自带品质名（走 proto_tier_1..9 / proto_quality_10..11 本地化，缺省回落中文 F级..SSS级/九律/主宰）。</summary>
        public static string QualityNameOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "—";
            string grade = AbilityQuality.GradeOf(pEntry);
            string key = AbilityQuality.LocalizationKey(grade);
            string raw = Code.UI.UILocalization.Get(key);
            if (string.IsNullOrEmpty(raw) || raw == key || raw.StartsWith("proto_tier_")) return AbilityQuality.QualityName(grade);
            return raw;
        }

        /// <summary>
        /// 尝试让单位持有的这条超能自进化：当前阶位 +1（原地升阶，条目与名称不变），上限=条目品质封顶。
        /// 成功后写回 ds_codex_tier，并登记 ds_codex_origin=evolved / ds_codex_evolve_count / ds_codex_awaken_year。
        /// </summary>
        public static bool TryEvolve(Actor pActor, out AbilityCodexEntry pResult)
        {
            pResult = null;
            AbilityCodexEntry current = AbilityCodexIdentity.Get(pActor);
            if (current == null) return false;

            string storedGrade = AbilityCodexIdentity.GetQuality(pActor);
            int currentTier = AbilityCodexIdentity.GetTier(pActor);
            int targetTier = AbilityQuality.NextTier(current, storedGrade, currentTier);
            if (targetTier <= 0) return false;
            int gateIndex = targetTier > TableMaxTier ? TableMaxTier : targetTier;

            // 品质联动：高品质门槛更优、成功率更高。
            string grade = AbilityQuality.GradeOf(current, storedGrade);
            float gateDiscount = AbilityQuality.GateDiscountFactor(grade);

            if (Code.Data.CultivationData.GetRealmTier(pActor) < MinRealm[gateIndex] * gateDiscount) return false;
            if (World.world != null && World.world.map_stats != null)
            {
                int years = World.world.map_stats.year - AbilityCodexIdentity.GetAwakenYear(pActor);
                if (years < MinYears[gateIndex] * gateDiscount) return false;
            }

            float chance = 0.015f * ChanceMul[gateIndex] * AbilityQuality.EvolutionChanceMul(current, storedGrade)
                * (1f + AbilityCodexIdentity.GetEvolveCount(pActor) * 0.15f);
            if (UnityEngine.Random.value > chance) return false;

            AbilityCodexIdentity.EnsureBase(pActor);
            AbilityCodexIdentity.SetTier(pActor, targetTier);
            AbilityCodexIdentity.RecordOrigin(pActor, true);
            pResult = current;
            Code.Core.DSDebug.Verbose("[GeneCultivation] " + pActor.getName() + " 超能自进化=" + current.Name
                + " " + currentTier + "→" + targetTier + "阶（" + AbilityCodexStages.StageOf(pActor) + "段："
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
                    AbilityCodexIdentity.EnsureTier(actor); // 旧档迁移：缺 ds_codex_tier 时按条目初始阶位补齐
                    if (Code.Data.CultivationData.GetRealmTier(actor) < 3) continue;
                    AbilityCodexEntry evolved;
                    TryEvolve(actor, out evolved);
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("AbilityCodexEvolutio", e); }
        }
    }
}