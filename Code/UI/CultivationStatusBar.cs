using System;
using Code.Core;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// HUD 侧承用状态条：贴在技能栏正上方，是 <see cref="CultivationStatusView"/> 的一层定位壳。
    /// 取数与绘制都在 View 里，超能树右栏用的是同一份。
    /// </summary>
    public sealed class CultivationStatusBar : MonoBehaviour
    {
        private readonly CultivationStatusView _view = new CultivationStatusView();
        private Actor _lastUnit;

        private void OnGUI()
        {
            try { Draw(); }
            catch (Exception ex) { Code.Core.Safe.Report("CultivationStatusBar", ex); }
        }

        private void Draw()
        {
            // 只在「操控单位」期间作为技能栏的配套条出现；普通选中单位不挂常驻浮层。
            Actor unit = null;
            try
            {
                if (ControllableUnit.isControllingUnit()) unit = ControllableUnit.getControllableUnit();
            }
            catch (Exception) { unit = null; }
            bool changed = !ReferenceEquals(unit, _lastUnit);
            _lastUnit = unit;
            _view.Refresh(unit, changed);
            if (!_view.Visible) return;
            if (TechniqueLibraryPanel.IsOpen) return;

            TechniqueBarPlacement place = TechniqueBarLayout.Current;
            float s = place.Scale;
            float w = place.Bar.W;
            float stripH = CultivationStatusView.Height(s);
            float pad = 4f * s;

            float x0 = place.Bar.X;
            float y0 = place.Bar.Y - stripH - 6f * s;

            Rect plate = new Rect(x0, y0 - pad, w, stripH + pad * 2f);
            InputBlocker.ReportWindowRect(plate);
            DSUIRoundArt.DrawRound(plate, new Color(0.09f, 0.10f, 0.13f, 0.80f), 6f * s);
            DSUIRoundArt.DrawRound(new Rect(plate.x + s, plate.y + s, plate.width - 2f * s, plate.height - 2f * s),
                new Color(0.13f, 0.14f, 0.18f, 0.45f), 5f * s);

            _view.Draw(new Rect(x0 + 7f * s, y0, w - 14f * s, stripH), s);
        }
    }
}
