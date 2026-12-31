namespace Code.Combat.Moves
{
    /// <summary>
    /// 受击闪光节流（纯逻辑，不依赖 Unity）：同一受害者在窗口内只放行一次，
    /// 避免 AoE 多段命中把受击闪光叠满；窗口与 <see cref="CombatImpactPose"/> 的 0.07s 同目标去抖对齐，取 0.08s。
    /// 时钟时间由调用方传入（实机传 <c>Time.realtimeSinceStartup</c>），节流类本身可脱离 Unity 单测。
    /// </summary>
    public sealed class HitFlashThrottle
    {
        private readonly System.Collections.Generic.Dictionary<object, float> _last =
            new System.Collections.Generic.Dictionary<object, float>();
        private readonly float _window;

        public HitFlashThrottle(float window = 0.08f)
        {
            _window = window;
        }

        /// <summary>
        /// 尝试放行：<paramref name="now"/> 为调用方传入的时钟时间；窗口内重复命中返回 false。
        /// 键为 null 时不节流（直接放行）。
        /// </summary>
        public bool TryAllow(object key, float now)
        {
            if (key == null) return true;
            if (_last.TryGetValue(key, out float last) && now - last < _window) return false;
            _last[key] = now;
            return true;
        }

        /// <summary>单位离场/死亡时清掉其记录，避免字典随战斗累积。</summary>
        public void Forget(object key)
        {
            if (key != null) _last.Remove(key);
        }

        /// <summary>清空全部节流记录（世界切换/重开时用）。</summary>
        public void Clear()
        {
            _last.Clear();
        }
    }
}
