using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 引火（8 条）：furan / liaoren / liushi / tuihuo / yinran / yuwen / huozhong / wenyang。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；前倾为正 = 朝施法方向压过去，负 = 后仰蓄势。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 Windup/Sweep/Hit 常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddYinhuo(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 复燃：两拍弹指烙印（0.55s 第一下、1.55s 第二下），每拍「后拉蓄势→前倾弹指→定帧回弹」。
            Put(d, "tq_furan", 4.2f,
                Rest(0f, PostureEase.Linear),
                K(0.30f, -10f, 1.07f, 0.93f, -0.10f, 0f, PostureEase.OutQuad),
                K(0.55f, 14f, 0.93f, 1.09f, 0.20f, 0f, PostureEase.InQuad),
                K(0.72f, 10f, 0.96f, 1.04f, 0.14f, 0f, PostureEase.Linear),
                Rest(1.10f, PostureEase.OutBack),
                K(1.38f, -7f, 1.05f, 0.95f, -0.07f, 0f, PostureEase.InQuad),
                K(1.55f, 11f, 0.94f, 1.07f, 0.15f, 0f, PostureEase.InQuad),
                K(1.74f, 7f, 0.97f, 1.03f, 0.08f, 0f, PostureEase.Linear),
                Rest(2.15f, PostureEase.OutBack));

            // 燎刃：蓄势后仰压低(0.075) → 斜下劈斩前倾 34° 拉长前探(0.17, HitAt=0.184) → 斩定格(0.25) → 回弹(0.46) → 复位。
            Put(d, "tq_liaoren", 0.75f,
                Rest(0f, PostureEase.Linear),
                K(0.075f, -14f, 1.10f, 0.90f, -0.12f, 0f, PostureEase.OutQuad),
                K(0.17f, 34f, 0.91f, 1.14f, 0.46f, 0f, PostureEase.InQuad),
                K(0.25f, 30f, 0.93f, 1.10f, 0.42f, 0f, PostureEase.Linear),
                K(0.46f, 4f, 1.03f, 0.98f, 0.06f, 0f, PostureEase.OutBack),
                Rest(0.75f, PostureEase.InOut));

            // 流矢：拉满(0.30 后仰后拉) → 甩手前探(0.50 拉长前倾) → 定帧(0.62) → 回弹(0.90) → 复位。
            Put(d, "tq_liushi", 1.2f,
                Rest(0f, PostureEase.Linear),
                K(0.28f, -16f, 1.07f, 0.93f, -0.14f, 0f, PostureEase.OutQuad),
                K(0.50f, 20f, 0.93f, 1.10f, 0.34f, 0f, PostureEase.InQuad),
                K(0.62f, 16f, 0.96f, 1.05f, 0.26f, 0f, PostureEase.Linear),
                K(0.90f, 3f, 1.02f, 0.99f, 0.05f, 0f, PostureEase.OutBack),
                Rest(1.20f, PostureEase.InOut));

            // 退火（身法后撤）：先缩身蓄势(0.10) → 顺灰迹后滑拉长微腾空(0.30) → 滑行定帧(0.48) → 落地微压(0.80) → 回弹复位。
            Put(d, "tq_tuihuo", 1.6f,
                Rest(0f, PostureEase.Linear),
                K(0.10f, -8f, 1.12f, 0.86f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.30f, 18f, 0.90f, 1.14f, 0.55f, 0.16f, PostureEase.InQuad),
                K(0.48f, 12f, 0.93f, 1.08f, 0.42f, 0.06f, PostureEase.Linear),
                K(0.80f, -4f, 1.06f, 0.94f, 0.08f, 0f, PostureEase.OutCubic),
                Rest(1.10f, PostureEase.OutBack));

            // 引燃：沉身蓄势(0.20 压扁) → 顿地前压(0.50 BurstAt 前倾拉长) → 定帧(0.62) → 起身回弹(0.95) → 复位。
            Put(d, "tq_yinran", 1.6f,
                Rest(0f, PostureEase.Linear),
                K(0.20f, -8f, 1.12f, 0.86f, -0.08f, 0f, PostureEase.OutQuad),
                K(0.50f, 16f, 0.92f, 1.12f, 0.30f, 0f, PostureEase.InQuad),
                K(0.62f, 12f, 0.95f, 1.06f, 0.24f, 0f, PostureEase.Linear),
                K(0.95f, -3f, 1.03f, 0.98f, 0.04f, 0f, PostureEase.OutBack),
                Rest(1.40f, PostureEase.InOut));

            // 余温护体：内收沉肩(0.30 微压扁) → 抱元定帧(0.62) → 受击一缩(1.00 HitAt 后仰压扁) → 回弹(1.30) → 复位。
            Put(d, "tq_yuwen", 2.4f,
                Rest(0f, PostureEase.Linear),
                K(0.30f, -6f, 1.08f, 0.90f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.62f, -4f, 1.05f, 0.95f, -0.04f, 0f, PostureEase.InOut),
                K(1.00f, -10f, 1.10f, 0.90f, -0.10f, 0f, PostureEase.OutQuad),
                K(1.30f, 2f, 0.98f, 1.03f, 0.02f, 0f, PostureEase.OutBack),
                Rest(1.80f, PostureEase.InOut));

            // 火种：短蓄后仰(0.10) → 甩臂抛出拉长前探(0.24) → 送势定帧(0.40) → 收手回弹(0.70) → 复位。
            Put(d, "tq_huozhong", 1.2f,
                Rest(0f, PostureEase.Linear),
                K(0.10f, -10f, 1.06f, 0.94f, -0.08f, 0f, PostureEase.OutQuad),
                K(0.24f, 22f, 0.92f, 1.12f, 0.34f, 0f, PostureEase.InQuad),
                K(0.40f, 14f, 0.96f, 1.05f, 0.20f, 0f, PostureEase.Linear),
                K(0.70f, 2f, 1.01f, 0.99f, 0.03f, 0f, PostureEase.OutBack),
                Rest(1.00f, PostureEase.InOut));

            // 温养：缓缓下按(0.45 微压扁前倾) → 沉住(0.90) → 呼气舒展(1.30 微拉长回弹) → 复位。
            Put(d, "tq_wenyang", 2.0f,
                Rest(0f, PostureEase.Linear),
                K(0.45f, 8f, 1.06f, 0.90f, 0.02f, 0f, PostureEase.OutQuad),
                K(0.90f, 6f, 1.04f, 0.93f, 0.02f, 0f, PostureEase.InOut),
                K(1.30f, -3f, 0.98f, 1.04f, 0f, 0f, PostureEase.OutQuad),
                Rest(1.75f, PostureEase.OutBack));
        }
    }
}