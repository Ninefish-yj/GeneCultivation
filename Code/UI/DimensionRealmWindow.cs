
using System;
using System.Collections.Generic;
using Code.UI;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.Dimension;

namespace Code.UI
{
    /// <summary>
    /// 维度空间窗口：两级结构。
    /// Shift+B 打开「世界主维度空间」星盘（世界无主、只承载次级空间）；
    /// 点选节点进入该空间详情页，操作页按阶段开放充能 / 升级 / 调配倍率 / 孕育能量生命。
    /// 节点、列表与详情共用阶段和状态对应的通用图标。
    /// </summary>
    public partial class DimensionRealmWindow
    {
    /// <summary>窗口内导航页：世界星盘 / 空间详情 / 空间操作。</summary>
        private enum RealmPage
        {
            World = 0,
            Detail = 1,
            Actions = 2
        }

        #region 静态实例
        private static DimensionRealmWindow _instance;
        public static DimensionRealmWindow Instance => _instance ?? (_instance = new DimensionRealmWindow());
        #endregion

        #region 实例变量
        private bool _visible;

        private RealmPage _page = RealmPage.World;
        private long _selectedOwnerId = -1;
        private Vector2 _panelScroll;

        private float _starAnimationTime = 0f;

        private readonly List<Rect> _nodeLabelRects = new List<Rect>();
        private readonly List<Rect> _nodeHitRects = new List<Rect>();
        private readonly List<long> _nodeOwnerIds = new List<long>();
        #endregion

        #region 静态方法
        public static void Ensure()
        {
            if (_instance == null) _instance = new DimensionRealmWindow();
        }

        public static void Show()
        {
            Show(null);
        }

        public static void Show(Actor actor)
        {
            Instance._visible = true;
            Instance._panelScroll = Vector2.zero;
            if (DimensionRealmManager.IsVisiting || DimensionRealmManager.IsTravelPending) return;
            Instance.OpenForActor(actor);
        }

        public static void Hide()
        {
            Instance._visible = false;
        }

        public static void Toggle()
        {
            if (Instance._visible) Hide();
            else Show();
        }

        public static void Toggle(Actor actor)
        {
            if (Instance._visible) Hide();
            else Show(actor);
        }

        public static bool IsVisible()
        {
            return Instance._visible;
        }

        public static void CheckHotkey()
        {
            bool shiftPressed = Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303);
            if (shiftPressed && Input.GetKeyDown((KeyCode)98))
            {
                Actor selectedActor = GetSelectedActor();
                if (selectedActor != null)
                {
                    Toggle(selectedActor);
                }
                else
                {
                    Toggle();
                }
            }
        }

        /// <summary>当前选中单位：直接读取原版 SelectedUnit（原 UnitWindow.actor 即 SelectedUnit.unit），不再反射兜底。</summary>
        private static Actor GetSelectedActor()
        {
            Actor actor = SelectedUnit.unit;
            return actor != null && actor.isAlive() ? actor : null;
        }
        #endregion

        #region 选中状态
        /// <summary>当前选中的次级空间；无选中或已崩解返回 null。</summary>
        private UnitDimensionSpace CurrentSpace()
        {
            return _selectedOwnerId > 0 ? DimensionRealmManager.GetSpace(_selectedOwnerId) : null;
        }

        private void SelectSpace(UnitDimensionSpace pSpace)
        {
            if (pSpace == null)
            {
                _selectedOwnerId = -1;
                _page = RealmPage.World;
                return;
            }
            _selectedOwnerId = pSpace.OwnerId;
            _panelScroll = Vector2.zero;
        }

        /// <summary>打开窗口时：若入口单位自身拥有 / 寄居某空间，直接落到该空间详情页。</summary>
        private void OpenForActor(Actor pActor)
        {
            _selectedOwnerId = -1;
            UnitDimensionSpace space = DimensionRealmManager.FindSpaceOfActor(pActor);
            if (space != null)
            {
                _selectedOwnerId = space.OwnerId;
                _page = RealmPage.Detail;
            }
            else
            {
                _page = RealmPage.World;
            }
        }

        /// <summary>「查看选中单位的空间」：定位当前选中单位所属空间并打开详情；没有则提示尚未开辟。</summary>
        private void ViewSelectedActorSpace()
        {
            Actor actor = GetSelectedActor();
            if (actor == null)
            {
                Notify(UILocalization.Get("dim_ui_no_stage"));
                return;
            }
            UnitDimensionSpace space = DimensionRealmManager.FindSpaceOfActor(actor);
            if (space == null)
            {
                Notify(UILocalization.Get("dim_ui_no_stage"));
                return;
            }
            SelectSpace(space);
            _page = RealmPage.Detail;
        }
        #endregion

        #region 主绘制
        public void OnGUI()
        {
            if (!_visible) return;

            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                Hide();
                Event.current.Use();
                return;
            }

            // 子世界的单位编号只在当地有效，不进入主世界的星盘和成员管理。
            if (DimensionRealmManager.IsVisiting || DimensionRealmManager.IsTravelPending)
            {
                DrawVisitPanel();
                return;
            }

            // 选中空间可能已在年度结算中崩解 / 承继，回落清洗。
            if (_selectedOwnerId > 0 && DimensionRealmManager.GetSpace(_selectedOwnerId) == null)
                _selectedOwnerId = -1;
            if (CurrentSpace() == null && _page != RealmPage.World) _page = RealmPage.World;

            if (Event.current.type == EventType.Repaint) _starAnimationTime += Time.deltaTime;
            DrawWindowBackdrop();
            DrawFlowUI();
            InputBlocker.ReportWindowRect(new Rect(0f, 0f, Screen.width, Screen.height));
        }

        /// <summary>沿用图鉴的星空图层，星盘自身承担视觉中心。</summary>
        private void DrawWindowBackdrop()
        {
            if (Event.current.type != EventType.Repaint) return;
            var screen = new Rect(0f, 0f, Screen.width, Screen.height);
            DrawTint(screen, DSUITheme.WindowBgTexture, Color.white);
            DrawTint(screen, Texture2D.whiteTexture, Alpha(CosmicCanvas.VoidDeep, 0.82f));
            CosmicCanvas.DrawNebulae(screen);
            CosmicCanvas.DrawStars(screen);
            CosmicCanvas.DrawVignette(screen, 0.52f);
        }
        #endregion
    }
}
