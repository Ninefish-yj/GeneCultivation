using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatSpotlight
    {
        private const float VeilAlpha = 0.42f;
        private const int SortRing = 29100;
        private const int SortMark = 29101;

        private class FocusUnit
        {
            public Actor Actor;
            public SpriteRenderer Ring;
            public SpriteRenderer Mark;
        }

        private static readonly List<FocusUnit> _units = new List<FocusUnit>(4);
        private static float _left;
        private static Sprite _ringSprite, _markSprite;

        public static bool Active => _left > 0f;

        public static void Focus(Actor a, Actor b, float seconds)
        {
            if (a == null && b == null) return;
            Actor anchor = a != null ? a : b;
            if (!GatePass(anchor)) return;
            SetWindow(seconds);
            Add(a);
            Add(b);
        }

        public static void Pulse(Actor actor, float seconds)
        {
            if (actor == null) return;
            if (!GatePass(actor)) return;
            SetWindow(seconds);
            Add(actor);
        }

        /// <summary>聚焦演出门禁：总开关、非高速档、在屏内且镜头未拉太远；不通过则降级不聚光。</summary>
        private static bool GatePass(Actor actor)
        {
            if (!CombatFxCinema.FocusEnabled) return false;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return false;
            if (actor == null || !actor.isAlive()) return false;
            return CombatFxDirector.CanFull(actor.current_position);
        }


        private static void SetWindow(float seconds)
        {
            _left = Mathf.Max(_left, Mathf.Max(seconds, 0.6f));
            CombatFxCinema.Dim(VeilAlpha, new Color(0.03f, 0.03f, 0.08f), 0.22f, vignette: true);
        }

        private static void Add(Actor actor)
        {
            if (actor == null) return;
            for (int i = 0; i < _units.Count; i++)
            {
                if (_units[i].Actor == actor) return;
            }
            EnsureSprites();
            FocusUnit u = new FocusUnit { Actor = actor };
            u.Ring = MakeRenderer(_ringSprite, SortRing);
            u.Mark = MakeRenderer(_markSprite, SortMark);
            _units.Add(u);
        }

        private static void Release(int i)
        {
            FocusUnit u = _units[i];
            _units.RemoveAt(i);
            if (u.Ring != null) UnityEngine.Object.Destroy(u.Ring.gameObject);
            if (u.Mark != null) UnityEngine.Object.Destroy(u.Mark.gameObject);
        }

        private static void ReleaseAll()
        {
            for (int i = _units.Count - 1; i >= 0; i--) Release(i);
        }

        public static void Tick()
        {
            if (_left <= 0f)
            {
                if (_units.Count > 0)
                {
                    ReleaseAll();
                    CombatFxCinema.Undim(0.5f);
                }
                return;
            }
            _left -= Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (World.world == null || World.world.isPaused()) return;
            for (int i = _units.Count - 1; i >= 0; i--)
            {
                FocusUnit u = _units[i];
                if (u.Actor == null || !u.Actor.isAlive())
                {
                    Release(i);
                    continue;
                }
                Vector2 p = FxAnchors.Of(u.Actor, u.Actor.current_position);
                float r = BodyRadius(u.Actor);
                float k = r / 0.35f;
                if (u.Ring != null)
                {
                    u.Ring.transform.position = new Vector3(p.x, p.y, 0f);
                    u.Ring.transform.localScale = new Vector3(0.40f * k, 0.40f * k, 1f);
                }
                if (u.Mark != null)
                {
                    u.Mark.transform.position = new Vector3(p.x, p.y + r + 0.22f, 0f);
                    u.Mark.transform.localScale = new Vector3(0.14f * k, 0.14f * k, 1f);
                }
            }
            if (_left <= 0f && _units.Count > 0)
            {
                ReleaseAll();
                CombatFxCinema.Undim(0.5f);
            }
        }

        public static void Clear()
        {
            _left = 0f;
            ReleaseAll();
            CombatFxCinema.Undim(0.5f);
        }

        private static float BodyRadius(Actor actor)
        {
            return 0.35f;
        }


        private static void EnsureSprites()
        {
            if (_ringSprite == null) _ringSprite = MakeRing();
            if (_markSprite == null) _markSprite = MakeMark();
        }

        private static SpriteRenderer MakeRenderer(Sprite s, int order)
        {
            GameObject go = new GameObject("GeneSpotlightFx");
            UnityEngine.Object.DontDestroyOnLoad(go);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (s != null) sr.sprite = s;
            sr.sortingLayerID = 0;
            sr.sortingOrder = order;
            return sr;
        }

        private static Sprite MakeRing()
        {
            const int s = 32;
            float c = (s - 1) * 0.5f;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(1.1f - Mathf.Abs(d - 10f) / 2.2f);
                    tex.SetPixel(x, y, new Color(1f, 0.94f, 0.78f, a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        private static Sprite MakeMark()
        {
            const int s = 16;
            float c = (s - 1) * 0.5f;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = Mathf.Abs(x - c) / c;
                    float ny = Mathf.Abs(y - c) / c;
                    float a = Mathf.Clamp01(1f - (nx + ny));
                    tex.SetPixel(x, y, new Color(1f, 0.85f, 0.4f, a * 0.95f));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}
