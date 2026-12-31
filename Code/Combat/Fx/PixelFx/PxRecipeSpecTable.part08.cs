// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 8 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SShanquanRunmai = new PxSkillRecipeSpec(
            "px-tech-shanquan_runmai", "山泉·润脉", 180, 124, 90, 102, 1.7f,
            PxMotif.Heal, 2, 8768, 0.46f, 32f, 0.45f, 0f, 5,
            99, 99, 2, false);

        public static readonly PxSkillRecipeSpec SShanquanTuquan = new PxSkillRecipeSpec(
            "px-tech-shanquan_tuquan", "山泉·吐流", 180, 124, 90, 102, 1.4f,
            PxMotif.Projectile, 1, 8775, 0.36f, 30f, 0.35f, 0f, 4,
            217, 217, 1, false);

        public static readonly PxSkillRecipeSpec SShixiaXiantong = new PxSkillRecipeSpec(
            "px-tech-shixia_xiantong", "石罅·线穿", 180, 124, 90, 102, 1.5f,
            PxMotif.Beam, 1, 8919, 0.45f, 30f, 0.3f, 0f, 3,
            247, 247, 1, false);

        public static readonly PxSkillRecipeSpec SShixiaXifang = new PxSkillRecipeSpec(
            "px-tech-shixia_xifang", "石罅·隙防", 180, 124, 90, 102, 1.7f,
            PxMotif.Shield, 2, 8947, 0.42f, 30f, 0.45f, 0f, 6,
            47, 47, 2, false);

        public static readonly PxSkillRecipeSpec SShiyanCangying = new PxSkillRecipeSpec(
            "px-tech-shiyan_cangying", "湿烟·隐身", 180, 124, 90, 102, 1.4f,
            PxMotif.Dash, 4, 7189, 0.35f, 36f, 0.5f, 0f, 4,
            217, 217, 2, false);

        public static readonly PxSkillRecipeSpec SShiyanYanrao = new PxSkillRecipeSpec(
            "px-tech-shiyan_yanrao", "湿烟·绕缕", 180, 124, 90, 102, 1.8f,
            PxMotif.Wave, 3, 7141, 0.38f, 40f, 0.55f, 0f, 6,
            99, 99, 1, false);

        public static readonly PxSkillRecipeSpec SShuilianChuimu = new PxSkillRecipeSpec(
            "px-tech-shuilian_chuimu", "水帘·垂幕", 204, 136, 102, 112, 1.6f,
            PxMotif.Wall, 2, 4467, 0.38f, 34f, 0.5f, 0f, 6,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SShuilianGeying = new PxSkillRecipeSpec(
            "px-tech-shuilian_geying", "水帘·隔影", 204, 136, 102, 112, 1.4f,
            PxMotif.Dash, 1, 4476, 0.35f, 28f, 0.4f, 0f, 4,
            12, 12, 1, false);

        public static readonly PxSkillRecipeSpec SShuilianJianzhu = new PxSkillRecipeSpec(
            "px-tech-shuilian_jianzhu", "水帘·溅珠", 204, 136, 102, 112, 1.6f,
            PxMotif.Rain, 2, 4464, 0.4f, 30f, 0.45f, 0f, 7,
            68, 68, 2, false);

        public static readonly PxSkillRecipeSpec SShuimanChanxun = new PxSkillRecipeSpec(
            "px-tech-shuiman_chanxun", "水漫·缠循", 204, 136, 102, 112, 1.8f,
            PxMotif.Vortex, 1, 6702, 0.42f, 32f, 0.45f, 0f, 5,
            89, 89, 1, false);

        public static readonly PxSkillRecipeSpec SShuimanManjin = new PxSkillRecipeSpec(
            "px-tech-shuiman_manjin", "水漫·漫踝", 204, 136, 102, 112, 1.8f,
            PxMotif.Wave, 3, 6630, 0.4f, 38f, 0.55f, 0f, 7,
            0, 0, 1, false);

        public static readonly PxSkillRecipeSpec SShuimanNianshui = new PxSkillRecipeSpec(
            "px-tech-shuiman_nianshui", "水漫·碾步", 204, 136, 102, 112, 1.4f,
            PxMotif.Dash, 3, 6720, 0.35f, 30f, 0.35f, 0f, 4,
            1, 1, 0, false);

        public static readonly PxSkillRecipeSpec SShuiqiRunmo = new PxSkillRecipeSpec(
            "px-tech-shuiqi_runmo", "水汽·润膜", 180, 124, 90, 102, 2.6f,
            PxMotif.Shield, 2, 3524, 0.44f, 34f, 0.5f, 0f, 5,
            93, 93, 2, false);

        public static readonly PxSkillRecipeSpec SShuiqiTengrao = new PxSkillRecipeSpec(
            "px-tech-shuiqi_tengrao", "水汽·腾绕", 180, 124, 90, 102, 2.8f,
            PxMotif.Corona, 1, 3527, 0.36f, 41.23f, 0.7f, 0f, 8,
            91, 91, 1, true);

        public static readonly PxSkillRecipeSpec SShuiwaHuace = new PxSkillRecipeSpec(
            "px-tech-shuiwa_huace", "水洼·滑让", 180, 124, 90, 102, 1.4f,
            PxMotif.Dash, 1, 5542, 0.35f, 38f, 0.5f, 0f, 4,
            148, 148, 2, false);

        public static readonly PxSkillRecipeSpec SShuiwaXianwa = new PxSkillRecipeSpec(
            "px-tech-shuiwa_xianwa", "水洼·陷洼", 180, 124, 90, 102, 1.9f,
            PxMotif.Cage, 1, 5477, 0.4f, 44f, 0.55f, 0f, 6,
            248, 248, 1, false);

        public static readonly PxSkillRecipeSpec SShuiwenLiebo = new PxSkillRecipeSpec(
            "px-tech-shuiwen_liebo", "水纹·裂波", 180, 124, 90, 102, 1.5f,
            PxMotif.Wave, 0, 7364, 0.37f, 34f, 0.48f, 0f, 5,
            99, 99, 1, false);

        public static readonly PxSkillRecipeSpec SShuiwenTuiwen = new PxSkillRecipeSpec(
            "px-tech-shuiwen_tuiwen", "水纹·推纹", 180, 124, 90, 102, 1.6f,
            PxMotif.Chain, 1, 7356, 0.4f, 36f, 0.45f, 0f, 5,
            249, 249, 2, false);

        public static readonly PxSkillRecipeSpec SShuizuBailiuzhao = new PxSkillRecipeSpec(
            "px-tech-shuizu_bailiuzhao", "水祖·百流朝", 252, 166, 126, 138, 2.8f,
            PxMotif.Summon, 4, 4430, 0.4f, 56f, 0.65f, 0f, 12,
            250, 250, 3, false);

        public static readonly PxSkillRecipeSpec SShuizuSuliu = new PxSkillRecipeSpec(
            "px-tech-shuizu_suliu", "水祖·溯流", 252, 166, 126, 138, 1.8f,
            PxMotif.Wave, 2, 4421, 0.35f, 40f, 0.5f, 0f, 7,
            251, 251, 1, false);

        public static readonly PxSkillRecipeSpec SShuizuXiansheng = new PxSkillRecipeSpec(
            "px-tech-shuizu_xiansheng", "水祖·先声", 252, 166, 126, 138, 2.2f,
            PxMotif.Roar, 2, 4279, 0.38f, 48f, 0.6f, 0f, 9,
            252, 252, 3, false);

        public static readonly PxSkillRecipeSpec SShuizuYinshen = new PxSkillRecipeSpec(
            "px-tech-shuizu_yinshen", "水祖·荫身", 252, 166, 126, 138, 2.5f,
            PxMotif.BuffAura, 2, 4377, 0.42f, 46f, 0.6f, 0f, 8,
            253, 253, 2, false);

        public static readonly PxSkillRecipeSpec SShuizuZhenmai = new PxSkillRecipeSpec(
            "px-tech-shuizu_zhenmai", "水祖·镇脉", 252, 166, 126, 138, 2.5f,
            PxMotif.Cage, 2, 4339, 0.4f, 50f, 0.55f, 0f, 9,
            254, 254, 3, false);

        public static readonly PxSkillRecipeSpec SSongmingJuzhao = new PxSkillRecipeSpec(
            "px-tech-songming_juzhao", "松明·举照", 180, 124, 90, 102, 1.5f,
            PxMotif.Projectile, 1, 7604, 0.36f, 48f, 0.4f, 0f, 5,
            255, 255, 1, false);

        public static readonly PxSkillRecipeSpec SSongmingSanzhao = new PxSkillRecipeSpec(
            "px-tech-songming_sanzhao", "松明·环照", 180, 124, 90, 102, 2.6f,
            PxMotif.Field, 0, 7632, 0.34f, 48f, 0.6f, 0f, 7,
            256, 256, 1, false);

        public static readonly PxSkillRecipeSpec SSuilangBengjian = new PxSkillRecipeSpec(
            "px-tech-suilang_bengjian", "碎浪·迸沫", 204, 136, 102, 112, 1.7f,
            PxMotif.Burst, 1, 6260, 0.4f, 40f, 0.6f, 0f, 8,
            31, 31, 1, false);

        public static readonly PxSkillRecipeSpec SSuilangBozhui = new PxSkillRecipeSpec(
            "px-tech-suilang_bozhui", "碎浪·拍追", 204, 136, 102, 112, 1.9f,
            PxMotif.Chain, 1, 6346, 0.42f, 36f, 0.5f, 0f, 7,
            0, 0, 1, false);

        public static readonly PxSkillRecipeSpec SSuilangLiefeng = new PxSkillRecipeSpec(
            "px-tech-suilang_liefeng", "碎浪·裂风", 204, 136, 102, 112, 1.6f,
            PxMotif.Slash, 2, 6314, 0.45f, 38f, 0.5f, 0f, 5,
            30, 30, 2, false);

        public static readonly PxSkillRecipeSpec SSuishiJianxing = new PxSkillRecipeSpec(
            "px-tech-suishi_jianxing", "燧石·溅星", 180, 124, 90, 102, 1.5f,
            PxMotif.Projectile, 1, 2741, 0.36f, 36f, 0.4f, 0f, 5,
            257, 257, 1, false);

        public static readonly PxSkillRecipeSpec SSuishiZuansheng = new PxSkillRecipeSpec(
            "px-tech-suishi_zuansheng", "燧石·钻缝", 180, 124, 90, 102, 2.2f,
            PxMotif.Chain, 0, 2833, 0.4f, 40f, 0.55f, 0f, 6,
            258, 258, 1, false);

        public static readonly PxSkillRecipeSpec STaihenNianbu = new PxSkillRecipeSpec(
            "px-tech-taihen_nianbu", "苔痕·黏步", 180, 124, 90, 102, 1.8f,
            PxMotif.Cage, 1, 5272, 0.4f, 40f, 0.5f, 0f, 6,
            217, 217, 1, false);

        public static readonly PxSkillRecipeSpec STaihenNianxie = new PxSkillRecipeSpec(
            "px-tech-taihen_nianxie", "苔痕·黏屑", 180, 124, 90, 102, 1.5f,
            PxMotif.Projectile, 1, 5245, 0.38f, 34f, 0.45f, 0f, 5,
            99, 99, 1, false);

        public static readonly PxSkillRecipeSpec STaiyiGuiyi = new PxSkillRecipeSpec(
            "px-tech-taiyi_guiyi", "太一·归一", 252, 166, 126, 138, 2.4f,
            PxMotif.Beam, 2, 4596, 0.42f, 54f, 0.35f, 0f, 6,
            259, 259, 3, false);

        public static readonly PxSkillRecipeSpec STaiyiHuanliu = new PxSkillRecipeSpec(
            "px-tech-taiyi_huanliu", "太一·还流", 252, 166, 126, 138, 1.6f,
            PxMotif.Dash, 4, 4681, 0.32f, 36f, 0.4f, 0f, 6,
            252, 252, 1, false);

        public static readonly PxSkillRecipeSpec STaiyiHundun = new PxSkillRecipeSpec(
            "px-tech-taiyi_hundun", "太一·浑沌", 252, 166, 126, 138, 3f,
            PxMotif.Summon, 5, 4701, 0.4f, 62f, 0.7f, 0f, 14,
            260, 260, 3, true);

        public static readonly PxSkillRecipeSpec STaiyiHunlun = new PxSkillRecipeSpec(
            "px-tech-taiyi_hunlun", "太一·混沦", 252, 166, 126, 138, 2.8f,
            PxMotif.Cage, 3, 4615, 0.4f, 56f, 0.6f, 0f, 11,
            261, 261, 3, false);

        public static readonly PxSkillRecipeSpec STaiyiWeixing = new PxSkillRecipeSpec(
            "px-tech-taiyi_weixing", "太一·未形", 252, 166, 126, 138, 2.7f,
            PxMotif.BuffAura, 3, 4610, 0.42f, 50f, 0.6f, 0f, 10,
            254, 254, 3, false);

        public static readonly PxSkillRecipeSpec STanbaoShen = new PxSkillRecipeSpec(
            "px-tech-tanbao_shen", "炭爆·碎喷", 180, 124, 90, 102, 2.6f,
            PxMotif.Burst, 4, 4332, 0.42f, 56f, 0.6f, 0f, 11,
            262, 262, 3, false);

        public static readonly PxSkillRecipeSpec STanhongBa = new PxSkillRecipeSpec(
            "px-tech-tanhong_ba", "炭红·摆圈", 180, 124, 90, 102, 1.8f,
            PxMotif.Field, 1, 4136, 0.36f, 50f, 0.55f, 0f, 8,
            263, 263, 2, false);

        public static readonly PxSkillRecipeSpec STanhongHuan = new PxSkillRecipeSpec(
            "px-tech-tanhong_huan", "炭红·环烤", 180, 124, 90, 102, 3f,
            PxMotif.Wall, 4, 4235, 0.4f, 54f, 0.55f, 0f, 9,
            263, 263, 2, false);

        public static readonly PxSkillRecipeSpec STanhuoAn = new PxSkillRecipeSpec(
            "px-tech-tanhuo_an", "炭火·按烙", 180, 124, 90, 102, 1.5f,
            PxMotif.Burst, 0, 4028, 0.34f, 42f, 0.45f, 0f, 5,
            264, 264, 2, false);

        public static readonly PxSkillRecipeSpec STanhuoLao = new PxSkillRecipeSpec(
            "px-tech-tanhuo_lao", "炭火·焦印", 180, 124, 90, 102, 2.4f,
            PxMotif.Mark, 3, 4118, 0.38f, 44f, 0.4f, 0f, 5,
            264, 264, 2, false);

        public static readonly PxSkillRecipeSpec STanxingDouxing = new PxSkillRecipeSpec(
            "px-tech-tanxing_douxing", "炭星·抖星", 180, 124, 90, 102, 1.5f,
            PxMotif.Projectile, 0, 7339, 0.36f, 46f, 0.5f, 0f, 5,
            265, 265, 2, false);

        public static readonly PxSkillRecipeSpec STanxingXinghuo = new PxSkillRecipeSpec(
            "px-tech-tanxing_xinghuo", "炭星·落火", 180, 124, 90, 102, 2.4f,
            PxMotif.Field, 1, 7414, 0.34f, 50f, 0.55f, 0f, 6,
            266, 266, 2, false);

        public static readonly PxSkillRecipeSpec STianchaoChaomo = new PxSkillRecipeSpec(
            "px-tech-tianchao_chaomo", "天潮·潮膜", 252, 166, 126, 138, 2f,
            PxMotif.Shield, 2, 2349, 0.45f, 36f, 0.55f, 0f, 6,
            31, 31, 2, false);

        public static readonly PxSkillRecipeSpec STianchaoJieshi = new PxSkillRecipeSpec(
            "px-tech-tianchao_jieshi", "天潮·借势", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 3, 2435, 0.3f, 30f, 0.4f, 0f, 3,
            31, 31, 1, false);

        public static readonly PxSkillRecipeSpec STianchaoMantou = new PxSkillRecipeSpec(
            "px-tech-tianchao_mantou", "天潮·漫头", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 3, 2359, 0.38f, 36f, 0.45f, 0f, 5,
            31, 31, 1, false);

        public static readonly PxSkillRecipeSpec STianchaoYaan = new PxSkillRecipeSpec(
            "px-tech-tianchao_yaan", "天潮·压岸", 252, 166, 126, 138, 2.6f,
            PxMotif.Wave, 1, 2445, 0.42f, 54f, 0.7f, 0f, 10,
            31, 31, 3, true);

        public static readonly PxSkillRecipeSpec STianchaoZizu = new PxSkillRecipeSpec(
            "px-tech-tianchao_zizu", "天潮·滞足", 252, 166, 126, 138, 1.8f,
            PxMotif.Cage, 2, 2377, 0.35f, 42f, 0.5f, 0f, 6,
            31, 31, 2, false);

        public static readonly PxSkillRecipeSpec STianchiChonghuan = new PxSkillRecipeSpec(
            "px-tech-tianchi_chonghuan", "天炽·重环", 228, 150, 114, 124, 3f,
            PxMotif.Corona, 1, 8404, 0.38f, 50.877f, 0.6f, 0f, 9,
            267, 267, 2, false);

        public static readonly PxSkillRecipeSpec STianchiDingbai = new PxSkillRecipeSpec(
            "px-tech-tianchi_dingbai", "天炽·顶白", 228, 150, 114, 124, 3.4f,
            PxMotif.Corona, 3, 8474, 0.5f, 50.877f, 0.65f, 0f, 10,
            268, 268, 3, false);

        public static readonly PxSkillRecipeSpec STianchiRewo = new PxSkillRecipeSpec(
            "px-tech-tianchi_rewo", "天炽·热涡", 228, 150, 114, 124, 2.7f,
            PxMotif.Vortex, 3, 8454, 0.42f, 56f, 0.6f, 0f, 7,
            269, 269, 2, false);

        public static readonly PxSkillRecipeSpec STianchiRiyan = new PxSkillRecipeSpec(
            "px-tech-tianchi_riyan", "天炽·日焰", 228, 150, 114, 124, 1.6f,
            PxMotif.Beam, 0, 8411, 0.36f, 50f, 0.4f, 0f, 4,
            270, 270, 2, false);

        public static readonly PxSkillRecipeSpec STianfen = new PxSkillRecipeSpec(
            "px-tech-tianfen", "天焚·Sky Burn", 288, 190, 144, 160, 3.4f,
            PxMotif.Rain, 3, 1207, 0.3f, 86f, 0.64f, 0f, 9,
            271, 271, 2, false);

        public static readonly PxSkillRecipeSpec STianliuChengchuan = new PxSkillRecipeSpec(
            "px-tech-tianliu_chengchuan", "天流·撑川", 228, 150, 114, 124, 2.1f,
            PxMotif.Wall, 1, 2015, 0.45f, 42f, 0.5f, 0f, 6,
            272, 272, 2, false);
    }
}
