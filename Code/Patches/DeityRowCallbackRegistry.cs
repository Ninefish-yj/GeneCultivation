using System;
using System.Runtime.CompilerServices;

namespace Code.Patches
{
    /// <summary>
    /// 神格行点击回调注册表（纯逻辑，不依赖 Unity 类型，供单测直接复用）。
    /// 背景：ReligionDeityRowPatch 接管行回调时必须保留原版 / 其他模组挂的原回调，
    /// 不可直接覆盖或置空；行被重建 / 销毁时，条目随弱引用键自动回收，不泄漏委托。
    /// </summary>
    public sealed class DeityRowCallbackRegistry
    {
        private readonly ConditionalWeakTable<object, Delegate> _originals =
            new ConditionalWeakTable<object, Delegate>();

        /// <summary>
        /// 首次接管行时记录接管前的原回调（可能为 null）；已接管过则回灌既有原回调，
        /// 重复 Postfix 不会把上一轮包装器误记为原回调（避免包装器递归嵌套）。
        /// </summary>
        public T RecordOriginal<T>(object row, T current) where T : Delegate
        {
            if (row == null) return current;
            Delegate orig;
            if (!_originals.TryGetValue(row, out orig))
            {
                orig = current;
                _originals.Add(row, orig);
            }
            return (T)orig;
        }

        /// <summary>
        /// 恢复接管前记录的原回调并注销记录；从未接管过返回 null。
        /// </summary>
        public T Restore<T>(object row) where T : Delegate
        {
            if (row == null) return null;
            Delegate orig;
            if (_originals.TryGetValue(row, out orig))
            {
                _originals.Remove(row);
                return (T)orig;
            }
            return null;
        }

        /// <summary>该行是否已被本注册表接管过。</summary>
        public bool IsTracked(object row)
        {
            return row != null && _originals.TryGetValue(row, out _);
        }
    }
}
