using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 像素动画推进时钟：实机 PxLayerView 与离线 pxfx-render 共用同一套 120Hz 细分（上限 24 子步），
    /// 保证同一时刻 t 的帧状态一致。
    /// </summary>
    public static class PxStageClock
    {
        public const float SubStepHz = 120f;
        public const int MaxSubSteps = 24;

        public static void Advance(IPxEffect pFx, float pDt)
        {
            if (pFx == null || pDt <= 0f || float.IsNaN(pDt) || float.IsInfinity(pDt)) return;
            int sub = (int)Math.Ceiling(pDt * SubStepHz - 1e-6f);
            if (sub < 1) sub = 1;
            if (sub > MaxSubSteps) sub = MaxSubSteps;
            float subDt = pDt / sub;
            for (int i = 0; i < sub; i++) pFx.Update(subDt);
        }
    }
}