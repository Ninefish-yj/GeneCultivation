using System;

namespace Code.Core
{
    public interface IFxHandle
    {
        void Kill();

        /// <summary>句柄代际快照：捕获句柄时记录，后续取用前比对是否同一代，避免误杀复用后的新特效。</summary>
        int Generation { get; }
    }

    public static class FxBridge
    {
        // 输入占用门控：被锁定时禁止相机缩放/拖拽；委托为空表示未被占用（不拦截）。
        public static Func<bool> InputLocked;

        public static bool CameraFree => InputLocked == null || !InputLocked();
    }
}
