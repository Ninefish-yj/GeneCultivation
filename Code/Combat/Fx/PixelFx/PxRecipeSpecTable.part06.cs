// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 6 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SLunlunLunzhuan = new PxSkillRecipeSpec(
            "px-tech-lunlun_lunzhuan", "涡轮·轮转", 204, 136, 102, 112, 1.7f,
            PxMotif.Vortex, 3, 5227, 0.38f, 36f, 0.5f, 0f, 8,
            67, 67, 1, false);

        public static readonly PxSkillRecipeSpec SLunlunShuikai = new PxSkillRecipeSpec(
            "px-tech-lunlun_shuikai", "涡轮·甩开", 204, 136, 102, 112, 1.6f,
            PxMotif.Corona, 1, 5211, 0.4f, 32f, 0.5f, 0f, 6,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SLunyanJiao = new PxSkillRecipeSpec(
            "px-tech-lunyan_jiao", "轮焰·绞", 228, 150, 114, 124, 2.4f,
            PxMotif.Chain, 0, 5865, 0.4f, 54f, 0.55f, 0f, 6,
            189, 189, 1, false);

        public static readonly PxSkillRecipeSpec SLunyanLunren = new PxSkillRecipeSpec(
            "px-tech-lunyan_lunren", "轮焰·轮刃", 228, 150, 114, 124, 1.8f,
            PxMotif.Slash, 4, 5766, 0.38f, 56f, 0.55f, 12f, 7,
            190, 190, 1, false);

        public static readonly PxSkillRecipeSpec SLunyanNeiwaiTongchi = new PxSkillRecipeSpec(
            "px-tech-lunyan_neiwai_tongchi", "轮焰·内外同炽", 228, 150, 114, 124, 3.2f,
            PxMotif.Corona, 4, 5898, 0.46f, 50.877f, 0.9f, 0f, 12,
            191, 191, 3, false);

        public static readonly PxSkillRecipeSpec SLuochaoHouche = new PxSkillRecipeSpec(
            "px-tech-luochao_houche", "落潮·后撤", 204, 136, 102, 112, 1.5f,
            PxMotif.Dash, 3, 5575, 0.35f, 28f, 0.4f, 0f, 4,
            192, 192, 1, false);

        public static readonly PxSkillRecipeSpec SLuochaoLianshui = new PxSkillRecipeSpec(
            "px-tech-luochao_lianshui", "落潮·敛水", 204, 136, 102, 112, 1.6f,
            PxMotif.Projectile, 1, 5636, 0.38f, 32f, 0.4f, 0f, 5,
            68, 68, 1, false);

        public static readonly PxSkillRecipeSpec SLuochaoTuoni = new PxSkillRecipeSpec(
            "px-tech-luochao_tuoni", "落潮·拖泥", 204, 136, 102, 112, 1.7f,
            PxMotif.Wave, 3, 5622, 0.4f, 36f, 0.5f, 0f, 7,
            66, 66, 2, false);

        public static readonly PxSkillRecipeSpec SLuqingCengre = new PxSkillRecipeSpec(
            "px-tech-luqing_cengre", "炉倾·侧热", 252, 166, 126, 138, 1.8f,
            PxMotif.Wave, 3, 6852, 0.36f, 52f, 0.5f, 8f, 6,
            193, 193, 1, false);

        public static readonly PxSkillRecipeSpec SLuqingDaoguan = new PxSkillRecipeSpec(
            "px-tech-luqing_daoguan", "炉倾·倒灌", 252, 166, 126, 138, 3.4f,
            PxMotif.Rain, 4, 6992, 0.48f, 62f, 1f, 0f, 12,
            194, 194, 3, false);

        public static readonly PxSkillRecipeSpec SLuqingSuolian = new PxSkillRecipeSpec(
            "px-tech-luqing_suolian", "炉倾·锁链", 252, 166, 126, 138, 2.4f,
            PxMotif.Cage, 3, 6884, 0.4f, 56f, 0.5f, 0f, 5,
            195, 195, 2, false);

        public static readonly PxSkillRecipeSpec SLuqingXiebu = new PxSkillRecipeSpec(
            "px-tech-luqing_xiebu", "炉倾·斜步", 252, 166, 126, 138, 1.5f,
            PxMotif.Dash, 1, 6917, 0.32f, 48f, 0.5f, 12f, 5,
            196, 196, 1, false);

        public static readonly PxSkillRecipeSpec SLuqingXiefu = new PxSkillRecipeSpec(
            "px-tech-luqing_xiefu", "炉倾·泻釜", 252, 166, 126, 138, 3.2f,
            PxMotif.Field, 5, 6870, 0.44f, 60f, 0.7f, 0f, 9,
            197, 197, 2, false);

        public static readonly PxSkillRecipeSpec SLuxinAnlu = new PxSkillRecipeSpec(
            "px-tech-luxin_anlu", "炉心·安炉", 252, 166, 126, 138, 3f,
            PxMotif.BuffAura, 1, 6581, 0.4f, 54f, 0.5f, 0f, 7,
            198, 198, 2, false);

        public static readonly PxSkillRecipeSpec SLuxinLiepan = new PxSkillRecipeSpec(
            "px-tech-luxin_liepan", "炉心·烈盘", 252, 166, 126, 138, 3.2f,
            PxMotif.Corona, 0, 6690, 0.46f, 57.018f, 1f, 0f, 10,
            199, 199, 3, false);

        public static readonly PxSkillRecipeSpec SLuxinXinzhan = new PxSkillRecipeSpec(
            "px-tech-luxin_xinzhan", "炉心·心斩", 252, 166, 126, 138, 1.6f,
            PxMotif.Slash, 0, 6524, 0.36f, 48f, 0.5f, 0f, 5,
            200, 200, 1, false);

        public static readonly PxSkillRecipeSpec SLuxinXuanhuan = new PxSkillRecipeSpec(
            "px-tech-luxin_xuanhuan", "炉心·旋环", 252, 166, 126, 138, 2.8f,
            PxMotif.Shield, 3, 6680, 0.36f, 52f, 0.5f, 0f, 6,
            201, 201, 2, false);

        public static readonly PxSkillRecipeSpec SLuxinZhendong = new PxSkillRecipeSpec(
            "px-tech-luxin_zhendong", "炉心·震脉", 252, 166, 126, 138, 2.2f,
            PxMotif.Chain, 0, 6657, 0.4f, 52f, 0.55f, 0f, 5,
            202, 202, 1, false);

        public static readonly PxSkillRecipeSpec SLuxingCanying = new PxSkillRecipeSpec(
            "px-tech-luxing_canying", "炉星·残影", 252, 166, 126, 138, 1.4f,
            PxMotif.Dash, 0, 6156, 0.32f, 48f, 0.6f, 0f, 6,
            203, 203, 2, false);

        public static readonly PxSkillRecipeSpec SLuxingChanshi = new PxSkillRecipeSpec(
            "px-tech-luxing_chanshi", "炉星·缠滞", 252, 166, 126, 138, 2f,
            PxMotif.Chain, 2, 6135, 0.4f, 50f, 0.55f, 0f, 5,
            204, 204, 1, false);

        public static readonly PxSkillRecipeSpec SLuxingJiafeng = new PxSkillRecipeSpec(
            "px-tech-luxing_jiafeng", "炉星·钻缝", 252, 166, 126, 138, 2.2f,
            PxMotif.Mark, 3, 6044, 0.44f, 44f, 0.5f, 0f, 4,
            205, 205, 2, false);

        public static readonly PxSkillRecipeSpec SLuxingJinbao = new PxSkillRecipeSpec(
            "px-tech-luxing_jinbao", "炉星·烬爆", 252, 166, 126, 138, 2.4f,
            PxMotif.Burst, 1, 6172, 0.46f, 53f, 0.9f, 0f, 9,
            206, 206, 3, false);

        public static readonly PxSkillRecipeSpec SLuxingXingzhao = new PxSkillRecipeSpec(
            "px-tech-luxing_xingzhao", "炉星·星照", 252, 166, 126, 138, 1.6f,
            PxMotif.Projectile, 1, 6007, 0.36f, 46f, 0.4f, 0f, 5,
            207, 207, 2, false);

        public static readonly PxSkillRecipeSpec SLuzhaSazha = new PxSkillRecipeSpec(
            "px-tech-luzha_sazha", "炉渣·撒渣", 180, 124, 90, 102, 1.6f,
            PxMotif.Wave, 2, 8373, 0.34f, 50f, 0.6f, 0f, 6,
            208, 208, 1, false);

        public static readonly PxSkillRecipeSpec SLuzhaTuobu = new PxSkillRecipeSpec(
            "px-tech-luzha_tuobu", "炉渣·拖步", 180, 124, 90, 102, 2.4f,
            PxMotif.Field, 2, 8373, 0.34f, 50f, 0.6f, 0f, 7,
            209, 209, 1, false);

        public static readonly PxSkillRecipeSpec SLuzhuNingzhu = new PxSkillRecipeSpec(
            "px-tech-luzhu_ningzhu", "露珠·凝珠", 180, 124, 90, 102, 1.5f,
            PxMotif.Projectile, 1, 5134, 0.38f, 34f, 0.45f, 0f, 5,
            69, 69, 1, false);

        public static readonly PxSkillRecipeSpec SLuzhuRunkou = new PxSkillRecipeSpec(
            "px-tech-luzhu_runkou", "露珠·润处", 180, 124, 90, 102, 1.6f,
            PxMotif.Heal, 2, 5121, 0.45f, 34f, 0.5f, 0f, 5,
            11, 11, 2, false);

        public static readonly PxSkillRecipeSpec SMaitanTangjiao = new PxSkillRecipeSpec(
            "px-tech-maitan_tangjiao", "埋炭·烫脚", 180, 124, 90, 102, 2.6f,
            PxMotif.Field, 1, 1612, 0.34f, 49f, 0.6f, 0f, 7,
            210, 210, 2, false);

        public static readonly PxSkillRecipeSpec SMaitanYincang = new PxSkillRecipeSpec(
            "px-tech-maitan_yincang", "埋炭·藏红", 180, 124, 90, 102, 1.6f,
            PxMotif.Burst, 0, 1539, 0.34f, 48f, 0.55f, 0f, 6,
            211, 211, 2, false);

        public static readonly PxSkillRecipeSpec SMeidingBishi = new PxSkillRecipeSpec(
            "px-tech-meiding_bishi", "没顶·闭息", 204, 136, 102, 112, 1.9f,
            PxMotif.Cage, 2, 6835, 0.45f, 34f, 0.5f, 0f, 6,
            0, 0, 2, false);

        public static readonly PxSkillRecipeSpec SMeidingHunyi = new PxSkillRecipeSpec(
            "px-tech-meiding_hunyi", "没顶·浑一", 204, 136, 102, 112, 2f,
            PxMotif.Shield, 2, 6813, 0.45f, 36f, 0.55f, 0f, 6,
            1, 1, 2, false);

        public static readonly PxSkillRecipeSpec SMeidingShuibi = new PxSkillRecipeSpec(
            "px-tech-meiding_shuibi", "没顶·水逼", 204, 136, 102, 112, 1.8f,
            PxMotif.Beam, 3, 6737, 0.42f, 34f, 0.45f, 0f, 5,
            2, 2, 1, false);

        public static readonly PxSkillRecipeSpec SMentanMengai = new PxSkillRecipeSpec(
            "px-tech-mentan_mengai", "闷炭·压盖", 180, 124, 90, 102, 2f,
            PxMotif.Field, 2, 1682, 0.34f, 54f, 0.6f, 0f, 7,
            212, 212, 2, false);

        public static readonly PxSkillRecipeSpec SMentanRelang = new PxSkillRecipeSpec(
            "px-tech-mentan_relang", "闷炭·热浪", 180, 124, 90, 102, 3f,
            PxMotif.Beam, 4, 1707, 0.42f, 58f, 0.7f, 0f, 10,
            213, 213, 3, false);

        public static readonly PxSkillRecipeSpec SMijinCuolu = new PxSkillRecipeSpec(
            "px-tech-mijin_cuolu", "迷津·错路", 180, 124, 90, 102, 1.3f,
            PxMotif.Dash, 2, 3350, 0.32f, 30f, 0.55f, 0f, 3,
            214, 214, 0, false);

        public static readonly PxSkillRecipeSpec SMijinHuanglu = new PxSkillRecipeSpec(
            "px-tech-mijin_huanglu", "迷津·误路", 180, 124, 90, 102, 2.8f,
            PxMotif.Mark, 0, 3369, 0.38f, 40f, 0.65f, 0f, 5,
            215, 215, 1, false);

        public static readonly PxSkillRecipeSpec SMingheChenzu = new PxSkillRecipeSpec(
            "px-tech-minghe_chenzu", "冥河·沉足", 252, 166, 126, 138, 1.8f,
            PxMotif.Cage, 2, 3117, 0.35f, 42f, 0.5f, 0f, 6,
            216, 216, 2, false);

        public static readonly PxSkillRecipeSpec SMingheDuying = new PxSkillRecipeSpec(
            "px-tech-minghe_duying", "冥河·渡影", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 3, 3259, 0.3f, 30f, 0.4f, 0f, 3,
            216, 216, 1, false);

        public static readonly PxSkillRecipeSpec SMingheGuihong = new PxSkillRecipeSpec(
            "px-tech-minghe_guihong", "冥河·归泓", 252, 166, 126, 138, 2.8f,
            PxMotif.Vortex, 4, 3299, 0.42f, 54f, 0.7f, 0f, 10,
            216, 216, 3, true);

        public static readonly PxSkillRecipeSpec SMingheLiangliu = new PxSkillRecipeSpec(
            "px-tech-minghe_liangliu", "冥河·凉流", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 5, 3074, 0.38f, 36f, 0.45f, 0f, 5,
            216, 216, 1, false);

        public static readonly PxSkillRecipeSpec SMingheShuiyi = new PxSkillRecipeSpec(
            "px-tech-minghe_shuiyi", "冥河·水衣", 252, 166, 126, 138, 2f,
            PxMotif.Shield, 5, 3172, 0.45f, 38f, 0.55f, 0f, 6,
            216, 216, 2, false);

        public static readonly PxSkillRecipeSpec SNijiangHuzu = new PxSkillRecipeSpec(
            "px-tech-nijiang_huzu", "泥浆·糊足", 180, 124, 90, 102, 1.9f,
            PxMotif.Cage, 2, 6369, 0.4f, 42f, 0.55f, 0f, 6,
            217, 217, 1, false);

        public static readonly PxSkillRecipeSpec SNijiangTuoni = new PxSkillRecipeSpec(
            "px-tech-nijiang_tuoni", "泥浆·甩团", 180, 124, 90, 102, 1.5f,
            PxMotif.Projectile, 0, 6416, 0.38f, 34f, 0.48f, 0f, 4,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SNixiFengxi = new PxSkillRecipeSpec(
            "px-tech-nixi_fengxi", "溺息·封息", 180, 124, 90, 102, 2.2f,
            PxMotif.Cage, 0, 2471, 0.4f, 36f, 0.55f, 0f, 6,
            91, 91, 1, false);

        public static readonly PxSkillRecipeSpec SNixiGuanqi = new PxSkillRecipeSpec(
            "px-tech-nixi_guanqi", "溺息·贯气", 180, 124, 90, 102, 2f,
            PxMotif.Vortex, 0, 2484, 0.38f, 34f, 0.5f, 0f, 5,
            93, 93, 0, false);

        public static readonly PxSkillRecipeSpec SNizhaoNizhu = new PxSkillRecipeSpec(
            "px-tech-nizhao_nizhu", "泥沼·黏住", 180, 124, 90, 102, 2.4f,
            PxMotif.Wave, 2, 2845, 0.36f, 42f, 0.7f, 0f, 7,
            93, 93, 1, false);

        public static readonly PxSkillRecipeSpec SNizhaoPaojiang = new PxSkillRecipeSpec(
            "px-tech-nizhao_paojiang", "泥沼·泡浆", 180, 124, 90, 102, 1.6f,
            PxMotif.Projectile, 3, 2885, 0.34f, 30f, 0.5f, 0f, 4,
            215, 215, 0, false);

        public static readonly PxSkillRecipeSpec SNuanluLubi = new PxSkillRecipeSpec(
            "px-tech-nuanlu_lubi", "暖炉·炉壁", 180, 124, 90, 102, 2.6f,
            PxMotif.Shield, 1, 8033, 0.38f, 44f, 0.6f, 0f, 7,
            218, 218, 1, false);

        public static readonly PxSkillRecipeSpec SNuanluTiebi = new PxSkillRecipeSpec(
            "px-tech-nuanlu_tiebi", "暖炉·贴壁", 180, 124, 90, 102, 1.8f,
            PxMotif.Shield, 0, 8038, 0.36f, 44f, 0.5f, 0f, 5,
            219, 219, 1, false);

        public static readonly PxSkillRecipeSpec SNuchaoCeliu = new PxSkillRecipeSpec(
            "px-tech-nuchao_celiu", "怒潮·侧流", 228, 150, 114, 124, 1.4f,
            PxMotif.Dash, 0, 8702, 0.35f, 34f, 0.4f, 0f, 4,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SNuchaoChaojuan = new PxSkillRecipeSpec(
            "px-tech-nuchao_chaojuan", "怒潮·潮卷", 228, 150, 114, 124, 1.9f,
            PxMotif.Slash, 1, 8701, 0.44f, 44f, 0.55f, 0f, 5,
            100, 100, 2, false);

        public static readonly PxSkillRecipeSpec SNuchaoHuituo = new PxSkillRecipeSpec(
            "px-tech-nuchao_huituo", "怒潮·回拖", 228, 150, 114, 124, 1.8f,
            PxMotif.Chain, 1, 8654, 0.42f, 38f, 0.5f, 0f, 5,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SNuchaoTuizhang = new PxSkillRecipeSpec(
            "px-tech-nuchao_tuizhang", "怒潮·推涨", 228, 150, 114, 124, 1.7f,
            PxMotif.Wave, 2, 8610, 0.4f, 40f, 0.6f, 0f, 6,
            47, 47, 1, false);

        public static readonly PxSkillRecipeSpec SPaianNianjiao = new PxSkillRecipeSpec(
            "px-tech-paian_nianjiao", "拍岸·黏脚", 204, 136, 102, 112, 1.6f,
            PxMotif.Chain, 3, 6069, 0.4f, 32f, 0.45f, 0f, 5,
            89, 89, 1, false);

        public static readonly PxSkillRecipeSpec SPaianPiwei = new PxSkillRecipeSpec(
            "px-tech-paian_piwei", "拍岸·劈尾", 204, 136, 102, 112, 1.5f,
            PxMotif.Slash, 1, 6093, 0.42f, 36f, 0.5f, 0f, 4,
            2, 2, 1, false);
    }
}
