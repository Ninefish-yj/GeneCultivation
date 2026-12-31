// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>一条领域场的规格数据（色板 / 种子 / 式样 / 徽记），由 JSON 数据源生成。</summary>
    public sealed class PxDomainSpec
    {
        public readonly string Id;
        public readonly string Name;
        public readonly int Seed;
        public readonly bool PeakGlow;
        public readonly int SkyClip;
        public readonly PxRimStyle Rim;
        public readonly PxMotifStyle Motif;
        public readonly PxWeather Weather;
        public readonly PxGroundStyle Ground;
        public readonly int? ThunderMotif;
        public readonly string[] Emblem;
        public readonly int PaletteIndex;

        public PxDomainSpec(string id, string name, int seed, bool peakGlow, int skyClip,
            PxRimStyle rim, PxMotifStyle motif, PxWeather weather, PxGroundStyle ground,
            int? thunderMotif, string[] emblem, int paletteIndex)
        {
            Id = id; Name = name; Seed = seed; PeakGlow = peakGlow; SkyClip = skyClip;
            Rim = rim; Motif = motif; Weather = weather; Ground = ground;
            ThunderMotif = thunderMotif; Emblem = emblem; PaletteIndex = paletteIndex;
        }
    }
}
