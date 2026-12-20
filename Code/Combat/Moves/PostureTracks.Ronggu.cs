using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 熔骨（5 条）：ronggu / cuigu / hengsao / tieshui / xiaogu。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；侧移走 KS 重载。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 ChargeEnd/HitAt/Windup 常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddRonggu(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 熔骨穿：收拳直刺贯穿(0.75s)。蓄力(0.18 后拉压扁) → 拧腰直刺(0.27 HitAt 拉长前探、直线捅出)
            // → 贯穿定格(0.42 HoldEnd) → 收拳回弹(0.60) → 复位。
            Put(d, "tq_ronggu", 0.75f,
                Rest(0f, PostureEase.Linear),
                K(0.18f, -12f, 1.08f, 0.90f, -0.12f, 0f, PostureEase.OutQuad),
                K(0.27f, 22f, 0.90f, 1.14f, 0.36f, 0f, PostureEase.InQuad),
                K(0.42f, 18f, 0.93f, 1.08f, 0.30f, 0f, PostureEase.Linear),
                K(0.60f, 3f, 1.02f, 0.99f, 0.05f, 0f, PostureEase.OutBack),
                Rest(0.75f, PostureEase.InOut));

            // 淬骨：结壳硬化(2.4s)。靠拢抱身压扁(0.30) → 绷紧拉长(0.72) → 合壳锁定定帧(1.15)
            // → 呼吸微压(1.85) → 回弹立身 → 复位；温和护体，无大前探。
            Put(d, "tq_cuigu", 2.40f,
                Rest(0f, PostureEase.Linear),
                K(0.30f, -6f, 1.10f, 0.88f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.72f, -3f, 0.96f, 1.05f, 0.00f, 0f, PostureEase.InOut),
                K(1.15f, 0f, 1.02f, 1.02f, 0.00f, 0f, PostureEase.InOut),
                K(1.85f, 2f, 1.05f, 0.95f, 0.02f, 0f, PostureEase.Linear),
                K(2.10f, -2f, 0.99f, 1.02f, 0.00f, 0f, PostureEase.OutBack),
                Rest(2.40f, PostureEase.InOut));

            // 熔骨横扫：扭腰 180° 横扫(1.2s)。后挽蓄势反侧拧身压扁(0.24 Side 负)
            // → 拧腰甩臂横扫(0.40 HitAt 前倾、摆向另一侧 Side 正) → 随势定格(0.56) → 收腰回弹(0.85) → 复位。
            Put(d, "tq_hengsao", 1.20f,
                Rest(0f, PostureEase.Linear),
                KS(0.24f, -14f, 1.10f, 0.90f, -0.10f, -0.30f, 0f, PostureEase.OutQuad),
                KS(0.40f, 24f, 0.91f, 1.10f, 0.28f, 0.34f, 0f, PostureEase.InQuad),
                KS(0.56f, 18f, 0.95f, 1.05f, 0.20f, 0.24f, 0f, PostureEase.Linear),
                KS(0.85f, 4f, 1.02f, 0.99f, 0.05f, 0.05f, 0f, PostureEase.OutBack),
                Rest(1.20f, PostureEase.InOut));

            // 铁水：甩熔滴摊面(1.4s)。回腕压滴蓄势(0.16) → 甩臂泼出(0.30 Launch 拉长前探)
            // → 随势收腕定格(0.44) → 回弹立身(0.70) → 复位。
            Put(d, "tq_tieshui", 1.40f,
                Rest(0f, PostureEase.Linear),
                K(0.16f, -12f, 1.07f, 0.92f, -0.10f, 0f, PostureEase.OutQuad),
                KS(0.30f, 18f, 0.92f, 1.10f, 0.32f, 0.12f, 0f, PostureEase.InQuad),
                KS(0.44f, 10f, 0.96f, 1.04f, 0.20f, 0.08f, 0f, PostureEase.Linear),
                K(0.70f, 2f, 1.02f, 0.98f, 0.04f, 0f, PostureEase.OutBack),
                Rest(1.40f, PostureEase.InOut));

            // 销骨：点按骨缝(1.6s)。抬指蓄势(0.20) → 下点触指(0.32 TapAt 微前倾)
            // → 淌线定格(0.60) → 收指回弹(1.15) → 复位。
            Put(d, "tq_xiaogu", 1.60f,
                Rest(0f, PostureEase.Linear),
                K(0.20f, -8f, 1.06f, 0.94f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.32f, 12f, 0.95f, 1.06f, 0.18f, 0f, PostureEase.InQuad),
                K(0.60f, 8f, 0.97f, 1.03f, 0.12f, 0f, PostureEase.Linear),
                K(1.15f, 2f, 1.01f, 0.99f, 0.03f, 0f, PostureEase.OutBack),
                Rest(1.60f, PostureEase.InOut));
        }
    }
}
