// ============================================================
// 文件: Code/Combat/Fx/Ambience/AmbientDirector.cs
// 归属: CombatFx（环境氛围联动）
// 职责: 环境异象的进入 / 保持 / 退出调度——压暗天色、偏色、云雨雪雾等。
//
// 重要边界: 原版天气 / 地图天色 / 全局色调 / Tile 染色 / 光照的可调用 API 尚未在
// 反编译中逐一核实。本骨架只维护氛围状态与生命周期，对应原版调用集中在
// ApplyPreset / RestorePreset 两处 TODO，核实 API 前不臆造字段、不直接调用。
// 粒子类氛围（雾 / 余烬 / 飘雪）可改走 ParticleFieldDirector，无需等待天气 API。
//
// 挂载: 由 CombatFxDirector.Tick() 每帧调用 Tick()；ClearAll() 调用 Clear()。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AmbientDirector
    {
        private sealed class ActiveAmbient
        {
            public AmbientPreset Preset;
            public Vector2 Anchor;
            public float Age;
        }

        private static ActiveAmbient _active;

        public static bool IsActive => _active != null;

        /// <summary>进入一套氛围预设。重复 Push 覆盖当前激活项。</summary>
        public static void Push(AmbientPreset preset, Vector2 anchor)
        {
            if (preset == null) return;
            _active = new ActiveAmbient { Preset = preset, Anchor = anchor, Age = 0f };
            ApplyPreset(preset, anchor);
        }

        /// <summary>退出当前氛围，恢复默认环境。</summary>
        public static void Release()
        {
            if (_active == null) return;
            RestorePreset(_active.Preset);
            _active = null;
        }

        /// <summary>每帧驱动：有限时长氛围到期自动退出。</summary>
        public static void Tick()
        {
            if (_active == null) return;
            if (_active.Preset.Duration < 0f) return;

            _active.Age += Time.unscaledDeltaTime;
            if (_active.Age >= _active.Preset.Duration) Release();
        }

        /// <summary>换世界 / 存档切换清空。</summary>
        public static void Clear()
        {
            if (_active != null) RestorePreset(_active.Preset);
            _active = null;
        }

        // ------------------------------------------------- 待 API 核实填充 --
        // TODO(反编译核实): 以下两类调用需先在原版反编译中确认真实可用入口与字段语义，
        // 禁止凭名称臆造。已在云主机副本见到的相关类：RainState(Add/Remove)、
        // Cloud/CloudLibrary、EffectDataRain、DivineLight/LightBlob/LightRenderer；
        // 全局天色 / Camera 背景色 / Tile 染色 / 光照强度入口待在完整反编译中定位。

        private static void ApplyPreset(AmbientPreset preset, Vector2 anchor)
        {
            // 占位：按 preset 压暗天色 / 偏色 / 起云落雨起雾。核实 API 后在此填充。
        }

        private static void RestorePreset(AmbientPreset preset)
        {
            // 占位：撤销 ApplyPreset 的环境改动，恢复默认天色 / 天气 / 光照。
        }
    }
}
