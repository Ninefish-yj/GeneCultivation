using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 焚天（4 条）：fentian / huozhao / rizhuo / yunfen。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；前倾为正 = 朝施法方向压过去，负 = 后仰蓄势。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 RaiseAt/CrackAt/DropAt/HitAt 常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddFentian(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 焚天落：抬手指天(0.12) → 双臂上举后仰蓄势(0.35) → 陨石离幕稳住(0.70) →
            // 落地大冲击下压前倾(1.60 HitAt) → 撞击定格(1.72) → 收臂回弹(2.20) → 复位。
            Put(d, "tq_fentian", 5.0f,
                Rest(0f, PostureEase.Linear),
                K(0.12f, -8f, 1.05f, 0.95f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.35f, -18f, 1.10f, 0.88f, -0.12f, 0f, PostureEase.OutQuad),
                K(0.70f, -10f, 1.06f, 0.92f, -0.06f, 0f, PostureEase.InOut),
                K(1.60f, 22f, 0.90f, 1.14f, 0.34f, 0f, PostureEase.InQuad),
                K(1.72f, 18f, 0.93f, 1.10f, 0.28f, 0f, PostureEase.Linear),
                K(2.20f, 3f, 1.02f, 0.99f, 0.04f, 0f, PostureEase.OutBack),
                Rest(3.20f, PostureEase.InOut));

            // 焚天火沼：提膝高抬后仰蓄势(0.25 Charge) → 重脚跺下发力前压(0.50 Stomp) →
            // 着地定格(0.60) → 收腿回稳回弹(1.05) → 复位。
            Put(d, "tq_huozhao", 2.5f,
                Rest(0f, PostureEase.Linear),
                K(0.25f, -12f, 1.12f, 0.86f, -0.10f, 0f, PostureEase.OutQuad),
                K(0.50f, 18f, 0.91f, 1.13f, 0.30f, 0f, PostureEase.InQuad),
                K(0.60f, 14f, 0.94f, 1.08f, 0.24f, 0f, PostureEase.Linear),
                K(1.05f, -2f, 1.03f, 0.98f, 0.04f, 0f, PostureEase.OutBack),
                Rest(1.80f, PostureEase.InOut));

            // 日灼：双手上举托光仰身蓄势(0.18 Charge) → 猛然下压前倾接光柱(0.50 Land) →
            // 下压定格(0.60) → 回稳回弹(0.85) → 复位。
            Put(d, "tq_rizhuo", 1.2f,
                Rest(0f, PostureEase.Linear),
                K(0.18f, -14f, 1.08f, 0.90f, -0.08f, 0f, PostureEase.OutQuad),
                K(0.50f, 20f, 0.92f, 1.12f, 0.26f, 0f, PostureEase.InQuad),
                K(0.60f, 16f, 0.95f, 1.07f, 0.20f, 0f, PostureEase.Linear),
                K(0.85f, 2f, 1.02f, 0.99f, 0.03f, 0f, PostureEase.OutBack),
                Rest(1.10f, PostureEase.InOut));

            // 云焚：抬手指天微仰蓄势(0.25 PatchGrow) → 指天注视火滴(0.55) →
            // 挥手焚云前压(1.00) → 压势定帧(1.15) → 收手回弹(1.60) → 复位。
            Put(d, "tq_yunfen", 3.0f,
                Rest(0f, PostureEase.Linear),
                K(0.25f, -10f, 1.08f, 0.90f, -0.07f, 0f, PostureEase.OutQuad),
                K(0.55f, -12f, 1.06f, 0.89f, -0.05f, 0f, PostureEase.InOut),
                K(1.00f, 10f, 0.94f, 1.08f, 0.18f, 0f, PostureEase.InQuad),
                K(1.15f, 8f, 0.96f, 1.05f, 0.14f, 0f, PostureEase.Linear),
                K(1.60f, -2f, 1.02f, 0.99f, 0.02f, 0f, PostureEase.OutBack),
                Rest(2.30f, PostureEase.InOut));
        }
    }
}
