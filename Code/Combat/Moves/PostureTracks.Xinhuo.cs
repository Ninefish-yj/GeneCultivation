using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 薪火（6 条）：yanghuo / tianxin / shouxin / yaxin / zhuohuan / chouxin。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；前倾为正 = 朝施法方向压过去，负 = 后仰蓄势。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 Windup/Sweep/Hit 常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddXinhuo(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 养火环：三拍呼吸（吸气蜷缩压扁 → 呼气张臂拉长前探，0.10/0.95/1.80 三轮），收臂回稳。
            Put(d, "tq_yanghuo", 3.0f,
                Rest(0f, PostureEase.Linear),
                K(0.10f, -6f, 1.10f, 0.88f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.30f, 12f, 0.94f, 1.10f, 0.14f, 0f, PostureEase.InQuad),
                K(0.55f, 4f, 1.02f, 0.98f, 0.04f, 0f, PostureEase.InOut),
                K(0.95f, -5f, 1.08f, 0.90f, -0.05f, 0f, PostureEase.OutQuad),
                K(1.15f, 10f, 0.95f, 1.08f, 0.12f, 0f, PostureEase.InQuad),
                K(1.55f, -4f, 1.06f, 0.92f, -0.04f, 0f, PostureEase.OutQuad),
                K(1.80f, 9f, 0.96f, 1.06f, 0.10f, 0f, PostureEase.InQuad),
                K(2.30f, 2f, 1.01f, 0.99f, 0.02f, 0f, PostureEase.OutBack),
                Rest(3.00f, PostureEase.InOut));

            // 添薪（增益·温和）：抬手预备 → 挥臂前抛 Snap(0.18) → 随势前倾(0.32) → 收臂回稳，不做劈斩。
            Put(d, "tq_tianxin", 2.2f,
                Rest(0f, PostureEase.Linear),
                K(0.08f, -4f, 1.04f, 0.96f, -0.03f, 0f, PostureEase.OutQuad),
                K(0.18f, 14f, 0.94f, 1.08f, 0.22f, 0f, PostureEase.InQuad),
                K(0.32f, 10f, 0.97f, 1.03f, 0.16f, 0f, PostureEase.Linear),
                K(0.55f, 3f, 1.01f, 0.99f, 0.04f, 0f, PostureEase.OutBack),
                K(0.90f, 2f, 1.00f, 1.00f, 0.02f, 0f, PostureEase.InOut),
                Rest(2.20f, PostureEase.InOut));

            // 守薪（增益·温和）：转体蓄势 → 旋身挥臂 → 兜臂护姿定格(0.55 hold) → 松臂回弹，护体不做劈斩。
            Put(d, "tq_shouxin", 2.2f,
                Rest(0f, PostureEase.Linear),
                K(0.18f, -8f, 1.10f, 0.90f, -0.07f, 0f, PostureEase.OutQuad),
                K(0.38f, 6f, 0.96f, 1.06f, 0.08f, 0f, PostureEase.InQuad),
                K(0.55f, 4f, 1.02f, 0.98f, 0.05f, 0f, PostureEase.Linear),
                K(0.80f, 3f, 1.03f, 0.97f, 0.04f, 0f, PostureEase.InOut),
                K(1.05f, -2f, 1.00f, 1.00f, 0.00f, 0f, PostureEase.OutBack),
                Rest(1.60f, PostureEase.InOut));

            // 压薪（近战掌压）：举手刀后仰蓄势 → 劈落下压(0.30，前倾 32°、前探、纵向压扁) → 压住定格(0.45) → 松掌回弹。
            Put(d, "tq_yaxin", 0.9f,
                Rest(0f, PostureEase.Linear),
                K(0.12f, -12f, 1.06f, 0.94f, -0.08f, 0f, PostureEase.OutQuad),
                K(0.30f, 32f, 1.08f, 0.86f, 0.34f, 0f, PostureEase.InQuad),
                K(0.45f, 28f, 1.10f, 0.88f, 0.30f, 0f, PostureEase.Linear),
                K(0.62f, 6f, 1.02f, 0.98f, 0.06f, 0f, PostureEase.OutBack),
                Rest(0.90f, PostureEase.InOut));

            // 灼环（跺地）：高抬蓄势 → 沉身压扁(0.45，Sx≥1.1/Sy≤0.9) → 重跺落地(0.70) → 弹起腾空(0.85，Up≥0.1) → 落地回弹站直。
            Put(d, "tq_zhuohuan", 3.9f,
                Rest(0f, PostureEase.Linear),
                K(0.20f, -10f, 1.05f, 0.95f, -0.10f, 0.05f, PostureEase.OutQuad),
                K(0.45f, -6f, 1.14f, 0.84f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.70f, 8f, 1.12f, 0.86f, 0.10f, 0f, PostureEase.InQuad),
                K(0.85f, 12f, 0.90f, 1.14f, 0.18f, 0.16f, PostureEase.OutCubic),
                K(1.05f, 4f, 0.98f, 1.02f, 0.06f, 0.04f, PostureEase.Linear),
                K(1.50f, 0f, 1.01f, 0.99f, 0.02f, 0f, PostureEase.OutBack),
                Rest(3.90f, PostureEase.InOut));

            // 抽薪（抽线回拉）：收手蓄势后仰 → 甩臂伸直前探(0.24，Fwd>0.2) → 丝到最长定帧 → 回拽后坐(0.62) → 拽回后仰(0.82，Fwd<0)，有「抽」的往复。
            Put(d, "tq_chouxin", 1.6f,
                Rest(0f, PostureEase.Linear),
                K(0.10f, -12f, 1.08f, 0.92f, -0.10f, 0f, PostureEase.OutQuad),
                K(0.24f, 16f, 0.92f, 1.10f, 0.30f, 0f, PostureEase.InQuad),
                K(0.42f, 12f, 0.94f, 1.06f, 0.26f, 0f, PostureEase.Linear),
                K(0.62f, -8f, 1.06f, 0.94f, -0.12f, 0f, PostureEase.OutQuad),
                K(0.82f, -14f, 1.10f, 0.88f, -0.18f, 0f, PostureEase.InQuad),
                K(1.08f, -4f, 1.02f, 0.98f, -0.04f, 0f, PostureEase.OutBack),
                Rest(1.60f, PostureEase.InOut));
        }
    }
}
