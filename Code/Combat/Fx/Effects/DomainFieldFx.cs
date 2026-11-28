// ============================================================
// 文件: Code/Combat/Fx/Effects/DomainFieldFx.cs
// 职责: 六阶+ 逻辑领域（DSDomainSystem）的常驻视觉演出
//
// 与 DomainAuraFx / CombatAuraFx 的分工（v0.59.34 去重）：
//   - DomainAuraFx 是 11 阶登神身份法阵，CombatAuraFx 是 11 阶+ 超能光环；
//   - 本服务只负责 6~10 阶：11 阶起把画面让给上面两套，避免同一位置
//     三个盘/三条环/三组脉冲叠在一起（旧版同 order 还会闪烁互盖）。
//
// 构成（围绕单位，视觉半径 VisualRadius，跟随单位）：
//   ① 元素领域帧书：GameResources/effects/gc_domain_<element>（24 帧循环，
//      自带环带与内盘），命中即由它承担盘面；缺素材回退下面的程序化三层；
//   ② 罩内染色盘（兜底）：低透明元素色覆盖圆，压在边界环之下；
//   ③ 边界环（兜底）：Ground 层慢旋法环，入场撑开淡入、脱战淡出；
//   ④ 领域核心（兜底）：脚下 AtomOrb 呼吸缩放；
//   ⑤ 脉冲环：节流外扩淡环（帧书自带脉动时不再叠）；
//   ⑥ 边界碎光：沿环切向漂移的短寿命火花；
//   ⑦ 微粒：按元素方向上浮/沉降；
//   ⑧ 压制态：整体压暗并轻微抖动。
//
// 性能：活跃名单由 DSDomainSystem.CopyActive 提供，本服务不扫全图；
//   屏幕外不建；同屏上限按人口分档；ShowUnitAura 闸关闭即清空；
//   帧书按元素种类限量驻留（MAX_BOOK_ELEMENTS），超出回退程序化，
//   避免 13 系大图同时常驻把移动端显存打爆；
//   压制态只读 DSDomainSystem 节拍缓存，视觉层不做近邻扫描。
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using Code.Realm;

namespace Code.Combat.Fx
{
    public static class DomainFieldFx
    {
        private const int MIN_TIER = 6;              // 与 DSDomainSystem 领域门槛一致
        private const int AURA_TAKEOVER_TIER = 11;   // 11 阶起只保留帧书底纹，环/核/脉冲交给 DomainAuraFx
        private const float VISUAL_RADIUS = 4f;      // 视觉半径（格），独立于逻辑 GetRadiusTiles
        private const float FADE_SECONDS = 1.1f;     // 淡出时间
        private const float ENTER_SECONDS = 0.4f;    // 入场撑开时长
        private const float PULSE_EVERY = 1.6f;      // 脉冲扩散环间隔
        private const float MOTE_EVERY = 0.45f;      // 微粒生成间隔
        private const float EDGE_EVERY = 0.5f;       // 边界游走碎光间隔

        /// <summary>
        /// 常驻帧书最多占用几种元素（其余回退程序化）。
        /// v0.59.40：4 → 6。原先 4 种在混编战场上经常先被火/冰/雷/暗占满，
        /// 后面进场的元素（风/水/土/木）全程只能看程序化环——用户观感就是"帧书没接入"。
        /// 单套 24 帧 242px 在 v0.59.39 起只剩 GPU 5.6MB（CPU 副本已丢弃），6 套 ≈ 34MB 仍可接受。
        /// </summary>
        private const int MAX_BOOK_ELEMENTS = 6;

        private const string BOOK_PREFIX = "gc_domain_";

