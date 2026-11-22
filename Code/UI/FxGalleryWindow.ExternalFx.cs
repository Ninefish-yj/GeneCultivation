// ============================================================
// 文件: FxGalleryWindow.ExternalFx.cs
// 归属: FxGalleryWindow（partial）
// 职责: 「外部帧书」预览页——枚举 GameResources/effects 下的序列帧书，
//       按 meta 帧率在 IMGUI 画布翻页预览，并在 2D 范围内尽量复现实战观感：
//       图层前后遮挡、地图地块底图、单位跟随、命中震屏近似。
// 边界: IMGUI 无法改粒子材质，加色仍按 alpha 近似；真实单位立绘/朝向动画、
//       地图光照、命中停顿与相机震动幅度，仍以进战斗实测为准。
// ============================================================
using System.Collections.Generic;
using Code.Combat.Fx;
using UnityEngine;

namespace Code.UI
{
    public partial class FxGalleryWindow
    {
        private readonly List<string> _extIds = new List<string>();
        private int _extIndex = -1;
        private Vector2 _extScroll;
        private float _extPlayStart;
        private bool _extLoop;
        private float _extZoom = 3.5f;      // 预览世界宽（格），与实战初始建议值一致
        private int _extBg;                  // 0 黑 / 1 中灰 / 2 浅灰 / 3 地图地块
        private bool _extShowUnit = true;
        private bool _extFollow;             // 跟随演示：单位往返移动，帧书锚单位
        private bool _extShake;              // 震屏近似：整体小幅抖动

        private static readonly string[] ExtBgName = { "黑底", "中灰", "浅灰", "地图" };

        private void DrawExternalTab(Rect body)
        {
            EnsureExtCatalog();

            float listW = 300f;
            Rect listRect = new Rect(body.x, body.y, listW, body.height);
            Rect viewRect = new Rect(body.x + listW + 10f, body.y, body.width - listW - 10f, body.height);

            if (Event.current != null && Event.current.type == EventType.ScrollWheel && listRect.Contains(Event.current.mousePosition))
            {
                _extScroll.y += Event.current.delta.y * 24f;
                Event.current.Use();
            }

            Rect content = new Rect(0f, 0f, listW - 20f, Mathf.Max(listRect.height, _extIds.Count * 26f + 8f));
            _extScroll = GUI.BeginScrollView(listRect, _extScroll, content);
            for (int i = 0; i < _extIds.Count; i++)
            {
                Rect row = new Rect(0f, i * 26f, content.width, 24f);
                if (i == _extIndex) GUI.backgroundColor = DSUITheme.CardBgActive;
                if (GUI.Button(row, "  " + _extIds[i], _rowStyle) && i != _extIndex)
                {
                    _extIndex = i;
                    SelectExtBook(_extIds[i]);
                }
                GUI.backgroundColor = Color.white;
            }
            GUI.EndScrollView();

            DrawExtPreview(viewRect);
        }

        private void EnsureExtCatalog()
        {
            if (_extIds.Count > 0) return;
            _extIds.Clear();
            _extIds.AddRange(ExternalFxLibrary.ListIds());
            _extIndex = Mathf.Clamp(_extIndex, 0, Mathf.Max(0, _extIds.Count - 1));
            if (_extIndex >= 0) SelectExtBook(_extIds[_extIndex]);
        }

        private void SelectExtBook(string pId)
        {
            _extPlayStart = Time.realtimeSinceStartup;
            if (ExternalFxLibrary.TryGet(pId, out ExternalFxBook book)) _extLoop = book.Loop;
        }

