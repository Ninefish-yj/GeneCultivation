// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 12 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SYuanbaoBaomo = new PxSkillRecipeSpec(
            "px-tech-yuanbao_baomo", "渊爆·爆膜", 252, 166, 126, 138, 2f,
            PxMotif.BuffAura, 4, 3026, 0.45f, 38f, 0.55f, 0f, 6,
            259, 259, 2, false);

        public static readonly PxSkillRecipeSpec SYuanbaoHengsao = new PxSkillRecipeSpec(
            "px-tech-yuanbao_hengsao", "渊爆·横扫", 252, 166, 126, 138, 2.8f,
            PxMotif.Corona, 2, 3116, 0.42f, 57.02f, 0.7f, 0f, 10,
            259, 259, 3, true);

        public static readonly PxSkillRecipeSpec SYuanbaoLiekou = new PxSkillRecipeSpec(
            "px-tech-yuanbao_liekou", "渊爆·裂口", 252, 166, 126, 138, 1.5f,
            PxMotif.Beam, 3, 3003, 0.38f, 38f, 0.4f, 0f, 5,
            259, 259, 1, false);

        public static readonly PxSkillRecipeSpec SYuanbaoLueying = new PxSkillRecipeSpec(
            "px-tech-yuanbao_lueying", "渊爆·掠影", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 5, 3125, 0.3f, 30f, 0.4f, 0f, 3,
            259, 259, 1, false);

        public static readonly PxSkillRecipeSpec SYuanbaoZhenshen = new PxSkillRecipeSpec(
            "px-tech-yuanbao_zhenshen", "渊爆·震身", 252, 166, 126, 138, 1.8f,
            PxMotif.Chain, 4, 2987, 0.35f, 44f, 0.5f, 0f, 6,
            259, 259, 2, false);

        public static readonly PxSkillRecipeSpec SYuanchaoDaojuan = new PxSkillRecipeSpec(
            "px-tech-yuanchao_daojuan", "渊潮·倒卷", 228, 150, 114, 124, 2.1f,
            PxMotif.Wave, 2, 8067, 0.36f, 46f, 0.6f, 0f, 8,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SYuanchaoGulang = new PxSkillRecipeSpec(
            "px-tech-yuanchao_gulang", "渊潮·裹浪", 228, 150, 114, 124, 2.2f,
            PxMotif.BuffAura, 2, 8190, 0.44f, 38f, 0.55f, 0f, 6,
            47, 47, 2, false);

        public static readonly PxSkillRecipeSpec SYuanchaoModing = new PxSkillRecipeSpec(
            "px-tech-yuanchao_moding", "渊潮·没顶", 228, 150, 114, 124, 2.2f,
            PxMotif.Rain, 1, 8186, 0.4f, 44f, 0.6f, 0f, 10,
            99, 99, 2, false);

        public static readonly PxSkillRecipeSpec SYuanchaoPaimeng = new PxSkillRecipeSpec(
            "px-tech-yuanchao_paimeng", "渊潮·拍懵", 228, 150, 114, 124, 1.6f,
            PxMotif.Beam, 2, 8137, 0.38f, 36f, 0.46f, 0f, 4,
            280, 280, 1, false);

        public static readonly PxSkillRecipeSpec SYuanhaiBoshen = new PxSkillRecipeSpec(
            "px-tech-yuanhai_boshen", "源海·泊身", 252, 166, 126, 138, 2.5f,
            PxMotif.Shield, 3, 4487, 0.42f, 44f, 0.55f, 0f, 8,
            274, 274, 3, false);

        public static readonly PxSkillRecipeSpec SYuanhaiCengchao = new PxSkillRecipeSpec(
            "px-tech-yuanhai_cengchao", "源海·层潮", 252, 166, 126, 138, 2.4f,
            PxMotif.Wave, 3, 4420, 0.38f, 52f, 0.6f, 0f, 10,
            304, 304, 2, false);

        public static readonly PxSkillRecipeSpec SYuanhaiChenshen = new PxSkillRecipeSpec(
            "px-tech-yuanhai_chenshen", "渊海·沉身", 228, 150, 114, 124, 2.4f,
            PxMotif.Shield, 3, 8217, 0.45f, 40f, 0.55f, 0f, 6,
            359, 359, 2, false);

        public static readonly PxSkillRecipeSpec SYuanhaiNaliu = new PxSkillRecipeSpec(
            "px-tech-yuanhai_naliu", "源海·纳流", 252, 166, 126, 138, 2.8f,
            PxMotif.Corona, 2, 4536, 0.4f, 57.02f, 0.65f, 0f, 12,
            261, 261, 3, false);

        public static readonly PxSkillRecipeSpec SYuanhaiQiandu = new PxSkillRecipeSpec(
            "px-tech-yuanhai_qiandu", "渊海·潜渡", 228, 150, 114, 124, 1.6f,
            PxMotif.Dash, 3, 8314, 0.32f, 34f, 0.42f, 0f, 3,
            97, 97, 1, true);

        public static readonly PxSkillRecipeSpec SYuanhaiQingya = new PxSkillRecipeSpec(
            "px-tech-yuanhai_qingya", "渊海·倾压", 228, 150, 114, 124, 2.2f,
            PxMotif.Burst, 2, 8328, 0.42f, 46f, 0.55f, 0f, 8,
            96, 96, 3, false);

        public static readonly PxSkillRecipeSpec SYuanhaiQinya = new PxSkillRecipeSpec(
            "px-tech-yuanhai_qinya", "源海·潜压", 252, 166, 126, 138, 1.9f,
            PxMotif.Thrust, 2, 4483, 0.42f, 40f, 0.45f, 0f, 6,
            273, 273, 2, false);

        public static readonly PxSkillRecipeSpec SYuanhaiWudi = new PxSkillRecipeSpec(
            "px-tech-yuanhai_wudi", "源海·无底", 252, 166, 126, 138, 2.6f,
            PxMotif.Vortex, 3, 4412, 0.4f, 52f, 0.6f, 0f, 10,
            259, 259, 3, false);

        public static readonly PxSkillRecipeSpec SYuanhaiYayu = new PxSkillRecipeSpec(
            "px-tech-yuanhai_yayu", "渊海·压域", 228, 150, 114, 124, 2.3f,
            PxMotif.Wave, 3, 8311, 0.36f, 48f, 0.62f, 0f, 9,
            360, 360, 1, false);

        public static readonly PxSkillRecipeSpec SYuankouDunxi = new PxSkillRecipeSpec(
            "px-tech-yuankou_dunxi", "渊口·遁隙", 228, 150, 114, 124, 1.3f,
            PxMotif.Dash, 1, 7658, 0.3f, 30f, 0.4f, 0f, 3,
            99, 99, 1, true);

        public static readonly PxSkillRecipeSpec SYuankouHanchao = new PxSkillRecipeSpec(
            "px-tech-yuankou_hanchao", "渊口·含潮", 228, 150, 114, 124, 2f,
            PxMotif.Shield, 2, 7628, 0.45f, 36f, 0.55f, 0f, 5,
            47, 47, 2, false);

        public static readonly PxSkillRecipeSpec SYuankouKaifeng = new PxSkillRecipeSpec(
            "px-tech-yuankou_kaifeng", "渊口·开缝", 228, 150, 114, 124, 1.5f,
            PxMotif.Projectile, 1, 7616, 0.38f, 34f, 0.45f, 0f, 5,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SYuankouXianliu = new PxSkillRecipeSpec(
            "px-tech-yuankou_xianliu", "渊口·衔流", 228, 150, 114, 124, 1.8f,
            PxMotif.Cage, 1, 7575, 0.35f, 38f, 0.5f, 0f, 6,
            280, 280, 1, false);

        public static readonly PxSkillRecipeSpec SYuanliuGuoshen = new PxSkillRecipeSpec(
            "px-tech-yuanliu_guoshen", "渊流·裹身", 228, 150, 114, 124, 2f,
            PxMotif.BuffAura, 1, 7771, 0.44f, 36f, 0.55f, 0f, 5,
            47, 47, 2, false);

        public static readonly PxSkillRecipeSpec SYuanliuJieliu = new PxSkillRecipeSpec(
            "px-tech-yuanliu_jieliu", "渊流·截流", 228, 150, 114, 124, 1.5f,
            PxMotif.Slash, 1, 7824, 0.4f, 34f, 0.48f, 0f, 4,
            99, 99, 2, false);

        public static readonly PxSkillRecipeSpec SYuanliuRaohuai = new PxSkillRecipeSpec(
            "px-tech-yuanliu_raohuai", "渊流·绕踝", 228, 150, 114, 124, 1.9f,
            PxMotif.Chain, 2, 7732, 0.34f, 38f, 0.5f, 0f, 6,
            280, 280, 1, false);

        public static readonly PxSkillRecipeSpec SYuanliuTiedi = new PxSkillRecipeSpec(
            "px-tech-yuanliu_tiedi", "渊流·贴底", 228, 150, 114, 124, 1.6f,
            PxMotif.Beam, 1, 7719, 0.36f, 36f, 0.42f, 0f, 4,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SYuanmenHemen = new PxSkillRecipeSpec(
            "px-tech-yuanmen_hemen", "渊门·合门", 252, 166, 126, 138, 2.6f,
            PxMotif.Burst, 1, 2346, 0.42f, 52f, 0.7f, 0f, 9,
            14, 14, 3, true);

        public static readonly PxSkillRecipeSpec SYuanmenMengfeng = new PxSkillRecipeSpec(
            "px-tech-yuanmen_mengfeng", "渊门·门缝", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 2, 2181, 0.38f, 34f, 0.45f, 0f, 5,
            14, 14, 1, false);

        public static readonly PxSkillRecipeSpec SYuanmenShanshen = new PxSkillRecipeSpec(
            "px-tech-yuanmen_shanshen", "渊门·闪身", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 2, 2326, 0.3f, 30f, 0.4f, 0f, 3,
            14, 14, 1, false);

        public static readonly PxSkillRecipeSpec SYuanmenShuizhang = new PxSkillRecipeSpec(
            "px-tech-yuanmen_shuizhang", "渊门·水障", 252, 166, 126, 138, 2f,
            PxMotif.BuffAura, 1, 2288, 0.45f, 36f, 0.55f, 0f, 6,
            14, 14, 2, false);

        public static readonly PxSkillRecipeSpec SYuanmenYehun = new PxSkillRecipeSpec(
            "px-tech-yuanmen_yehun", "渊门·曳魂", 252, 166, 126, 138, 1.8f,
            PxMotif.Chain, 1, 2213, 0.35f, 42f, 0.5f, 0f, 6,
            14, 14, 2, false);

        public static readonly PxSkillRecipeSpec SYuannuFandi = new PxSkillRecipeSpec(
            "px-tech-yuannu_fandi", "渊怒·翻底", 252, 166, 126, 138, 2.6f,
            PxMotif.Corona, 1, 2775, 0.42f, 54f, 0.7f, 0f, 10,
            30, 30, 3, true);

        public static readonly PxSkillRecipeSpec SYuannuHuiying = new PxSkillRecipeSpec(
            "px-tech-yuannu_huiying", "渊怒·回影", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 2, 2706, 0.3f, 30f, 0.4f, 0f, 3,
            30, 30, 1, false);

        public static readonly PxSkillRecipeSpec SYuannuNumo = new PxSkillRecipeSpec(
            "px-tech-yuannu_numo", "渊怒·怒膜", 252, 166, 126, 138, 2f,
            PxMotif.Shield, 3, 2639, 0.45f, 36f, 0.55f, 0f, 6,
            30, 30, 2, false);

        public static readonly PxSkillRecipeSpec SYuannuZhuangshen = new PxSkillRecipeSpec(
            "px-tech-yuannu_zhuangshen", "渊怒·撞身", 252, 166, 126, 138, 1.8f,
            PxMotif.Cage, 3, 2587, 0.35f, 42f, 0.5f, 0f, 6,
            30, 30, 2, false);

        public static readonly PxSkillRecipeSpec SYuannuZhuyong = new PxSkillRecipeSpec(
            "px-tech-yuannu_zhuyong", "渊怒·浊涌", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 1, 2585, 0.38f, 36f, 0.45f, 0f, 5,
            30, 30, 1, false);

        public static readonly PxSkillRecipeSpec SYuanshuiChudi = new PxSkillRecipeSpec(
            "px-tech-yuanshui_chudi", "原水·初滴", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 1, 3549, 0.38f, 34f, 0.45f, 0f, 5,
            147, 147, 1, false);

        public static readonly PxSkillRecipeSpec SYuanshuiHuabu = new PxSkillRecipeSpec(
            "px-tech-yuanshui_huabu", "原水·滑步", 252, 166, 126, 138, 1.3f,
            PxMotif.Dash, 1, 3575, 0.3f, 28f, 0.35f, 0f, 3,
            86, 86, 0, false);

        public static readonly PxSkillRecipeSpec SYuanshuiJuxing = new PxSkillRecipeSpec(
            "px-tech-yuanshui_juxing", "原水·聚形", 252, 166, 126, 138, 2f,
            PxMotif.Summon, 1, 3661, 0.4f, 40f, 0.5f, 0f, 6,
            217, 217, 2, false);

        public static readonly PxSkillRecipeSpec SYuanshuiRunhen = new PxSkillRecipeSpec(
            "px-tech-yuanshui_runhen", "原水·润痕", 252, 166, 126, 138, 1.6f,
            PxMotif.Heal, 2, 3564, 0.45f, 34f, 0.5f, 0f, 5,
            157, 157, 2, false);

        public static readonly PxSkillRecipeSpec SYuanshuiYinmai = new PxSkillRecipeSpec(
            "px-tech-yuanshui_yinmai", "原水·洇脉", 252, 166, 126, 138, 1.6f,
            PxMotif.Mark, 1, 3542, 0.35f, 30f, 0.4f, 0f, 4,
            99, 99, 1, false);

        public static readonly PxSkillRecipeSpec SYuanwoJiaoxin = new PxSkillRecipeSpec(
            "px-tech-yuanwo_jiaoxin", "渊涡·绞心", 228, 150, 114, 124, 2f,
            PxMotif.Vortex, 1, 8113, 0.4f, 42f, 0.55f, 0f, 8,
            99, 99, 2, false);

        public static readonly PxSkillRecipeSpec SYuanwoJiexuan = new PxSkillRecipeSpec(
            "px-tech-yuanwo_jiexuan", "渊涡·借旋", 228, 150, 114, 124, 1.4f,
            PxMotif.Dash, 2, 7996, 0.32f, 30f, 0.4f, 0f, 3,
            47, 47, 1, true);

        public static readonly PxSkillRecipeSpec SYuanwoJuanzu = new PxSkillRecipeSpec(
            "px-tech-yuanwo_juanzu", "渊涡·卷足", 228, 150, 114, 124, 2f,
            PxMotif.Chain, 1, 7991, 0.34f, 40f, 0.5f, 0f, 7,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SYuanwoXuanci = new PxSkillRecipeSpec(
            "px-tech-yuanwo_xuanci", "渊涡·旋刺", 228, 150, 114, 124, 1.5f,
            PxMotif.Projectile, 1, 7956, 0.38f, 34f, 0.45f, 0f, 5,
            280, 280, 1, false);

        public static readonly PxSkillRecipeSpec SYuanyaChengya = new PxSkillRecipeSpec(
            "px-tech-yuanya_chengya", "渊压·承压", 228, 150, 114, 124, 2.1f,
            PxMotif.Shield, 1, 7898, 0.45f, 36f, 0.55f, 0f, 5,
            47, 47, 2, false);

        public static readonly PxSkillRecipeSpec SYuanyaChenjian = new PxSkillRecipeSpec(
            "px-tech-yuanya_chenjian", "渊压·沉肩", 228, 150, 114, 124, 2f,
            PxMotif.Wave, 1, 7789, 0.36f, 42f, 0.55f, 0f, 7,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SYuanyaCuogu = new PxSkillRecipeSpec(
            "px-tech-yuanya_cuogu", "渊压·挫骨", 228, 150, 114, 124, 1.6f,
            PxMotif.Projectile, 2, 7913, 0.38f, 34f, 0.44f, 0f, 5,
            280, 280, 1, false);

        public static readonly PxSkillRecipeSpec SYuanyaYading = new PxSkillRecipeSpec(
            "px-tech-yuanya_yading", "渊压·压顶", 228, 150, 114, 124, 1.7f,
            PxMotif.Burst, 1, 7904, 0.42f, 40f, 0.5f, 0f, 6,
            99, 99, 2, false);

        public static readonly PxSkillRecipeSpec SYuhuoDanduan = new PxSkillRecipeSpec(
            "px-tech-yuhuo_danduan", "狱火·挫胆", 204, 136, 102, 112, 2.4f,
            PxMotif.Roar, 1, 3687, 0.38f, 44f, 0.6f, 0f, 7,
            361, 361, 1, false);

        public static readonly PxSkillRecipeSpec SYuhuoZhenshe = new PxSkillRecipeSpec(
            "px-tech-yuhuo_zhenshe", "狱火·慑神", 204, 136, 102, 112, 2.2f,
            PxMotif.Mark, 2, 3704, 0.4f, 36f, 0.4f, 0f, 5,
            362, 362, 2, false);

        public static readonly PxSkillRecipeSpec SYujiChenlei = new PxSkillRecipeSpec(
            "px-tech-yuji_chenlei", "淤积·沉垒", 180, 124, 90, 102, 1.5f,
            PxMotif.Burst, 1, 3159, 0.42f, 36f, 0.6f, 0f, 6,
            91, 91, 1, false);

        public static readonly PxSkillRecipeSpec SYujiZhusai = new PxSkillRecipeSpec(
            "px-tech-yuji_zhusai", "淤积·阻塞", 180, 124, 90, 102, 2.6f,
            PxMotif.Chain, 1, 3129, 0.4f, 38f, 0.55f, 0f, 6,
            90, 90, 1, false);

        public static readonly PxSkillRecipeSpec SYumenKailang = new PxSkillRecipeSpec(
            "px-tech-yumen_kailang", "狱门·开张", 204, 136, 102, 112, 2.2f,
            PxMotif.Roar, 5, 4109, 0.42f, 50f, 0.65f, 0f, 8,
            363, 363, 1, false);

        public static readonly PxSkillRecipeSpec SYumenRepu = new PxSkillRecipeSpec(
            "px-tech-yumen_repu", "狱门·热扑", 204, 136, 102, 112, 2.8f,
            PxMotif.Wall, 3, 4144, 0.36f, 52f, 0.55f, 0f, 9,
            364, 364, 2, false);
    }
}
