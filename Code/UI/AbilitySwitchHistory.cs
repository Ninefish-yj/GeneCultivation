using System.Collections.Generic;

namespace Code.UI
{
    /// <summary>
    /// 单位主超能「换用」的历史栈（纯逻辑，无 UnityEngine 依赖，可直接单测）。
    /// 语义：每次玩家手动换超能成功，把**切换前**的主超能 id 压栈；
    /// 「返回上一个超能」= 弹出栈顶切回去（等于撤销刚才那次换超能，方便来回对比试用）。
    /// 口径：相邻重复不入栈；最多保留 <see cref="MaxDepth"/> 条，超限丢最旧；空 id 不入栈。
    /// </summary>
    public sealed class AbilitySwitchHistory
    {
        /// <summary>历史深度上限（超限丢最旧）。</summary>
        public const int MaxDepth = 32;

        private readonly List<string> _ids = new List<string>(MaxDepth);

        /// <summary>栈内条数。</summary>
        public int Count { get { return _ids.Count; } }

        /// <summary>是否还能返回上一个超能。</summary>
        public bool CanBack { get { return _ids.Count > 0; } }

        /// <summary>栈顶（下一次「返回」的目标）；空栈返回 null。</summary>
        public string Peek()
        {
            return _ids.Count > 0 ? _ids[_ids.Count - 1] : null;
        }

        /// <summary>压入切换前的主超能 id；空 id 与"与栈顶相同"都不入栈，返回是否真的入栈。</summary>
        public bool Push(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return false;
            if (_ids.Count > 0 && _ids[_ids.Count - 1] == pId) return false;
            _ids.Add(pId);
            while (_ids.Count > MaxDepth) _ids.RemoveAt(0);
            return true;
        }

        /// <summary>弹出栈顶并返回；空栈返回 null。</summary>
        public string Back()
        {
            if (_ids.Count == 0) return null;
            string id = _ids[_ids.Count - 1];
            _ids.RemoveAt(_ids.Count - 1);
            return id;
        }

        /// <summary>清空历史（换单位/关闭面板时用）。</summary>
        public void Clear()
        {
            _ids.Clear();
        }

        /// <summary>只读快照（测试与调试用），栈底在前。</summary>
        public IReadOnlyList<string> Snapshot()
        {
            return _ids.ToArray();
        }
    }
}
