// ============================================================
// 文件: ExternalFx.Contract.cs
// 归属: Code.Combat.Fx.External
// 职责: 外部序列帧（AI 手绘/美术 PNG）的数据契约与通用规格常量。
// 说明: 素材全部为本模组原创生产；本层只定义帧书结构与清单规格，
//       不复制任何第三方模组的贴图、形象、命名或设定。
//       加载/缓存逻辑见 ExternalFxLibrary.cs；meta 解析见 ExternalFxMeta.cs。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>特效图层（对应清单 Ground / Behind / Over / Top / Cine）。</summary>
    internal enum ExternalFxLayer
    {
        /// <summary>地面：裂缝、血泊、法阵、尘环。</summary>
        Ground = 0,
        /// <summary>角色后：残影、背景虚影、大范围烟幕。</summary>
        Behind = 1,
        /// <summary>角色前：主要能量体、光柱、浪头。</summary>
        Over = 2,
        /// <summary>顶层：火花、碎片、高光、白闪。</summary>
        Top = 3,
        /// <summary>电影层：终极技暗幕中仍需可见的核心。</summary>
        Cine = 4
    }

    /// <summary>混合模式：普通 alpha / 加色（能量核心）。</summary>
    internal enum ExternalFxBlend
    {
        Alpha = 0,
        Additive = 1
    }

    /// <summary>外部序列帧书：一个特效目录加载后的结果。素材缺失时 <see cref="Ready"/> 为 false，调用方回退现有程序化图元。</summary>
    internal struct ExternalFxBook
    {
        /// <summary>按帧号升序排列的帧；空表示无外部素材。</summary>
        internal Sprite[] Frames;
        /// <summary>播放帧率（清单默认 24 fps）。</summary>
        internal float Fps;
        /// <summary>是否循环（常驻光环/循环场为 true，单次演出为 false）。</summary>
        internal bool Loop;
        /// <summary>轴心 X（0..1），中心类 0.5。</summary>
        internal float PivotX;
        /// <summary>轴心 Y（0..1），中心类 0.5，地面类 0.15。</summary>
        internal float PivotY;
        /// <summary>每单位像素（清单默认 64）。</summary>
        internal float Ppu;
        /// <summary>建议挂载图层。</summary>
        internal ExternalFxLayer Layer;
        /// <summary>建议混合模式。</summary>
        internal ExternalFxBlend Blend;
        /// <summary>来源特效 id（目录名）。</summary>
        internal string SourceId;

        internal bool Ready { get { return Frames != null && Frames.Length > 0; } }
        internal int FrameCount { get { return Frames == null ? 0 : Frames.Length; } }
    }

    /// <summary>清单通用规格常量（见《特效美术清单.md》第一章）。</summary>
    internal static class ExternalFxSpec
    {
        /// <summary>画布边长（px）。</summary>
        internal const int CanvasSize = 242;
        /// <summary>四周安全边（px）。</summary>
        internal const int SafeMargin = 8;
        /// <summary>默认帧率。</summary>
        internal const float DefaultFps = 24f;
        /// <summary>默认 PPU。</summary>
        internal const float DefaultPpu = 64f;
        internal const float CenterPivotX = 0.5f;
        internal const float CenterPivotY = 0.5f;
        internal const float GroundPivotY = 0.15f;
        /// <summary>素材根目录（相对 GameResources）。</summary>
        internal const string RootDir = "effects";
    }
}
