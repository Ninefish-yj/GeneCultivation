// ============================================================
// 职责: uGUI 悬浮按钮可拖拽处理器——按住拖动改变 anchoredPosition，松手后位置独立持久化到 PlayerPrefs。
// 说明: 由旧 GeneButtonDragHandler 泛化而来（基因悬浮按钮已移除，现仅超能树入口按钮使用）；
//       不同按钮用不同 PrefsPrefix 实例化，位置互不覆盖。
// ============================================================

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Code.Core;

namespace Code.UI
{
    /// <summary>
    /// 挂在 uGUI 按钮（RectTransform）上，使其可被鼠标/触摸拖动，位置按前缀独立保存。
    /// 短按仍触发按钮自身 onClick，不与点击事件冲突。
    /// </summary>
    public class DraggableUguiButton : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private RectTransform _rectTransform;
        private Vector2 _dragOffset;
        private bool _isDragging;

        /// <summary>PlayerPrefs 键名前缀（不同按钮用不同前缀，防止位置互相覆盖）</summary>
        public string PrefsPrefix = "DS_GeneButton";

        /// <summary>无已保存位置时的默认锚点位置</summary>
        public Vector2 DefaultPosition = new Vector2(156f, -84f);

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        private void Start()
        {
            LoadPosition();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_rectTransform == null) return;

            _isDragging = true;

            // 记录鼠标相对按钮自身的偏移，拖动时按钮保持在抓手位置
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
            _dragOffset = localPoint;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_rectTransform == null || !_isDragging) return;

            RectTransform parentRect = _rectTransform.parent as RectTransform;
            if (parentRect == null) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
            _rectTransform.anchoredPosition = new Vector2(
                localPoint.x - _dragOffset.x,
                localPoint.y - _dragOffset.y);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_isDragging) return;
            _isDragging = false;
            SavePosition();
        }

        /// <summary>保存位置到 PlayerPrefs</summary>
        private void SavePosition()
        {
            if (_rectTransform == null) return;
            try
            {
                PlayerPrefs.SetFloat(PrefsPrefix + "_X", _rectTransform.anchoredPosition.x);
                PlayerPrefs.SetFloat(PrefsPrefix + "_Y", _rectTransform.anchoredPosition.y);
                PlayerPrefs.SetInt(PrefsPrefix + "_Initialized", 1);
                PlayerPrefs.Save();
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 保存按钮位置失败: " + e.Message);
            }
        }

        /// <summary>从 PlayerPrefs 加载位置；无存档则回默认位置</summary>
        private void LoadPosition()
        {
            if (_rectTransform == null) return;
            try
            {
                if (PlayerPrefs.GetInt(PrefsPrefix + "_Initialized", 0) == 1)
                {
                    float x = PlayerPrefs.GetFloat(PrefsPrefix + "_X", DefaultPosition.x);
                    float y = PlayerPrefs.GetFloat(PrefsPrefix + "_Y", DefaultPosition.y);
                    _rectTransform.anchoredPosition = new Vector2(x, y);
                }
                else
                {
                    _rectTransform.anchoredPosition = DefaultPosition;
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 加载按钮位置失败: " + e.Message);
                _rectTransform.anchoredPosition = DefaultPosition;
            }
        }
    }
}
