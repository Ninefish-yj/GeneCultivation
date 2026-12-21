using System;
using System.Collections.Generic;
using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律 47 条之外的技巧姿态轨（独立表，不污染 PostureTracks 47 条计数）：
    /// 目前承载炎龙降等扩展技巧的出招动作，时间轴与各自 PxTech 演出节拍对齐。
    /// </summary>
    public static partial class PostureTracks
    {
        private static readonly Dictionary<string, PostureTrack> ExtraTable = BuildExtra();

        public static int ExtraCount { get { return ExtraTable.Count; } }

        /// <summary>按招式类型兜底的关键姿态轨（键 "auto:&lt;TechniqueId 枚举名&gt;"）：没有专属轨的招式不再"人不动特效自己出"。</summary>
        private static readonly Dictionary<string, PostureTrack> AutoTable = BuildAuto();

        public static int AutoCount { get { return AutoTable.Count; } }

        public static bool TryGetAuto(string pKind, out PostureTrack pTrack)
        {
            pTrack = null;
            if (string.IsNullOrEmpty(pKind)) return false;
            if (AutoTable.TryGetValue("auto:" + pKind, out pTrack)) return true;
            pTrack = null;
            return false;
        }

        public static bool TryGetExtra(string pId, out PostureTrack pTrack)
        {
            if (string.IsNullOrEmpty(pId)) { pTrack = null; return false; }
            return ExtraTable.TryGetValue(pId, out pTrack);
        }

        private static Dictionary<string, PostureTrack> BuildExtra()
        {
            Dictionary<string, PostureTrack> d = new Dictionary<string, PostureTrack>(8, StringComparer.Ordinal);

            // 炎龙降·龙口（2.4167s 手绘组合版）：0.125 蓄势 → 0.167 猛劈甩出（火龙同帧起势）→ 跟随压势到 1.7917 命中帧微沉 → 收势回稳 2.4167。
            d["tq_yanlongjiang_longkou"] = new PostureTrack("tq_yanlongjiang_longkou", 2.4167f,
                Rest(0f, PostureEase.Linear),
                K(0.08f, -8f, 1.08f, 0.90f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.125f, -15f, 1.16f, 0.82f, -0.15f, 0f, PostureEase.InOut),
                K(0.150f, -12f, 1.17f, 0.80f, -0.11f, 0f, PostureEase.InQuad),
                K(0.167f, 26f, 0.82f, 1.22f, 0.44f, 0.03f, PostureEase.InQuad),
                K(0.26f, 21f, 0.88f, 1.14f, 0.36f, 0f, PostureEase.Linear),
                K(0.55f, 17f, 0.91f, 1.10f, 0.28f, 0f, PostureEase.InOut),
                K(1.20f, 15f, 0.93f, 1.07f, 0.24f, 0f, PostureEase.Linear),
                K(1.7917f, 14f, 0.94f, 1.06f, 0.22f, 0f, PostureEase.Linear),
                K(2.08f, 6f, 0.98f, 1.02f, 0.10f, 0f, PostureEase.InOut),
                K(2.30f, -1f, 1.01f, 1.00f, -0.01f, 0f, PostureEase.OutBack),
                Rest(2.4167f, PostureEase.InOut));

            // 初炎·快矢（1.25s · ⑨推掌焰束手绘组合版）：蓄焰回掌(0.125) → 推掌发力帧 0.1667（焰梭同帧出掌）→ 0.4167 命中帧 → 收势 1.25。
            d["tq_chuyan_kuaishi"] = new PostureTrack("tq_chuyan_kuaishi", 1.25f,
                Rest(0f, PostureEase.Linear),
                K(0.08f, -8f, 1.08f, 0.92f, -0.10f, 0f, PostureEase.OutQuad),
                K(0.125f, -11f, 1.10f, 0.90f, -0.13f, 0f, PostureEase.InOut),
                K(0.1667f, 16f, 0.84f, 1.16f, 0.34f, 0f, PostureEase.InQuad),
                K(0.26f, 14f, 0.88f, 1.11f, 0.30f, 0f, PostureEase.Linear),
                K(0.4167f, 12f, 0.91f, 1.08f, 0.24f, 0f, PostureEase.Linear),
                K(0.78f, 5f, 0.98f, 1.02f, 0.08f, 0f, PostureEase.InOut),
                K(1.06f, -1f, 1.00f, 1.00f, -0.01f, 0f, PostureEase.OutBack),
                Rest(1.25f, PostureEase.InOut));

            // 炭爆·踩裂（1.25s · 下踏震地手绘组合版）：提膝蓄势(0.125) → 跺地触发帧 0.1667（脚下闪爆地裂同帧）→ 0.4167 命中帧微震 → 收势 1.25。
            d["tq_tanbao_cai"] = new PostureTrack("tq_tanbao_cai", 1.25f,
                Rest(0f, PostureEase.Linear),
                K(0.08f, -6f, 1.05f, 0.94f, -0.04f, 0.06f, PostureEase.OutQuad),
                K(0.125f, -9f, 1.02f, 0.96f, -0.05f, 0.12f, PostureEase.InOut),
                K(0.1667f, 12f, 1.20f, 0.74f, 0.10f, 0f, PostureEase.InQuad),
                K(0.26f, 10f, 1.12f, 0.84f, 0.08f, 0f, PostureEase.Linear),
                K(0.4167f, 9f, 1.10f, 0.86f, 0.07f, 0f, PostureEase.Linear),
                K(0.50f, 7f, 1.05f, 0.93f, 0.05f, 0f, PostureEase.OutQuad),
                K(0.80f, 3f, 0.99f, 1.01f, 0.02f, 0f, PostureEase.InOut),
                K(1.06f, -1f, 1.00f, 1.00f, -0.01f, 0f, PostureEase.OutBack),
                Rest(1.25f, PostureEase.InOut));

            return d;
        }

        // —— 类型兜底姿态（0.55s）：蓄势 → 发力帧 → 收势；方向由 PostureRuntime 按出手方向翻转/前移 ——
        // 仅作通用层兜底，具体拳掌/踢踩/武器轨迹由各自专属轨（ExtraTable）与专属特效接管。
        private static Dictionary<string, PostureTrack> BuildAuto()
        {
            var d = new Dictionary<string, PostureTrack>(8, StringComparer.Ordinal);
            // 近战挥击：后引 → 前倾跨步劈出
            d["auto:Melee"] = new PostureTrack("auto:Melee", 0.55f,
                Rest(0f, PostureEase.Linear), K(0.11f, -10f, 1.08f, 0.90f, -0.08f, 0f, PostureEase.OutQuad),
                K(0.20f, 20f, 0.86f, 1.16f, 0.34f, 0f, PostureEase.InQuad), K(0.30f, 16f, 0.91f, 1.09f, 0.26f, 0f, PostureEase.Linear),
                K(0.42f, 5f, 0.98f, 1.01f, 0.08f, 0f, PostureEase.InOut), Rest(0.55f, PostureEase.InOut));
            // 远程出手：收拳蓄力 → 前推射出
            d["auto:Ranged"] = new PostureTrack("auto:Ranged", 0.55f,
                Rest(0f, PostureEase.Linear), K(0.12f, -8f, 1.07f, 0.92f, -0.07f, 0f, PostureEase.OutQuad),
                K(0.22f, 15f, 0.86f, 1.14f, 0.30f, 0f, PostureEase.InQuad), K(0.32f, 13f, 0.90f, 1.08f, 0.24f, 0f, PostureEase.Linear),
                K(0.44f, 4f, 0.98f, 1.01f, 0.07f, 0f, PostureEase.InOut), Rest(0.55f, PostureEase.InOut));
            // 咒蚀/指向：抬指前探
            d["auto:Hex"] = new PostureTrack("auto:Hex", 0.55f,
                Rest(0f, PostureEase.Linear), K(0.14f, -5f, 1.03f, 0.97f, -0.03f, 0f, PostureEase.OutQuad),
                K(0.24f, 11f, 0.95f, 1.06f, 0.20f, 0f, PostureEase.InQuad), K(0.36f, 9f, 0.98f, 1.03f, 0.16f, 0f, PostureEase.Linear),
                K(0.46f, 3f, 1.00f, 1.00f, 0.05f, 0f, PostureEase.InOut), Rest(0.55f, PostureEase.InOut));
            // 场地/落点：抬手蓄势 → 下踏按地
            d["auto:Field"] = new PostureTrack("auto:Field", 0.62f,
                Rest(0f, PostureEase.Linear), K(0.14f, -7f, 1.12f, 0.84f, -0.06f, 0.06f, PostureEase.OutQuad),
                K(0.26f, 12f, 1.08f, 0.82f, 0.10f, 0f, PostureEase.InQuad), K(0.36f, 9f, 1.05f, 0.90f, 0.07f, 0f, PostureEase.Linear),
                K(0.48f, 3f, 1.01f, 1.00f, 0.02f, 0f, PostureEase.InOut), Rest(0.62f, PostureEase.InOut));
            // 增益/护体：沉肩聚气 → 挺胸张开
            d["auto:Boon"] = new PostureTrack("auto:Boon", 0.60f,
                Rest(0f, PostureEase.Linear), K(0.16f, -3f, 1.05f, 0.92f, -0.04f, 0f, PostureEase.OutQuad),
                K(0.28f, 3f, 0.93f, 1.12f, 0.04f, 0.05f, PostureEase.OutBack), K(0.40f, 2f, 0.97f, 1.05f, 0.02f, 0.02f, PostureEase.InOut),
                Rest(0.60f, PostureEase.InOut));
            // 召唤：仰身举势 → 前挥指使
            d["auto:Summon"] = new PostureTrack("auto:Summon", 0.70f,
                Rest(0f, PostureEase.Linear), K(0.16f, -10f, 1.10f, 0.88f, -0.08f, 0.08f, PostureEase.OutQuad),
                K(0.30f, 14f, 0.88f, 1.14f, 0.28f, 0.03f, PostureEase.InQuad), K(0.42f, 11f, 0.93f, 1.07f, 0.20f, 0f, PostureEase.Linear),
                K(0.55f, 3f, 0.99f, 1.01f, 0.05f, 0f, PostureEase.InOut), Rest(0.70f, PostureEase.InOut));
            // 身法/位移：压身起跳 → 前窜落地
            d["auto:Mobility"] = new PostureTrack("auto:Mobility", 0.60f,
                Rest(0f, PostureEase.Linear), K(0.10f, 8f, 1.14f, 0.80f, -0.05f, 0f, PostureEase.OutQuad),
                K(0.22f, 26f, 0.82f, 1.20f, 0.48f, 0.12f, PostureEase.OutQuad), K(0.36f, 16f, 0.94f, 1.05f, 0.22f, 0.02f, PostureEase.InQuad),
                K(0.48f, 5f, 1.02f, 0.98f, 0.05f, 0f, PostureEase.InOut), Rest(0.60f, PostureEase.InOut));
            return d;
        }
    }
}
