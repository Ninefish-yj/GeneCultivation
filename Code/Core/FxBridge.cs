// ============================================================
// 表现层门面（v1.0.3）
//
// 解决的问题：World 内容层（Code/Disaster）原先直接 using Code.Combat.Fx，
// 拿 CombatFxParticle / CombatFxCore / CombatFxArt 现拼虚空裂隙的演出，
// 在模块边界检查里构成一条 World → Combat 的逆向依赖（表现层不该被内容层反向引用）。
//
// 做法是依赖倒置：
//   · 抽象与数据放在 Core（内容层与表现层都允许依赖 Core）；
//   · 具体实现留在 Code/Combat/Fx/Effects/VoidRiftFx.cs，由 ModClass 启动时装配；
//   · 未装配（单元测试、关闭渲染的构建）时全部降级为空操作，逻辑侧不受影响。
// ============================================================
using System;
using UnityEngine;

namespace Code.Core
{
    /// <summary>粒子句柄的最小抽象：内容层只保留「能把它收掉」这一个能力，
    /// 不感知具体特效类型（CombatFxParticle）。</summary>
    public interface IFxHandle
    {
        /// <summary>请求结束该粒子（标记 Life=0，真正回收走特效主循环）。</summary>
        void Kill();
    }

    /// <summary>裂隙外观参数：内容层能提供、表现层需要的全部信息（世界坐标 + 视觉倍率）。</summary>
    public struct RiftLook
    {
        public float X;
        public float Y;
        /// <summary>视觉倍率（裂隙随机大小，&lt;0.8 由表现层抬到 0.8）。</summary>
        public float Scale;

        public RiftLook(float pX, float pY, float pScale)
        {
            X = pX;
            Y = pY;
            Scale = pScale;
        }
    }

    /// <summary>
    /// 虚空裂隙演出总线：内容层发意图，表现层装实现。
    /// 三个入口都为 null 时调用方必须静默跳过——表现层缺失只影响观感，不影响裂隙本身的数据流转。
    /// </summary>
    public static class FxBridge
    {
        /// <summary>裂隙生成：播破开段并把最大张开帧挂成常驻定格，返回定格帧句柄（失败返回 null）。</summary>
        public static Func<RiftLook, IFxHandle> RiftOpening;

        /// <summary>裂隙消散：播收拢淡出段（定格帧由内容层先行 Kill）。</summary>
        public static Action<RiftLook> RiftClosing;

        /// <summary>虚空能量爆发：贴地暗紫涟漪环 + 上升旋涡（位置 + 视觉倍率）。</summary>
        public static Action<Vector2, float> VoidBurst;

        /// <summary>空间撕裂：位置 + 主色 + 强度（维度裂缝等场景用）。</summary>
        public static Action<Vector2, Color, int> SpaceTear;

        /// <summary>屏幕震动总闸（表现层按用户配置回填；未装配时视为允许）。</summary>
        public static Func<bool> ShakeAllowed;

        /// <summary>镜头是否正被演出占用（突破推近等）。输入层据此屏蔽滚轮缩放与拖拽平移。</summary>
        public static Func<bool> InputLocked;

        /// <summary>当前是否已装配表现层（诊断用）。</summary>
        public static bool Wired => RiftOpening != null || RiftClosing != null || VoidBurst != null;

        /// <summary>屏幕震动是否放行（未装配表现层时放行，行为与旧版一致）。</summary>
        public static bool ShakeOn => ShakeAllowed == null || ShakeAllowed();

        /// <summary>玩家能否操作镜头（未装配表现层时恒可操作）。</summary>
        public static bool CameraFree => InputLocked == null || !InputLocked();

        /// <summary>卸载全部实现（世界销毁/换档时由表现层调用，避免持有旧世界的委托）。</summary>
        public static void Unwire()
        {
            RiftOpening = null;
            RiftClosing = null;
            VoidBurst = null;
            SpaceTear = null;
            ShakeAllowed = null;
            InputLocked = null;
        }
    }
}
