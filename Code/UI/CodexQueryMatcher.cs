using System;
using System.Collections.Generic;
using System.Linq;

namespace Code.UI
{
    /// <summary>
    /// 图鉴 / 技巧库条目名称检索纯规则（无 UnityEngine / Actor 依赖，可单测）。
    ///
    /// 口径：
    ///   · 查询串按空白与标点切词，每个词都必须在「中文名 / 英文名 / 条目 id / 系列标签」任一 haystack 中出现才算命中（AND 语义）；
    ///   · 大小写、全半角空白归一化；空查询串视为匹配全部条目；
    ///   · 只做子串包含匹配，不做拼音 / 模糊拼写纠正（避免误命中与维护成本）。
    /// 面板侧只负责把条目字段喂进来并渲染命中集合，匹配规则全部在本类内，便于离线单测与跨面板复用。
    /// </summary>
    public static class CodexQueryMatcher
    {
        /// <summary>归一化：去首尾空白、折叠内部空白、转小写；null/空串返回 ""。</summary>
        public static string Normalize(string pText)
        {
            if (string.IsNullOrEmpty(pText)) return string.Empty;
            var chars = pText.Trim().ToLowerInvariant();
            if (chars.Length == 0) return string.Empty;
            var sb = new System.Text.StringBuilder(chars.Length);
            bool lastSpace = false;
            foreach (char c in chars)
            {
                bool space = char.IsWhiteSpace(c) || c == '_' || c == '-' || c == '/';
                if (space)
                {
                    if (!lastSpace && sb.Length > 0) sb.Append(' ');
                    lastSpace = true;
                }
                else
                {
                    sb.Append(c);
                    lastSpace = false;
                }
            }
            return sb.ToString();
        }

        /// <summary>把查询串切成非空词元；空白 / 标点 / 下划线 / 连字符 / 斜杠均为分隔符。</summary>
        public static IReadOnlyList<string> Tokenize(string pQuery)
        {
            var tokens = new List<string>();
            string norm = Normalize(pQuery);
            if (norm.Length == 0) return tokens;
            foreach (var raw in norm.Split(' ', '_', '-', '/', ',', '、', '，'))
            {
                if (!string.IsNullOrEmpty(raw)) tokens.Add(raw);
            }
            return tokens;
        }

        /// <summary>单条目匹配：查询为空时恒命中；否则每个词元都要在任一 haystack 中出现。</summary>
        public static bool Matches(string pQuery, string pNameZh, string pNameEn, string pId, params string[] pTags)
        {
            var tokens = Tokenize(pQuery);
            if (tokens.Count == 0) return true;

            var haystack = new List<string>(4)
            {
                Normalize(pNameZh),
                Normalize(pNameEn),
                Normalize(pId),
            };
            if (pTags != null)
            {
                foreach (var tag in pTags) haystack.Add(Normalize(tag));
            }

            foreach (var token in tokens)
            {
                bool hit = false;
                foreach (var field in haystack)
                {
                    if (field.Length > 0 && field.Contains(token)) { hit = true; break; }
                }
                if (!hit) return false;
            }
            return true;
        }

        /// <summary>按检索词过滤一组条目；查询为空时原样返回（保持原顺序）。</summary>
        public static List<T> Filter<T>(IEnumerable<T> pItems,
            Func<T, string> pNameZh, Func<T, string> pNameEn, Func<T, string> pId,
            Func<T, string[]> pTags, string pQuery)
        {
            var result = new List<T>();
            if (pItems == null) return result;
            bool hasQuery = Tokenize(pQuery).Count > 0;
            foreach (var item in pItems)
            {
                if (item == null) continue;
                if (!hasQuery) { result.Add(item); continue; }
                string[] tags = pTags != null ? pTags(item) : null;
                if (Matches(pQuery, pNameZh(item), pNameEn(item), pId(item), tags)) result.Add(item);
            }
            return result;
        }
    }
}
