// ============================================================
// 境界常驻描边光环（v0.45.0 重构，参考战斗之神 Auras 设计）
//
// 设计目标：
//   给 10 阶+（使徒及以上）单位挂一层"呼吸式像素描边"，
//   一眼从人群里认出高阶修士，同时手机端不闪退。
//
// 构成：
//   ① 描边：复制单位当前 sprite，上下左右各偏移 1 像素，叠在单位脚下，
//      颜色按境界分档（使徒青/登神金/真神紫/超神白）；
//   ② 呼吸：alpha 缓慢脉动，战斗中整体提亮；
//   ③ 超神额外外层淡金晕（再偏移 2 像素一圈，alpha 更低）。
//
// 性能控制（防手机闪退）：
//   - 同屏最多 120 个描边（超出只留高阶的）；
//   - 相机拉远 > 40 格时整层跳过（描边只剩 1-2 像素纯浪费）；
//   - SpriteRenderer 全部对象池复用，不频繁 new；
//   - 扫描间隔 0.5 秒，不是每帧遍历全图。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>境界常驻描边光环（10 阶+单位可见）。</summary>
    public static class RealmAuraFx
    {
        private const int MaxRings = 120;
        /// <summary>相机 orthographicSize 超过此值时不画描边。</summary>
        private const float FarZoom = 40f;
        private const float ScanEvery = 0.5f;
        private const int MinTier = 10;   // 使徒及以上

        /// <summary>单个描边的渲染器状态。</summary>
        private sealed class Ring
        {
            public long Id;
            public SpriteRenderer[] R;   // 4 方向偏移（真神 8 个）
            public int N;
            public int Seen;
            public float Phase;
            public int Tier;
        }

        private static readonly Dictionary<long, Ring> _rings = new Dictionary<long, Ring>();
        private static readonly List<long> _drop = new List<long>();
        private static readonly Stack<SpriteRenderer> _free = new Stack<SpriteRenderer>();
        private static readonly List<int> _cands = new List<int>();
        private static readonly List<int> _candTier = new List<int>();
        private static readonly List<long> _candIds = new List<long>();
        private static Transform _root;
        private static float _nextScan;
        private static int _frame;

        /// <summary>4 方向偏移（像素），真神再加 2 像素外圈。</summary>
        private static readonly Vector2[] Offsets =
        {
            new Vector2(1f, 0f), new Vector2(-1f, 0f), new Vector2(0f, 1f), new Vector2(0f, -1f),
            new Vector2(2f, 0f), new Vector2(-2f, 0f), new Vector2(0f, 2f), new Vector2(0f, -2f)
        };

        /// <summary>按境界返回描边颜色。</summary>
        private static Color TierColor(int tier)
        {
            switch (tier)
            {
                case 10: return new Color(0.44f, 0.90f, 0.82f);  // 使徒：青
                case 11: return new Color(0.95f, 0.82f, 0.42f);  // 登神：金
                case 12: return new Color(0.85f, 0.75f, 1.00f);  // 真神：紫
                default: return new Color(1.00f, 1.00f, 1.00f); // 超神及以上：白
            }
        }

        /// <summary>每帧驱动。由 CombatFxFramePatch 调用。</summary>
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
            // 远距整层跳过
            bool far = cam.orthographicSize > FarZoom;
            if (far)
            {
                // 回收所有已有描边
                foreach (var kv in _rings) Release(kv.Value);
                _rings.Clear();
                return;
            }

            // 定期扫描可见单位
            if (Time.realtimeSinceStartup >= _nextScan)
            {
                _nextScan = Time.realtimeSinceStartup + ScanEvery;
                Scan();
            }

            // 动画所有存活描边
            float time = Time.unscaledTime;
            ActorVisibleDataArray vis = World.world.units.visible_units;
            ActorRenderData rd = World.world.units.render_data;
            int count = vis != null ? Mathf.Min(vis.count, rd.positions.Length) : 0;

            // 标记存活
            foreach (var kv in _rings) kv.Value.Seen = -1;
            for (int i = 0; i < count; i++)
            {
                Actor a = vis.array[i];
                if (a == null || !rd.has_normal_render[i]) continue;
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

            // 回收本帧不可见的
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

        /// <summary>扫描可见单位，给 10 阶+的建描边。</summary>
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

            // 超过上限时按境界排序，只留高阶的
            int n = _cands.Count;
            if (n > MaxRings)
            {
                // 简单冒泡：按 tier 降序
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
                    N = 0
                };
                _rings[id] = r;
            }
        }

        /// <summary>摆放/更新单个描边。</summary>
        private static void Place(Ring r, Sprite s, Vector3 pos, Vector3 sc, Vector3 rot, bool fight, float time)
        {
            // v0.45.24：登神三阶分层特效（原创设计，符合基因修炼世界观）
            // 登神（11阶）：4个描边，淡淡的生物荧光光环
            // 真神（12阶）：6个（4描边+2外环），更亮的光环，有微弱压迫感
            // 超神（13阶）：8个（4描边+4外环），耀眼光环，有压倒性气场
            int want = r.Tier >= 13 ? 8 : (r.Tier >= 12 ? 6 : 4);
            while (r.N < want)
            {
                SpriteRenderer sr = Take();
                if (sr == null) break;
                sr.sortingOrder = r.N < 4 ? 890 : 880;
                r.R[r.N++] = sr;
            }

            float texel = Mathf.Abs(sc.y) / Mathf.Max(1f, s.pixelsPerUnit);
            float hz = 1.2f + r.Tier * 0.05f;
            float wave = Mathf.Sin(time * hz * 6.283f + r.Phase);
            
            // v0.45.24：按境界调整光环亮度和呼吸幅度（神性分层）
            float baseAlpha;
            float pulse;
            if (r.Tier >= 13)      // 超神：耀眼
            {
                baseAlpha = fight ? 0.9f : 0.6f;
                pulse = 0.15f;
            }
            else if (r.Tier >= 12) // 真神：明显
            {
                baseAlpha = fight ? 0.8f : 0.55f;
                pulse = 0.12f;
            }
            else if (r.Tier >= 11) // 登神：淡淡
            {
                baseAlpha = fight ? 0.7f : 0.45f;
                pulse = 0.10f;
            }
            else                   // 使徒及以下：普通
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
        }

        private static void ReleaseAll()
        {
            foreach (var kv in _rings) Release(kv.Value);
            _rings.Clear();
        }
    }
}