        private void DrawExtPreview(Rect view)
        {
            GUI.DrawTexture(new Rect(view.x, view.y, view.width, view.height), DSUITheme.WindowBgTexture);

            // 工具行（两行）：刷新 / 循环 / 跟随 / 震屏 / 单位 / 背景；第二行缩放。
            float tx = view.x + 16f;
            if (GUI.Button(new Rect(tx, view.y + 8f, 64f, 24f), "刷新"))
            {
                ExternalFxLibrary.RefreshIds();
                _extIds.Clear();
                _extIds.AddRange(ExternalFxLibrary.ListIds());
                _extIndex = Mathf.Clamp(_extIndex, 0, Mathf.Max(0, _extIds.Count - 1));
            }
            tx += 70f;
            if (GUI.Button(new Rect(tx, view.y + 8f, 64f, 24f), _extLoop ? "循环●" : "单次")) _extLoop = !_extLoop;
            tx += 70f;
            if (GUI.Button(new Rect(tx, view.y + 8f, 64f, 24f), _extFollow ? "跟随●" : "跟随")) _extFollow = !_extFollow;
            tx += 70f;
            if (GUI.Button(new Rect(tx, view.y + 8f, 64f, 24f), _extShake ? "震屏●" : "震屏")) _extShake = !_extShake;
            tx += 70f;
            if (GUI.Button(new Rect(tx, view.y + 8f, 76f, 24f), _extShowUnit ? "单位●" : "单位")) _extShowUnit = !_extShowUnit;
            tx += 82f;
            if (GUI.Button(new Rect(tx, view.y + 8f, 64f, 24f), ExtBgName[_extBg]))
            {
                _extBg = (_extBg + 1) % ExtBgName.Length;
            }

            GUI.Label(new Rect(view.x + 16f, view.y + 38f, 50f, 20f), "宽 " + _extZoom.ToString("0.0"), _smallStyle);
            _extZoom = GUI.HorizontalSlider(new Rect(view.x + 62f, view.y + 38f, 160f, 18f), _extZoom, 1.5f, 6f);

            float box = Mathf.Min(view.width - 40f, view.height - 180f);
            Rect boxRect = new Rect(view.x + (view.width - box) * 0.5f, view.y + 64f, box, box);
            DrawExtBackground(boxRect);

            if (_extIndex < 0 || _extIndex >= _extIds.Count)
            {
                GUI.Label(new Rect(boxRect.x, boxRect.center.y - 10f, boxRect.width, 24f), "没有已入库的帧书", _smallStyle);
                return;
            }

            string id = _extIds[_extIndex];
            if (!ExternalFxLibrary.TryGet(id, out ExternalFxBook book) || !book.Ready)
            {
                GUI.Label(new Rect(boxRect.x, boxRect.center.y - 10f, boxRect.width, 24f), "无帧书或帧不足（miss）", _smallStyle);
                DrawExtInfo(view, id, -1, 0, book);
                return;
            }

            int n = book.FrameCount;
            float t = Time.realtimeSinceStartup - _extPlayStart;
            int frame = _extLoop ? (int)(t * book.Fps) % n : Mathf.Min((int)(t * book.Fps), n - 1);
            Sprite sp = book.Frames[frame];

            // 锚点：跟随演示时单位在画布内往返，帧书锚单位；否则锚画布中心。
            bool ground = book.Layer == ExternalFxLayer.Ground;
            float anchorX = _extFollow
                ? boxRect.center.x + Mathf.Sin(t * 1.3f) * boxRect.width * 0.26f
                : boxRect.center.x;
            float anchorY = ground
                ? boxRect.yMax - boxRect.height * 0.10f
                : boxRect.center.y;

            // 震屏近似：帧书与单位整体叠加小幅抖动偏移。
            Vector2 shake = Vector2.zero;
            if (_extShake)
            {
                float amp = boxRect.width * 0.012f;
                shake = new Vector2(Mathf.Sin(t * 43f), Mathf.Cos(t * 37f)) * amp;
            }
            anchorX += shake.x;
            anchorY += shake.y;

            // 帧世界宽按 _extZoom 格铺满 box 宽；高按帧宽高比，轴心锚定锚点。
            float fw = boxRect.width;
            float fh = fw * (sp.rect.height / Mathf.Max(1f, sp.rect.width));
            Rect fr = new Rect(anchorX - book.PivotX * fw, anchorY - book.PivotY * fh, fw, fh);

            // 层级遮挡：Ground/Behind 画在单位身后，Over/Top/Cine 画在身前。
            bool fxBehind = book.Layer == ExternalFxLayer.Ground || book.Layer == ExternalFxLayer.Behind;
            if (_extShowUnit && fxBehind)
            {
                DrawSprite(fr, sp, Color.white);
                DrawExtUnit(boxRect, anchorX, anchorY, ground);
            }
            else
            {
                if (_extShowUnit) DrawExtUnit(boxRect, anchorX, anchorY, ground);
                DrawSprite(fr, sp, Color.white);
            }

            DrawExtInfo(view, id, frame, n, book);
        }

