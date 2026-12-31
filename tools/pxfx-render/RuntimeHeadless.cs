using System;
using Code.Combat.Fx.PixelFx;

namespace PxfxRender
{
    /// <summary>
    /// 无头「实机管线」对照层：复刻 PxLayerView 的运行时步骤（PxStageClock 细分推进 → PxRenderPipeline 拆两层 →
    /// 实机 PxPlacement 缩放/原点 pivot/镜像 → 按实机两层混合公式合成到世界取景）。
    /// 不复制第二套算法：只调用 PixelFx 里实机同款公共方法，用于和离线预览逐像素对照。
    /// </summary>
    internal sealed class RuntimeHeadlessLayer
    {
        private readonly PxEffectMeta _meta;
        private readonly PxFrame _frame;
        private readonly PxPainter _painter;
        private readonly IPxEffect _fx;
        private readonly byte[] _baseRgba;
        private byte[] _lightRgba;
        private bool _hasLight;
        private readonly float _layerScale;
        private readonly float _hue;
        private readonly float _alpha;
        private readonly bool _mirror;

        public RuntimeHeadlessLayer(string pEffectId, float pScale, float pFitRadiusTiles, float pDiskRadiusPx,
            float pHue, float pAlpha, bool pMirror, PxSealText pSeal = default(PxSealText))
        {
            _meta = PxEffects.MetaOf(pEffectId);
            if (_meta == null) throw new ArgumentException("unknown effect: " + pEffectId);
            _fx = PxEffects.Create(pEffectId);
            // 律名落印（law-seal）：与实机 PxLayerView 同口径，起层前把律名文本写进效果。
            var sealFx = _fx as IPxSealTextEffect;
            if (sealFx != null && pSeal.HasValue) sealFx.SetSeal(pSeal.Text, pSeal.Water);
            _frame = new PxFrame(_meta.W, _meta.H);
            _painter = new PxPainter(_frame);
            _baseRgba = new byte[_meta.W * _meta.H * 4];
            _hue = pHue;
            _alpha = pAlpha;
            _mirror = pMirror;
            float worldTiles = PxPlacement.ResolveWorldTiles(_meta.W,
                PxPlacement.WorldTilesOf(_meta.W, pScale), pFitRadiusTiles, pDiskRadiusPx);
            _layerScale = PxPlacement.LayerScale(_meta.W, worldTiles);
        }

        public PxEffectMeta Meta { get { return _meta; } }

        public float LayerScale { get { return _layerScale; } }

        public IPxEffect Effect { get { return _fx; } }

        public void Advance(float pDt)
        {
            PxStageClock.Advance(_fx, pDt);
        }

        public void Render()
        {
            _hasLight = PxRenderPipeline.RenderFrame(_frame, _painter, _fx, _meta, _baseRgba, ref _lightRgba, _hue, _alpha);
        }

        public void PresentTo(byte[] pDstRgba, PxWorldView pView)
        {
            PxWorldView view = pView;
            view.MirrorX = pView.MirrorX || _mirror;
            PxWorldComposer.Composite(pDstRgba, view, _meta, _layerScale, _baseRgba, _hasLight ? _lightRgba : null);
        }
    }
}