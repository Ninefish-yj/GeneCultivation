// ============================================================
// 文件: Code/Combat/Fx/Ambience/AmbientState.cs
// 归属: CombatFx（环境氛围联动）
// 职责: 一套环境异象预设——天色压暗、色调倾向、云 / 雨 / 雾与影响范围、时长。
// 说明: 本文件只承载氛围参数；对应的原版天气 / 天色 / 光照 API 语义尚未在
//       反编译中核实，落地调用见 AmbientDirector 内的 TODO 占位，核实前不臆造字段。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>全局色调倾向（骨架枚举，具体着色方式待 API 核实后确定）。</summary>
    public enum AmbientTint
    {
        /// <summary>不偏色。</summary>
        None,
        /// <summary>整体压暗（威压 / 蓄力）。</summary>
        Darken,
        /// <summary>泛红（杀伐 / 火域）。</summary>
        Redden,
        /// <summary>偏冷（冰域 / 雷罚）。</summary>
        Chill,
        /// <summary>泛金（神性 / 突破）。</summary>
        Golden,
    }

    /// <summary>环境氛围预设。</summary>
    public sealed class AmbientPreset
    {
        public AmbientTint Tint = AmbientTint.None;

        /// <summary>天色压暗强度 0..1。</summary>
        public float SkyAlpha;

        /// <summary>色调偏移强度 0..1。</summary>
        public float TintStrength;

        /// <summary>云量 0..1（占位，待天气 API 核实）。</summary>
        public float CloudAmount;

        /// <summary>是否降雨（占位，待天气 API 核实）。</summary>
        public bool Rain;

        /// <summary>雾气密度 0..1（占位）。</summary>
        public float FogDensity;

        /// <summary>影响半径（格）。</summary>
        public float Radius = 6f;

        /// <summary>持续时间（秒）；-1 = 持续到显式 Release。</summary>
        public float Duration = -1f;

        public Color TintColor = Color.white;

        public static AmbientPreset Create(AmbientTint tint)
        {
            return new AmbientPreset { Tint = tint };
        }

        public AmbientPreset WithSkyAlpha(float v) { SkyAlpha = v; return this; }
        public AmbientPreset WithTint(float strength, Color color) { TintStrength = strength; TintColor = color; return this; }
        public AmbientPreset WithCloud(float v) { CloudAmount = v; return this; }
        public AmbientPreset WithRain(bool v) { Rain = v; return this; }
        public AmbientPreset WithFog(float v) { FogDensity = v; return this; }
        public AmbientPreset WithRadius(float r) { Radius = r; return this; }
        public AmbientPreset WithDuration(float seconds) { Duration = seconds; return this; }
    }
}
