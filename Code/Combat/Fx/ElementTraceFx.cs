// ============================================================
// 战斗表现层 · 基因原素路线（v0.28.0）
// 与"通用战斗演出"的区别：
//   1) 颜色不是按境界给，而是读该单位的**原素基因**（火/冰/雷/木/土/金/水/风/光/暗/空间/灵/血/机）
//   2) 命中不画通用星爆，而是画**血脉纹路**（分叉折线，像基因链扩散）
//   3) 命中之后不再"世界冻结"，而是在地面留**元素残留**（余韵）：一圈残留色斑 + 缓慢上浮的元素微尘
// 设计约束：全部走 CombatFxCore 池化粒子，无新贴图、无新纹理。
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    public static class ElementTraceFx
    {
        // ---- 原素 → 主色/副色（基因原素的视觉语言） ----
        private struct Palette { public Color Main; public Color Accent; }

        private static readonly Dictionary<string, Palette> _palette = new Dictionary<string, Palette>
        {
            { "fire",     new Palette { Main = new Color(1.00f, 0.42f, 0.16f), Accent = new Color(1.00f, 0.82f, 0.35f) } },
            { "ice",      new Palette { Main = new Color(0.55f, 0.85f, 1.00f), Accent = new Color(0.85f, 0.97f, 1.00f) } },
            { "thunder",  new Palette { Main = new Color(0.72f, 0.55f, 1.00f), Accent = new Color(0.95f, 0.90f, 1.00f) } },
            { "wood",     new Palette { Main = new Color(0.45f, 0.85f, 0.45f), Accent = new Color(0.78f, 0.95f, 0.55f) } },
            { "earth",    new Palette { Main = new Color(0.72f, 0.55f, 0.32f), Accent = new Color(0.92f, 0.80f, 0.52f) } },
            { "metal",    new Palette { Main = new Color(0.80f, 0.84f, 0.90f), Accent = new Color(0.97f, 0.98f, 1.00f) } },
            { "water",    new Palette { Main = new Color(0.35f, 0.65f, 1.00f), Accent = new Color(0.70f, 0.90f, 1.00f) } },
            { "wind",     new Palette { Main = new Color(0.70f, 0.95f, 0.90f), Accent = new Color(0.92f, 1.00f, 0.98f) } },
            { "light",    new Palette { Main = new Color(1.00f, 0.92f, 0.55f), Accent = new Color(1.00f, 1.00f, 0.85f) } },
            { "dark",     new Palette { Main = new Color(0.45f, 0.30f, 0.65f), Accent = new Color(0.72f, 0.55f, 0.95f) } },
            { "space",    new Palette { Main = new Color(0.45f, 0.45f, 0.95f), Accent = new Color(0.80f, 0.75f, 1.00f) } },
            { "spirit",   new Palette { Main = new Color(0.60f, 0.85f, 0.85f), Accent = new Color(0.88f, 0.98f, 0.98f) } },
            { "blood",    new Palette { Main = new Color(0.85f, 0.20f, 0.28f), Accent = new Color(1.00f, 0.55f, 0.55f) } },
            { "machine",  new Palette { Main = new Color(0.70f, 0.72f, 0.78f), Accent = new Color(0.55f, 0.95f, 1.00f) } }
        };

        private static readonly Color Fallback = new Color(0.80f, 0.85f, 1.00f);
        private static Sprite[] _veinFrames;

        /// <summary>v0.28.52：别名表——同一意象的不同 id 写法归到调色板键</summary>
        private static readonly Dictionary<string, string> _alias = new Dictionary<string, string>
        {
            { "frost", "ice" }, { "snow", "ice" }, { "lava", "fire" }, { "flame", "fire" },
            { "holy", "light" }, { "sacred", "light" }, { "shadow", "dark" }, { "void", "space" },
            { "soul", "spirit" }, { "ghost", "spirit" }, { "beast", "wood" }, { "plant", "wood" },
            { "storm", "thunder" }, { "machine", "machine" }, { "metal", "metal" }
        };

        // ---- v0.39.37：按单位缓存主导原素 ----
        // 为什么要缓存：ActorDataAccessor.GetData 是 FieldInfo.GetValue（反射），
        // 每次 PrimaryElement 都要走一次反射 + 字典 + 标签映射；而命中/地形/场域/取色都会调它。
        // 缓存 2 秒（超能觉醒/进化变化是低频事件，2 秒的延迟对视觉无感）。
        internal sealed class ElemCacheEntry
        {
            public string Element;
            public Color Color;
            public bool HasColor;
            public int ProtoVersion;   // v0.48.6：原型版本变更立即失效，避免切换超能后仍放旧元素
            public float Expire;
        }

        private const float ELEM_CACHE_TTL = 2f;
        private const int ELEM_CACHE_PRUNE_AT = 256;

        internal static readonly Dictionary<Actor, ElemCacheEntry> _elemCache =
            new Dictionary<Actor, ElemCacheEntry>();
        private static readonly List<Actor> _pruneBuf = new List<Actor>();

        /// <summary>v0.39.36：**主导原素**——先看单位的超能（异能）小类，映射到 14 元素系；
        /// 没有超能才退回基因原素。多原素的单位仍按出现最多的那一系取。v0.39.37：结果按单位缓存 2 秒。</summary>
        public static string PrimaryElement(Actor pActor)
        {
            if (pActor == null) return null;
            return GetCacheEntry(pActor).Element;
        }

        /// <summary>取缓存条目（过期或未命中则重算并写回）</summary>
        private static ElemCacheEntry GetCacheEntry(Actor pActor)
        {
            float now = Time.unscaledTime;
            int ver = PrototypeRegistry.Version;   // 静态计数器，比每次反查原型便宜
            ElemCacheEntry e;
            if (_elemCache.TryGetValue(pActor, out e) && now < e.Expire && e.ProtoVersion == ver) return e;

            e = new ElemCacheEntry { Expire = now + ELEM_CACHE_TTL, ProtoVersion = ver };
            e.Element = ComputePrimaryElement(pActor);

            Palette pal;
            if (!string.IsNullOrEmpty(e.Element) && _palette.TryGetValue(e.Element, out pal))
            {
                e.Color = pal.Main;
                e.HasColor = true;
            }

            _elemCache[pActor] = e;
            if (_elemCache.Count > ELEM_CACHE_PRUNE_AT) PruneElemCache(now);
            return e;
        }

        /// <summary>清理已销毁单位与过期条目；极端膨胀时整体丢弃</summary>
        private static void PruneElemCache(float now)
        {
            _pruneBuf.Clear();
            foreach (var kv in _elemCache)
            {
                // Unity 已销毁对象的 == null 判定为 true（伪空引用）
                if (kv.Key == null || now >= kv.Value.Expire) _pruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _pruneBuf.Count; i++) _elemCache.Remove(_pruneBuf[i]);
            _pruneBuf.Clear();

            if (_elemCache.Count > ELEM_CACHE_PRUNE_AT * 2) _elemCache.Clear();
        }

        /// <summary>真正的计算路径（不做缓存）</summary>
        private static string ComputePrimaryElement(Actor pActor)
        {
            try
            {
                if (pActor == null) return null;

                // 第一优先：异能（超能）小类
                var proto = PrototypeRegistry.GetForActor(pActor);
                string result;
                if (proto != null)
                {
                    string bySub = SubCategoryToElement(proto.SubCategory);
                    if (bySub != null) { result = bySub; goto Done; }
                    string byTag = TagToElement(proto.MainTag);
                    if (byTag != null) { result = byTag; goto Done; }
                    string bySubTag = TagToElement(proto.SubTag);
                    if (bySubTag != null) { result = bySubTag; goto Done; }
                }

                // v0.44.6：用户要求"没觉醒怎么会有雷系特效"——
                // 普通基因只是加面板属性，不出元素炫酷特效；
                // 只有觉醒了对应系超能的人，打出去才有元素特效
                // result = GenePrimaryElement(pActor);
                result = null;
                Done:
                Code.Core.DSDebug.Verbose($"[ElementTraceFx] {pActor?.name} → {result} (proto={proto?.Id ?? "null"})");
                return result;
            }
            catch (System.Exception) { return null; }
        }

        /// <summary>v0.40.6：超能 id 关键词 → 元素系（小类没覆盖时兜底；顺序敏感：lightning 必须在 light 之前）</summary>
        internal static string KeywordElement(string protoId)
        {
            if (string.IsNullOrEmpty(protoId)) return null;
            string id = protoId.ToLowerInvariant();

            // 注意顺序：先长词后短词，避免 "lightning" 命中 "light"
            if (Contains(id, "lightning") || Contains(id, "thunder") || Contains(id, "storm")
                || Contains(id, "plasma") || Contains(id, "electric")) return "thunder";
            if (Contains(id, "frost") || Contains(id, "ice") || Contains(id, "snow")) return "ice";
            if (Contains(id, "fire") || Contains(id, "flame") || Contains(id, "burn") || Contains(id, "lava")) return "fire";
            if (Contains(id, "water") || Contains(id, "tide") || Contains(id, "wave") || Contains(id, "ocean")) return "water";
            if (Contains(id, "wind") || Contains(id, "gale") || Contains(id, "cyclone")) return "wind";
            if (Contains(id, "earth") || Contains(id, "rock") || Contains(id, "stone") || Contains(id, "sand")) return "earth";
            if (Contains(id, "wood") || Contains(id, "plant") || Contains(id, "vine") || Contains(id, "forest") || Contains(id, "leaf")) return "wood";
            if (Contains(id, "metal") || Contains(id, "steel") || Contains(id, "iron") || Contains(id, "gear") || Contains(id, "machine")) return "metal";
            if (Contains(id, "holy") || Contains(id, "sacred") || Contains(id, "radiant") || Contains(id, "light")) return "light";
            if (Contains(id, "shadow") || Contains(id, "night") || Contains(id, "dark") || Contains(id, "curse")) return "dark";
            if (Contains(id, "space") || Contains(id, "time") || Contains(id, "void") || Contains(id, "dimension") || Contains(id, "gravity")) return "space";
            if (Contains(id, "soul") || Contains(id, "spirit") || Contains(id, "death") || Contains(id, "undead") || Contains(id, "ghost")) return "spirit";
            if (Contains(id, "blood") || Contains(id, "fang") || Contains(id, "crimson") || Contains(id, "vampire")) return "blood";
            return null;
        }

        private static bool Contains(string haystack, string needle)
        {
            return haystack.IndexOf(needle, System.StringComparison.Ordinal) >= 0;
        }

        /// <summary>异能小类（中文）→ 14 元素系 id；未归类返回 null（走默认星爆）</summary>
        internal static string SubCategoryToElement(string subCat)
        {
            if (string.IsNullOrEmpty(subCat)) return null;
            switch (subCat)
            {
                case "火": return "fire";
                case "冰": return "ice";
                case "雷": return "thunder";
                case "水": return "water";
                case "风": return "wind";
                case "土": return "earth";
                case "木": case "植物": return "wood";
                case "金属": case "钢铁": return "metal";
                case "电磁": return "thunder";
                case "圣光": case "光刃": return "light";
                case "暗影": case "腐蚀": case "诅咒": case "腐化": return "dark";
                case "空间": case "次元": case "引力": case "时间": return "space";
                case "灵魂": case "死亡": case "亡灵": return "spirit";
                case "生命": case "再生": case "治愈": case "祝福": return "spirit";
                case "嗜血": case "血缚": case "血咒": return "blood";
                default: return null;    // 命运/念力/心灵/强化/兽化/召唤 等走默认
            }
        }

        /// <summary>超能标签兜底映射（小类没覆盖到时用）</summary>
        internal static string TagToElement(PrototypeTag tag)
        {
            switch (tag)
            {
                case PrototypeTag.Burn: case PrototypeTag.Plasma: return "fire";
                case PrototypeTag.Frost: case PrototypeTag.Frostbite: return "ice";
                case PrototypeTag.Slow: return "ice";
                case PrototypeTag.Water: return "water";
                case PrototypeTag.Blood: case PrototypeTag.Lifesteal: case PrototypeTag.Drain: return "blood";
                case PrototypeTag.Soul: return "spirit";
                case PrototypeTag.Gravity: case PrototypeTag.TimeSlow: case PrototypeTag.Teleport: return "space";
                case PrototypeTag.Blessing: case PrototypeTag.Heal: return "light";
                case PrototypeTag.Curse: case PrototypeTag.Poison: return "dark";
                case PrototypeTag.Entangle: return "wood";
                case PrototypeTag.Petrify: return "earth";
                case PrototypeTag.Magnetism: case PrototypeTag.Vibration: return "metal";
                default: return null;
            }
        }

        /// <summary>基因原素兜底（v0.28.52 原有逻辑，保留给没有超能的单位）</summary>
        private static string GenePrimaryElement(Actor pActor)
        {
            try
            {
                var els = CultivationData.GetUnlockedElements(pActor);
                if (els == null || els.Count == 0) return Code.Compat.ZergCompat.DefaultElement(pActor);

                var counts = new Dictionary<string, int>();
                string first = null;
                for (int i = 0; i < els.Count; i++)
                {
                    if (string.IsNullOrEmpty(els[i])) continue;
                    string raw = els[i].ToLowerInvariant();
                    string key = null;
                    foreach (var kv in _palette)
                    {
                        if (raw.IndexOf(kv.Key, System.StringComparison.Ordinal) >= 0) { key = kv.Key; break; }
                    }
                    if (key == null)
                    {
                        foreach (var kv in _alias)
                        {
                            if (raw.IndexOf(kv.Key, System.StringComparison.Ordinal) >= 0) { key = kv.Value; break; }
                        }
                    }
                    if (key == null) continue;
                    if (first == null) first = key;
                    int c;
                    counts.TryGetValue(key, out c);
                    counts[key] = c + 1;
                }

                string best = first;
                int bestCount = -1;
                foreach (var kv in counts)
                {
                    if (kv.Value > bestCount) { bestCount = kv.Value; best = kv.Key; }
                }
                return best;
            }
            catch (System.Exception) { return null; }
        }
        /// <summary>v0.28.37：取单位首个原素 id（小写，如 "fire"/"ice"），没有则 null</summary>
        public static string ElementId(Actor pActor)
        {
            try
            {
                    // v0.28.52：统一走主导原素（原来"第一个匹配"导致多原素单位特效错配）
                return PrimaryElement(pActor);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return null;
        }

        /// <summary>v0.28.37：演出取色——有原素用原素主色，没有才回退（境界色）。v0.39.37：与主导原素共用缓存。</summary>
        public static Color ColorFor(Actor pActor, Color pFallback)
        {
            if (pActor == null) return pFallback;
            var e = GetCacheEntry(pActor);
            return e.HasColor ? e.Color : pFallback;
        }
        /// <summary>单位当前的主色（读原素基因；没有则用中性色）</summary>
        public static Color Primary(Actor pActor)
        {
            if (pActor == null) return Fallback;
            // v0.40.3：先走"主导原素"（异能小类优先），命中/拖影才和命中图元同色
            try
            {
                Palette pal;
                var entry = GetCacheEntry(pActor);
                if (!string.IsNullOrEmpty(entry.Element) && _palette.TryGetValue(entry.Element, out pal)) return pal.Main;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            try
            {
                List<string> els = CultivationData.GetUnlockedElements(pActor);
                if (els != null)
                {
                    foreach (string raw in els)
                    {
                        if (string.IsNullOrEmpty(raw)) continue;
                        string id = raw.ToLowerInvariant();
                        foreach (var kv in _palette)
                        {
                            if (id.IndexOf(kv.Key, System.StringComparison.Ordinal) >= 0) return kv.Value.Main;
                        }
                    }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return Fallback;
        }

        /// <summary>单位当前的副色</summary>
        public static Color Accent(Actor pActor)
        {
            if (pActor == null) return Fallback;
            // v0.40.3：与 Primary 同源（异能小类 → 调色板副色）
            try
            {
                Palette pal;
                var entry = GetCacheEntry(pActor);
                if (!string.IsNullOrEmpty(entry.Element) && _palette.TryGetValue(entry.Element, out pal)) return pal.Accent;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            try
            {
                List<string> els = CultivationData.GetUnlockedElements(pActor);
                if (els != null)
                {
                    foreach (string raw in els)
                    {
                        if (string.IsNullOrEmpty(raw)) continue;
                        string id = raw.ToLowerInvariant();
                        foreach (var kv in _palette)
                        {
                            if (id.IndexOf(kv.Key, System.StringComparison.Ordinal) >= 0) return kv.Value.Accent;
                        }
                    }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return Fallback;
        }

        /// <summary>
        /// 命中演出（血脉纹路 + 元素残留）。
        /// 与通用星爆的区别：纹路是**分叉折线**（先直后分叉），且不依赖"命中星"贴图。
        /// </summary>
        public static void OnHit(Actor pAttacker, Vector2 pPos, int pTier)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pPos, 0.5f)) return;
                Color main = Primary(pAttacker);
                Color accent = Accent(pAttacker);
                VeinBurst(pPos, main, accent, pTier);
                Residue(pPos, main, accent, pTier);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>血脉纹路：数条分叉折线，向外扩散并迅速淡出</summary>
        private static void VeinBurst(Vector2 pPos, Color pMain, Color pAccent, int pTier)
        {
            int arms = 3 + Mathf.Min(4, pTier / 4);
            for (int i = 0; i < arms; i++)
            {
                float ang = (Mathf.PI * 2f / arms) * i + UnityEngine.Random.Range(-0.25f, 0.25f);
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                // 主链：一条短线
                SpawnVeinSegment(pPos, dir, 0.55f + pTier * 0.02f, pMain, 0.05f);
                // 分叉：两条斜向短枝
                float branch = 0.45f;
                SpawnVeinSegment(pPos + dir * 0.35f, Rotate(dir, branch), 0.35f, pAccent, 0.04f);
                SpawnVeinSegment(pPos + dir * 0.35f, Rotate(dir, -branch), 0.35f, pAccent, 0.04f);
            }
        }

        private static void SpawnVeinSegment(Vector2 pFrom, Vector2 pDir, float pLen, Color pColor, float pThick)
        {
            try
            {
                Sprite s = VeinFrames()[UnityEngine.Random.Range(0, VeinFrames().Length)];
                var p = CombatFxCore.Spawn(s, pFrom, 0.1f, 0.22f + pLen * 0.1f, FxLayer.Top, 44);
                if (p == null) return;
                p.Color(pColor, new Color(pColor.r, pColor.g, pColor.b, 0f))
                 .Sized(pLen, pLen * 1.15f)
                 .Moving(pDir * (1.5f + pLen), 0f, 6f, 0f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>元素残留：地面色斑 + 缓慢上浮的微尘（"慢速余韵"的承接物）</summary>
        public static void Residue(Vector2 pPos, Color pMain, Color pAccent, int pTier)
        {
            try
            {
                // 地面残留（贴地，长寿命、低透明度）
                CombatFxCore.Spawn(CombatFxArt.Rings[0], pPos, 0.09f, 1.4f, FxLayer.Ground, 60)
                    .Color(pMain, new Color(pMain.r, pMain.g, pMain.b, 0f))
                    .Sized(0.35f + pTier * 0.03f, 0.10f);

                // 上升微尘：慢，且带一点左右漂移（余韵感）
                int motes = 2 + Mathf.Min(3, pTier / 5);
                for (int i = 0; i < motes; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    Vector2 drift = new Vector2(Mathf.Cos(ang) * 0.35f, Mathf.Abs(Mathf.Sin(ang)) * 0.25f);
                    CombatFxCore.Spawn(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                        pPos, 0.1f, 0.9f + UnityEngine.Random.Range(0f, 0.6f), FxLayer.Over, 26)
                        .Color(pAccent, new Color(pAccent.r, pAccent.g, pAccent.b, 0f))
                        .Sized(0.03f, 0.012f)
                        .Moving(drift, 0.35f, 1.2f, -0.15f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static Vector2 Rotate(Vector2 pDir, float pRad)
        {
            float c = Mathf.Cos(pRad), s = Mathf.Sin(pRad);
            return new Vector2(pDir.x * c - pDir.y * s, pDir.x * s + pDir.y * c);
        }

        private static Sprite[] VeinFrames()
        {
            if (_veinFrames == null || _veinFrames.Length == 0)
            {
                _veinFrames = CombatFxArt.HitStars;   // 复用"星"图元做纹路节点（不新增贴图）
            }
            return _veinFrames;
        }
    }
}