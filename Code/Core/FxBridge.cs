using System;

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
    }
}
