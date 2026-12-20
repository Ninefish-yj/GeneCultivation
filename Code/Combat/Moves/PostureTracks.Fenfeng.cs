using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 焚风（7 条）：fenfeng / fengren / fengyin / fengkou / huibu / fenglie / nifeng。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；侧移走 KS 重载。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 Prep/Swing/Impact 常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddFenfeng(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 焚风卷：蹲身收袖蓄势(0.50) → 摆袖挥臂拉长(0.66) → 风锋撞定格(0.78 hold) → 收臂回弹 → 风墙散余韵。
            Put(d, "tq_fenfeng", 3.0f,
                Rest(0f, PostureEase.Linear),
                K(0.15f, -10f, 1.12f, 0.86f, -0.10f, 0f, PostureEase.OutQuad),
                K(0.50f, -12f, 1.10f, 0.88f, -0.12f, 0f, PostureEase.InOut),
                K(0.66f, 20f, 0.90f, 1.14f, 0.30f, 0f, PostureEase.InQuad),
                K(0.78f, 16f, 0.93f, 1.08f, 0.26f, 0f, PostureEase.Linear),
                K(1.10f, 12f, 0.96f, 1.04f, 0.20f, 0f, PostureEase.InOut),
                K(1.55f, 2f, 1.02f, 0.99f, 0.04f, 0f, PostureEase.OutBack),
                K(2.20f, -2f, 1.01f, 1.00f, 0.00f, 0f, PostureEase.InOut),
                Rest(3.00f, PostureEase.InOut));

            // 焚风刃：侧身压肘蓄势(0.14) → 侧甩拉长带侧移(0.20) → 刃尖定格(0.34 hold) → 引刃回手 → 回稳垂臂。
            Put(d, "tq_fengren", 1.0f,
                Rest(0f, PostureEase.Linear),
                KS(0.14f, -8f, 1.10f, 0.88f, -0.08f, -0.10f, 0f, PostureEase.OutQuad),
                KS(0.20f, 18f, 0.91f, 1.12f, 0.26f, 0.22f, 0f, PostureEase.InQuad),
                KS(0.34f, 15f, 0.94f, 1.07f, 0.22f, 0.18f, 0f, PostureEase.Linear),
                KS(0.50f, 10f, 0.97f, 1.03f, 0.14f, 0.10f, 0f, PostureEase.InOut),
                KS(0.64f, 2f, 1.02f, 0.99f, 0.04f, -0.06f, 0f, PostureEase.OutBack),
                Rest(1.00f, PostureEase.InOut));

            // 风引：张臂拢势 → 收臂向内(0.18) → 压紧蓄势压扁(0.36) → 抱核归一(0.52) → 归一 hold(0.64) → 松手回弹。
            Put(d, "tq_fengyin", 1.0f,
                Rest(0f, PostureEase.Linear),
                K(0.18f, -6f, 1.07f, 0.90f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.36f, -4f, 1.10f, 0.88f, -0.04f, 0f, PostureEase.OutQuad),
                K(0.52f, 10f, 0.92f, 1.10f, 0.16f, 0f, PostureEase.InQuad),
                K(0.64f, 8f, 0.95f, 1.06f, 0.12f, 0f, PostureEase.Linear),
                K(0.80f, -2f, 1.01f, 0.99f, 0.00f, 0f, PostureEase.OutBack),
                Rest(1.00f, PostureEase.InOut));

            // 风口：蹲身拢臂蓄势(0.28) → 双掌猛然张开拉长(0.52) → 张掌定格内吸 hold(0.95) → 收臂回弹 → 余尘落定。
            Put(d, "tq_fengkou", 2.2f,
                Rest(0f, PostureEase.Linear),
                K(0.14f, -6f, 1.12f, 0.86f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.28f, -4f, 1.10f, 0.88f, -0.04f, 0f, PostureEase.InOut),
                K(0.52f, 8f, 0.90f, 1.12f, 0.14f, 0f, PostureEase.InQuad),
                K(0.62f, 6f, 0.93f, 1.08f, 0.12f, 0f, PostureEase.Linear),
                K(0.95f, 4f, 0.96f, 1.04f, 0.08f, 0f, PostureEase.InOut),
                K(1.30f, -2f, 1.02f, 0.99f, 0.00f, 0f, PostureEase.OutBack),
                Rest(1.90f, PostureEase.InOut));

            // 灰步（身法窜位）：蹲身压扁内收成灰蓬(0.25) → 低弧窜位拉长滑步(0.45，侧移+前探+小腾空) → 滑行定帧(0.62) → 落点撑地起势(0.85) → 立起成形(1.08)。
            Put(d, "tq_huibu", 1.6f,
                Rest(0f, PostureEase.Linear),
                KS(0.12f, -6f, 1.14f, 0.82f, -0.04f, 0f, 0f, PostureEase.OutQuad),
                KS(0.25f, -4f, 1.16f, 0.78f, 0.00f, 0f, 0f, PostureEase.OutQuad),
                KS(0.45f, 8f, 0.88f, 1.16f, 0.34f, 0.28f, 0.10f, PostureEase.InQuad),
                KS(0.62f, 6f, 0.90f, 1.12f, 0.28f, 0.24f, 0.06f, PostureEase.Linear),
                KS(0.85f, 0f, 1.04f, 0.94f, 0.06f, 0.08f, 0f, PostureEase.OutCubic),
                KS(1.08f, 2f, 0.98f, 1.02f, 0.02f, 0f, 0f, PostureEase.OutBack),
                Rest(1.60f, PostureEase.InOut));

            // 风裂（手撕风束）：探手攥住(0.14) → 后坐绷紧压扁(0.30) → 猛撕反拧拉长(0.46) → 定格撇开(0.56) → 收臂回稳。
            Put(d, "tq_fenglie", 1.0f,
                Rest(0f, PostureEase.Linear),
                K(0.14f, -4f, 1.05f, 0.94f, 0.10f, 0f, PostureEase.OutQuad),
                K(0.30f, -10f, 1.10f, 0.88f, -0.10f, 0f, PostureEase.OutQuad),
                K(0.46f, 18f, 0.90f, 1.14f, 0.22f, 0f, PostureEase.InQuad),
                K(0.56f, 14f, 0.93f, 1.08f, 0.18f, 0f, PostureEase.Linear),
                K(0.72f, 0f, 1.02f, 0.99f, 0.04f, 0f, PostureEase.OutBack),
                Rest(1.00f, PostureEase.InOut));

            // 逆风（身法滑步）：沉身蓄力压扁(0.10) → 蹬地后仰滑出(0.22，侧移+后探+小腾空) → 滑退定格(0.34) → 收势(0.46) → 站稳回弹。
            Put(d, "tq_nifeng", 1.0f,
                Rest(0f, PostureEase.Linear),
                KS(0.10f, -8f, 1.12f, 0.86f, -0.06f, 0f, 0f, PostureEase.OutQuad),
                KS(0.22f, -16f, 0.90f, 1.14f, -0.22f, -0.22f, 0.08f, PostureEase.InQuad),
                KS(0.34f, -14f, 0.92f, 1.10f, -0.18f, -0.18f, 0.04f, PostureEase.Linear),
                KS(0.46f, -4f, 1.02f, 0.98f, -0.04f, -0.06f, 0f, PostureEase.OutCubic),
                KS(0.70f, 0f, 1.00f, 1.00f, 0.00f, 0f, 0f, PostureEase.OutBack),
                Rest(1.00f, PostureEase.InOut));
        }
    }
}
