// ============================================================
// 单位窗·超能能量条：文本接管锚点
//
// 背景：原版 StatBar 在 OnEnable / Start / 布局尺寸变化 / 点击按钮时
// 都会 restartBar() → setBar(..., pUpdateText: true)，用内部缓存的
// 计数器值跑 DOUpCounter 重写 textField。本模组的条文本是手写缩写
// （当前/上限），与原版计数器口径不同；若放任原版重放，文本会被覆盖
// 成缓存的比例值（比例×1000 的裸数字），看起来像"点一下数值就变了"。
//
// 职责：锚点只负责把 textField 维持在模组给定的期望值；条宽补间仍交
// 原版 StatBar，本组件不碰宽度。
// ============================================================

using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    /// <summary>把能量条文本锁定为模组给定的缩写串，纠正原版计数器的覆盖写入。</summary>
    public sealed class AbilityEnergyBarTextAnchor : MonoBehaviour
    {
        private Text _text;
        private string _expected = string.Empty;

        /// <summary>绑定条上的文本组件（模板复制时已存在）。</summary>
        public void Bind(Text pText)
        {
            _text = pText;
            if (_text != null && _text.text != _expected) _text.text = _expected;
        }

        /// <summary>登记期望显示的文本；立即同步一次，剩余覆盖由 LateUpdate 兜底。</summary>
        public void SetExpected(string pText)
        {
            _expected = pText ?? string.Empty;
            if (_text != null && _text.text != _expected) _text.text = _expected;
        }

        private void LateUpdate()
        {
            if (_text != null && _text.text != _expected) _text.text = _expected;
        }
    }
}