        internal sealed class TrackState
        {
            public Actor Actor;
            public long Id;
            public string Element;
            public float Alpha;          // 当前透明度 0..1
            public float BornAt;         // 入场时间（撑开包络用）
            public bool Suppressed;
            public CombatFxParticle Book;   // 元素领域帧书（命中素材时取代下面三层）
            public string BookId;           // 占用的帧书 id（用于释放配额）
            public string BookElement;      // 建立时的元素（换元素要重建）
            public float NextBookRetry;     // 帧书建失败后的重试时刻（高速档粒子会被概率丢弃，避免每帧重试）
            public CombatFxParticle Veil;    // 罩内染色盘
            public CombatFxParticle Ring;    // 边界环
            public CombatFxParticle Core;   // 领域核心
            public float NextPulse;
            public float NextMote;
            public float NextEdge;
        }

        internal static readonly Dictionary<long, TrackState> _tracked = new Dictionary<long, TrackState>();
        private static readonly List<long> _removeBuf = new List<long>();
        private static readonly List<Actor> _activeBuf = new List<Actor>(64);
        private static readonly HashSet<long> _activeIds = new HashSet<long>();

        /// <summary>当前被领域场域视觉跟踪的单位数量（调试面板只读监控）。</summary>
        public static int LiveCount => _tracked.Count;
        /// <summary>元素帧书占用计数（id → 使用者数）；用于限制同屏常驻的帧书种类。</summary>
        private static readonly Dictionary<string, int> _bookUsers = new Dictionary<string, int>();

        /// <summary>每帧驱动。由 CombatFxDirector.Tick 调用。</summary>
        public static void Tick()
        {
            // 常驻光环闸关闭时不做任何跟踪/更新（UltraLow/Minimal 直接清空）
            if (!Code.Core.PerfGovernor.ShowUnitAura) { if (_tracked.Count > 0) Clear(); return; }

            DSDomainSystem.CopyActive(_activeBuf);

            _activeIds.Clear();
            foreach (Actor a in _activeBuf)
            {
                if (a == null || !a.isAlive() || a.data == null) continue;
                long id = a.data.id;
                if (id < 0) continue;
                int tier = Code.Data.CultivationData.GetRealmTier(a);
                if (tier < MIN_TIER) continue;
                // 11 阶+ 也进名单：本层只提供元素帧书底纹（不画环/核/脉冲），
                // 上层由 DomainAuraFx/CombatAuraFx 承担，观感是"元素领域 + 登神法阵"。
                _activeIds.Add(id);

                if (!_tracked.TryGetValue(id, out TrackState st))
                {
                    if (_tracked.Count >= MaxActive()) continue;
                    st = new TrackState
                    {
                        Actor = a,
                        Id = id,
                        BornAt = Time.unscaledTime
                    };
                    _tracked[id] = st;
                }
            }

            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                TrackState st = kv.Value;
                if (st.Actor == null || !st.Actor.isAlive() || !_activeIds.Contains(st.Id))
                {
                    _removeBuf.Add(st.Id);
                    continue;
                }
                if (!UpdateOne(st)) _removeBuf.Add(st.Id);
            }
            for (int i = 0; i < _removeBuf.Count; i++)
            {
                KillParticles(_tracked[_removeBuf[i]]);
                _tracked.Remove(_removeBuf[i]);
            }
        }

        /// <summary>清空（换档/世界销毁/闸关闭）。</summary>
        public static void Clear()
        {
            foreach (var kv in _tracked) KillParticles(kv.Value);
            _tracked.Clear();
            _activeIds.Clear();
            _bookUsers.Clear();
        }

