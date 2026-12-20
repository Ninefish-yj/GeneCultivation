using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 涅槃（3 条）：niepan / huisheng / fenshen。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；前倾为正 = 朝施法方向压过去，负 = 后仰蓄势。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 GatherAt/BurstAt/DashAt 等常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddNiepan(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 涅槃归位：蜷缩灰身收拢(0.30 GatherAt) → 灰烬内卷压紧、收缩下沉(1.78 GatherEnd) →
            // 爆开挺直前探、小腾空(2.68 BurstAt) → 展臂定格(2.85) → 收臂回弹(3.40) →
            // 保持中性到 4.8s(4.15 GoneAt)。
            Put(d, "tq_niepan", 4.8f,
                Rest(0f, PostureEase.Linear),
                K(0.30f, -8f, 1.10f, 0.88f, -0.10f, 0f, PostureEase.OutQuad),
                K(1.78f, -14f, 1.14f, 0.82f, -0.14f, 0f, PostureEase.InOut),
                K(2.68f, 26f, 0.88f, 1.18f, 0.38f, 0.10f, PostureEase.OutCubic),
                K(2.85f, 22f, 0.91f, 1.12f, 0.32f, 0.06f, PostureEase.Linear),
                K(3.40f, 4f, 1.02f, 0.99f, 0.05f, 0f, PostureEase.OutBack),
                Rest(4.15f, PostureEase.InOut));

            // 灰生：蜷缩弓身抱手向内收拢(0.28 GatherAt) → 胸口一挺、舒展 Snap 前探(0.92 CloseAt) →
            // 抱胸定格(1.05) → 愈核脉动 hold(1.42 HoldEnd) → 肩松回弹(1.75) → 复位。
            Put(d, "tq_huisheng", 2.2f,
                Rest(0f, PostureEase.Linear),
                K(0.28f, -10f, 1.12f, 0.86f, -0.08f, 0f, PostureEase.OutQuad),
                K(0.92f, 14f, 0.92f, 1.12f, 0.16f, 0f, PostureEase.InQuad),
                K(1.05f, 12f, 0.94f, 1.08f, 0.12f, 0f, PostureEase.Linear),
                K(1.42f, 4f, 1.00f, 1.00f, 0.03f, 0f, PostureEase.InOut),
                K(1.75f, -2f, 1.02f, 0.99f, 0f, 0f, PostureEase.OutBack),
                Rest(2.05f, PostureEase.InOut));

            // 焚身：低弓后摆蓄势(0.28 Swell) → 周身火涨、鼓胀 Sx/Sy 同 >1(0.50) →
            // 猛然前冲、前倾拉长(0.72 DashAt) → 末端弓步定格(1.20 StopAt) →
            // 停住缓冲回直(1.70 BurnEnd) → 回弹(2.05) → 复位。
            Put(d, "tq_fenshen", 2.6f,
                Rest(0f, PostureEase.Linear),
                K(0.28f, -10f, 1.06f, 0.94f, -0.10f, 0f, PostureEase.OutQuad),
                K(0.50f, -4f, 1.18f, 1.16f, -0.02f, 0f, PostureEase.InOut),
                K(0.72f, 28f, 0.90f, 1.15f, 0.55f, 0f, PostureEase.InQuad),
                K(1.20f, 30f, 0.93f, 1.08f, 0.42f, 0f, PostureEase.Linear),
                K(1.70f, 10f, 1.00f, 1.00f, 0.12f, 0f, PostureEase.OutCubic),
                K(2.05f, 2f, 1.01f, 0.99f, 0.02f, 0f, PostureEase.OutBack),
                Rest(2.40f, PostureEase.InOut));
        }
    }
}
