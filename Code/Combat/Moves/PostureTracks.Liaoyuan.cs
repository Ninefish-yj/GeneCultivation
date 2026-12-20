using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律姿态轨 · 燎原（5 条）：liaoyuan / bohuo / yanshao / shaohuang / yehuo。
    /// 键写法：K(秒, 前倾角, Sx, Sy, 前探, 腾空, 缓动)；侧移走 KS 重载。
    /// 每条时长对齐各自 PxTech 的 Meta.Duration，节拍对齐其 Release/HitAt/Ignite 常量。
    /// </summary>
    public static partial class PostureTracks
    {
        private static void AddLiaoyuan(System.Collections.Generic.Dictionary<string, PostureTrack> d)
        {
            // 燎原：贴地铺火链式蔓延(4.0s)。蹲身拢火蓄势(0.20 压扁后拉) → 甩臂上抛送出火种
            // (0.30 Release 前探微腾空) → 贴地扑出压低(0.70 压扁) → 起身半程(1.70) → 回弹中立(2.80) → 复位。
            Put(d, "tq_liaoyuan", 4.00f,
                Rest(0f, PostureEase.Linear),
                K(0.20f, -10f, 1.12f, 0.86f, -0.08f, 0f, PostureEase.OutQuad),
                K(0.30f, 16f, 0.94f, 1.08f, 0.22f, 0.10f, PostureEase.InQuad),
                K(0.70f, 12f, 1.08f, 0.90f, 0.14f, 0f, PostureEase.OutCubic),
                K(1.70f, 4f, 1.03f, 0.97f, 0.06f, 0f, PostureEase.InOut),
                K(2.80f, -2f, 0.99f, 1.01f, 0.00f, 0f, PostureEase.OutBack),
                Rest(4.00f, PostureEase.InOut));

            // 播火：三连抛撒火星(1.8s)。拢火收臂蓄势(0.10 后拉压扁) → 一甩右臂前送(0.30)
            // → 二甩左臂反侧(0.55 Side 反转) → 双手齐甩(0.80 前探) → 收手回弹(1.20) → 复位。
            Put(d, "tq_bohuo", 1.80f,
                Rest(0f, PostureEase.Linear),
                K(0.10f, -10f, 1.09f, 0.88f, -0.08f, 0f, PostureEase.OutQuad),
                KS(0.30f, 16f, 0.93f, 1.09f, 0.24f, 0.18f, 0f, PostureEase.InQuad),
                KS(0.55f, 14f, 0.94f, 1.07f, 0.22f, -0.18f, 0f, PostureEase.InQuad),
                K(0.80f, 18f, 0.92f, 1.10f, 0.28f, 0f, PostureEase.InQuad),
                K(1.20f, 3f, 1.02f, 0.99f, 0.05f, 0f, PostureEase.OutBack),
                Rest(1.80f, PostureEase.InOut));

            // 延烧：火线蛇形匍匐(2.4s)。深蹲伏身蓄势(0.14 大压扁后拉) → 贴地低姿扑出
            // (0.28 LungeAt 前倾拉长) → 低姿爬进(0.80 压扁前探) → 起身(1.70) → 回弹(2.10) → 复位。
            Put(d, "tq_yanshao", 2.40f,
                Rest(0f, PostureEase.Linear),
                K(0.14f, -12f, 1.14f, 0.84f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.28f, 14f, 0.92f, 1.06f, 0.26f, 0f, PostureEase.InQuad),
                K(0.80f, 10f, 1.10f, 0.88f, 0.12f, 0f, PostureEase.OutCubic),
                K(1.70f, 3f, 1.02f, 0.98f, 0.05f, 0f, PostureEase.InOut),
                K(2.10f, -2f, 0.99f, 1.01f, 0.00f, 0f, PostureEase.OutBack),
                Rest(2.40f, PostureEase.InOut));

            // 烧荒：镰刀式横扫锋(3.0s)。压低收弓后倾蓄势(0.34 WindupEnd Side 负)
            // → 拧腰甩镰横扫(0.62 HitAt 前倾拉长、摆向另一侧) → 随势定格(1.10) → 收镰回弹(1.85) → 复位。
            Put(d, "tq_shaohuang", 3.00f,
                Rest(0f, PostureEase.Linear),
                KS(0.34f, -16f, 1.12f, 0.86f, -0.12f, -0.20f, 0f, PostureEase.OutQuad),
                KS(0.62f, 22f, 0.91f, 1.10f, 0.30f, 0.26f, 0f, PostureEase.InQuad),
                KS(1.10f, 16f, 0.95f, 1.05f, 0.22f, 0.18f, 0f, PostureEase.Linear),
                K(1.85f, 4f, 1.02f, 0.99f, 0.05f, 0f, PostureEase.OutBack),
                Rest(3.00f, PostureEase.InOut));

            // 野火：跺脚两边分头窜(2.6s)。提膝收臂蓄势(0.26 WindupEnd 微腾空)
            // → 跺地砸落(0.42 HitAt 压扁扎稳) → 砸实定格(0.72) → 收腿回稳(1.30) → 复位。
            Put(d, "tq_yehuo", 2.60f,
                Rest(0f, PostureEase.Linear),
                K(0.26f, -10f, 1.08f, 0.88f, -0.06f, 0.12f, PostureEase.OutQuad),
                K(0.42f, 10f, 1.14f, 0.84f, 0.10f, 0f, PostureEase.InQuad),
                K(0.72f, 6f, 1.10f, 0.88f, 0.08f, 0f, PostureEase.Linear),
                K(1.30f, 2f, 1.02f, 0.99f, 0.04f, 0f, PostureEase.OutBack),
                Rest(2.60f, PostureEase.InOut));
        }
    }
}