        /// <summary>
        /// 按存活名单清理（StaticDictionaryCleaner 每 60s 调用）。
        /// 必须走 KillParticles：life=∞ 的常驻粒子不会自然到期，直接删字典会留下
        /// 永不回收的粒子，并让帧书配额（_bookUsers）永久偏大。
        /// </summary>
        internal static void PruneDead(HashSet<long> pAliveIds)
        {
            if (_tracked.Count == 0) return;
            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                if (!pAliveIds.Contains(kv.Key)) _removeBuf.Add(kv.Key);
            }
            for (int i = 0; i < _removeBuf.Count; i++)
            {
                TrackState st;
                if (!_tracked.TryGetValue(_removeBuf[i], out st)) continue;
                KillParticles(st);
                _tracked.Remove(_removeBuf[i]);
            }
        }

        // ------------------------------------------------------------ 内部

        /// <summary>同屏上限按世界人口分档（与 DomainAuraFx 同口径）。</summary>
        private static int MaxActive()
        {
            int pop = 0;
            try { if (World.world != null && World.world.units != null) pop = World.world.units.units_only_alive.Count; }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (pop > 800) return 8;
            if (pop > 400) return 12;
            if (pop > 150) return 18;
            return 24;
        }

        /// <summary>维护单个单位的领域视觉；返回 false 表示该移出名单。</summary>
        private static bool UpdateOne(TrackState st)
        {
            Actor a = st.Actor;
            if (a == null || !a.isAlive()) return false;

            int tier = Code.Data.CultivationData.GetRealmTier(a);
            if (tier < MIN_TIER) return false;

            // 11 阶起：上层（DomainAuraFx 法阵 + CombatAuraFx 光环）负责环/脉冲/光点，
            // 本层只留元素帧书底纹——素材缺失就什么也不画，不叠第二套盘。
            bool bookOnly = tier >= AURA_TAKEOVER_TIER;

            st.Suppressed = DSDomainSystem.IsSuppressedCached(a);
            string el = ElementTraceFx.PrimaryElement(a);
            if (st.Element != el)
            {
                // 元素变了（觉醒/进化）：旧帧书释放，稍后按新元素重建。
                KillBook(st);
                st.Element = el;
            }

            // 入场撑开：0→1 透明度 + 尺寸 0.5→满；脱战由名单移除后整体淡出移除。
            float now = Time.unscaledTime;
            float enter = Mathf.Clamp01((now - st.BornAt) / ENTER_SECONDS);
            st.Alpha = Mathf.MoveTowards(st.Alpha, 1f, Time.deltaTime / FADE_SECONDS);
            float alpha = st.Alpha * enter;
            if (st.Suppressed) alpha *= 0.55f;   // 压制态压暗

            Color c = ElementTraceFx.ColorFor(a, new Color(0.95f, 0.82f, 0.42f));
            Vector2 pos = a.current_position;
            // 压制态轻微抖动，领域不稳。
            Vector2 jitter = st.Suppressed
                ? new Vector2(Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f))
                : Vector2.zero;

            // 帧书优先：命中素材就只播帧书（盘/环/脉动都在帧里），
            // 缺素材或配额满则回退程序化三层（Veil/Ring/Core）。
            if (st.Book == null || !st.Book.Alive) SpawnBook(st, el);
            bool hasBook = st.Book != null && st.Book.Alive;

            if (bookOnly)
            {
                KillProgrammatic(st);
                if (hasBook)
                {
                    st.Book.Pos = pos;
                    // 11 阶+ 底下还压着登神光盘，帧书压到 0.85 亮度避免两层加起来过曝。
                    st.Book.R.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha * 0.85f));
                }
                return true;
            }

            // 粒子丢了就重建
            if (!hasBook)
            {
                if (st.Veil == null || st.Veil.Life <= 0.01f) SpawnVeil(st, c);
                if (st.Ring == null || st.Ring.Life <= 0.01f) SpawnRing(st, c);
                if (st.Core == null || st.Core.Life <= 0.01f) SpawnCore(st, c);
            }

            float diameter = VISUAL_RADIUS * 2f;
            float breathe = 1f + 0.06f * Mathf.Sin(now * 2.3f);

            if (hasBook)
            {
                // 常驻循环帧书：位置手写（不加 FollowOffset），颜色用白色乘算 alpha，
                // 保持素材原色不被染色，同时能随入场/压制做明暗。
                st.Book.Pos = pos;
                st.Book.R.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
            }

            if (st.Veil != null && st.Veil.Alive)
            {
                st.Veil.Pos = pos;
                st.Veil.Sized(diameter * (0.5f + 0.5f * enter), diameter);
                st.Veil.Color(new Color(c.r, c.g, c.b, 0.12f * alpha), new Color(c.r, c.g, c.b, 0.05f * alpha));
            }
            if (st.Ring != null && st.Ring.Alive)
            {
                st.Ring.Pos = pos + jitter;
                st.Ring.Sized(diameter * (0.5f + 0.5f * enter), diameter);
                st.Ring.Color(new Color(c.r, c.g, c.b, 0.55f * alpha), new Color(c.r, c.g, c.b, 0f));
                st.Ring.Spin = 1.2f;
            }
            if (st.Core != null && st.Core.Alive)
            {
                st.Core.Pos = pos + jitter;
                st.Core.Sized(0.55f * breathe, 0.55f * breathe);
                st.Core.Color(new Color(c.r, c.g, c.b, 0.8f * alpha), new Color(c.r, c.g, c.b, 0f));
            }

            // 脉冲扩散环（屏幕内、有透明度时生成）；帧书自带脉动，不再叠程序环。
            st.NextPulse -= Time.deltaTime;
            if (!hasBook && st.NextPulse <= 0f && alpha > 0.3f && CombatFxCore.OnScreen(pos, 5f))
            {
                st.NextPulse = PULSE_EVERY;
                SpawnPulse(pos, c, alpha);
            }

            // 边界游走碎光（沿环切向漂移）
            st.NextEdge -= Time.deltaTime;
            if (st.NextEdge <= 0f && alpha > 0.3f && CombatFxCore.OnScreen(pos, 5f))
            {
                st.NextEdge = EDGE_EVERY;
                SpawnEdgeSpark(pos, c, alpha);
            }

            // 微粒（屏幕外不生成，省性能）
            st.NextMote -= Time.deltaTime;
            if (st.NextMote <= 0f && alpha > 0.3f && CombatFxCore.OnScreen(pos, 5f))
            {
                st.NextMote = MOTE_EVERY;
                SpawnMote(pos, c, st.Element, alpha);
            }
            return true;
        }

        /// <summary>
        /// 建元素领域帧书（GameResources/effects/gc_domain_&lt;element&gt;）。
        /// 命中素材返回 true，盘面由 24 帧循环承担；素材缺失或配额满返回 false，调用方回退程序化三层。
        /// 帧书按元素限量占用（MAX_BOOK_ELEMENTS），超出时后来的元素先用程序化，避免显存失控。
        /// </summary>
        private static void SpawnBook(TrackState st, string pElement)
        {
            if (string.IsNullOrEmpty(pElement)) return;
            // 高速档（>50 倍速）核心会按 90% 概率丢弃新粒子；建失败后冷却 0.5s 再试，
            // 避免每帧“失败→重试”在 24 个单位上叠成开销。
            if (Time.unscaledTime < st.NextBookRetry) return;
            string id = BOOK_PREFIX + pElement;
            try
            {
                ExternalFxBook book;
                if (!ExternalFxLibrary.TryGet(id, out book))
                {
                    // v0.59.40：取书失败（配额满/素材缺失/静默期）也要记重试时刻。
                    // 原实现直接 return，NextBookRetry 不变 → 每个跟踪单位每帧都再试一次，
                    // 6 种元素打满后同屏几十个单位把这里的失败路径打成每帧数百次。
                    st.NextBookRetry = Time.unscaledTime + 0.5f;
                    return;
                }
                if (!AcquireBook(id)) return;

                Sprite first = book.Frames[0];
                float texW = Mathf.Max(1f, first.rect.width);
                float ppu = Mathf.Max(1f, book.Ppu > 0f ? book.Ppu : first.pixelsPerUnit);
                // 核心 localScale = Px*100；世界宽 = Px*100*texW/ppu → 反解 Px。
                float px = (VISUAL_RADIUS * 2f) * ppu / (texW * 100f);

                // 图层强制 Ground：清单 meta 写的是 Over（单次演出的建议层），
                // 但领域是铺在脚下的环带，盖到单位身上会挡住立绘。
                var p = CombatFxCore.Spawn(book.Frames, st.Actor.current_position, px,
                    float.PositiveInfinity, FxLayer.Ground, 2, ignoreBudget: true);
                if (p == null)
                {
                    ReleaseBook(id);
                    st.NextBookRetry = Time.unscaledTime + 0.5f;
                    return;
                }
                p.Fps = book.Fps > 0f ? book.Fps : 24f;
                p.Loop = true;
                // 相位错开：同屏多个同系领域不会同步呼吸成一整块。
                p.FramePhase = Random.value;
                // 13 系为黑底 Additive：必须用加色材质，否则普通 alpha 会把黑底画成黑方块。
                Material mat = book.Blend == ExternalFxBlend.Additive
                    ? CombatFxCore.AdditiveMaterial : CombatFxCore.NormalMaterial;
                if (mat == null)
                {
                    // 加色着色器缺失时黑底素材不可用，宁可回退程序化也不要铺一块黑盘。
                    p.Kill();
                    st.Book = null;
                    ReleaseBook(id);
                    st.NextBookRetry = Time.unscaledTime + 5f;
                    return;
                }
                p.R.sharedMaterial = mat;
                p.Grad = null;
                p.R.color = new Color(1f, 1f, 1f, 0f);
                st.Book = p;
                st.BookId = id;
                st.BookElement = pElement;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>占用一帧书配额；超过种类上限返回 false。</summary>
        private static bool AcquireBook(string pId)
        {
            int n;
            if (_bookUsers.TryGetValue(pId, out n))
            {
                _bookUsers[pId] = n + 1;
                return true;
            }
            if (_bookUsers.Count >= MAX_BOOK_ELEMENTS) return false;
            _bookUsers[pId] = 1;
            return true;
        }

        private static void ReleaseBook(string pId)
        {
            int n;
            if (string.IsNullOrEmpty(pId) || !_bookUsers.TryGetValue(pId, out n)) return;
            if (n <= 1) _bookUsers.Remove(pId);
            else _bookUsers[pId] = n - 1;
        }

        /// <summary>只收程序化三层（保留帧书），用于 11 阶+ 只留底纹的场景。</summary>
        private static void KillProgrammatic(TrackState st)
        {
            if (st.Veil == null && st.Ring == null && st.Core == null) return;
            try { if (st.Veil != null) st.Veil.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Ring != null) st.Ring.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Core != null) st.Core.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            st.Veil = null;
            st.Ring = null;
            st.Core = null;
        }

        /// <summary>只收帧书（保留程序化三层），用于元素变更重建。</summary>
        private static void KillBook(TrackState st)
        {
            try { if (st.Book != null) st.Book.Kill(); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            st.Book = null;
            ReleaseBook(st.BookId);
            st.BookId = null;
            st.BookElement = null;
        }

        /// <summary>建罩内染色盘（低透明元素色柔辉圆，压在边界环之下）。</summary>
        private static void SpawnVeil(TrackState st, Color c)
        {
            try
            {
                Sprite sp = CombatFxArt.DomainVeil;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Actor.current_position, 1f / 100f, 9999f, FxLayer.Ground, 2);
                if (p == null) return;
                p.Sized(VISUAL_RADIUS * 2f, VISUAL_RADIUS * 2f);
                st.Veil = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>边界游走碎光：沿边界环切向漂移的短寿命火花。</summary>
        private static void SpawnEdgeSpark(Vector2 center, Color c, float alpha)
        {
            try
            {
                Sprite sp = CombatFxArt.AtomSpark;
                if (sp == null) return;
                float ang = Random.Range(0f, Mathf.PI * 2f);
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Vector2 at = center + dir * VISUAL_RADIUS;
                // 切向（垂直于径向），随机转向
                float turn = Random.value < 0.5f ? 1f : -1f;
                Vector2 tangent = new Vector2(-dir.y, dir.x) * turn;
                var p = CombatFxCore.Spawn(sp, at, 1f / 100f, 0.7f, FxLayer.Ground, 4);
                if (p == null) return;
                p.Sized(0.14f, 0.14f);
                p.Moving(tangent * 1.4f, 0f, 1.5f, 0f);
                p.Color(new Color(c.r, c.g, c.b, 0.75f * alpha), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>建边界环（Ground 层慢旋法环）。</summary>
        private static void SpawnRing(TrackState st, Color c)
        {
            try
            {
                Sprite sp = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1 ? CombatFxArt.Rings[1] : null;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Actor.current_position, 1f / 100f, 9999f, FxLayer.Ground, 3);
                if (p == null) return;
                p.Sized(VISUAL_RADIUS, VISUAL_RADIUS * 2f);
                st.Ring = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>建领域核心（脚下光球，呼吸缩放）。</summary>
        private static void SpawnCore(TrackState st, Color c)
        {
            try
            {
                Sprite sp = CombatFxArt.AtomOrb;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Actor.current_position, 1f / 100f, 9999f, FxLayer.Ground, 2);
                if (p == null) return;
                p.Sized(0.55f, 0.55f);
                st.Core = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>脉冲扩散环（临时粒子，从中心往外扩然后消失）。</summary>
        private static void SpawnPulse(Vector2 center, Color c, float alpha)
        {
            try
            {
                Sprite sp = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0 ? CombatFxArt.Rings[0] : null;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, center, 1f / 100f, 0.9f, FxLayer.Ground, 3);
                if (p == null) return;
                p.Sized(0.5f, VISUAL_RADIUS * 2.2f);
                p.Color(new Color(c.r, c.g, c.b, 0.5f * alpha), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>微粒：按元素方向上浮/沉降，边缘横向漂移。</summary>
        private static void SpawnMote(Vector2 center, Color c, string element, float alpha)
        {
            try
            {
                Sprite sp = CombatFxArt.AtomSpark;
                if (sp == null) return;
                float side = Random.value < 0.5f ? -1f : 1f;
                Vector2 at = center + new Vector2(side * VISUAL_RADIUS * 0.5f, Random.Range(-0.2f, 0.3f));
                var p = CombatFxCore.Spawn(sp, at, 1f / 100f, 0.6f, FxLayer.Ground, 4);
                if (p == null) return;
                p.Sized(0.15f, 0.15f);
                float vertical = MoteVertical(element);
                p.Moving(new Vector2(side * 0.3f, vertical * 1.2f), 0f, 2f, 0f);
                p.Color(new Color(c.r, c.g, c.b, 0.8f * alpha), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>微粒垂直方向：火/光/风/雷/念上浮，土/水/木/金/暗/血/冰/机沉降，空间水平。</summary>
        private static float MoteVertical(string element)
        {
            switch (element)
            {
                case "fire":
                case "light":
                case "wind":
                case "thunder":
                case "spirit":
                    return 1f;
                case "earth":
                case "water":
                case "wood":
                case "metal":
                case "dark":
                case "blood":
                case "ice":
                case "machine":
                    return -1f;
                default:
                    return 0.3f;
            }
        }

        private static void KillParticles(TrackState st)
        {
            if (st.Book == null && st.Veil == null && st.Ring == null && st.Core == null && st.BookId == null) return;
            KillBook(st);
            try { if (st.Veil != null) st.Veil.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Ring != null) st.Ring.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Core != null) st.Core.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            st.Veil = null;
            st.Ring = null;
            st.Core = null;
        }
    }
}
