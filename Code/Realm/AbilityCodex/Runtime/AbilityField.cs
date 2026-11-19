// ============================================================
// 文件: AbilityField.cs
// 职责: 一个持续型超能力场（DoT/缓速/压制），由主系统按帧推进。
// ============================================================

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityField
    {
        internal readonly AbilityCastContext Ctx;
        internal readonly float Radius;
        internal readonly float TickEvery;
        internal float Remaining;
        internal float SinceTick;

        internal AbilityField(AbilityCastContext pCtx, float pRadius, float pDuration, float pTickEvery)
        {
            Ctx = pCtx;
            Radius = pRadius;
            Remaining = pDuration;
            TickEvery = pTickEvery > 0.05f ? pTickEvery : 0.05f;
        }
    }
}
