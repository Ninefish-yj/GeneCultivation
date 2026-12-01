using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class RealmAuraFx
    {
        private const int MaxRings = 120;
        private const float FarZoom = 40f;
        private const float ScanEvery = 0.5f;
        private const int MinTier = 1;

        internal sealed class Ring
        {
            public long Id;
            public SpriteRenderer[] R;
            public SpriteRenderer[] Halo;
            public SpriteRenderer Overlay;
            public int N;
            public int HaloN;
            public int Seen;
            public float Phase;
            public int Tier;
        }

        internal static readonly Dictionary<long, Ring> _rings = new Dictionary<long, Ring>();
        private static readonly List<long> _drop = new List<long>();
        private static readonly Stack<SpriteRenderer> _free = new Stack<SpriteRenderer>();
        private static readonly Stack<SpriteRenderer> _freeHalo = new Stack<SpriteRenderer>();
        private static readonly Stack<SpriteRenderer> _freeOverlay = new Stack<SpriteRenderer>();
        private static readonly List<int> _cands = new List<int>();
        private static readonly List<int> _candTier = new List<int>();
        private static readonly List<long> _candIds = new List<long>();
        private static Transform _root;
        private static float _nextScan;
        private static int _frame;

        private static readonly Vector2[] Offsets =
        {
            new Vector2(1f, 0f), new Vector2(-1f, 0f), new Vector2(0f, 1f), new Vector2(0f, -1f),
            new Vector2(2f, 0f), new Vector2(-2f, 0f), new Vector2(0f, 2f), new Vector2(0f, -2f)
        };

        private static Color TierColor(int tier)
        {
            switch (tier)
            {
                case 10: return new Color(0.44f, 0.90f, 0.82f);
                case 11: return new Color(0.95f, 0.82f, 0.42f);
                case 12: return new Color(0.85f, 0.75f, 1.00f);
                default: return new Color(1.00f, 1.00f, 1.00f);
            }
        }

        public static void Tick(float dt)
        {
            _frame++;
            if (World.world == null || World.world.units == null)
            {
                ReleaseAll();
                return;
            }
            Camera cam = Camera.main;
            if (cam == null) return;
            bool far = cam.orthographicSize > FarZoom;
            if (far)
            {
                foreach (var kv in _rings) Release(kv.Value);
                _rings.Clear();
                return;
            }

            if (Time.realtimeSinceStartup >= _nextScan)
            {
                _nextScan = Time.realtimeSinceStartup + ScanEvery;
                Scan();
            }

            float time = Time.unscaledTime;

            ActorVisibleDataArray vis = World.world.units.visible_units;
            ActorRenderData rd = World.world.units.render_data;
            int count = vis != null ? Mathf.Min(vis.count, rd.positions.Length) : 0;

            foreach (var kv in _rings) kv.Value.Seen = -1;
            for (int i = 0; i < count; i++)
            {
                Actor a = vis.array[i];
                if (a == null || !rd.has_normal_render[i]) continue;
                if (!a.isAlive()) continue;
                long id = a.data != null ? a.data.id : -1;
                if (id < 0) continue;
                Ring r;
                if (!_rings.TryGetValue(id, out r)) continue;
                r.Seen = _frame;
                Sprite s = rd.main_sprite_colored[i] != null ? rd.main_sprite_colored[i] : rd.main_sprites[i];
                Vector3 sc = rd.scales[i];
                if (s == null || Mathf.Abs(sc.x) < 1e-4f) continue;
                Place(r, s, rd.positions[i], sc, rd.rotations[i], a.isFighting(), time);
            }

            _drop.Clear();
            foreach (var kv in _rings)
            {
                if (kv.Value.Seen != _frame) _drop.Add(kv.Key);
            }
            for (int i = 0; i < _drop.Count; i++)
            {
                Release(_rings[_drop[i]]);
                _rings.Remove(_drop[i]);
            }
        }

        private static void Scan()
        {
            ActorVisibleDataArray vis = World.world.units.visible_units;
            ActorRenderData rd = World.world.units.render_data;
            int count = vis != null ? Mathf.Min(vis.count, rd.positions.Length) : 0;

            _cands.Clear();
            _candTier.Clear();
            _candIds.Clear();

            for (int i = 0; i < count; i++)
            {
                if (_cands.Count >= MaxRings * 2) break;
                Actor a = vis.array[i];
                if (a == null || !rd.has_normal_render[i] || !a.isAlive()) continue;
                int tier = Code.Data.CultivationData.GetRealmTier(a);
                if (tier < MinTier) continue;
                long id = a.data != null ? a.data.id : -1;
                if (id < 0 || _rings.ContainsKey(id)) continue;
                _cands.Add(i);
                _candTier.Add(tier);
                _candIds.Add(id);
            }

            int n = _cands.Count;
            if (n > MaxRings)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = i + 1; j < n; j++)
                    {
                        if (_candTier[j] > _candTier[i])
                        {
                            int ti = _candTier[i]; _candTier[i] = _candTier[j]; _candTier[j] = ti;
                            int ci = _cands[i]; _cands[i] = _cands[j]; _cands[j] = ci;
                            long idi = _candIds[i]; _candIds[i] = _candIds[j]; _candIds[j] = idi;
                        }
                    }
                }
                n = MaxRings;
            }

            for (int i = 0; i < n; i++)
            {
                long id = _candIds[i];
                Ring r = new Ring
                {
                    Id = id,
                    Tier = _candTier[i],
                    Phase = Random.value * 6.283f,
                    R = new SpriteRenderer[8],
                    Halo = new SpriteRenderer[3],
                    N = 0,
                    HaloN = 0
                };
                _rings[id] = r;
            }
        }

        private static void Place(Ring r, Sprite s, Vector3 pos, Vector3 sc, Vector3 rot, bool fight, float time)
        {
            bool high = r.Tier >= 10;

            int want = !high ? 0 : (r.Tier >= 13 ? 8 : (r.Tier >= 12 ? 6 : 4));
            while (r.N < want)
            {
                SpriteRenderer sr = Take();
                if (sr == null) break;
                sr.sortingOrder = r.N < 4 ? 890 : 880;
                r.R[r.N++] = sr;
            }

            int wantHalo = !high ? 0 : (r.Tier >= 13 ? 3 : (r.Tier >= 12 ? 2 : (r.Tier >= 11 ? 1 : 0)));
            if (r.Tier >= 13 && CelestialAuraFx.Enabled) wantHalo = 0;
            while (r.HaloN < wantHalo)
            {
                SpriteRenderer sr = TakeHalo();
                if (sr == null) break;
                sr.sortingOrder = 870;
                sr.sprite = RealmHaloArt.Get(r.Tier, r.HaloN);
                r.Halo[r.HaloN++] = sr;
            }
            while (r.HaloN > wantHalo)
            {
                r.HaloN--;
                SpriteRenderer sr = r.Halo[r.HaloN];
                r.Halo[r.HaloN] = null;
                if (sr == null) continue;
                sr.enabled = false;
                _freeHalo.Push(sr);
            }

            float texel = Mathf.Abs(sc.y) / Mathf.Max(1f, s.pixelsPerUnit);
            float unitH = Mathf.Max(1e-4f, Mathf.Abs(s.bounds.size.y) * Mathf.Abs(sc.y));
            float pivotY = s.rect.height > 0.001f ? Mathf.Clamp01(s.pivot.y / s.rect.height) : 0.5f;
            float feetY = pos.y - unitH * pivotY;
            float hz = 1.2f + r.Tier * 0.05f;
            float wave = Mathf.Sin(time * hz * 6.283f + r.Phase);

            float baseAlpha;
            float pulse;
            if (r.Tier >= 13)
            {
                baseAlpha = fight ? 0.9f : 0.6f;
                pulse = 0.15f;
            }
            else if (r.Tier >= 12)
            {
                baseAlpha = fight ? 0.8f : 0.55f;
                pulse = 0.12f;
            }
            else if (r.Tier >= 11)
            {
                baseAlpha = fight ? 0.7f : 0.45f;
                pulse = 0.10f;
            }
            else
            {
                baseAlpha = fight ? 0.6f : 0.35f;
                pulse = 0.08f;
            }

            float a = baseAlpha * (1f + pulse * wave);
            Color edge = TierColor(r.Tier);
            edge.a = Mathf.Clamp01(a);
            Color outer = TierColor(r.Tier);
            outer.a = Mathf.Clamp01(a * 0.3f);

            Quaternion q = Quaternion.Euler(rot);
            for (int k = 0; k < want; k++)
            {
                SpriteRenderer sr = r.R[k];
                if (sr == null) continue;
                if ((object)sr.sprite != s) sr.sprite = s;
                Vector2 o = Offsets[k] * texel;
                sr.transform.SetPositionAndRotation(new Vector3(pos.x + o.x, pos.y + o.y, pos.z), q);
                sr.transform.localScale = sc;
                sr.color = k < 4 ? edge : outer;
                if (!sr.enabled) sr.enabled = true;
            }

            for (int k = 0; k < wantHalo; k++)
            {
                SpriteRenderer sr = r.Halo[k];
                if (sr == null) continue;
                Sprite wantSprite = RealmHaloArt.Get(r.Tier, k);
                if ((object)sr.sprite != wantSprite) sr.sprite = wantSprite;
                float haloScale;
                float rotSpeed;
                if (r.Tier >= 13)
                {
                    haloScale = k == 0 ? 1.50f : (k == 1 ? 1.80f : 2.10f);
                    rotSpeed = k == 0 ? 20f : (k == 1 ? -15f : 10f);
                }
                else if (r.Tier >= 12)
                {
                    haloScale = k == 0 ? 1.55f : 1.85f;
                    rotSpeed = k == 0 ? 15f : -10f;
                }
                else
                {
                    haloScale = 1.50f;
                    rotSpeed = 10f;
                }
                haloScale *= unitH;
                Vector3 haloPos = new Vector3(pos.x, feetY + unitH * 0.06f, pos.z - 0.1f);
                float rotation = time * rotSpeed + r.Phase;
                sr.transform.SetPositionAndRotation(haloPos, Quaternion.Euler(0, 0, rotation));
                sr.transform.localScale = new Vector3(haloScale, haloScale, 1f);
                Color haloColor = TierColor(r.Tier);
                float haloAlpha = k == 0 ? a * 0.62f : (k == 1 ? a * 0.40f : a * 0.26f);
                haloColor.a = Mathf.Clamp01(haloAlpha);
                sr.color = haloColor;
                if (!sr.enabled) sr.enabled = true;
            }

            Sprite mark = high ? null : CombatFxArt.HandCultivatorMark;
            if (mark != null)
            {
                if (r.Overlay == null) r.Overlay = TakeOverlay();
                if (r.Overlay != null)
                {
                    if ((object)r.Overlay.sprite != mark) r.Overlay.sprite = mark;
                    float markH = Mathf.Max(1e-4f, mark.bounds.size.y);
                    float k = unitH / markH;
                    Vector3 bodyCenter = new Vector3(pos.x, feetY + unitH * 0.5f, pos.z);
                    r.Overlay.transform.SetPositionAndRotation(bodyCenter, Quaternion.Euler(rot));
                    r.Overlay.transform.localScale = new Vector3(k, k, 1f);
                    Color c = TierTint(r.Tier);
                    c.a = Mathf.Clamp01(0.10f + 0.05f * (0.5f + 0.5f * wave));
                    r.Overlay.color = c;
                    if (!r.Overlay.enabled) r.Overlay.enabled = true;
                }
            }
            else if (r.Overlay != null && r.Overlay.enabled)
            {
                r.Overlay.enabled = false;
            }
        }

        private static Color TierTint(int tier)
        {
            if (tier >= 9) return new Color(1.00f, 0.86f, 0.48f);
            if (tier >= 7) return new Color(0.80f, 0.66f, 1.00f);
            if (tier >= 4) return new Color(0.56f, 0.92f, 0.76f);
            return new Color(0.62f, 0.82f, 1.00f);
        }

        private static SpriteRenderer TakeOverlay()
        {
            while (_freeOverlay.Count > 0)
            {
                SpriteRenderer pooled = _freeOverlay.Pop();
                if (pooled != null) return pooled;
            }
            if (_root == null)
            {
                GameObject rootGo = new GameObject("GeneRealmAura");
                Object.DontDestroyOnLoad(rootGo);
                _root = rootGo.transform;
            }
            GameObject go = new GameObject("mark");
            go.transform.SetParent(_root, false);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sortingLayerID = SortingLayer.NameToID("Objects");
            sr.sortingOrder = 885;
            sr.enabled = false;
            return sr;
        }

        private static SpriteRenderer Take()
        {
            while (_free.Count > 0)
            {
                SpriteRenderer pooled = _free.Pop();
                if (pooled != null) return pooled;
            }
            if (_root == null)
            {
                GameObject go = new GameObject("GeneRealmAura");
                Object.DontDestroyOnLoad(go);
                _root = go.transform;
            }
            GameObject go2 = new GameObject("aura");
            go2.transform.SetParent(_root, false);
            SpriteRenderer sr = go2.AddComponent<SpriteRenderer>();
            sr.sortingLayerID = SortingLayer.NameToID("Objects");
            sr.enabled = false;
            return sr;
        }

        private static SpriteRenderer TakeHalo()
        {
            while (_freeHalo.Count > 0)
            {
                SpriteRenderer pooled = _freeHalo.Pop();
                if (pooled != null) return pooled;
            }
            if (_root == null)
            {
                GameObject go = new GameObject("GeneRealmAura");
                Object.DontDestroyOnLoad(go);
                _root = go.transform;
            }
            GameObject go2 = new GameObject("halo");
            go2.transform.SetParent(_root, false);
            SpriteRenderer sr = go2.AddComponent<SpriteRenderer>();
            sr.sortingLayerID = SortingLayer.NameToID("Objects");
            sr.enabled = false;
            return sr;
        }

        private static void Release(Ring r)
        {
            for (int k = 0; k < r.N; k++)
            {
                SpriteRenderer sr = r.R[k];
                if (sr != null)
                {
                    sr.enabled = false;
                    _free.Push(sr);
                }
                r.R[k] = null;
            }
            r.N = 0;

            for (int k = 0; k < r.HaloN; k++)
            {
                SpriteRenderer sr = r.Halo[k];
                if (sr != null)
                {
                    sr.enabled = false;
                    _freeHalo.Push(sr);
                }
                r.Halo[k] = null;
            }
            r.HaloN = 0;

            if (r.Overlay != null)
            {
                r.Overlay.enabled = false;
                _freeOverlay.Push(r.Overlay);
                r.Overlay = null;
            }
        }

        private static void ReleaseAll()
        {
            foreach (var kv in _rings) Release(kv.Value);
            _rings.Clear();
        }

        /// <summary>世界重开清场：释放全部光环句柄并清空实例表（对齐 DomainAuraFx.Clear 口径）。</summary>
        public static void Clear()
        {
            ReleaseAll();
        }

        /// <summary>备用周期清理：先释放不在存活集合内实例持有的池内句柄，再移除条目（对齐 DomainAuraFx.PruneDead 口径）。</summary>
        internal static void PruneDead(HashSet<long> pAliveIds)
        {
            if (_rings.Count == 0) return;
            _drop.Clear();
            foreach (var kv in _rings)
            {
                if (pAliveIds == null || !pAliveIds.Contains(kv.Key)) _drop.Add(kv.Key);
            }
            for (int i = 0; i < _drop.Count; i++)
            {
                Ring r;
                if (_rings.TryGetValue(_drop[i], out r))
                {
                    Release(r);
                    _rings.Remove(_drop[i]);
                }
            }
            _drop.Clear();
        }

        /// <summary>死亡即时清理：释放该实例持有的池内句柄后移除条目。</summary>
        internal static void Purge(long pId)
        {
            Ring r;
            if (_rings.TryGetValue(pId, out r))
            {
                Release(r);
                _rings.Remove(pId);
            }
        }

        internal static int RingCount => _rings.Count;
    }
}
