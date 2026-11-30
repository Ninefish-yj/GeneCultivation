// ============================================================
// 星辰绕身·常驻光环（v1.0.5）
//
// 替换 13 阶原来的「三层镂空法阵环」：执道境不该踩着一块地砖，
// 而是星辰绕体——三圈倾斜的像素虚线椭圆，轨道前半压在本体之上、
// 后半藏在本体之下，亮头沿轨道掠过，行星与星尘点缀其间。
//
// 结构：每个单位一份 Body（3 环 × 前后 × 亮头 + 行星 + 雾 + 星尘），
// 全部 SpriteRenderer 走对象池；同屏最多 6 个单位（12 阶起），
// 相机拉远或换世界整层回收。
//
// 为什么不用粒子池：这条特效是「常驻 + 逐帧改位置」，用池粒子会被
// 生命周期/颜色包络每帧覆盖一遍，反而需要绕过它；独立渲染器更省也更稳。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CelestialAuraFx
    {
        /// <summary>挂载门槛：12 阶（真神）两条轨道，13 阶（超神/执道境）三条轨道 + 行星。</summary>
        internal const int MinTier = 12;
        private const int MaxBodies = 6;
        private const float ScanEvery = 0.5f;
        /// <summary>相机拉远到此值以上整层跳过（此时轨道只有几像素宽）。</summary>
        private const float FarZoom = 34f;
        private const int SparksPerBody = 8;

        private sealed class Spark
        {
            public SpriteRenderer SR;
            public Vector2 Pos;
            public Vector2 Vel;
            public float Age;
            public float Life;
            public float Size;
        }

        private sealed class Body
        {
            public long Id;
            public int Seen;
            public Actor Actor;
            public int Tier;
            public float Age;
            public float Phase;
            public SpriteRenderer Haze;
            public SpriteRenderer Planet;
            public SpriteRenderer Burst;
            public float BurstAge = 99f;
            public readonly SpriteRenderer[] Back = new SpriteRenderer[CelestialOrbits.MaxOrbits];
            public readonly SpriteRenderer[] Front = new SpriteRenderer[CelestialOrbits.MaxOrbits];
            public readonly SpriteRenderer[] Head = new SpriteRenderer[CelestialOrbits.MaxOrbits];
            public readonly Spark[] Sparks = new Spark[SparksPerBody];
        }

        private sealed class LooseBurst
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public SpriteRenderer SR;
        }

        private static readonly Dictionary<long, Body> _bodies = new Dictionary<long, Body>();
        private static readonly List<long> _drop = new List<long>(8);
        private static readonly List<int> _candIdx = new List<int>(8);
        private static readonly List<int> _candTier = new List<int>(8);
        private static readonly Stack<SpriteRenderer> _free = new Stack<SpriteRenderer>(64);
        private static readonly List<LooseBurst> _loose = new List<LooseBurst>(4);
        private static Transform _root;
        private static float _nextScan;
        private static int _frame;

        internal static bool Enabled
        {
            get
            {
                try { return Code.Core.GeneCultivationConfig.EnableCelestialAura; }
                catch { return false; }
            }
        }

        /// <summary>当前挂载星辰的单位数（调试面板只读）。</summary>
        public static int LiveCount { get { return _bodies.Count; } }

        // ---------------------------------------------------------- 驱动 --

        /// <summary>每帧驱动（由 CombatFxFramePatch 在粒子更新之后调用）。</summary>
        public static void Tick(float pDt)
        {
            _frame++;
            if (!Enabled || World.world == null || World.world.units == null)
            {
                ReleaseAll();
                return;
            }
            Camera cam = Camera.main;
            if (cam == null) return;
            if (cam.orthographicSize > FarZoom)
            {
                ReleaseAll();
                return;
            }

            if (Time.realtimeSinceStartup >= _nextScan)
            {
                _nextScan = Time.realtimeSinceStartup + ScanEvery;
                Scan();
            }

            ActorVisibleDataArray vis = World.world.units.visible_units;
            ActorRenderData rd = World.world.units.render_data;
            int count = vis != null ? Mathf.Min(vis.count, rd.positions.Length) : 0;

            foreach (var kv in _bodies) kv.Value.Seen = -1;
            for (int i = 0; i < count; i++)
            {
                Actor a = vis.array[i];
                if (a == null || !a.isAlive() || !rd.has_normal_render[i]) continue;
                long id = a.data != null ? a.data.id : -1;
                if (id < 0) continue;
                Body b;
                if (!_bodies.TryGetValue(id, out b)) continue;
                b.Seen = _frame;
                Sprite s = rd.main_sprite_colored[i] != null ? rd.main_sprite_colored[i] : rd.main_sprites[i];
                if (s == null) continue;
                Place(b, s, rd.positions[i], rd.scales[i], rd.rotations[i], pDt);
            }

            _drop.Clear();
            foreach (var kv in _bodies)
            {
                if (kv.Value.Seen != _frame) _drop.Add(kv.Key);
            }
            for (int i = 0; i < _drop.Count; i++)
            {
                Release(_bodies[_drop[i]]);
                _bodies.Remove(_drop[i]);
            }
            _drop.Clear();

            TickLoose(pDt);
        }

        /// <summary>扫描可见单位，给 12 阶+ 建轨道（超过上限时只留阶位最高的）。</summary>
        private static void Scan()
        {
            ActorVisibleDataArray vis = World.world.units.visible_units;
            ActorRenderData rd = World.world.units.render_data;
            int count = vis != null ? Mathf.Min(vis.count, rd.positions.Length) : 0;

            _candIdx.Clear();
            _candTier.Clear();
            for (int i = 0; i < count; i++)
            {
                Actor a = vis.array[i];
                if (a == null || !a.isAlive() || !rd.has_normal_render[i]) continue;
                int tier = Code.Data.CultivationData.GetRealmTier(a);
                if (tier < MinTier) continue;
                long id = a.data != null ? a.data.id : -1;
                if (id < 0 || _bodies.ContainsKey(id)) continue;
                _candIdx.Add(i);
                _candTier.Add(tier);
                if (_candIdx.Count >= MaxBodies * 2) break;
            }

            // 候选很少（12 阶+ 本就稀缺），插入排序足够；阶位高的优先
            for (int i = 1; i < _candIdx.Count; i++)
            {
                int ci = _candIdx[i], ti = _candTier[i], j = i - 1;
                while (j >= 0 && _candTier[j] < ti)
                {
                    _candIdx[j + 1] = _candIdx[j];
                    _candTier[j + 1] = _candTier[j];
                    j--;
                }
                _candIdx[j + 1] = ci;
                _candTier[j + 1] = ti;
            }

            int n = Mathf.Min(_candIdx.Count, MaxBodies - _bodies.Count);
            for (int i = 0; i < n; i++)
            {
                int idx = _candIdx[i];
                Actor a = vis.array[idx];
                long id = a.data != null ? a.data.id : -1;
                if (id < 0) continue;
                Body b = NewBody(id, a, _candTier[i]);
                if (b != null) _bodies[id] = b;
            }
        }

        private static Body NewBody(long pId, Actor pActor, int pTier)
        {
            var b = new Body { Id = pId, Actor = pActor, Tier = pTier, Phase = (pId % 628) * 0.01f };
            b.Haze = Take();
            if (b.Haze != null)
            {
                b.Haze.sprite = CelestialArt.Haze;
                b.Haze.sortingOrder = 856;
                b.Haze.color = new Color(1f, 0.86f, 0.64f, 0.12f);
            }
            int orbits = CelestialOrbits.CountForTier(pTier);
            for (int i = 0; i < orbits; i++)
            {
                CelestialOrbitSpec spec = CelestialOrbits.Spec(pTier, i);
                b.Back[i] = Take();
                if (b.Back[i] != null)
                {
                    b.Back[i].sprite = CelestialArt.Ring(spec, false);
                    b.Back[i].sortingOrder = 860;
                }
                b.Front[i] = Take();
                if (b.Front[i] != null)
                {
                    b.Front[i].sprite = CelestialArt.Ring(spec, true);
                    b.Front[i].sortingOrder = 866;
                }
                b.Head[i] = Take();
                if (b.Head[i] != null)
                {
                    b.Head[i].sprite = CelestialArt.Glint;
                    b.Head[i].sortingOrder = 870;
                }
            }
            if (pTier >= 13)
            {
                b.Planet = Take();
                if (b.Planet != null)
                {
                    b.Planet.sprite = CelestialArt.Planet;
                    b.Planet.sortingOrder = 868;
                }
            }
            b.Burst = Take();
            if (b.Burst != null) b.Burst.sprite = CelestialArt.BurstFan(0);
            for (int i = 0; i < SparksPerBody; i++)
            {
                var sp = new Spark { SR = Take(), Life = 0f };
                if (sp.SR != null)
                {
                    sp.SR.sprite = CelestialArt.Glint;
                    sp.SR.sortingOrder = 872;
                }
                b.Sparks[i] = sp;
            }
            return b;
        }

        private static void Place(Body pBody, Sprite pSprite, Vector3 pPos, Vector3 pScale, float pRot, float pDt)
        {
            float unitH = Mathf.Max(1e-4f, Mathf.Abs(pSprite.bounds.size.y) * Mathf.Abs(pScale.y));
            Vector2 center = new Vector2(pPos.x, pPos.y + unitH * 0.5f);
            pBody.Age += pDt;
            float t = pBody.Age;
            float pulse = 0.88f + 0.12f * Mathf.Sin(t * 1.7f + pBody.Phase);
            int orbits = CelestialOrbits.CountForTier(pBody.Tier);

            if (pBody.Haze != null)
            {
                Transform tr = pBody.Haze.transform;
                tr.position = new Vector3(center.x, center.y, pPos.z - 0.2f);
                tr.localRotation = Quaternion.Euler(0f, 0f, pRot + t * 4f);
                tr.localScale = new Vector3(unitH * 9f, unitH * 9f, 1f);
                pBody.Haze.color = new Color(1f, 0.86f, 0.64f, 0.10f + 0.03f * pulse);
            }

            for (int i = 0; i < orbits; i++)
            {
                CelestialOrbitSpec spec = CelestialOrbits.Spec(pBody.Tier, i);
                float r = Mathf.Max(0.05f, spec.RadiusMul * unitH);
                // 贴图里轨道外径占画布 0.904，缩放换算回"世界直径"
                float diameter = 2f * r / 0.904f;
                float ringRot = spec.Tilt * Mathf.Rad2Deg;

                PlaceRing(pBody.Back[i], center, pPos.z - 0.1f, diameter, ringRot, 0.55f * pulse);
                PlaceRing(pBody.Front[i], center, pPos.z + 0.05f, diameter, ringRot, 0.95f * pulse);

                // 亮头：沿轨道快速掠过（速度是环的 1 倍，环本身不转）
                float ang = spec.Phase + t * spec.Speed * Mathf.PI * 2f;
                float hx, hy;
                CelestialOrbits.Evaluate(spec, ang, unitH, out hx, out hy);
                Vector2 hp = center + new Vector2(hx, hy);
                bool near = CelestialOrbits.IsNearSide(spec, ang);
                SpriteRenderer head = pBody.Head[i];
                if (head != null)
                {
                    head.sortingOrder = near ? 870 : 862;
                    float hs = unitH * 0.62f;
                    Transform ht = head.transform;
                    ht.position = new Vector3(hp.x, hp.y, pPos.z + (near ? 0.1f : -0.1f));
                    ht.localRotation = Quaternion.identity;
                    ht.localScale = new Vector3(hs, hs, 1f);
                    float a = (near ? 1f : 0.55f) * pulse;
                    head.color = new Color(1f, 0.93f, 0.76f, a);
                }

                if (spec.RingedPlanet && pBody.Planet != null)
                {
                    float pang = spec.Phase + 1.7f + t * spec.Speed * 0.5f * Mathf.PI * 2f;
                    float px2, py2;
                    CelestialOrbits.Evaluate(spec, pang, unitH, out px2, out py2);
                    Vector2 pp = center + new Vector2(px2, py2);
                    bool pnear = CelestialOrbits.IsNearSide(spec, pang);
                    pBody.Planet.sortingOrder = pnear ? 868 : 861;
                    float ps = unitH * 0.52f;
                    Transform pt = pBody.Planet.transform;
                    pt.position = new Vector3(pp.x, pp.y, pPos.z + (pnear ? 0.08f : -0.08f));
                    pt.localRotation = Quaternion.Euler(0f, 0f, pang * Mathf.Rad2Deg * 0.25f);
                    pt.localScale = new Vector3(ps, ps, 1f);
                    pBody.Planet.color = new Color(1f, 1f, 1f, pnear ? 1f : 0.78f);
                }
            }

            TickSparks(pBody, center, pPos.z, unitH, pDt);

            // 星爆：一次 0.6 秒的扇面 + 核心闪光
            if (pBody.Burst != null)
            {
                if (pBody.BurstAge < 0.6f)
                {
                    pBody.BurstAge += pDt;
                    float k = Mathf.Clamp01(pBody.BurstAge / 0.6f);
                    float s = unitH * (1.4f + 7.6f * Mathf.Sqrt(k));
                    Transform bt = pBody.Burst.transform;
                    bt.position = new Vector3(center.x, center.y, pPos.z + 0.3f);
                    bt.localRotation = Quaternion.Euler(0f, 0f, k * 24f);
                    bt.localScale = new Vector3(s, s * 0.62f, 1f);
                    pBody.Burst.color = new Color(1f, 0.95f, 0.82f, 0.85f * Mathf.Pow(1f - k, 1.7f));
                    pBody.Burst.enabled = true;
                }
                else if (pBody.Burst.enabled)
                {
                    pBody.Burst.enabled = false;
                }
            }
        }

        private static void PlaceRing(SpriteRenderer pSR, Vector2 pCenter, float pZ, float pDiameter, float pRot, float pAlpha)
        {
            if (pSR == null) return;
            Transform tr = pSR.transform;
            tr.position = new Vector3(pCenter.x, pCenter.y, pZ);
            tr.localRotation = Quaternion.Euler(0f, 0f, pRot);
            tr.localScale = new Vector3(pDiameter, pDiameter, 1f);
            pSR.color = new Color(1f, 1f, 1f, Mathf.Clamp01(pAlpha));
            if (!pSR.enabled) pSR.enabled = true;
        }

        private static void TickSparks(Body pBody, Vector2 pCenter, float pZ, float pUnitH, float pDt)
        {
            for (int i = 0; i < SparksPerBody; i++)
            {
                Spark sp = pBody.Sparks[i];
                if (sp == null || sp.SR == null) continue;
                sp.Age += pDt;
                if (sp.Age >= sp.Life)
                {
                    // 重生：随机落在轨道外侧，缓慢上升
                    float a = Hash01(i * 97 + pBody.Id.GetHashCode() + _frame / 30) * Mathf.PI * 2f;
                    float rad = pUnitH * (1.5f + 2.2f * Hash01(i * 41 + _frame / 17));
                    sp.Pos = pCenter + new Vector2(Mathf.Cos(a) * rad, Mathf.Sin(a) * rad * 0.55f);
                    sp.Vel = new Vector2(0f, pUnitH * (0.10f + 0.12f * Hash01(i * 13 + _frame)));
                    sp.Age = 0f;
                    sp.Life = 0.5f + 0.6f * Hash01(i * 29 + _frame / 7);
                    sp.Size = pUnitH * (0.16f + 0.10f * Hash01(i * 7));
                }
                sp.Pos += sp.Vel * pDt;
                float k = 1f - sp.Age / Mathf.Max(0.01f, sp.Life);
                float s = sp.Size * (0.6f + 0.6f * k);
                Transform st = sp.SR.transform;
                st.position = new Vector3(sp.Pos.x, sp.Pos.y, pZ + 0.15f);
                st.localScale = new Vector3(s, s, 1f);
                sp.SR.color = new Color(1f, 0.90f, 0.70f, 0.55f * k);
                if (!sp.SR.enabled) sp.SR.enabled = true;
            }
        }

        // ---------------------------------------------------------- 事件 --

        /// <summary>触发一次星爆（突破/登神瞬间）。单位当前没有轨道时也照样爆一次。</summary>
        public static void Burst(Actor pActor)
        {
            if (pActor == null) return;
            long id = pActor.data != null ? pActor.data.id : -1;
            Body b;
            if (id >= 0 && _bodies.TryGetValue(id, out b))
            {
                b.BurstAge = 0f;
                return;
            }
            var loose = new LooseBurst
            {
                Pos = FxAnchors.Of(pActor, pActor.current_position) + new Vector2(0f, FxAnchors.BodyCenterOffset),
                Age = 0f,
                Scale = 0.9f,
                SR = Take()
            };
            if (loose.SR == null) return;
            loose.SR.sprite = CelestialArt.BurstFan(1);
            loose.SR.sortingOrder = 874;
            _loose.Add(loose);
        }

        private static void TickLoose(float pDt)
        {
            for (int i = _loose.Count - 1; i >= 0; i--)
            {
                LooseBurst b = _loose[i];
                b.Age += pDt;
                if (b.Age >= 0.6f)
                {
                    Return(b.SR);
                    _loose.RemoveAt(i);
                    continue;
                }
                if (b.SR == null) continue;
                float k = Mathf.Clamp01(b.Age / 0.6f);
                float s = b.Scale * (1.2f + 6.4f * Mathf.Sqrt(k));
                Transform tr = b.SR.transform;
                tr.position = new Vector3(b.Pos.x, b.Pos.y, 0f);
                tr.localRotation = Quaternion.Euler(0f, 0f, k * 20f);
                tr.localScale = new Vector3(s, s * 0.6f, 1f);
                b.SR.color = new Color(1f, 0.95f, 0.82f, 0.8f * Mathf.Pow(1f - k, 1.7f));
                if (!b.SR.enabled) b.SR.enabled = true;
            }
        }

        /// <summary>换世界/关闭开关：整层回收。</summary>
        public static void Clear()
        {
            ReleaseAll();
            for (int i = 0; i < _loose.Count; i++)
            {
                Return(_loose[i].SR);
            }
            _loose.Clear();
        }

        private static void ReleaseAll()
        {
            if (_bodies.Count == 0) return;
            foreach (var kv in _bodies) Release(kv.Value);
            _bodies.Clear();
        }

        private static void Release(Body pBody)
        {
            Return(pBody.Haze); pBody.Haze = null;
            Return(pBody.Planet); pBody.Planet = null;
            Return(pBody.Burst); pBody.Burst = null;
            for (int i = 0; i < pBody.Back.Length; i++)
            {
                Return(pBody.Back[i]); pBody.Back[i] = null;
                Return(pBody.Front[i]); pBody.Front[i] = null;
                Return(pBody.Head[i]); pBody.Head[i] = null;
            }
            for (int i = 0; i < pBody.Sparks.Length; i++)
            {
                if (pBody.Sparks[i] != null) { Return(pBody.Sparks[i].SR); pBody.Sparks[i].SR = null; }
            }
        }

        private static void Return(SpriteRenderer pSR)
        {
            if (pSR == null) return;
            pSR.enabled = false;
            _free.Push(pSR);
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
                var go = new GameObject("GeneCelestialAura");
                Object.DontDestroyOnLoad(go);
                _root = go.transform;
            }
            var item = new GameObject("star");
            item.transform.SetParent(_root, false);
            SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
            sr.sortingLayerID = SortingLayer.NameToID("Objects");
            sr.enabled = false;
            return sr;
        }

        private static float Hash01(int pV)
        {
            unchecked
            {
                uint x = (uint)pV * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                return (x & 0xFFFFFF) / 16777216f;
            }
        }
    }
}
