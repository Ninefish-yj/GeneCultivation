using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 境界阶位到演出色：低阶素白，往上依次发青、紫、幽蓝，十三阶转金。
    /// 招式与平A共用一套配色，避免各处自定色阶。
    /// </summary>
    internal static class TierTint
    {
        internal static Color Of(int tier)
        {
            if (tier >= 13) return new Color(1f, 0.85f, 0.25f);
            if (tier >= 11) return new Color(0.75f, 0.9f, 1f);
            if (tier >= 9) return new Color(0.85f, 0.7f, 1f);
            if (tier >= 6) return new Color(0.55f, 0.8f, 1f);
            return new Color(1f, 1f, 1f);
        }
    }
}
