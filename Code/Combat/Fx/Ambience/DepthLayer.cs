// ============================================================
// 文件: Code/Combat/Fx/Ambience/DepthLayer.cs
// 归属: CombatFx（三层纵深叠加）
// 职责: 定义前景 / 中景 / 背景三个纵深平面，以及各平面在尺寸、透明度、
//       速度上的分层倍率。出图时按所在平面取倍率，形成前后景层次感。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>演出纵深平面。</summary>
    public enum DepthPlane
    {
        /// <summary>前景：近景碎屑 / 近景光束，尺寸略大、速度快、透明度偏高。</summary>
        Foreground,

        /// <summary>中景：主体法阵 / 光柱，标准尺寸与透明度。</summary>
        Midground,

        /// <summary>背景：云雾 / 暗幕 / 远景光环，尺寸偏大、速度慢、透明度低。</summary>
        Background,
    }

    /// <summary>各纵深平面的分层倍率（骨架默认值，后续按观感微调）。</summary>
    public static class DepthLayer
    {
        /// <summary>尺寸倍率。</summary>
        public static float SizeScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 1.15f;
                case DepthPlane.Background: return 1.3f;
                default: return 1f;
            }
        }

        /// <summary>透明度倍率（0..1 系数，乘到粒子 alpha 上）。</summary>
        public static float AlphaScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 0.9f;
                case DepthPlane.Background: return 0.45f;
                default: return 1f;
            }
        }

        /// <summary>速度倍率（漂移 / 扩散快慢）。</summary>
        public static float SpeedScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 1.25f;
                case DepthPlane.Background: return 0.6f;
                default: return 1f;
            }
        }

        /// <summary>纵深平面对应的渲染层（背景压单位后，前景压单位前）。</summary>
        public static FxLayer ToLayer(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return FxLayer.Top;
                case DepthPlane.Background: return FxLayer.Behind;
                default: return FxLayer.Over;
            }
        }
    }
}
