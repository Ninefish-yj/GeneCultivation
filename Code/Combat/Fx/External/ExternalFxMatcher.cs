// ============================================================
// 文件: ExternalFxMatcher.cs
// 归属: Code.Combat.Fx.External
// 职责: 段规格 → 帧书 id 的"最像的一本"匹配器。
//       1188 条段规格（AbilityCodexFxSpecData.*）目前一条都没写 FrameBook，
//       于是每次施法都走程序化图元——40 套手绘帧书实际只有 ~10 个硬编码 id 在用。
//       这里按【主图元名 → 副图元名 → 图鉴主图元 → 系列】四级顺序做关键词匹配，
//       命中后用 ExternalFxLibrary.Exists 校验素材真实存在，存在才返回。
// 边界: 只做字符串匹配与缓存，不读盘、不加载；匹配不到返回 null（调用方回退程序化）。
// 口径: 候选列表的第一个"存在"的 id 即选中；所以列表要按"最像 → 次像"排序。
// ============================================================
using System;
using System.Collections.Generic;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    internal static class ExternalFxMatcher
    {
        private struct Rule
        {
            public string Key;          // 小写关键词，按 art 名做 Contains
            public string[] Books;      // 候选帧书 id，从最像到次像
        }

        /// <summary>关键词规则：先具体后笼统，同一图元命中第一条即停。</summary>
        private static readonly Rule[] _rules =
        {
            new Rule { Key = "blood",    Books = new[] { "gc_blood_ocean", "gc_blood_flame_form", "gc_blood_clone", "gc_domain_blood" } },
            new Rule { Key = "poison",   Books = new[] { "gc_dust_void", "gc_domain_dark", "gc_concept_null" } },
            new Rule { Key = "abyss",    Books = new[] { "gc_space_tear", "gc_dust_void", "gc_domain_dark" } },
            new Rule { Key = "shadow",   Books = new[] { "gc_dust_void", "gc_domain_dark" } },
            new Rule { Key = "void",     Books = new[] { "gc_space_tear", "gc_domain_space" } },
            new Rule { Key = "glass",    Books = new[] { "gc_space_tear", "gc_domain_space" } },
            new Rule { Key = "time",     Books = new[] { "gc_domain_space", "gc_space_tear" } },
            new Rule { Key = "hourglass",Books = new[] { "gc_domain_space", "gc_space_tear" } },
            new Rule { Key = "star",     Books = new[] { "gc_domain_space", "gc_omniscient_eye" } },
            new Rule { Key = "portal",   Books = new[] { "gc_space_tear", "gc_domain_space" } },
            new Rule { Key = "soul",     Books = new[] { "gc_undead_tide", "gc_domain_spirit" } },
            new Rule { Key = "bone",     Books = new[] { "gc_dead_legion", "gc_domain_spirit" } },
            new Rule { Key = "fire",     Books = new[] { "gc_inferno_sky", "gc_domain_fire", "gc_element_doom" } },
            new Rule { Key = "flame",    Books = new[] { "gc_inferno_sky", "gc_domain_fire" } },
            new Rule { Key = "ember",    Books = new[] { "gc_inferno_sky", "gc_domain_fire" } },
            new Rule { Key = "ice",      Books = new[] { "gc_absolute_zero", "gc_domain_ice" } },
            new Rule { Key = "frost",    Books = new[] { "gc_absolute_zero", "gc_domain_ice" } },
            new Rule { Key = "storm",    Books = new[] { "gc_lightning_strike", "gc_domain_thunder" } },
            new Rule { Key = "thunder",  Books = new[] { "gc_lightning_strike", "gc_domain_thunder" } },
            new Rule { Key = "bolt",     Books = new[] { "gc_lightning_strike", "gc_domain_thunder" } },
            new Rule { Key = "water",    Books = new[] { "gc_domain_water" } },
            new Rule { Key = "wave",     Books = new[] { "gc_domain_water" } },
            new Rule { Key = "tide",     Books = new[] { "gc_domain_water" } },
            new Rule { Key = "sea",      Books = new[] { "gc_domain_water" } },
            new Rule { Key = "mist",     Books = new[] { "gc_domain_water" } },
            new Rule { Key = "vapor",    Books = new[] { "gc_domain_water" } },
            new Rule { Key = "spout",    Books = new[] { "gc_domain_water" } },
            new Rule { Key = "wind",     Books = new[] { "gc_eagle_dive", "gc_domain_wind" } },
            new Rule { Key = "cyclone",  Books = new[] { "gc_eagle_dive", "gc_domain_wind" } },
            new Rule { Key = "rock",     Books = new[] { "gc_domain_earth" } },
            new Rule { Key = "stone",    Books = new[] { "gc_domain_earth" } },
            new Rule { Key = "earth",    Books = new[] { "gc_domain_earth" } },
            new Rule { Key = "sand",     Books = new[] { "gc_domain_earth" } },
            new Rule { Key = "tectonic", Books = new[] { "gc_domain_earth" } },
            new Rule { Key = "debris",   Books = new[] { "gc_domain_earth", "gc_blast_burst" } },
            new Rule { Key = "metal",    Books = new[] { "gc_domain_metal", "gc_construct_awaken" } },
            new Rule { Key = "magnet",   Books = new[] { "gc_domain_metal" } },
            new Rule { Key = "machine",  Books = new[] { "gc_construct_awaken", "gc_domain_metal" } },
            new Rule { Key = "wood",     Books = new[] { "gc_domain_wood" } },
            new Rule { Key = "vine",     Books = new[] { "gc_domain_wood" } },
            new Rule { Key = "tree",     Books = new[] { "gc_domain_wood" } },
            new Rule { Key = "spore",    Books = new[] { "gc_domain_wood" } },
            new Rule { Key = "heal",     Books = new[] { "gc_holy_judgment", "gc_domain_light" } },
            new Rule { Key = "bloom",    Books = new[] { "gc_holy_judgment", "gc_domain_wood" } },
            new Rule { Key = "holy",     Books = new[] { "gc_holy_judgment", "gc_domain_light" } },
            new Rule { Key = "prism",    Books = new[] { "gc_holy_judgment", "gc_domain_light" } },
            new Rule { Key = "seal",     Books = new[] { "gc_domain_light", "gc_holy_judgment" } },
            new Rule { Key = "rune",     Books = new[] { "gc_domain_light", "gc_holy_judgment" } },
            new Rule { Key = "wheel",    Books = new[] { "gc_holy_judgment", "gc_domain_light" } },
            new Rule { Key = "ray",      Books = new[] { "gc_holy_judgment", "gc_domain_light" } },
            new Rule { Key = "eye",      Books = new[] { "gc_omniscient_eye" } },
            new Rule { Key = "fate",     Books = new[] { "gc_fate_verdict" } },
            new Rule { Key = "karma",    Books = new[] { "gc_fate_verdict" } },
            new Rule { Key = "beast",    Books = new[] { "gc_beast_lord", "gc_wolf_pack", "gc_beast_aura" } },
            new Rule { Key = "wolf",     Books = new[] { "gc_wolf_pack", "gc_beast_lord" } },
            new Rule { Key = "claw",     Books = new[] { "gc_beast_lord", "gc_wolf_pack" } },
            new Rule { Key = "fang",     Books = new[] { "gc_beast_lord", "gc_wolf_pack" } },
            new Rule { Key = "blade",    Books = new[] { "gc_blade_downfall", "gc_slash_arc_red" } },
            new Rule { Key = "sword",    Books = new[] { "gc_blade_downfall", "gc_slash_arc_red" } },
            new Rule { Key = "slash",    Books = new[] { "gc_slash_arc_red", "gc_blade_downfall" } },
            new Rule { Key = "split",    Books = new[] { "gc_split_self" } },
            new Rule { Key = "clone",    Books = new[] { "gc_split_self", "gc_blood_clone" } },
            new Rule { Key = "mirror",   Books = new[] { "gc_split_self" } },
            new Rule { Key = "chain",    Books = new[] { "gc_domain_spirit", "gc_undead_tide" } },
            new Rule { Key = "shock",    Books = new[] { "gc_blast_burst", "gc_element_doom" } },
            new Rule { Key = "burst",    Books = new[] { "gc_blast_burst", "gc_element_doom" } },
        };

        private static readonly Dictionary<string, string> _cache = new Dictionary<string, string>();

        /// <summary>当前条目的稳定哈希：同一超能永远选同一本，避免"同一个技能每次演出图案不同"。</summary>
        private static int _seed;

        private static int Seed(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return 0;
            int h = 0;
            for (int i = 0; i < pId.Length; i++) h = (h * 31 + pId[i]) & 0x7fffffff;
            return h;
        }

        /// <summary>按段规格 + 图鉴条目取"最像的一本"帧书；无匹配返回 null。</summary>
        internal static string Resolve(CodexStageFx pFx, AbilityCodexEntry pEntry)
        {
            if (pFx == null || pEntry == null) return null;

            string key = pEntry.Id + "#" + pFx.Stage;
            string cached;
            if (_cache.TryGetValue(key, out cached)) return cached.Length == 0 ? null : cached;

            _seed = Seed(pEntry.Id);
            string id = Match(pFx.Art, pFx.SubArt, pEntry.Art, pEntry.Series);
            _cache[key] = id ?? "";
            return id;
        }

        /// <summary>清空匹配缓存（素材目录刷新后调用）。</summary>
        internal static void Clear()
        {
            _cache.Clear();
        }

        private static string Match(string pArt, string pSubArt, string pEntryArt, AbilitySeries pSeries)
        {
            string id = MatchText(pArt);
            if (id != null) return id;
            id = MatchText(pSubArt);
            if (id != null) return id;
            id = MatchText(pEntryArt);
            if (id != null) return id;
            return MatchSeries(pSeries);
        }

        private static string MatchText(string pText)
        {
            if (string.IsNullOrEmpty(pText)) return null;
            string s = pText.ToLowerInvariant();
            for (int i = 0; i < _rules.Length; i++)
            {
                if (s.IndexOf(_rules[i].Key, StringComparison.Ordinal) < 0) continue;
                string[] books = _rules[i].Books;
                // 同一语义桶里挑：按条目哈希取一本，既保留"最像"，又不会所有技能都用同一张图。
                int existing = 0;
                for (int b = 0; b < books.Length; b++) if (ExternalFxLibrary.Exists(books[b])) existing++;
                if (existing == 0) return null;
                int pick = _seed % existing;
                for (int b = 0; b < books.Length; b++)
                {
                    if (!ExternalFxLibrary.Exists(books[b])) continue;
                    if (pick-- == 0) return books[b];
                }
            }
            return null;
        }

        private static string MatchSeries(AbilitySeries pSeries)
        {
            string[] books;
            switch (pSeries)
            {
                case AbilitySeries.Space:
                case AbilitySeries.Time: books = new[] { "gc_space_tear", "gc_domain_space" }; break;
                case AbilitySeries.Death: books = new[] { "gc_undead_tide", "gc_domain_spirit" }; break;
                case AbilitySeries.Life:
                case AbilitySeries.Fate: books = new[] { "gc_holy_judgment", "gc_domain_light" }; break;
                case AbilitySeries.Machine: books = new[] { "gc_construct_awaken", "gc_domain_metal" }; break;
                case AbilitySeries.Beast: books = new[] { "gc_beast_lord", "gc_wolf_pack" }; break;
                case AbilitySeries.Mind:
                case AbilitySeries.Concept: books = new[] { "gc_concept_null", "gc_dust_void" }; break;
                case AbilitySeries.Perception: books = new[] { "gc_omniscient_eye" }; break;
                case AbilitySeries.Element: books = new[] { "gc_element_doom", "gc_blast_burst" }; break;
                default: books = new[] { "gc_blast_burst" }; break;
            }
            for (int i = 0; i < books.Length; i++)
            {
                if (ExternalFxLibrary.Exists(books[i])) return books[i];
            }
            return null;
        }
    }
}
