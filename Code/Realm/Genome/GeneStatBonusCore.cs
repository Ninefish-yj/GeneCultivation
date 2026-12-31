using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>
    /// 基因属性加成 · 纯逻辑差量计算（不依赖 Actor / WorldBox，供单测直接复用）。
    /// 输入本轮期望加成 <paramref name="desired"/> 与上一轮已落地 <paramref name="applied"/>，
    /// 按属性归并出正负增量：上升项给正增量、下降 / 卸载项给负增量；
    /// desired 中缺失的项视为 0（即该项加成全量回退）。
    /// 非法值（NaN / 无穷 / 负值）按 0 处理；超过上限的期望先夹到上限；
    /// 增量绝对值小于 <see cref="DeltaEpsilon"/> 视为无变化，不输出。
    /// </summary>
    public static class GeneStatBonusCore
    {
        /// <summary>增量判等阈值：小于该值的差值不写属性，保证重复 Apply 幂等。</summary>
        public const float DeltaEpsilon = 0.01f;

        /// <summary>
        /// 计算每个属性本轮应落地的增量（正 = 加上，负 = 回退）。
        /// </summary>
        /// <param name="desired">本轮期望加成（属性名 → 数值），可为 null。</param>
        /// <param name="applied">上一轮已落地加成（属性名 → 数值），可为 null。</param>
        /// <param name="caps">属性上限表（属性名 → 上限），上限 &lt;= 0 表示不夹取，可为 null。</param>
        public static Dictionary<string, float> ComputeDeltas(
            IReadOnlyDictionary<string, float> desired,
            IReadOnlyDictionary<string, float> applied,
            IReadOnlyDictionary<string, float> caps)
        {
            var deltas = new Dictionary<string, float>();
            var keys = new HashSet<string>();
            if (desired != null)
            {
                foreach (string key in desired.Keys) keys.Add(key);
            }
            if (applied != null)
            {
                foreach (string key in applied.Keys) keys.Add(key);
            }

            foreach (string key in keys)
            {
                float d = Normalize(GetValue(desired, key));
                float a = Normalize(GetValue(applied, key));
                float cap = caps != null && caps.TryGetValue(key, out float c) ? c : 0f;
                if (cap > 0f && d > cap) d = cap;

                float delta = d - a;
                if (System.Math.Abs(delta) < DeltaEpsilon) continue;
                deltas[key] = delta;
            }
            return deltas;
        }

        private static float GetValue(IReadOnlyDictionary<string, float> map, string key)
        {
            if (map == null) return 0f;
            float v;
            return map.TryGetValue(key, out v) ? v : 0f;
        }

        private static float Normalize(float v)
        {
            if (float.IsNaN(v) || float.IsInfinity(v) || v < 0f) return 0f;
            return v;
        }
    }
}
