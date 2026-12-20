using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 余烬不熄（4 条）：yujin / maihui / bohui / shijin。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；KS 带侧移 Side（正 = 施法方向逆时针 90°）。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 GuardAt/HitAt/SweepStart 等常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddYujin(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 余烬折壳：侧身举板缩身蓄势(0.16 GuardAt) → 受击后仰压扁(0.24 HitAt) →
            // 弹开分壳拉伸前探(0.36 SplitEnd) → 缓冲回稳(0.55) → 松手回弹(0.80) → 复位。
            Put(d, "tq_yujin", 1.10f,
                Rest(0f, PostureEase.Linear),
                K(0.16f, -10f, 1.10f, 0.88f, -0.08f, 0f, PostureEase.OutQuad),
                K(0.24f, -16f, 1.13f, 0.84f, -0.12f, 0f, PostureEase.OutQuad),
                K(0.36f, 8f, 0.94f, 1.08f, 0.14f, 0f, PostureEase.OutCubic),
                K(0.55f, 4f, 0.97f, 1.04f, 0.08f, 0f, PostureEase.Linear),
                K(0.80f, -2f, 1.02f, 0.99f, 0.02f, 0f, PostureEase.OutBack),
                Rest(1.05f, PostureEase.InOut));

            // 埋灰：微抬引势(0.30 小腾空) → 灰落埋身沉蹲压扁(0.70 FallEnd) →
            // 半埋定帧(1.10 ShellEnd) → 回弹起身(1.50) → 复位。
            Put(d, "tq_maihui", 2.0f,
                Rest(0f, PostureEase.Linear),
                K(0.30f, -6f, 1.06f, 0.92f, -0.04f, 0.06f, PostureEase.OutQuad),
                K(0.70f, -8f, 1.14f, 0.82f, -0.06f, 0f, PostureEase.OutQuad),
                K(1.10f, -6f, 1.10f, 0.86f, -0.04f, 0f, PostureEase.InOut),
                K(1.50f, -2f, 1.03f, 0.96f, 0.02f, 0f, PostureEase.OutBack),
                Rest(1.85f, PostureEase.InOut));

            // 拨灰：俯身手落左侧地皮(0.12 SweepStart，Side 负) → 贴地横扫过中线(0.30) →
            // 发力伸展扫划到右侧(0.45 ScratchEnd，前倾 + 前探 + Side 正) → 半身后撤定格(0.55) →
            // 直起回弹(0.75) → 复位。
            Put(d, "tq_bohui", 1.0f,
                Rest(0f, PostureEase.Linear),
                KS(0.12f, 14f, 1.08f, 0.88f, 0.12f, -0.35f, 0f, PostureEase.OutQuad),
                KS(0.30f, 26f, 0.94f, 1.06f, 0.34f, -0.10f, 0f, PostureEase.InQuad),
                KS(0.45f, 32f, 0.91f, 1.12f, 0.42f, 0.28f, 0f, PostureEase.OutCubic),
                KS(0.55f, 18f, 0.95f, 1.06f, 0.26f, 0.18f, 0f, PostureEase.Linear),
                K(0.75f, 6f, 1.01f, 0.99f, 0.06f, 0f, PostureEase.OutBack),
                Rest(0.95f, PostureEase.InOut));

            // 拾烬：沉身抬手引势(0.25 BandEnd，微腾空) → 向上吸起拉长(0.70) →
            // 灰烬回落贴身收拢压扁(1.20 RiseEnd) → 薄光裹身 hold(1.65 SettleEnd) →
            // 回弹(1.90) → 复位。
            Put(d, "tq_shijin", 2.2f,
                Rest(0f, PostureEase.Linear),
                K(0.25f, -6f, 0.96f, 1.06f, 0.02f, 0.12f, PostureEase.OutQuad),
                K(0.70f, -4f, 0.94f, 1.10f, 0.04f, 0.18f, PostureEase.InOut),
                K(1.20f, -2f, 1.08f, 0.90f, -0.02f, 0.06f, PostureEase.InQuad),
                K(1.65f, 2f, 1.05f, 0.94f, 0.02f, 0f, PostureEase.InOut),
                K(1.90f, -1f, 1.01f, 1.00f, 0f, 0f, PostureEase.OutBack),
                Rest(2.10f, PostureEase.InOut));
        }
    }
}
