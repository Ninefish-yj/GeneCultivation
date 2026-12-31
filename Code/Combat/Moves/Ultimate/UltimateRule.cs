using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    /// <summary>终极技准入未通过的原因码（纯枚举，供 UI 显示人话原因与无头单测共用）。</summary>
    public enum UltimateReason
    {
        /// <summary>准入通过，可施放。</summary>
        Ok = 0,
        /// <summary>施法单位不存在 / 已死亡。</summary>
        UnitInvalid,
        /// <summary>境界未达终极技门槛（11 阶）。</summary>
        RealmBelowGate,
        /// <summary>冷却尚未结束。</summary>
        OnCooldown,
        /// <summary>未持有可释放的超能条目，或该系别无终极技。</summary>
        NoEntry,
    }

    /// <summary>
    /// 终极技准入与选招纯规则（供施放入口与无头单测共用；不碰 Unity / Actor）。
    ///
    /// 口径说明：存档未规定终极技境界门槛、冷却与施放代价；2026-12-28 用户拍板维持「登神·真神 11 阶起、冷却 90s、无代价（不耗怒气）」
    /// 派生默认（集中在本类常量，可调）。准入只看：存活 + 11 阶 + 冷却就绪 + 持有可终极条目；不要求领域在场、不看血量、不读怒气。
    /// </summary>
    public static class UltimateRule
    {
        /// <summary>终极技境界门槛（阶）：11 阶登神·真神起（档 3）。</summary>
        public const int RealmGate = 11;

        /// <summary>终极技默认冷却（秒，派生默认值）。</summary>
        public const float DefaultCooldown = 90f;

        /// <summary>
        /// 准入判定（纯数据重载，调用方负责取活 / 境界 / 冷却状态）：
        /// 存活 + 境界达标 + 冷却已好 + 持有可释放的超能条目（终极技按其系别选招）。
        /// </summary>
        public static bool CanCast(bool pAlive, int pRealmTier, bool pCooldownReady, AbilityCodexEntry pIdentity)
        {
            return Evaluate(pAlive, pRealmTier, pCooldownReady, pIdentity) == UltimateReason.Ok;
        }

        /// <summary>
        /// 准入判定（返回原因码）：存活 + 境界达标 + 冷却已好 + 持有可释放的超能条目。
        /// 逐项短路，便于 UI 与单测区分「境界不足 / 冷却中 / 无可终极条目」。
        /// </summary>
        public static UltimateReason Evaluate(bool pAlive, int pRealmTier, bool pCooldownReady, AbilityCodexEntry pIdentity)
        {
            if (!pAlive) return UltimateReason.UnitInvalid;
            if (!MeetsRealmGate(pRealmTier)) return UltimateReason.RealmBelowGate;
            if (!pCooldownReady) return UltimateReason.OnCooldown;
            if (pIdentity == null || UltimateDb.MoveIdOf(pIdentity.Series) == null) return UltimateReason.NoEntry;
            return UltimateReason.Ok;
        }

        /// <summary>
        /// 冷却剩余秒数（纯规则）：上次施放时间 ≤ 0 视为冷却已好返回 0；
        /// 已过冷却返回 0；冷却中返回剩余整秒（调用方按需取整）。
        /// </summary>
        public static float RemainingCooldown(float pCooldown, float pLastCastAt, float pNow)
        {
            if (pCooldown <= 0f) return 0f;
            if (pLastCastAt <= 0f) return 0f;
            float left = pLastCastAt + pCooldown - pNow;
            return left > 0f ? left : 0f;
        }

        /// <summary>按施法者所持超能系别解析终极招 id；无该系终极技返回 null。</summary>
        public static string ResolveMoveId(AbilitySeries pSeries)
        {
            return UltimateDb.MoveIdOf(pSeries);
        }

        /// <summary>按施法者所持超能系别解析机制；无登记返回 null。</summary>
        public static UltimateMechanic Resolve(AbilitySeries pSeries)
        {
            return UltimateDb.OfSeries(pSeries);
        }

        /// <summary>境界是否达到终极技门槛。</summary>
        public static bool MeetsRealmGate(int pRealmTier) => pRealmTier >= RealmGate;
    }
}
