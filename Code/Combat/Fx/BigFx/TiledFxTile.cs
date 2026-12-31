using System;
using UnityEngine;
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx.BigFx
{
    /// <summary>
    /// 整屏演出的单张瓦片：一张 256×160 画布（= 8×5 格）+ 底色层 / 辉光层两张 <see cref="PxSprite"/>，
    /// 各自挂一个 <see cref="SpriteRenderer"/> 在 <see cref="BigFxStage.Root"/> 下。
    /// 大画幅由多张本瓦片拼成，不建单张巨图（几何口径见 <see cref="TiledFxGeometry"/>）。
    /// 坐标口径：画布像素 x 向右、y 向下；1 格 = 32 画布像素；世界坐标 y 向上，故画布 y 向下换算取负。
    /// </summary>
    internal sealed class TiledFxTile
    {
        private readonly PxFrame _frame;
        private readonly PxPainter _painter;
        private readonly PxSprite _baseSprite;
        private PxSprite _lightSprite;
        private readonly GameObject _go;
        private readonly SpriteRenderer _sr;
        private GameObject _lightGo;
        private SpriteRenderer _lightSr;
        private byte[] _rgba;
        private byte[] _lightRgba;
        private bool _hasLight;
        private readonly int _baseOrder;

        /// <summary>
        /// 建一张瓦片。排序层 / order 口径对齐 <see cref="Code.Combat.Fx.PxStage"/>：
        /// Ground 槽退化到单位层时用 <see cref="PxRenderLayers.FallbackOrderOf"/>；辉光层 order = 底色 order + 1。
        /// </summary>
        public TiledFxTile(PxRenderLayer pLayer)
        {
            _frame = new PxFrame(TiledFxGeometry.TileW, TiledFxGeometry.TileH);
            _painter = new PxPainter(_frame);
            _rgba = new byte[TiledFxGeometry.TileW * TiledFxGeometry.TileH * 4];
            // pivot 左上角：pivotX=0、pivotY=1（Sprite pivot 的 y 自底往上量）。
            _baseSprite = new PxSprite(_frame, 1f, 1f, 0f);

            _go = new GameObject("bigfx_tile");
            _go.transform.SetParent(BigFxStage.Root, false);
            // 1 格 = 32px：画布 256×160 缩放到世界 8×5 格。
            float scale = 1f / TiledFxGeometry.PixelsPerTile;
            _go.transform.localScale = new Vector3(scale, scale, 1f);

            _sr = _go.AddComponent<SpriteRenderer>();
            _sr.sprite = _baseSprite.Sprite;

            Material normal = CombatFxCore.NormalMaterial;
            if (normal == null) normal = CombatFxCore.AdditiveMaterial;
            if (normal != null) _sr.sharedMaterial = normal;

            int layerId = Code.Combat.Fx.PxStage.ResolveSortingLayerId(PxRenderLayers.SlotOf(pLayer));
            _sr.sortingLayerID = layerId >= 0 ? layerId : 0;
            _baseOrder = PxRenderLayers.DefaultOrderOf(pLayer);
            if (PxRenderLayers.SlotOf(pLayer) == PxSortingSlot.Ground && CombatFxCore.GroundFallbackToUnits)
                _baseOrder = PxRenderLayers.FallbackOrderOf(pLayer);
            _sr.sortingOrder = _baseOrder;
            _sr.enabled = false;
        }

        /// <summary>
        /// 重绘本瓦片：清帧 → 复位画家 → 回调作画 → 边缘 8px 渐隐 → 拆底色/辉光两层 → 上传。
        /// 辉光层仅在帧内确实含光时显示；无辉光时隐藏光层。
        /// </summary>
        public void Render(Action<PxPainter> pDraw)
        {
            _frame.Clear();
            _painter.Reset();
            pDraw(_painter);
            _frame.EdgeFade(PxRenderPipeline.EdgeFadePixels);
            _hasLight = PxRenderPipeline.SplitLayers(_frame, _rgba, ref _lightRgba);
            _baseSprite.UploadRgba(_rgba);
            if (_hasLight)
            {
                EnsureLightRenderer();
                _lightSr.enabled = true;
                _lightSprite.UploadRgba(_lightRgba);
            }
            else if (_lightSr != null)
            {
                _lightSr.enabled = false;
            }
        }

        /// <summary>把瓦片左上角摆到指定世界格坐标（position=(x, y, 0)，换算由调用方完成）。</summary>
        public void SetWorldTopLeft(Vector2 pWorldUnits)
        {
            _go.transform.position = new Vector3(pWorldUnits.x, pWorldUnits.y, 0f);
        }

        /// <summary>整体显隐（底色层与辉光层同步）。</summary>
        public void SetVisible(bool pVisible)
        {
            if (_sr != null) _sr.enabled = pVisible;
            if (_lightSr != null) _lightSr.enabled = pVisible && _hasLight;
        }

        private void EnsureLightRenderer()
        {
            if (_lightSprite != null || _go == null) return;
            _lightSprite = new PxSprite(_frame, 1f, 1f, 0f);
            _lightGo = new GameObject("bigfx_tile_light");
            _lightGo.transform.SetParent(_go.transform, false);
            _lightGo.transform.localPosition = Vector3.zero;
            _lightGo.transform.localScale = Vector3.one;
            _lightSr = _lightGo.AddComponent<SpriteRenderer>();
            _lightSr.sprite = _lightSprite.Sprite;
            Material additive = CombatFxCore.AdditiveMaterial;
            if (additive == null) additive = CombatFxCore.NormalMaterial;
            if (additive != null) _lightSr.sharedMaterial = additive;
            _lightSr.sortingLayerID = _sr.sortingLayerID;
            // 辉光必须画在底色层之后：恒为底色 order + 1，成对不分离。
            _lightSr.sortingOrder = PxRenderLayers.LightOrderAfter(_baseOrder);
            _lightSr.enabled = false;
        }

        /// <summary>释放精灵与 GameObject。</summary>
        public void Dispose()
        {
            if (_lightSprite != null) _lightSprite.Dispose();
            if (_lightGo != null) UnityEngine.Object.Destroy(_lightGo);
            _baseSprite.Dispose();
            UnityEngine.Object.Destroy(_go);
        }
    }
}
