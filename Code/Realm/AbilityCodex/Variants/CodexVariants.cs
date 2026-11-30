// ============================================================
// 文件: CodexVariants.cs
// 职责: 演法变体的静态注册表（按条目 Id 索引）。
// 说明: 阶段 1 为空表——所有条目回退主形态，行为零变化；
//       阶段 2 在 Register() 内按系试点登记，不改本文件结构。
// ============================================================

using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    public static class CodexVariants
    {
        /// <summary>软上限：单条目变体数建议 ≤4，超出在数据层收敛（方案 12.7）。</summary>
        public const int PerEntrySoftLimit = 4;

        private static readonly Dictionary<string, List<CodexVariant>> _byEntry =
            new Dictionary<string, List<CodexVariant>>(StringComparer.Ordinal);

        private static readonly CodexVariant[] _empty = new CodexVariant[0];

        static CodexVariants()
        {
            Register();
        }

        /// <summary>变体登记入口；阶段 1 留空，仅建立结构。</summary>
        private static void Register()
        {
            // 阶段 2 试点示例（勿在无演法设计依据时填写）：
            // Add(new CodexVariant("sprite_012", "attack", "直射", "…",
            //     CodexVariantRole.Strike, CodexVariantRoute.Line, "ember"));
        }

        private static void Add(CodexVariant pVariant)
        {
            if (pVariant == null || string.IsNullOrEmpty(pVariant.EntryId)) return;

            List<CodexVariant> list;
            if (!_byEntry.TryGetValue(pVariant.EntryId, out list))
            {
                list = new List<CodexVariant>(PerEntrySoftLimit);
                _byEntry[pVariant.EntryId] = list;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].VariantId, pVariant.VariantId, StringComparison.Ordinal)) return;
            }
            list.Add(pVariant);
        }

        /// <summary>某条目的全部变体；无变体返回空数组（不返回 null，调用方无需判空）。</summary>
        public static IReadOnlyList<CodexVariant> Of(string pEntryId)
        {
            if (string.IsNullOrEmpty(pEntryId)) return _empty;
            List<CodexVariant> list;
            return _byEntry.TryGetValue(pEntryId, out list) ? (IReadOnlyList<CodexVariant>)list : _empty;
        }

        /// <summary>已登记变体总数（诊断用）。</summary>
        public static int Count
        {
            get
            {
                int n = 0;
                foreach (KeyValuePair<string, List<CodexVariant>> kv in _byEntry) n += kv.Value.Count;
                return n;
            }
        }
    }
}
