using System;
using UnityEngine;

namespace Code.Core
{
    public interface IFxHandle
    {
        void Kill();

        /// <summary>句柄代际快照：捕获句柄时记录，后续取用前比对是否同一代，避免误杀复用后的新特效。</summary>
        int Generation { get; }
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

    public static class FxBridge
    {
        // 输入占用门控：被锁定时禁止相机缩放/拖拽；委托为空表示未被占用（不拦截）。
        public static Func<bool> InputLocked;

        public static bool CameraFree => InputLocked == null || !InputLocked();

        /// <summary>裂隙生成：播破开段并把最大张开帧挂成常驻定格，返回定格帧句柄（失败返回 null）。</summary>
        public static Func<RiftLook, IFxHandle> RiftOpening;

        /// <summary>裂隙消散：播收拢淡出段（定格帧由内容层先行 Kill）。</summary>
        public static Action<RiftLook> RiftClosing;

        /// <summary>卸载裂隙演出实现（世界销毁/换档时由表现层调用，避免持有旧世界委托）。</summary>
        public static void UnwireRift()
        {
            RiftOpening = null;
            RiftClosing = null;
        }

        // ===== 维度空间奇观演出（C 方向）：内容层只报"在哪发生"，像素表现层负责画面 =====
        /// <summary>空间升档（投影/固化）或小世界承继：天穹极光 + 贯地光柱（主世界可见）。</summary>
        public static Action<Vector2> DimensionStageOpenFx;
        /// <summary>空间崩解 / 无主遗迹：黯淡极光（主世界可见）。</summary>
        public static Action<Vector2> DimensionStageDeclineFx;
        /// <summary>能量潮汐：青蓝极光 + 祝福光柱。</summary>
        public static Action<Vector2> DimensionTideFx;
        /// <summary>空间裂缝前兆：紫色天幕微光。</summary>
        public static Action<Vector2> DimensionRiftOmenFx;
        /// <summary>虚空入侵前兆：天幕浮出虚空之眼。</summary>
        public static Action<Vector2> DimensionInvasionOmenFx;
        /// <summary>雏形开辟 / 空间升级 / 充能 / 居民入域：小型光柱（雏形只有小范围微光）。</summary>
        public static Action<Vector2> DimensionUpgradeFx;
        /// <summary>能量生命诞生：祝福光柱。</summary>
        public static Action<Vector2> DimensionLifeformFx;
        /// <summary>虚空入侵者降临落点。</summary>
        public static Action<Vector2> DimensionInvaderFx;
        /// <summary>入侵者被击溃的爆点。</summary>
        public static Action<Vector2> DimensionInvaderBurstFx;

        /// <summary>卸载维度空间演出实现。</summary>
        public static void UnwireDimension()
        {
            DimensionStageOpenFx = null;
            DimensionStageDeclineFx = null;
            DimensionTideFx = null;
            DimensionRiftOmenFx = null;
            DimensionInvasionOmenFx = null;
            DimensionUpgradeFx = null;
            DimensionLifeformFx = null;
            DimensionInvaderFx = null;
            DimensionInvaderBurstFx = null;
        }
    }
}
