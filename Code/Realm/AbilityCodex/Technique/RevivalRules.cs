namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 还魂 / 尸变两条死亡系归档条目的纯判定规则（无 Unity / Actor 依赖，可无头单测）。
    ///
    /// 条目本体尚未入册（见 <see cref="SummonIntent"/> 名册），规则先行：将来专属系统接线时直接复用
    /// 新鲜度窗口与尸傀强度档判定，不在规则里直接操作 Actor。
    /// </summary>
    public static class RevivalRules
    {
        /// <summary>还魂新鲜度窗口（秒）：超过窗口的死者只是回光返照都做不到。</summary>
        public const float DefaultRevivalWindowSeconds = 60f;

        /// <summary>尸傀役使新鲜度窗口（秒）：尸体腐烂出窗口后不能役使。</summary>
        public const float DefaultCorpseWindowSeconds = 120f;

        /// <summary>
        /// 还魂资格：死者在新鲜度窗口内才短暂还魂；时间非法 / 已出窗口一律 false。
        /// 不做复活落地，只给资格判定。
        /// </summary>
        public static bool CanRevive(float pSecondsSinceDeath, float pWindowSeconds = DefaultRevivalWindowSeconds)
        {
            if (IsInvalid(pSecondsSinceDeath)) return false;
            if (IsInvalidWindow(pWindowSeconds)) return false;
            return pSecondsSinceDeath <= pWindowSeconds;
        }

        /// <summary>尸傀役使资格：尸体在役使窗口内才可被尸变驱使。</summary>
        public static bool CanRaiseCorpse(float pSecondsSinceDeath, float pWindowSeconds = DefaultCorpseWindowSeconds)
        {
            if (IsInvalid(pSecondsSinceDeath)) return false;
            if (IsInvalidWindow(pWindowSeconds)) return false;
            return pSecondsSinceDeath <= pWindowSeconds;
        }

        /// <summary>
        /// 尸傀新鲜度强度档：0 = 不能役使；1 = 衰弱尸傀（腐烂过半）；2 = 新鲜尸傀。
        /// 时间非法按 0 处理。
        /// </summary>
        public static int CorpseFreshnessTier(float pSecondsSinceDeath, float pWindowSeconds = DefaultCorpseWindowSeconds)
        {
            if (IsInvalid(pSecondsSinceDeath)) return 0;
            if (IsInvalidWindow(pWindowSeconds)) return 0;
            if (pSecondsSinceDeath >= pWindowSeconds) return 0;
            float ratio = 1f - pSecondsSinceDeath / pWindowSeconds;
            return ratio > 0.66f ? 2 : 1;
        }

        private static bool IsInvalid(float pValue)
        {
            return float.IsNaN(pValue) || float.IsInfinity(pValue) || pValue < 0f;
        }

        private static bool IsInvalidWindow(float pWindow)
        {
            return float.IsNaN(pWindow) || float.IsInfinity(pWindow) || pWindow <= 0f;
        }
    }
}