        private void DrawExtBackground(Rect box)
        {
            switch (_extBg)
            {
                case 1: GUI.DrawTexture(box, Texture2D.grayTexture); break;
                case 2: GUI.DrawTexture(box, Texture2D.whiteTexture); break;
                case 3: DrawExtMapGround(box); break;
                default: GUI.DrawTexture(box, Texture2D.blackTexture); break;
            }
        }

        /// <summary>程序化地块棋盘：草绿/土黄交替，模拟地图底图上的落地观感。</summary>
        private static void DrawExtMapGround(Rect box)
        {
            const int cols = 8;
            const int rows = 8;
            float cw = box.width / cols;
            float ch = box.height / rows;
            Color grassA = new Color(0.30f, 0.40f, 0.24f);
            Color grassB = new Color(0.42f, 0.38f, 0.24f);
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    GUI.color = (r + c) % 2 == 0 ? grassA : grassB;
                    GUI.DrawTexture(new Rect(box.x + c * cw, box.y + r * ch, cw, ch), Texture2D.whiteTexture);
                }
            }
            GUI.color = Color.white;
        }

        /// <summary>灰模占位：宽对应 1 格，按地面/中心定位；不实例化真实单位。</summary>
        private void DrawExtUnit(Rect box, float anchorX, float anchorY, bool ground)
        {
            float tileW = box.width / Mathf.Max(0.1f, _extZoom);
            float bodyW = tileW * 0.5f;
            float bodyH = tileW * 1.1f;
            float feet = ground ? anchorY : anchorY + bodyH * 0.5f;
            Color c = new Color(0.62f, 0.64f, 0.70f, 0.35f);
            Rect body = new Rect(anchorX - bodyW * 0.5f, feet - bodyH, bodyW, bodyH);
            GUI.color = c;
            GUI.DrawTexture(body, Texture2D.grayTexture);
            Rect head = new Rect(anchorX - tileW * 0.16f, body.y - tileW * 0.34f, tileW * 0.32f, tileW * 0.32f);
            GUI.DrawTexture(head, Texture2D.grayTexture);
            GUI.color = Color.white;
        }

        private void DrawExtInfo(Rect view, string id, int frame, int n, ExternalFxBook book)
        {
            float y = view.y + view.height - 96f;
            string loop = book.Ready ? (book.Loop ? "循环" : "单次") : "—";
            string layer = book.Ready ? LayerName(book.Layer) : "—";
            string blend = book.Ready ? BlendName(book.Blend) : "—";
            string pivot = book.Ready ? string.Format("({0:0.00},{1:0.00})", book.PivotX, book.PivotY) : "—";
            GUI.Label(new Rect(view.x + 16f, y, view.width - 32f, 22f), id, _titleStyle);
            y += 24f;
            string frameText = book.Ready
                ? string.Format("帧 {0}/{1}   {2:0} fps   {3}   图层 {4}   混合 {5}   轴心 {6}",
                    frame + 1, n, book.Fps, loop, layer, blend, pivot)
                : "帧书未就绪";
            GUI.Label(new Rect(view.x + 16f, y, view.width - 32f, 22f), frameText, _smallStyle);
            y += 20f;
            GUI.Label(new Rect(view.x + 16f, y, view.width - 32f, 34f),
                "已近似：前后遮挡/跟随往返/震屏抖动/地块底图。加色在 IMGUI 仍按 alpha 近似；真实单位立绘、地图光照、命中停顿以实战为准。", _smallStyle);
        }

        private static string LayerName(ExternalFxLayer layer)
        {
            switch (layer)
            {
                case ExternalFxLayer.Ground: return "地面";
                case ExternalFxLayer.Behind: return "身后";
                case ExternalFxLayer.Top: return "顶层";
                case ExternalFxLayer.Cine: return "电影";
                default: return "身前";
            }
        }

        private static string BlendName(ExternalFxBlend blend)
        {
            return blend == ExternalFxBlend.Additive ? "加色" : "普通";
        }
    }
}
