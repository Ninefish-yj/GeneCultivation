// ============================================================
// 战斗表现层 · 瞬时停顿（GeneCultivation）
// 思路：把"停顿"当作一个可申请的时间信用额度——申请者给出想要的停顿时长，
// 系统在冷却窗口内只接受一次，并按真实时间逐帧归还，避免大战场连续顿帧。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFxHitStop
    {
        /// <summary>同一个冷却窗口内最多接受一次申请（真实秒）</summary>
        private const float WindowSeconds = 1.8f;
        /// <summary>单帧最多归还的时长，防止一帧把整段停顿吞掉</summary>
        private const float MaxReturnPerFrame = 0.05f;
        /// <summary>镜头拉到这个尺寸以上视为"看全局"，不触发停顿</summary>
        private const float FarCameraSize = 45f;

        private static float _creditLeft;
        private static float _windowEnd;

        /// <summary>世界是否仍处于停顿中</summary>
        public static bool Active => _creditLeft > 0f;

        /// <summary>
        /// 申请一次停顿：仅在镜头较近、冲击点在屏幕内、冷却窗口已过时生效。
        /// 多次申请取较长的剩余时长（不会叠加）。
        /// </summary>
        public static void Request(Vector2 pWhere, float pSeconds)
        {
            if (World.world == null || pSeconds <= 0f) return;
            // v0.47.3：高倍速下不申请停顿。击停会让 checkMainSimulationUpdate 整帧跳掉（Prefix 返回 false），
            // 倍速越高单次跳帧丢掉的模拟进度越多 → 表现为"开了万倍速世界反而不动"（伪卡死）。
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            Camera view = Camera.main;
            if (view == null) return;
            if (view.orthographicSize > FarCameraSize) return;
            if (!CombatFxCore.OnScreen(pWhere, 0f)) return;

            float realNow = Time.unscaledTime;
            if (realNow < _windowEnd) return;

            _windowEnd = realNow + WindowSeconds;
            _creditLeft = pSeconds > _creditLeft ? pSeconds : _creditLeft;
        }

        /// <summary>按真实时间逐帧归还停顿额度（世界冻结时游戏时间不走）</summary>
        public static void Tick()
        {
            if (_creditLeft <= 0f) return;
            float spend = Time.unscaledDeltaTime;
            if (spend > MaxReturnPerFrame) spend = MaxReturnPerFrame;
            _creditLeft -= spend;
            if (_creditLeft < 0f) _creditLeft = 0f;
        }

        /// <summary>立即清除（换世界/重载时调用）</summary>
        public static void Clear()
        {
            _creditLeft = 0f;
            _windowEnd = 0f;
        }
    }
}