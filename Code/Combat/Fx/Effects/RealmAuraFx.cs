// ============================================================
// 境界常驻描边光环（v0.45.28 重构，原创设计）
//
// 设计目标：
//   给 10 阶+（使徒及以上）单位挂一层"呼吸式像素描边 + 脚下能量光环"，
//   一眼从人群里认出高阶修士，同时手机端不闪退。
//
// 构成：
//   ① 描边：复制单位当前 sprite，上下左右各偏移 1 像素，叠在单位脚下，
//      颜色按境界分档（使徒青/登神金/真神紫/超神白）；
//   ② 脚下光环：单位脚下一个圆形能量场，
//      登神1层/真神1层/超神2层（内层+外层冲击波）；
//   ③ 呼吸：alpha 缓慢脉动，战斗中整体提亮；
//   ④ 超神额外外层淡金晕（再偏移 2 像素一圈，alpha 更低）。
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
        private const int MinTier = 1;   // v0.54.0：1 阶起挂"修炼纹"覆盖层；10 阶起才是描边光环

        /// <summary>单个描边的渲染器状态。</summary>
        internal sealed class Ring
        {
            public long Id;
            public SpriteRenderer[] R;   // 描边（4/6/8个）
            public SpriteRenderer[] Halo; // 脚下光环（登神1/真神2/超神3个）
            public SpriteRenderer Overlay; // v0.54.0：低阶修炼者的身体修炼纹覆盖层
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
        private static Sprite _haloSprite; // 预生成的圆形光环sprite

        /// <summary>4 方向偏移（像素），真神再加 2 像素外圈。</summary>
        private static readonly Vector2[] Offsets =
        {
            new Vector2(1f, 0f), new Vector2(-1f, 0f), new Vector2(0f, 1f), new Vector2(0f, -1f),
            new Vector2(2f, 0f), new Vector2(-2f, 0f), new Vector2(0f, 2f), new Vector2(0f, -2f)
        };

        /// <summary>按境界返回描边颜色。</summary>
        // 注意：与 CombatFxDirector / CombatMoveDirector 的 TierColor 是【有意的分档差异】（光环用 10/11/12 三档），不要合并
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

        /// <summary>预生成圆形光环sprite。</summary>
        private static void EnsureHaloSprite()
        {
            if (_haloSprite != null) return;
            // 生成一个32x32的半透明圆
            int size = 32;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[size * size];
            float center = size / 2f;
            float radius = size / 2f - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center + 0.5f;
                    float dy = y - center + 0.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    // 边缘渐变：中心不透明，边缘透明
                    float alpha = Mathf.Clamp01(1f - dist / radius);
                    // 让边缘更柔和
                    alpha = alpha * alpha;
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            _haloSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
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

            // 位置/朝向必须每帧同步：原来整段更新被压在 10Hz，
            // 单位跑动/突进时描边、脚环、修炼纹会明显落后于本体（"贴图分离/滞后"）。
            // 颜色呼吸只是纯算术，顺带每帧算也无压力。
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
                // v0.47.0：候选上限 = 2×环上限。原来无上限收集后对全部候选做**冒泡排序**，
                // 可见 10 阶+ 单位上千时是 O(n²)（每 0.5 秒一次，百万级比较）。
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

            // 超过上限时按境界排序，只留高阶的（候选已限流到 ≤2×MaxRings，冒泡成本可接受）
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

        /// <summary>摆放/更新单个描边。</summary>
        private static void Place(Ring r, Sprite s, Vector3 pos, Vector3 sc, Vector3 rot, bool fight, float time)
        {
            EnsureHaloSprite();
            bool high = r.Tier >= 10;

            // v0.45.29：登神三阶分层特效（三层旋转符文环）
            // 登神（11阶）：4个描边 + 1层脚下金色光环（简单圆环，缓慢旋转）
            // 真神（12阶）：6个描边 + 2层脚下紫色光环（内层旋转 + 外层反向旋转）
            // 超神（13阶）：8个描边 + 3层脚下白色光环（三层旋转，像天体符文环）
            int want = !high ? 0 : (r.Tier >= 13 ? 8 : (r.Tier >= 12 ? 6 : 4));
            while (r.N < want)
            {
                SpriteRenderer sr = Take();
                if (sr == null) break;
                sr.sortingOrder = r.N < 4 ? 890 : 880;
                r.R[r.N++] = sr;
            }

            // 脚下光环：登神1层/真神2层/超神3层
            int wantHalo = !high ? 0 : (r.Tier >= 13 ? 3 : (r.Tier >= 12 ? 2 : (r.Tier >= 11 ? 1 : 0)));
            while (r.HaloN < wantHalo)
            {
                SpriteRenderer sr = TakeHalo();
                if (sr == null) break;
                sr.sortingOrder = 870;
                sr.sprite = _haloSprite;
                r.Halo[r.HaloN++] = sr;
            }

            float texel = Mathf.Abs(sc.y) / Mathf.Max(1f, s.pixelsPerUnit);
            // 单位本体在世界的实际高度（sprite 高 × 缩放）：光环/修炼纹都以它为基准。
            // 原来脚环用 1.8~2.8 的绝对世界缩放，而单位只有 ~0.4 格高 → 画成整屏大的白圈。
            float unitH = Mathf.Max(1e-4f, Mathf.Abs(s.bounds.size.y) * Mathf.Abs(sc.y));
            float pivotY = s.rect.height > 0.001f ? Mathf.Clamp01(s.pivot.y / s.rect.height) : 0.5f;
            float feetY = pos.y - unitH * pivotY;
            float hz = 1.2f + r.Tier * 0.05f;
            float wave = Mathf.Sin(time * hz * 6.283f + r.Phase);

            // v0.45.28：按境界调整光环亮度和呼吸幅度（神性分层）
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

            // v0.45.29：脚下能量光环（三层旋转符文环）
            for (int k = 0; k < wantHalo; k++)
            {
                SpriteRenderer sr = r.Halo[k];
                if (sr == null) continue;
                // 光环大小：相对本体高度（登神1.5倍/真神1.55~1.85/超神1.5~2.1，内层小外层大）
                float haloScale;
                float rotSpeed;
                if (r.Tier >= 13) // 超神：三层
                {
                    haloScale = k == 0 ? 1.50f : (k == 1 ? 1.80f : 2.10f);
                    rotSpeed = k == 0 ? 20f : (k == 1 ? -15f : 10f);
                }
                else if (r.Tier >= 12) // 真神：两层
                {
                    haloScale = k == 0 ? 1.55f : 1.85f;
                    rotSpeed = k == 0 ? 15f : -10f;
                }
                else // 登神：一层
                {
                    haloScale = 1.50f;
                    rotSpeed = 10f;
                }
                haloScale *= unitH;
                // 光环位置：贴在本体脚底（用 sprite 的实际 pivot 推算，不再假设 pos 就是脚底）
                Vector3 haloPos = new Vector3(pos.x, feetY + unitH * 0.06f, pos.z - 0.1f);
                // 旋转：每一层都以不同速度旋转
                float rotation = time * rotSpeed + r.Phase;
                sr.transform.SetPositionAndRotation(haloPos, Quaternion.Euler(0, 0, rotation));
                sr.transform.localScale = new Vector3(haloScale, haloScale, 1f);
                // 光环颜色：登神金/真神紫/超神白
                Color haloColor = TierColor(r.Tier);
                // 光环透明度：内层更亮，外层更淡
                float haloAlpha = k == 0 ? a * 0.4f : (k == 1 ? a * 0.25f : a * 0.15f);
                haloColor.a = Mathf.Clamp01(haloAlpha);
                sr.color = haloColor;
                if (!sr.enabled) sr.enabled = true;
            }

            // v0.54.0：低阶修炼者的"修炼纹"覆盖层（不替换身体，只叠一层淡纹）
            Sprite mark = high ? null : CombatFxArt.HandCultivatorMark;
            if (mark != null)
            {
                if (r.Overlay == null) r.Overlay = TakeOverlay();
                if (r.Overlay != null)
                {
                    if ((object)r.Overlay.sprite != mark) r.Overlay.sprite = mark;
                    // 按本体实际高度缩放并居中到身体：原来的固定 1.45 倍世界缩放与单位尺寸无关，
                    // 会变成身体上的一块错位贴图。这里用 sprite 的 pivot 反推脚底 → 躯干中心。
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

        /// <summary>低阶修炼纹的品阶色（与高阶描边色区分：1~3 青、4~6 碧、7~9 金紫）。</summary>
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

        /// <summary>v0.47.9：当前描边环数量（诊断用）</summary>
        internal static int RingCount => _rings.Count;
    }
}
