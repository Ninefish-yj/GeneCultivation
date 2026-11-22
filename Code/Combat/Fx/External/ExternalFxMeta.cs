// ============================================================
// 文件: ExternalFxMeta.cs
// 归属: Code.Combat.Fx.External
// 职责: 解析特效目录下的 sprites.json（轴心 / PPU / 图层 / 混合 / 循环 / 帧率）。
// 说明: 文件缺失或字段缺失时回退清单默认值；解析失败不抛异常，
//       仅告警并使用默认值，保证演出链不被素材元数据打断。
// ============================================================
using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>单个特效目录的播放元数据。</summary>
    internal sealed class ExternalFxMeta
    {
        internal float PivotX = ExternalFxSpec.CenterPivotX;
        internal float PivotY = ExternalFxSpec.CenterPivotY;
        internal float Ppu = ExternalFxSpec.DefaultPpu;
        internal ExternalFxLayer Layer = ExternalFxLayer.Over;
        internal ExternalFxBlend Blend = ExternalFxBlend.Alpha;
        internal bool Loop = false;
        internal float Fps = ExternalFxSpec.DefaultFps;

        private sealed class MetaDto
        {
            [JsonProperty("PivotX")] public float? PivotX { get; set; }
            [JsonProperty("PivotY")] public float? PivotY { get; set; }
            [JsonProperty("PixelsPerUnit")] public float? Ppu { get; set; }
            [JsonProperty("Layer")] public string Layer { get; set; }
            [JsonProperty("Blend")] public string Blend { get; set; }
            [JsonProperty("Loop")] public bool? Loop { get; set; }
            [JsonProperty("Fps")] public float? Fps { get; set; }
        }

        private sealed class MetaRoot
        {
            [JsonProperty("Default")] public MetaDto Default { get; set; }
        }

        /// <summary>读取并解析 sprites.json；路径不存在或解析失败时返回默认元数据。</summary>
        internal static ExternalFxMeta Load(string pJsonPath)
        {
            var meta = new ExternalFxMeta();
            try
            {
                if (string.IsNullOrEmpty(pJsonPath) || !File.Exists(pJsonPath)) return meta;
                MetaRoot root = JsonConvert.DeserializeObject<MetaRoot>(File.ReadAllText(pJsonPath));
                MetaDto dto = root != null ? root.Default : null;
                if (dto == null) return meta;

                if (dto.PivotX.HasValue) meta.PivotX = Mathf.Clamp01(dto.PivotX.Value);
                if (dto.PivotY.HasValue) meta.PivotY = Mathf.Clamp01(dto.PivotY.Value);
                if (dto.Ppu.HasValue && dto.Ppu.Value > 1f) meta.Ppu = dto.Ppu.Value;
                if (!string.IsNullOrEmpty(dto.Layer))
                {
                    ExternalFxLayer layer;
                    if (Enum.TryParse(dto.Layer, true, out layer)) meta.Layer = layer;
                }
                if (!string.IsNullOrEmpty(dto.Blend))
                {
                    ExternalFxBlend blend;
                    if (Enum.TryParse(dto.Blend, true, out blend)) meta.Blend = blend;
                }
                if (dto.Loop.HasValue) meta.Loop = dto.Loop.Value;
                if (dto.Fps.HasValue && dto.Fps.Value > 1f) meta.Fps = dto.Fps.Value;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] sprites.json 解析失败 " + pJsonPath + ": " + e.Message);
            }
            return meta;
        }
    }
}
