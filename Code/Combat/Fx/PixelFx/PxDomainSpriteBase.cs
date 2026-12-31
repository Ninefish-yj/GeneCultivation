// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 领域场薄类共享基类：把规格数据接到 <see cref="PxTechDomainField"/> 的各钩子上。
    /// 子类只保留 <see cref="PxEffectMeta"/> 与规格引用；绘制 / 三段生命 / 常驻语义全部走基类，零行为变化。
    /// </summary>
    public abstract class PxDomainSpriteBase : PxTechDomainField
    {
        protected readonly PxDomainSpec Spec;

        protected PxDomainSpriteBase(PxDomainSpec spec)
        {
            Spec = spec;
        }

        public PxDomainSpec DomainSpec { get { return Spec; } }

        protected override uint[] Pal { get { return PxDomainPalettes.Get(Spec.PaletteIndex); } }
        protected override int Seed { get { return Spec.Seed; } }
        protected override bool PeakGlow { get { return Spec.PeakGlow; } }
        protected override int SkyClip { get { return Spec.SkyClip; } }
        protected override PxRimStyle Rim { get { return Spec.Rim; } }
        protected override PxMotifStyle Motif { get { return Spec.Motif; } }
        protected override PxWeather Weather { get { return Spec.Weather; } }
        protected override PxGroundStyle GroundStyle { get { return Spec.Ground; } }
        protected override string[] Emblem { get { return Spec.Emblem; } }

        protected override PxThunderFieldMotif ThunderMotif
        {
            get
            {
                return Spec.ThunderMotif.HasValue
                    ? (PxThunderFieldMotif)Spec.ThunderMotif.Value
                    : base.ThunderMotif;
            }
        }
    }
}
