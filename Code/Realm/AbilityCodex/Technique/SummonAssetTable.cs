using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 召唤技巧 → 现役原版生物资产 id 映射表（纯数据，无 Unity 依赖，可在单测里直接校验）。
    ///
    /// 口径（2026-12-27 核定，反编译 0.51.2 build 719）：
    /// - 名册内 <see cref="TechniqueId.Summon"/> 槽共 17 条：火系 3 条、水系 14 条；其中 13 条
    ///   <see cref="AbilityEffectKind.Summon"/> 真正进 <see cref="Code.Realm.Prototype.SummonEngine"/> 召唤结算，
    ///   另 4 条（火 082/122/136、水 146）EffectKind 为 Dot/Damage，只借 Summon 演出形态，本身不召唤，表内映射为备用。
    /// - 直接超能施放路径还会以条目 id（sprite_281 万水听令）进召唤，一并入表。
    /// - 表内每个 id 都在反编译 `ActorAssetLibrary.cs` 核实存在（id 注册行 / kingdom / name_locale 行号见
    ///   docs/原创单位与召唤_方案比较.md §三）；未命中本表的技巧/条目仍走 SummonEngine 既有系别随机兜底，本表不改兜底。
    ///
    /// 注意：原版生物只是临时代步外形，各技巧的原创专属外形仍待定（见 docs §五），不视为最终美术。
    /// </summary>
    public static class SummonAssetTable
    {
        /// <summary>已核实存在的原版生物 id 白名单（反编译 ActorAssetLibrary.cs，不含 `$模板$` 内部模板）。</summary>
        private static readonly HashSet<string> _verifiedVanillaIds = new HashSet<string>
        {
            "bee", "dragon", "fire_elemental",
            "crocodile", "frog", "crab", "turtle", "seal", "snake",
            "acid_blob", "piranha", "penguin", "worm",
        };

        /// <summary>技巧/条目 id → 原版生物资产 id。键为 TechniqueRow.Id，超能直召为 AbilityCodexEntry.Id。</summary>
        private static readonly Dictionary<string, string> _byEntryId = new Dictionary<string, string>
        {
            // —— 火系 Summon 槽（3 条，EffectKind 为 Dot/Damage，不进召唤结算，映射备用）——
            { "tq_huoying_rao", "bee" },             // 火萤·围旋 → 蜜蜂（萤火虫群盘旋，飞行虫群，备用）
            { "tq_yanlongjiang_longkou", "dragon" },  // 炎龙降·龙口 → 龙（炎龙自高空压下）
            { "tq_huozhu_wanhuo", "fire_elemental" },// 火主·万火听令 → 火焰元素（火灵应令）

            // —— 水系 EffectKind.Summon（13 条，实际召唤）——
            { "tq_hongfeng_xiezhu", "crocodile" },   // 洪峰·泄注 → 鳄鱼（洪峰激涌的河川猛兽）
            { "tq_yuanshui_juxing", "frog" },        // 原水·聚形 → 青蛙（初阶近水两栖）
            { "tq_wanchuan_guicha", "crab" },        // 万川·归汊 → 螃蟹（汊道滩涂横行）
            { "tq_guihai_hepu", "turtle" },          // 归海·合浦 → 乌龟（合流沉压、厚甲缓重）
            { "tq_zaohuashui_yuling", "seal" },      // 造化水·孕灵 → 海豹（贴身护持的灵动水影）
            { "tq_xiantian_chumang", "snake" },      // 先天水·初茫 → 蛇（浑茫暗水中的游影）
            { "tq_wanxiangliu_baizhuang", "acid_blob" }, // 万象流·百状 → 史莱姆（百形万变、不定之体）
            { "tq_shuizu_bailiuzhao", "piranha" },   // 水祖·百流朝 → 食人鱼（百川汇聚处群鱼争朝）
            { "tq_yuanhai_naliu", "penguin" },       // 源海·纳流 → 企鹅（远洋纳流的海栖者）
            { "tq_taiyi_hundun", "worm" },           // 太一·浑沌 → 蠕虫（浑沌未判的原始生物）
            { "tq_wujinhai_liantian", "crocodile" }, // 无尽海·连天 → 鳄鱼（无边汪洋的巨型河海猛兽，复用）
            { "tq_ling_shuijun", "crab" },           // 万水听令·水军成阵 → 螃蟹（蟹列成阵，复用）
            { "tq_ling_wangyang", "seal" },          // 万水听令·汪洋落定 → 海豹（汪洋成片的海栖者，复用）

            // —— 水系主超能直召（EffectKind.Damage，不进召唤结算，映射备用）——
            { "tq_shuizhu_wanshui", "piranha" },     // 水主·万水听令 → 食人鱼（群鱼应令，复用）

            // —— 超能直召条目（sprite_281 万水听令，走 AbilitySystem.OnCast → Summon 分支）——
            { "sprite_281", "seal" },
        };

        /// <summary>火系备用映射池（仅用于单测语义分组校验）。</summary>
        public static readonly string[] FirePool = { "bee", "dragon", "fire_elemental" };

        /// <summary>水系映射池（仅用于单测语义分组校验）。</summary>
        public static readonly string[] WaterPool =
        {
            "crocodile", "frog", "crab", "turtle", "seal", "snake",
            "acid_blob", "piranha", "penguin", "worm",
        };

        /// <summary>只读视图：技巧/条目 id → 原版生物 id。</summary>
        public static IReadOnlyDictionary<string, string> All
        {
            get { return _byEntryId; }
        }

        /// <summary>是否为已核实存在的原版生物 id（不含 `$模板$` 内部模板）。</summary>
        public static bool IsVerifiedVanilla(string pAssetId)
        {
            return !string.IsNullOrEmpty(pAssetId) && _verifiedVanillaIds.Contains(pAssetId);
        }

        /// <summary>按技巧/条目 id 取映射的原版生物 id；未命中返回 false（调用方走既有兜底）。</summary>
        public static bool TryGet(string pEntryId, out string pAssetId)
        {
            if (string.IsNullOrEmpty(pEntryId))
            {
                pAssetId = null;
                return false;
            }
            return _byEntryId.TryGetValue(pEntryId, out pAssetId);
        }
    }
}
