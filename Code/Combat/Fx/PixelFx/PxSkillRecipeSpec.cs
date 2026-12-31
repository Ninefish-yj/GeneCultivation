// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>一条技巧配方的规格数据（母题 / 几何 / 节奏 / 色板索引），由 JSON 数据源生成。</summary>
    public sealed class PxSkillRecipeSpec
    {
        public readonly string Id;
        public readonly string Name;
        public readonly int W, H, Ox, Oy;
        public readonly float Dur;
        public readonly PxMotif Motif;
        public readonly int Variant;
        public readonly int Seed;
        public readonly float HitU, Radius, Spread, Tilt;
        public readonly int Count;
        public readonly int PalIndex, SparkIndex;
        public readonly int Accent;
        public readonly bool Alt;

        public PxSkillRecipeSpec(string id, string name, int w, int h, int ox, int oy, float dur,
            PxMotif motif, int variant, int seed, float hitU, float radius, float spread, float tilt,
            int count, int palIndex, int sparkIndex, int accent, bool alt)
        {
            Id = id; Name = name; W = w; H = h; Ox = ox; Oy = oy; Dur = dur;
            Motif = motif; Variant = variant; Seed = seed;
            HitU = hitU; Radius = radius; Spread = spread; Tilt = tilt; Count = count;
            PalIndex = palIndex; SparkIndex = sparkIndex; Accent = accent; Alt = alt;
        }
    }
}
