namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火主（sprite_136）·御火直控技巧组：5 条。火主总揽全火系 136 条超能的 433 条一般技巧（九律 48 + 同源 385）之外，
    /// 另有这一组亲手驱使火的直控招式（聚火 / 驱火 / 夺火 / 火墙 / 万火听令）；
    /// 只挂 sprite_136 自身（RequireEntryId = "sprite_136"），不进任何同源组。
    /// 演出复用既有已注册特效（PxTechniqueTable 指向现役 px-tech-*，不新建特效类）；
    /// 境界门槛 9/9/10/10/11 对齐主宰封顶 11 阶；全部非 Field 形态（不属领域技）。
    /// </summary>
    internal static class TechniqueRowsLordFire
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 火主·聚火：四散火气被一指收拢，在掌心压成一颗赤亮火核，弹出去只剩一线白光。
            new TechniqueRow(
                "tq_huozhu_juhuo", "火主·聚火", "Fire Lord: Gather Flame",
                "四散的火气被一指收拢，在掌心压成一颗赤亮的火核，越收越紧，弹出去时只剩一线白光。",
                TechniqueId.Ranged, "sprite_136", 9, 6,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandDivineCircle", "HandEmber", 0xFF8A2E,
                1.5f, 2.4f, 1.6f,
                "burning", 2.5f, 5f),

            // 特征技 · 火主·驱火：手背一翻，把聚来的火整片推出去，火头贴地卷成一道横浪。
            new TechniqueRow(
                "tq_huozhu_quhuo", "火主·驱火", "Fire Lord: Drive Flame",
                "手背一翻，把聚来的火整片推出去，火头贴地卷成一道横浪，所过之处草木自燃。",
                TechniqueId.Ranged, "sprite_136", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandRuneGlow", 0xFF7A1A,
                1.7f, 3.2f, 2.0f,
                "burning", 3.0f, 8f),

            // 控制技 · 火主·夺火：隔空一抓，把对方借来的火头连根抽走，火线垂回掌心，对方力气也跟着散去。
            new TechniqueRow(
                "tq_huozhu_duohuo", "火主·夺火", "Fire Lord: Seize Flame",
                "隔空一抓，把对方身上借来的火头连根抽走，火线垂回掌心，对方只觉周身一凉、力气也跟着散去。",
                TechniqueId.Hex, "sprite_136", 10, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Chain,
                "HandRuneGlow", "HandScorch", 0xFFB24A,
                1.6f, 3.0f, 2.4f,
                "weakened", 3.0f, 10f),

            // 护体技 · 火主·火墙：往身前一划，火沿地面立起一道人高的墙，墙头舔着热舌，靠近的人先被逼退半步。
            new TechniqueRow(
                "tq_huozhu_huoqiang", "火主·火墙", "Fire Lord: Wall of Flame",
                "往身前一划，火沿地面立起一道人高的墙，墙头舔着热舌，靠近的人先被逼退半步。",
                TechniqueId.Hex, "sprite_136", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandEmbersFloat", "HandDivineCircle", 0xFF6A1A,
                1.5f, 4.2f, 3.5f,
                "burning", 3.5f, 12f),

            // 终结技 · 火主·万火听令：四野火头齐齐伏低，随他一声令下，万道火线自四面汇落于一处。
            new TechniqueRow(
                "tq_huozhu_wanhuo", "火主·万火听令", "Fire Lord: All Flames Obey",
                "四野火头齐齐伏低，随他一声令下，万道火线自四面汇落于一处，火海落定后余烬仍在俯首。",
                TechniqueId.Summon, "sprite_136", 11, 6,
                AbilityCostKind.Soul, 0.13f,
                AbilityEffectKind.Damage, AbilityFxPattern.Summon,
                "HandDivineCircle", "DetailedFireVortex", 0xFFEED0,
                3.0f, 6.0f, 4.0f,
                "burning", 4.0f, 20f),
        };
    }
}