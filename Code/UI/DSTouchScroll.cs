using System;
using UnityEngine;

namespace Code.UI
{
    public static class DSTouchScroll
    {
        public static Vector2 Handle(Vector2 scrollPos, Rect area)
        {
            if (Input.touchCount != 1) return scrollPos;
            Touch t = Input.GetTouch(0);
            if (t.phase != TouchPhase.Moved && t.phase != TouchPhase.Stationary) return scrollPos;
            Vector2 local = new Vector2(t.position.x, Screen.height - t.position.y);
            if (!area.Contains(local)) return scrollPos;
            if (Event.current.type == EventType.MouseDrag) Event.current.Use();
            if (Event.current.type != EventType.Repaint) return scrollPos;
            scrollPos.y -= t.deltaPosition.y;
            if (scrollPos.y < 0f) scrollPos.y = 0f;
            return scrollPos;
        }
    }
}
