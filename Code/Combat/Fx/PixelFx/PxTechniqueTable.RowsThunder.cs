using System;
using System.Collections.Generic;

// 性能与移植说明：本文件只放技巧演出的序列表与纯判定，不引 UnityEngine，便于单元测试直接跑。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷系样板技巧演出表（sprite_282..290 各 2 条，共 18 行；与 TechniqueRowsThunder 一一对应）。
    /// 锚点口径同基底：自身增益/身法贴施法者；贴地铺场贴落点地面；斩击/投射/连线/咒蚀贴落点。
    /// </summary>
    public static partial class PxTechniqueTable
    {
        internal static readonly Dictionary<string, PxLayerSpec[]> RowsThunder = new Dictionary<string, PxLayerSpec[]>(StringComparer.Ordinal)
        {
            // ── 电弧指（sprite_282）──
            { "tq_arc_slash", new[] { new PxLayerSpec("px-tech-arc_slash", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_arc_shot", new[] { new PxLayerSpec("px-tech-arc_shot", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── 落雷（sprite_283）──
            { "tq_drop_launch", new[] { new PxLayerSpec("px-tech-drop_launch", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_drop_beam", new[] { new PxLayerSpec("px-tech-drop_bolt", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── 连锁闪（sprite_284）──
            { "tq_chain_leap", new[] { new PxLayerSpec("px-tech-chain_leap", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chain_dart", new[] { new PxLayerSpec("px-tech-chain_dart", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── 麻索（sprite_285）──
            { "tq_lash_wrap", new[] { new PxLayerSpec("px-tech-lash_wrap", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_lash_trip", new[] { new PxLayerSpec("px-tech-lash_trip", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 雷云覆顶（sprite_286）──
            { "tq_cloud_veil", new[] { new PxLayerSpec("px-tech-cloud_veil", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_cloud_drizzle", new[] { new PxLayerSpec("px-tech-cloud_drizzle", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── 雷躯（sprite_287）──
            { "tq_veins_guard", new[] { new PxLayerSpec("px-tech-veins_guard", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_veins_charge", new[] { new PxLayerSpec("px-tech-veins_charge", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── 踏雷行（sprite_288）──
            { "tq_step_dash", new[] { new PxLayerSpec("px-tech-step_dash", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_step_afterglow", new[] { new PxLayerSpec("px-tech-step_afterglow", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── 雷柱镇（sprite_289）──
            { "tq_pillar_strike", new[] { new PxLayerSpec("px-tech-pillar_strike", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_pillar_pin", new[] { new PxLayerSpec("px-tech-pillar_pin", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 雷主（sprite_290）──
            { "tq_lord_command", new[] { new PxLayerSpec("px-tech-lord_command", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_lord_summon", new[] { new PxLayerSpec("px-tech-lord_summon", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
        };
    }
}
