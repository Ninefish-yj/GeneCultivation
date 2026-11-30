
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Code.Core;

namespace Code.UI
{
    public class DraggableUguiButton : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private RectTransform _rectTransform;
        private Vector2 _dragOffset;
        private bool _isDragging;

        public string PrefsPrefix = "DS_GeneButton";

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
