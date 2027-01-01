using System;

namespace Code.Dimension
{
    /// <summary>每个可见单位单独保存上一拍的落点。只在相邻逻辑拍之间插值，不回写存档坐标。</summary>
    internal struct DimensionActorMotion
    {
        private bool _initialized;
        private double _lastTime;
        private int _fromX, _fromY, _toX, _toY;
        internal float X { get; private set; }
        internal float Y { get; private set; }
        internal bool Walking => _fromX != _toX || _fromY != _toY;
        internal int Direction => _toX - _fromX;

        /// <summary>返回是否需要写入显示坐标。暂停时同一时刻反复采样不会推进动作。</summary>
        internal bool Sample(int x, int y, double time, bool resumed)
        {
            const int rate = DimensionEcology.StepsPerSecond;
            double tick = Math.Floor(time * rate);
            double previous = Math.Floor(_lastTime * rate);
            bool changed = x != _toX || y != _toY;
            bool snap = !_initialized || resumed || time < _lastTime || time - _lastTime >= 1d / rate
                || (changed && (tick != previous + 1 || Math.Abs(x - _toX) > 1 || Math.Abs(y - _toY) > 1));
            _lastTime = time;
            if (snap || tick != previous)
            {
                _fromX = snap ? x : _toX;
                _fromY = snap ? y : _toY;
                _toX = x;
                _toY = y;
            }
            // 对齐世界时钟的逻辑拍边界，避免渲染帧率不同造成累积延迟。
            float t = (float)(time * rate - tick);
            float px = _fromX + (_toX - _fromX) * t;
            float py = _fromY + (_toY - _fromY) * t;
            bool dirty = !_initialized || X != px || Y != py;
            _initialized = true;
            X = px;
            Y = py;
            return dirty;
        }
    }
}
