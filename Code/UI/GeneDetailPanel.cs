// ============================================================
// 文件: GeneDetailPanel.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: 选中基因详情面板——用原版 KeyValueFieldStats 预制体画出整齐的属性列表
// ============================================================

using System;
using UnityEngine;

namespace Code.UI
{
    /// <summary>选中基因详情面板（KeyValueFieldStats 风格）</summary>
    public static class GeneDetailPanel
    {
        /// <summary>每帧调用，检测选中基因变化并刷新详情面板</summary>
        public static void Tick(GeneEditor editor)
        {
            // 暂时空实现，先确保编译通过
        }

        /// <summary>隐藏面板（会话结束时调用）</summary>
        public static void Hide()
        {
            // 暂时空实现
        }
    }
}
