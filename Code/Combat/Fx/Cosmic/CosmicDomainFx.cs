// ============================================================
// 领域星云·全屏宇宙（v1.0.6）
//
// 参考《执道境·诸星绕身》后半段「维度宇宙」：
//   真神在战斗中展开领域，脚下不再是 4 格法阵，而是铺到视野边缘的一片深空——
//   深空盘压住地表颜色，两条反向旋转的星云带从中心甩出去，恒星悬在上方，
//   星尘与流星点缀其间。
//
// 与既有三层的分工：
//   · DomainFieldFx  6~10 阶，4 格小场域；
//   · DomainAuraFx   11 阶+，4 格法阵；
//   · CelestialAuraFx 12 阶+，贴身 2~3 格星轨；
//   · 本服务 12 阶+，22~30 格星云底 + 远景天体。四层尺寸递进，不互相遮挡。
//
// 触发：12 阶真神，且正在战斗（或 3.5 秒内打过）。脱战 1.6 秒淡出并回收。
// 性能：同屏最多 2 片；屏幕外不建；扫描 0.8 秒一次；每片 22 个 SpriteRenderer。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CosmicDomainFx
    {
        private const int MaxBodies = 2;
        private const float ScanEvery = 0.8f;
        private const float EnterSeconds = 1.0f;
        private const float FadeSeconds = 1.6f;
        private const float CombatMemory = 3.5f;
        private const int DustPerBody = 14;
        private const float FarZoom = 40f;

        private sealed class DustMote
        {
            public SpriteRenderer SR;
            public float Rad;      // 相对星云半径 0..1
            public float Ang;
            public float Phase;
            public float Size;     // 世界格
            public float Speed;
        }

        private sealed class Body
        {
            public long Id;
            public Actor Actor;
            public int Tier;
            public Vector2 Anchor;       // 星云中心（缓慢追随主人）
            public float BornAt;
            public float Age;
            public float Alpha;
            public float CombatUntil;
            public float Phase;
            public bool Visible;
            public SpriteRenderer Disk;
            public SpriteRenderer Star;
            public SpriteRenderer Vortex;
            public readonly SpriteRenderer[] Bands = new SpriteRenderer[2];
            public readonly SpriteRenderer[] Meteors = new SpriteRenderer[CosmicDomainLayout.MeteorCount];
            public readonly DustMote[] Dust = new DustMote[DustPerBody];
        }

        private static readonly Dictionary<long, Body> _bodies = new Dictionary<long, Body>();
        private static readonly List<long> _drop = new List<long>(4);
        private static readonly List<int> _candIdx = new List<int>(8);
        private static readonly List<int> _candTier = new List<int>(8);
        private static readonly Stack<SpriteRenderer> _free = new Stack<SpriteRenderer>(64);
        private static Transform _root;
        private static float _nextScan;
        private static int _groundLayer = int.MinValue;

        internal static bool Enabled
        {
            get
            {
                try { return Code.Core.GeneCultivationConfig.EnableCosmicDomain; }
                catch { return false; }
            }
        }

        /// <summary>当前展开星云的单位数（调试面板只读）。</summary>
        public static int LiveCount { get { return _bodies.Count; } }

        // ---------------------------------------------------------- 驱动 --

        /// <summary>每帧驱动（由 CombatFxFramePatch 在星辰绕身之后调用）。</summary>
        public static void Tick(float pDt)
        {
            if (!Enabled || World.world == null || World.world.units == null)
            {
                // 关闭开关/换世界时连烘焙贴图一起释放（约 4MB），下次开启重新烘焙一次
                Clear();
                return;
            }
            Camera cam = Camera.main;
            if (cam != null && cam.orthographicSize > FarZoom)
            {
                ReleaseAll();
                return;
            }
            // 常驻光环闸关闭（UltraLow/Minimal）时不铺大场面
            try { if (!Code.Core.PerfGovernor.ShowUnitAura) { ReleaseAll(); return; } }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            float now = Time.unscaledTime;
            if (now >= _nextScan)
            {
                _nextScan = now + ScanEvery;
                Scan(now);
            }

            _drop.Clear();
            foreach (var kv in _bodies)
            {
                Body b = kv.Value;
                if (b.Actor == null || !b.Actor.isAlive()) { _drop.Add(kv.Key); continue; }
                if (!Place(b, pDt, now)) _drop.Add(kv.Key);
            }
            for (int i = 0; i < _drop.Count; i++)
            {
                Release(_bodies[_drop[i]]);
                _bodies.Remove(_drop[i]);
            }
            _drop.Clear();
        }

        /// <summary>清空（换世界/关闭开关）。</summary>
        public static void Clear()
        {
            ReleaseAll();
            CosmicDomainArt.Clear();
        }

        // ---------------------------------------------------------- 扫描 --

        private static void Scan(float pNow)
        {
            ActorVisibleDataArray vis = World.world.units.visible_units;
            ActorRenderData rd = World.world.units.render_data;
            if (vis == null || rd == null) return;
            int count = Mathf.Min(vis.count, rd.positions.Length);

            _candIdx.Clear();
            _candTier.Clear();
            for (int i = 0; i < count; i++)
            {
                Actor a = vis.array[i];
                if (a == null || !a.isAlive() || !rd.has_normal_render[i]) continue;
                int tier = Code.Data.CultivationData.GetRealmTier(a);
                if (!CosmicDomainLayout.AnyForTier(tier)) continue;

                long id = a.data != null ? a.data.id : -1;
                if (id < 0) continue;

                Body exist;
                if (_bodies.TryGetValue(id, out exist))
                {
                    // 已在名单：打斗就续战斗记忆，不打就让它自然淡出
                    if (a.isFighting()) exist.CombatUntil = pNow + CombatMemory;
                    continue;
                }
                if (!a.isFighting()) continue;   // 不在战斗的新单位不展开

                _candIdx.Add(i);
                _candTier.Add(tier);
                if (_candIdx.Count >= MaxBodies * 3) break;
            }

            // 阶位高的优先（同屏名额极少，插入排序足够）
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
                Actor a = vis.array[_candIdx[i]];
                if (a == null || a.data == null) continue;
                Body b = NewBody(a, _candTier[i], pNow);
                if (b != null) _bodies[a.data.id] = b;
            }
        }

        private static Body NewBody(Actor pActor, int pTier, float pNow)
        {
            long id = pActor.data != null ? pActor.data.id : -1;
            var b = new Body
            {
                Id = id,
                Actor = pActor,
                Tier = pTier,
                Anchor = pActor.current_position,
                BornAt = pNow,
                CombatUntil = pNow + CombatMemory,
                Phase = (id % 628) * 0.01f
            };

            b.Disk = Take();
            if (b.Disk != null)
            {
                b.Disk.sprite = CosmicDomainArt.Disk;
                SetGround(b.Disk, 1);
            }
            for (int i = 0; i < 2; i++)
            {
                b.Bands[i] = Take();
                if (b.Bands[i] != null)
                {
                    b.Bands[i].sprite = CosmicDomainArt.Band(i);
                    SetGround(b.Bands[i], 2 + i);
                }
            }
            b.Vortex = Take();
            if (b.Vortex != null)
            {
                b.Vortex.sprite = CosmicDomainArt.Vortex;
                SetGround(b.Vortex, 4);
            }
            for (int i = 0; i < CosmicDomainLayout.MeteorCount; i++)
            {
                b.Meteors[i] = Take();
                if (b.Meteors[i] != null)
                {
                    b.Meteors[i].sprite = CosmicDomainArt.Meteor;
                    SetGround(b.Meteors[i], 6);
                }
            }
            for (int i = 0; i < DustPerBody; i++)
            {
                var d = new DustMote
                {
                    SR = Take(),
                    Rad = 0.16f + 0.80f * CosmicDomainLayout.Hash01(i * 71 + (int)(id & 0xFFFF)),
                    Ang = CosmicDomainLayout.Tau * CosmicDomainLayout.Hash01(i * 131 + 7),
                    Phase = CosmicDomainLayout.Tau * CosmicDomainLayout.Hash01(i * 37 + 3),
                    Speed = 0.55f + 0.85f * CosmicDomainLayout.Hash01(i * 17 + 11),
                    Size = 0.10f + 0.16f * CosmicDomainLayout.Hash01(i * 53 + 5)
                };
                if (d.SR != null)
                {
                    d.SR.sprite = CosmicDomainArt.Dust;
                    SetGround(d.SR, 5);
                }
                b.Dust[i] = d;
            }

            b.Star = Take();
            if (b.Star != null)
            {
                b.Star.sprite = CosmicDomainArt.Star;
                b.Star.sortingLayerID = UnitLayer();
                b.Star.sortingOrder = 878;
            }
            return b;
        }

        // ---------------------------------------------------------- 摆放 --

        private static bool Place(Body b, float pDt, float pNow)
        {
            Actor a = b.Actor;
            if (a == null || !a.isAlive()) return false;

            int tier = Code.Data.CultivationData.GetRealmTier(a);
            if (!CosmicDomainLayout.AnyForTier(tier)) return false;
            b.Tier = tier;

            bool fighting = a.isFighting() || pNow < b.CombatUntil;
            b.Alpha = Mathf.MoveTowards(b.Alpha, fighting ? 1f : 0f, pDt / FadeSeconds);
            if (!fighting && b.Alpha <= 0.01f) return false;

            // 星云中心缓慢追随主人：22~30 格的大盘若"留地"，人一走就整片瞬移；
            // 指数跟随（≈0.6s 时间常数）让盘面像被拖着走，又不会像贴纸粘在脚上。
            float follow = 1f - Mathf.Exp(-pDt * 1.6f);
            b.Anchor = Vector2.Lerp(b.Anchor, a.current_position, follow);
            b.Age += pDt;

            float radius = CosmicDomainLayout.RadiusForTier(tier);
            float enter = CosmicDomainLayout.EnterEase(b.Age, EnterSeconds);
            float alpha = b.Alpha * enter;
            if (alpha <= 0.002f) return true;

            bool onScreen = CombatFxCore.OnScreen(b.Anchor, 6f);
            if (!onScreen)
            {
                if (b.Visible) { SetVisible(b, false); b.Visible = false; }
                return true;
            }
            // 从屏幕外回到屏幕内：先整层打开，再由下面各元素自行决定隐藏（流星不在飞行段等）
            if (!b.Visible) { SetVisible(b, true); b.Visible = true; }

            float t = b.Age + b.Phase;
            float breath = CosmicDomainLayout.Breath(t, b.Phase);
            Vector2 anchor = b.Anchor;

            // 深空盘：入场从 0.55 倍撑到满
            if (b.Disk != null)
            {
                float d = CosmicDomainLayout.DiskDiameter(tier) * (0.55f + 0.45f * enter);
                PlaceSR(b.Disk, anchor, 0f, d, t * 4f, 0.62f * alpha * breath);
            }
            // 星云带：两条反向慢转
            for (int i = 0; i < 2; i++)
            {
                SpriteRenderer band = b.Bands[i];
                if (band == null) continue;
                float d = CosmicDomainLayout.BandDiameter(tier) * (0.60f + 0.40f * enter);
                float rot = t * CosmicDomainLayout.BandSpin(i) * Mathf.Rad2Deg + (i == 0 ? 0f : 118f);
                float a = (i == 0 ? 0.40f : 0.30f) * alpha * breath;
                PlaceSR(band, anchor, 0.02f, d, rot, a);
            }
            // 漩涡：偏左下，自转出旋臂
            if (b.Vortex != null)
            {
                float vx, vy;
                CosmicDomainLayout.VortexOffset(t, b.Phase, radius, out vx, out vy);
                PlaceSR(b.Vortex, anchor + new Vector2(vx, vy), 0.03f, radius * 0.66f,
                    t * 6.5f, 0.60f * alpha);
            }
            // 星尘：固定极坐标 + 明暗闪烁
            for (int i = 0; i < DustPerBody; i++)
            {
                DustMote d = b.Dust[i];
                if (d == null || d.SR == null) continue;
                Vector2 pos = anchor + new Vector2(
                    Mathf.Cos(d.Ang + t * 0.02f * d.Speed) * d.Rad * radius,
                    Mathf.Sin(d.Ang + t * 0.02f * d.Speed) * d.Rad * radius * 0.92f);
                float twinkle = 0.22f + 0.62f * Mathf.Abs(Mathf.Sin(t * d.Speed + d.Phase));
                PlaceSR(d.SR, pos, 0.04f, d.Size, 0f, twinkle * alpha);
            }
            // 流星：三条错峰，头尾淡入淡出
            for (int i = 0; i < CosmicDomainLayout.MeteorCount; i++)
            {
                SpriteRenderer m = b.Meteors[i];
                if (m == null) continue;
                float k, x0, y0, dx, dy;
                if (!CosmicDomainLayout.MeteorAt(t, 17 + i * 41, out k, out x0, out y0, out dx, out dy))
                {
                    if (m.enabled) m.enabled = false;
                    continue;
                }
                Vector2 pos = anchor + new Vector2((x0 + dx * k) * radius, (y0 + dy * k) * radius);
                float a = Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI);
                float rot = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                PlaceSR(m, pos, 0.06f, radius * 0.16f, rot, a * 0.85f * alpha);
            }
            // 恒星：中心偏上缓慢漂浮
            if (b.Star != null)
            {
                float sx, sy;
                CosmicDomainLayout.StarOffset(t, b.Phase, radius, out sx, out sy);
                float pulse = CosmicDomainLayout.StarPulse(t, b.Phase);
                PlaceSR(b.Star, anchor + new Vector2(sx, sy), 0.10f, radius * 0.22f,
                    t * 2.2f, pulse * alpha);
            }

            return true;
        }

        /// <summary>摆放一个贴地/贴单位元素。pZ 只用于同层内错开，排序仍由 sortingOrder 决定。</summary>
        private static void PlaceSR(SpriteRenderer pSR, Vector2 pPos, float pZ, float pSize,
            float pRot, float pAlpha)
        {
            if (pSR == null) return;
            Transform tr = pSR.transform;
            tr.position = new Vector3(pPos.x, pPos.y, pZ);
            tr.localRotation = Quaternion.Euler(0f, 0f, pRot);
            tr.localScale = new Vector3(pSize, pSize, 1f);
            float a = Mathf.Clamp01(pAlpha);
            pSR.color = new Color(1f, 1f, 1f, a);
            if (!pSR.enabled) pSR.enabled = true;
        }

        private static void SetVisible(Body b, bool pVisible)
        {
            SetEnabled(b.Disk, pVisible);
            SetEnabled(b.Star, pVisible);
            SetEnabled(b.Vortex, pVisible);
            for (int i = 0; i < b.Bands.Length; i++) SetEnabled(b.Bands[i], pVisible);
            for (int i = 0; i < b.Meteors.Length; i++) SetEnabled(b.Meteors[i], pVisible);
            for (int i = 0; i < b.Dust.Length; i++) if (b.Dust[i] != null) SetEnabled(b.Dust[i].SR, pVisible);
        }

        private static void SetEnabled(SpriteRenderer pSR, bool pOn)
        {
            if (pSR != null && pSR.enabled != pOn) pSR.enabled = pOn;
        }

        // ---------------------------------------------------------- 池 --

        private static void ReleaseAll()
        {
            if (_bodies.Count == 0) return;
            foreach (var kv in _bodies) Release(kv.Value);
            _bodies.Clear();
        }

        private static void Release(Body b)
        {
            Return(b.Disk); b.Disk = null;
            Return(b.Star); b.Star = null;
            Return(b.Vortex); b.Vortex = null;
            for (int i = 0; i < b.Bands.Length; i++) { Return(b.Bands[i]); b.Bands[i] = null; }
            for (int i = 0; i < b.Meteors.Length; i++) { Return(b.Meteors[i]); b.Meteors[i] = null; }
            for (int i = 0; i < b.Dust.Length; i++)
            {
                if (b.Dust[i] != null) { Return(b.Dust[i].SR); b.Dust[i].SR = null; }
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
                var go = new GameObject("GeneCosmicDomain");
                Object.DontDestroyOnLoad(go);
                _root = go.transform;
            }
            var item = new GameObject("cosmos");
            item.transform.SetParent(_root, false);
            SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
            sr.enabled = false;
            return sr;
        }

        private static void SetGround(SpriteRenderer pSR, int pOrder)
        {
            if (pSR == null) return;
            pSR.sortingLayerID = GroundLayer();
            pSR.sortingOrder = 30000 + pOrder;   // 与 CombatFxCore 的 Ground 层同口径：压在地形之上
        }

        private static int GroundLayer()
        {
            if (_groundLayer != int.MinValue) return _groundLayer;
            int id = -1;
            try
            {
                if (World.world != null)
                {
                    var wr = World.world.GetComponent<SpriteRenderer>();
                    if (wr != null) id = wr.sortingLayerID;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (id < 0) id = SortingLayer.NameToID("MapOverlay");
            if (!SortingLayer.IsValid(id)) id = SortingLayer.NameToID("Objects");
            if (!SortingLayer.IsValid(id)) id = 0;
            _groundLayer = id;
            return id;
        }

        private static int UnitLayer()
        {
            int id = SortingLayer.NameToID("Objects");
            return SortingLayer.IsValid(id) ? id : GroundLayer();
        }
    }
}
