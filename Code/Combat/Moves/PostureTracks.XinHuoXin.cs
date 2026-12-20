using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 心火（5 条）：xinhuo / xinyan / xuefei / pingxin / fennian。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；侧移走 KS 重载。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 Lub/Rise/Burst/Deflate/IgniteAt 常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddXinHuoXin(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 心火燃血：双拍心跳血丝(2.4s)。Lub1 胸口一胀挺身(0.10 拉长) → Dub1 缩肩(0.30 压扁)
            // → Lub2 再胀(1.30 拉长) → Dub2 再缩(1.50 压扁) → 余韵回弹(1.90) → 复位；胸腔起伏，不劈斩。
            Put(d, "tq_xinhuo", 2.40f,
                Rest(0f, PostureEase.Linear),
                K(0.10f, 4f, 0.94f, 1.08f, 0.04f, 0f, PostureEase.InQuad),
                K(0.30f, -2f, 1.06f, 0.92f, -0.02f, 0f, PostureEase.InOut),
                K(1.30f, 5f, 0.93f, 1.10f, 0.05f, 0f, PostureEase.InQuad),
                K(1.50f, -3f, 1.07f, 0.91f, -0.03f, 0f, PostureEase.InOut),
                K(1.90f, 1f, 1.01f, 1.00f, 0.00f, 0f, PostureEase.OutBack),
                Rest(2.40f, PostureEase.InOut));

            // 心焰：直拳白痕(0.9s)。短促前冲(0.08 Dash) → 拧腰出拳(0.15 HitAt 前倾 28° 拉长前探)
            // → 打满定帧(0.42 StrikeEnd) → 收拳回弹(0.60 CurlEnd) → 复位。
            Put(d, "tq_xinyan", 0.90f,
                Rest(0f, PostureEase.Linear),
                K(0.08f, -6f, 1.05f, 0.94f, 0.10f, 0f, PostureEase.OutQuad),
                K(0.15f, 28f, 0.90f, 1.12f, 0.38f, 0f, PostureEase.InQuad),
                K(0.42f, 20f, 0.94f, 1.06f, 0.28f, 0f, PostureEase.Linear),
                K(0.60f, 3f, 1.02f, 0.99f, 0.06f, 0f, PostureEase.OutBack),
                Rest(0.90f, PostureEase.InOut));

            // 血沸：血泡鼓胀破裂(2.0s)。起手微僵(0.16 Rise) → 胸腹泡胀、身体被顶得微后仰(0.60 宽扁)
            // → 猛然破裂四溅(1.12 Burst 拉长) → 余韵回落(1.50) → 复位。
            Put(d, "tq_xuefei", 2.00f,
                Rest(0f, PostureEase.Linear),
                K(0.16f, -4f, 1.06f, 0.94f, -0.03f, 0f, PostureEase.OutQuad),
                K(0.60f, -8f, 1.12f, 0.88f, -0.06f, 0f, PostureEase.InOut),
                K(1.12f, 6f, 0.92f, 1.10f, 0.10f, 0f, PostureEase.InQuad),
                K(1.50f, -2f, 1.03f, 0.98f, 0.02f, 0f, PostureEase.OutBack),
                Rest(2.00f, PostureEase.InOut));

            // 平心：沉肩内收静立(2.0s)。Deflate 沉肩压扁(0.50) → Gather 内收拉细成核(1.05)
            // → 化为横向细带(1.50) → 舒展回正(1.75) → 复位。
            Put(d, "tq_pingxin", 2.00f,
                Rest(0f, PostureEase.Linear),
                K(0.50f, 4f, 1.12f, 0.86f, 0.02f, 0f, PostureEase.OutQuad),
                K(1.05f, -2f, 0.90f, 1.08f, -0.04f, 0f, PostureEase.InOut),
                K(1.50f, 0f, 0.96f, 1.02f, 0.00f, 0f, PostureEase.InOut),
                K(1.75f, 2f, 1.01f, 1.00f, 0.02f, 0f, PostureEase.OutBack),
                Rest(2.00f, PostureEase.InOut));

            // 焚念：后坐蓄势后点燃(1.8s)。右臂后拉后坐(0.10) → 第一片点燃拍(0.18 IgniteAt 前倾拉长上挑)
            // → 举臂定格(0.60) → 回落回弹(1.20) → 复位。
            Put(d, "tq_fennian", 1.80f,
                Rest(0f, PostureEase.Linear),
                K(0.10f, -12f, 1.08f, 0.90f, -0.10f, 0f, PostureEase.OutQuad),
                K(0.18f, 14f, 0.93f, 1.08f, 0.20f, 0f, PostureEase.InQuad),
                K(0.60f, 8f, 0.97f, 1.03f, 0.12f, 0f, PostureEase.Linear),
                K(1.20f, 2f, 1.02f, 0.99f, 0.04f, 0f, PostureEase.OutBack),
                Rest(1.80f, PostureEase.InOut));
        }
    }
}
