// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 3 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SGuihaiHepu = new PxSkillRecipeSpec(
            "px-tech-guihai_hepu", "归海·合浦", 252, 166, 126, 138, 2.4f,
            PxMotif.Vortex, 2, 3901, 0.4f, 48f, 0.6f, 0f, 9,
            92, 92, 2, false);

        public static readonly PxSkillRecipeSpec SGuihaiNashen = new PxSkillRecipeSpec(
            "px-tech-guihai_nashen", "归海·纳身", 252, 166, 126, 138, 1.9f,
            PxMotif.Shield, 1, 3897, 0.42f, 36f, 0.5f, 0f, 6,
            93, 93, 2, false);

        public static readonly PxSkillRecipeSpec SGuihaiZhuadi = new PxSkillRecipeSpec(
            "px-tech-guihai_zhuadi", "归海·拽底", 252, 166, 126, 138, 2f,
            PxMotif.Vortex, 1, 3758, 0.4f, 40f, 0.5f, 0f, 6,
            94, 94, 2, false);

        public static readonly PxSkillRecipeSpec SGuiliuBaogui = new PxSkillRecipeSpec(
            "px-tech-guiliu_baogui", "归流·抱归", 228, 150, 114, 124, 2.3f,
            PxMotif.Corona, 1, 8514, 0.44f, 40f, 0.55f, 0f, 7,
            95, 95, 2, false);

        public static readonly PxSkillRecipeSpec SGuiliuHuiyuan = new PxSkillRecipeSpec(
            "px-tech-guiliu_huiyuan", "归流·回源", 228, 150, 114, 124, 2.2f,
            PxMotif.Heal, 1, 8335, 0.45f, 36f, 0.5f, 0f, 6,
            96, 96, 2, false);

        public static readonly PxSkillRecipeSpec SGuiliuRaoshen = new PxSkillRecipeSpec(
            "px-tech-guiliu_raoshen", "归流·绕身", 228, 150, 114, 124, 2.1f,
            PxMotif.BuffAura, 3, 8386, 0.42f, 38f, 0.55f, 0f, 6,
            97, 97, 1, false);

        public static readonly PxSkillRecipeSpec SGuiliuZhedao = new PxSkillRecipeSpec(
            "px-tech-guiliu_zhedao", "归流·折道", 228, 150, 114, 124, 1.4f,
            PxMotif.Dash, 1, 8461, 0.3f, 32f, 0.4f, 0f, 3,
            98, 98, 1, true);

        public static readonly PxSkillRecipeSpec SGujingJingbo = new PxSkillRecipeSpec(
            "px-tech-gujing_jingbo", "古井·静波", 180, 124, 90, 102, 1.5f,
            PxMotif.Projectile, 1, 7946, 0.36f, 30f, 0.35f, 0f, 4,
            47, 47, 1, false);

        public static readonly PxSkillRecipeSpec SGujingWodi = new PxSkillRecipeSpec(
            "px-tech-gujing_wodi", "古井·窝底", 180, 124, 90, 102, 1.7f,
            PxMotif.Heal, 2, 8010, 0.46f, 32f, 0.45f, 0f, 5,
            99, 99, 2, false);

        public static readonly PxSkillRecipeSpec SGuoliuBanzu = new PxSkillRecipeSpec(
            "px-tech-guoliu_banzu", "涡流·绊足", 204, 136, 102, 112, 1.6f,
            PxMotif.Chain, 2, 4813, 0.4f, 28f, 0.45f, 0f, 6,
            67, 67, 2, false);

        public static readonly PxSkillRecipeSpec SGuoliuHuishen = new PxSkillRecipeSpec(
            "px-tech-guoliu_huishen", "涡流·回身", 204, 136, 102, 112, 1.4f,
            PxMotif.Dash, 1, 4855, 0.35f, 26f, 0.4f, 0f, 4,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SGuoliuQingxuan = new PxSkillRecipeSpec(
            "px-tech-guoliu_qingxuan", "涡流·轻旋", 204, 136, 102, 112, 1.5f,
            PxMotif.Vortex, 1, 4807, 0.38f, 28f, 0.45f, 0f, 5,
            12, 12, 1, false);

        public static readonly PxSkillRecipeSpec SHailiBabu = new PxSkillRecipeSpec(
            "px-tech-haili_babu", "海立·拔步", 252, 166, 126, 138, 1.8f,
            PxMotif.Chain, 2, 2506, 0.35f, 42f, 0.5f, 0f, 6,
            31, 31, 2, false);

        public static readonly PxSkillRecipeSpec SHailiLibei = new PxSkillRecipeSpec(
            "px-tech-haili_libei", "海立·立壁", 252, 166, 126, 138, 2f,
            PxMotif.BuffAura, 2, 2548, 0.45f, 36f, 0.55f, 0f, 6,
            31, 31, 2, false);

        public static readonly PxSkillRecipeSpec SHailiQiangying = new PxSkillRecipeSpec(
            "px-tech-haili_qiangying", "海立·墙影", 252, 166, 126, 138, 1.5f,
            PxMotif.Beam, 1, 2448, 0.38f, 36f, 0.4f, 0f, 5,
            31, 31, 1, false);

        public static readonly PxSkillRecipeSpec SHailiQingqiang = new PxSkillRecipeSpec(
            "px-tech-haili_qingqiang", "海立·倾墙", 252, 166, 126, 138, 2.6f,
            PxMotif.Vortex, 2, 2577, 0.42f, 54f, 0.7f, 0f, 10,
            31, 31, 3, true);

        public static readonly PxSkillRecipeSpec SHailiTalang = new PxSkillRecipeSpec(
            "px-tech-haili_talang", "海立·踏浪", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 1, 2583, 0.3f, 30f, 0.4f, 0f, 3,
            31, 31, 1, false);

        public static readonly PxSkillRecipeSpec SHaixiaoHengtui = new PxSkillRecipeSpec(
            "px-tech-haixiao_hengtui", "海啸·横推", 228, 150, 114, 124, 1.9f,
            PxMotif.Wave, 3, 8915, 0.4f, 52f, 0.8f, 0f, 8,
            100, 100, 1, false);

        public static readonly PxSkillRecipeSpec SHaixiaoHuichuan = new PxSkillRecipeSpec(
            "px-tech-haixiao_huichuan", "海啸·回环", 228, 150, 114, 124, 2f,
            PxMotif.Corona, 1, 8945, 0.45f, 40f, 0.55f, 0f, 6,
            99, 99, 2, false);

        public static readonly PxSkillRecipeSpec SHaixiaoJuanjia = new PxSkillRecipeSpec(
            "px-tech-haixiao_juanjia", "海啸·卷脚", 228, 150, 114, 124, 1.9f,
            PxMotif.Chain, 2, 8903, 0.42f, 40f, 0.55f, 0f, 6,
            45, 45, 1, false);

        public static readonly PxSkillRecipeSpec SHaixiaoPaiying = new PxSkillRecipeSpec(
            "px-tech-haixiao_paiying", "海啸·拍营", 228, 150, 114, 124, 2.1f,
            PxMotif.Burst, 1, 1036, 0.46f, 54f, 0.8f, 0f, 8,
            46, 46, 2, false);

        public static readonly PxSkillRecipeSpec SHanzhuQinliang = new PxSkillRecipeSpec(
            "px-tech-hanzhu_qinliang", "汗珠·沁凉", 180, 124, 90, 102, 1.6f,
            PxMotif.BuffAura, 1, 6164, 0.42f, 32f, 0.5f, 0f, 5,
            101, 101, 2, false);

        public static readonly PxSkillRecipeSpec SHanzhuTanzhu = new PxSkillRecipeSpec(
            "px-tech-hanzhu_tanzhu", "汗珠·弹珠", 180, 124, 90, 102, 1.3f,
            PxMotif.Projectile, 5, 6164, 0.34f, 30f, 0.4f, 0f, 3,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SHetangFuye = new PxSkillRecipeSpec(
            "px-tech-hetang_fuye", "荷塘·浮叶", 180, 124, 90, 102, 1.5f,
            PxMotif.Dash, 2, 8247, 0.35f, 30f, 0.4f, 0f, 4,
            102, 102, 2, false);

        public static readonly PxSkillRecipeSpec SHetangPingbo = new PxSkillRecipeSpec(
            "px-tech-hetang_pingbo", "荷塘·平波", 180, 124, 90, 102, 1.5f,
            PxMotif.Wave, 1, 8232, 0.34f, 36f, 0.5f, 0f, 6,
            86, 86, 1, false);

        public static readonly PxSkillRecipeSpec SHewanBaowan = new PxSkillRecipeSpec(
            "px-tech-hewan_baowan", "河湾·抱弯", 204, 136, 102, 112, 1.6f,
            PxMotif.Wave, 2, 3927, 0.38f, 36f, 0.55f, 0f, 6,
            12, 12, 1, false);

        public static readonly PxSkillRecipeSpec SHewanBokan = new PxSkillRecipeSpec(
            "px-tech-hewan_bokan", "河湾·泊岸", 204, 136, 102, 112, 1.4f,
            PxMotif.Dash, 1, 4024, 0.35f, 28f, 0.4f, 0f, 4,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SHewanHuixuan = new PxSkillRecipeSpec(
            "px-tech-hewan_huixuan", "河湾·回旋", 204, 136, 102, 112, 1.7f,
            PxMotif.Vortex, 1, 3911, 0.4f, 32f, 0.5f, 0f, 6,
            67, 67, 2, false);

        public static readonly PxSkillRecipeSpec SHongfengGuoniao = new PxSkillRecipeSpec(
            "px-tech-hongfeng_guoniao", "洪峰·裹绕", 204, 136, 102, 112, 2f,
            PxMotif.Cage, 3, 7345, 0.42f, 36f, 0.5f, 0f, 7,
            31, 31, 2, false);

        public static readonly PxSkillRecipeSpec SHongfengXiezhu = new PxSkillRecipeSpec(
            "px-tech-hongfeng_xiezhu", "洪峰·泄注", 204, 136, 102, 112, 1.9f,
            PxMotif.Summon, 1, 7340, 0.4f, 38f, 0.6f, 0f, 6,
            103, 103, 2, false);

        public static readonly PxSkillRecipeSpec SHongfengYading = new PxSkillRecipeSpec(
            "px-tech-hongfeng_yading", "洪峰·压顶", 204, 136, 102, 112, 2f,
            PxMotif.Wave, 5, 7308, 0.42f, 44f, 0.65f, 0f, 9,
            30, 30, 1, false);

        public static readonly PxSkillRecipeSpec SHongshuiJuanwo = new PxSkillRecipeSpec(
            "px-tech-hongshui_juanwo", "洪水·卷涡", 204, 136, 102, 112, 1.9f,
            PxMotif.Vortex, 2, 7088, 0.42f, 34f, 0.5f, 0f, 6,
            89, 89, 1, false);

        public static readonly PxSkillRecipeSpec SHongshuiShunxing = new PxSkillRecipeSpec(
            "px-tech-hongshui_shunxing", "洪水·顺行", 204, 136, 102, 112, 1.4f,
            PxMotif.Dash, 4, 7108, 0.35f, 30f, 0.4f, 0f, 4,
            1, 1, 0, false);

        public static readonly PxSkillRecipeSpec SHongshuiTouchong = new PxSkillRecipeSpec(
            "px-tech-hongshui_touchong", "洪水·头冲", 204, 136, 102, 112, 1.8f,
            PxMotif.Wave, 4, 7081, 0.4f, 42f, 0.6f, 0f, 8,
            0, 0, 1, false);

        public static readonly PxSkillRecipeSpec SHuangquanAnmo = new PxSkillRecipeSpec(
            "px-tech-huangquan_anmo", "黄泉·暗膜", 252, 166, 126, 138, 2f,
            PxMotif.Shield, 2, 3471, 0.45f, 38f, 0.55f, 0f, 6,
            104, 104, 2, false);

        public static readonly PxSkillRecipeSpec SHuangquanFengzhi = new PxSkillRecipeSpec(
            "px-tech-huangquan_fengzhi", "黄泉·封肢", 252, 166, 126, 138, 1.8f,
            PxMotif.Cage, 4, 3418, 0.35f, 44f, 0.5f, 0f, 6,
            104, 104, 2, false);

        public static readonly PxSkillRecipeSpec SHuangquanGuishen = new PxSkillRecipeSpec(
            "px-tech-huangquan_guishen", "黄泉·归深", 252, 166, 126, 138, 2.8f,
            PxMotif.Burst, 3, 3504, 0.42f, 56f, 0.7f, 0f, 10,
            104, 104, 3, true);

        public static readonly PxSkillRecipeSpec SHuangquanQianzong = new PxSkillRecipeSpec(
            "px-tech-huangquan_qianzong", "黄泉·潜踪", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 1, 3438, 0.3f, 30f, 0.4f, 0f, 3,
            104, 104, 1, false);

        public static readonly PxSkillRecipeSpec SHuangquanZhuyong = new PxSkillRecipeSpec(
            "px-tech-huangquan_zhuyong", "黄泉·浊涌", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 2, 3371, 0.38f, 38f, 0.45f, 0f, 5,
            104, 104, 1, false);

        public static readonly PxSkillRecipeSpec SHuisuiChenshi = new PxSkillRecipeSpec(
            "px-tech-huisui_chenshi", "回水·沉势", 204, 136, 102, 112, 1.7f,
            PxMotif.Shield, 2, 4071, 0.45f, 32f, 0.5f, 0f, 5,
            12, 12, 2, false);

        public static readonly PxSkillRecipeSpec SHuisuiDaojuan = new PxSkillRecipeSpec(
            "px-tech-huisui_daojuan", "回水·倒卷", 204, 136, 102, 112, 1.6f,
            PxMotif.Wave, 3, 4005, 0.38f, 36f, 0.5f, 0f, 6,
            67, 67, 1, false);

        public static readonly PxSkillRecipeSpec SHuisuiTuodi = new PxSkillRecipeSpec(
            "px-tech-huisui_tuodi", "回水·拖底", 204, 136, 102, 112, 1.8f,
            PxMotif.Vortex, 2, 4102, 0.4f, 34f, 0.45f, 0f, 7,
            66, 66, 2, false);

        public static readonly PxSkillRecipeSpec SHuituranCeishen = new PxSkillRecipeSpec(
            "px-tech-huituran_ceishen", "回燃·侧身回火", 228, 150, 114, 124, 1.5f,
            PxMotif.Dash, 2, 5483, 0.32f, 46f, 0.5f, 0f, 4,
            105, 105, 1, true);

        public static readonly PxSkillRecipeSpec SHuituranFanshaolu = new PxSkillRecipeSpec(
            "px-tech-huituran_fanshaolu", "回燃·反烧退路", 228, 150, 114, 124, 2.6f,
            PxMotif.Field, 2, 5407, 0.36f, 56f, 0.6f, 0f, 8,
            106, 106, 2, false);

        public static readonly PxSkillRecipeSpec SHuituranQianhoujiashao = new PxSkillRecipeSpec(
            "px-tech-huituran_qianhoujiashao", "回燃·前后夹烧", 228, 150, 114, 124, 3f,
            PxMotif.Wave, 1, 5523, 0.42f, 58f, 0.7f, 0f, 10,
            107, 107, 2, false);

        public static readonly PxSkillRecipeSpec SHuituranTuihuo = new PxSkillRecipeSpec(
            "px-tech-huituran_tuihuo", "回燃·推火", 228, 150, 114, 124, 1.7f,
            PxMotif.Wave, 0, 5411, 0.36f, 50f, 0.6f, 0f, 6,
            108, 108, 1, false);

        public static readonly PxSkillRecipeSpec SHuixuanPanzhuan = new PxSkillRecipeSpec(
            "px-tech-huixuan_panzhuan", "回旋·盘转", 180, 124, 90, 102, 1.5f,
            PxMotif.Chain, 0, 1804, 0.38f, 36f, 0.5f, 0f, 6,
            54, 54, 1, false);

        public static readonly PxSkillRecipeSpec SHuixuanRaozu = new PxSkillRecipeSpec(
            "px-tech-huixuan_raozu", "回旋·缠足", 180, 124, 90, 102, 2f,
            PxMotif.Vortex, 1, 1881, 0.4f, 40f, 0.6f, 0f, 7,
            85, 85, 1, false);

        public static readonly PxSkillRecipeSpec SHuohuanyiGuoshen = new PxSkillRecipeSpec(
            "px-tech-huohuanyi_guoshen", "火浣衣·裹身", 204, 136, 102, 112, 2.8f,
            PxMotif.Shield, 4, 5391, 0.4f, 49f, 0.55f, 0f, 8,
            109, 109, 2, false);

        public static readonly PxSkillRecipeSpec SHuohuanyiSaojin = new PxSkillRecipeSpec(
            "px-tech-huohuanyi_saojin", "火浣衣·扫襟", 204, 136, 102, 112, 1.8f,
            PxMotif.Slash, 0, 5317, 0.36f, 48f, 0.6f, 0f, 7,
            110, 110, 2, false);

        public static readonly PxSkillRecipeSpec SHuohuanyiZhuojin = new PxSkillRecipeSpec(
            "px-tech-huohuanyi_zhuojin", "火浣衣·灼襟", 204, 136, 102, 112, 2.3f,
            PxMotif.Mark, 0, 5413, 0.42f, 42f, 0.5f, 0f, 6,
            111, 111, 1, false);

        public static readonly PxSkillRecipeSpec SHuolianRefeng = new PxSkillRecipeSpec(
            "px-tech-huolian_refeng", "火镰·热锋", 180, 124, 90, 102, 2.2f,
            PxMotif.Slash, 4, 7528, 0.4f, 52f, 0.6f, 0f, 6,
            112, 112, 2, false);

        public static readonly PxSkillRecipeSpec SHuolianYicuo = new PxSkillRecipeSpec(
            "px-tech-huolian_yicuo", "火镰·相错", 180, 124, 90, 102, 1.4f,
            PxMotif.Slash, 0, 7485, 0.34f, 50f, 0.5f, 0f, 4,
            113, 113, 2, false);

        public static readonly PxSkillRecipeSpec SHuopenPen = new PxSkillRecipeSpec(
            "px-tech-huopen_pen", "火盆·搁盆", 180, 124, 90, 102, 1.8f,
            PxMotif.Field, 1, 2596, 0.36f, 46f, 0.5f, 0f, 6,
            114, 114, 2, false);

        public static readonly PxSkillRecipeSpec SHuopenWei = new PxSkillRecipeSpec(
            "px-tech-huopen_wei", "火盆·围暖", 180, 124, 90, 102, 2.8f,
            PxMotif.Wall, 4, 2662, 0.4f, 50f, 0.5f, 0f, 8,
            114, 114, 1, false);
    }
}
