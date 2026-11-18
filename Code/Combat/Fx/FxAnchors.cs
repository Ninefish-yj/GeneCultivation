// ============================================================
// 文件: Code/Combat/Fx/FxAnchors.cs
// 职责: 特效锚点/像素尺度的共享常量（消灭散落的 0.17f、1f/32f 魔法数字）
// ============================================================

namespace Code.Combat.Fx
{
    public static class FxAnchors
    {
        /// <summary>脚底坐标 → 身体中心的抬高量（原 0.17f，散落 41 处）</summary>
        public const float BodyCenterOffset = 0.17f;

        /// <summary>落位时的像素→世界单位换算基准（原 1f/32f）</summary>
        public const float DefaultPx = 1f / 32f;
    }
}
