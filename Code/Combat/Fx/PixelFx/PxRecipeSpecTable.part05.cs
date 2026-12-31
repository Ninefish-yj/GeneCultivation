// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 5 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SJuediPukou = new PxSkillRecipeSpec(
            "px-tech-juedi_pukou", "决堤·溃口", 204, 136, 102, 112, 1.8f,
            PxMotif.Burst, 3, 7194, 0.4f, 42f, 0.65f, 0f, 9,
            31, 31, 1, false);

        public static readonly PxSkillRecipeSpec SKuanglanChanshui = new PxSkillRecipeSpec(
            "px-tech-kuanglan_chanshui", "狂澜·缠水", 228, 150, 114, 124, 1.6f,
            PxMotif.Chain, 0, 8556, 0.4f, 36f, 0.5f, 0f, 4,
            47, 47, 1, false);

        public static readonly PxSkillRecipeSpec SKuanglanLanwei = new PxSkillRecipeSpec(
            "px-tech-kuanglan_lanwei", "狂澜·澜围", 228, 150, 114, 124, 1.8f,
            PxMotif.Shield, 2, 8575, 0.45f, 36f, 0.5f, 0f, 5,
            11, 11, 2, false);

        public static readonly PxSkillRecipeSpec SKuanglanLinmian = new PxSkillRecipeSpec(
            "px-tech-kuanglan_linmian", "狂澜·临面", 228, 150, 114, 124, 1.9f,
            PxMotif.Wave, 1, 8597, 0.42f, 46f, 0.7f, 0f, 6,
            152, 152, 2, false);

        public static readonly PxSkillRecipeSpec SKuanglanTuijin = new PxSkillRecipeSpec(
            "px-tech-kuanglan_tuijin", "狂澜·推劲", 228, 150, 114, 124, 1.5f,
            PxMotif.Projectile, 1, 8473, 0.38f, 34f, 0.45f, 0f, 5,
            153, 153, 1, false);

        public static readonly PxSkillRecipeSpec SLajuLitu = new PxSkillRecipeSpec(
            "px-tech-laju_litu", "蜡炬·立炬", 180, 124, 90, 102, 2f,
            PxMotif.BuffAura, 1, 1406, 0.36f, 50f, 0.6f, 0f, 6,
            154, 154, 2, false);

        public static readonly PxSkillRecipeSpec SLajuWengxin = new PxSkillRecipeSpec(
            "px-tech-laju_wengxin", "蜡炬·稳心", 180, 124, 90, 102, 2.8f,
            PxMotif.Field, 4, 1512, 0.34f, 46f, 0.6f, 0f, 8,
            155, 155, 2, false);

        public static readonly PxSkillRecipeSpec SLangfengDingzhu = new PxSkillRecipeSpec(
            "px-tech-langfeng_dingzhu", "浪峰·顶注", 204, 136, 102, 112, 1.5f,
            PxMotif.Projectile, 1, 5852, 0.38f, 32f, 0.4f, 0f, 5,
            89, 89, 1, false);

        public static readonly PxSkillRecipeSpec SLangfengZhenmai = new PxSkillRecipeSpec(
            "px-tech-langfeng_zhenmai", "浪峰·震脉", 204, 136, 102, 112, 1.6f,
            PxMotif.Beam, 1, 5874, 0.42f, 30f, 0.35f, 0f, 4,
            1, 1, 2, false);

        public static readonly PxSkillRecipeSpec SLangfengZhuiyi = new PxSkillRecipeSpec(
            "px-tech-langfeng_zhuiyi", "浪峰·缀衣", 204, 136, 102, 112, 1.8f,
            PxMotif.Shield, 1, 5982, 0.45f, 34f, 0.5f, 0f, 5,
            11, 11, 2, false);

        public static readonly PxSkillRecipeSpec SLangyanJuan = new PxSkillRecipeSpec(
            "px-tech-langyan_juan", "狼烟·卷地", 180, 124, 90, 102, 1.8f,
            PxMotif.Wall, 2, 2991, 0.36f, 50f, 0.6f, 0f, 8,
            156, 156, 1, false);

        public static readonly PxSkillRecipeSpec SLangyanMan = new PxSkillRecipeSpec(
            "px-tech-langyan_man", "狼烟·裹身", 180, 124, 90, 102, 3f,
            PxMotif.Field, 3, 3066, 0.42f, 54f, 0.65f, 0f, 9,
            156, 156, 1, false);

        public static readonly PxSkillRecipeSpec SLangyongCebu = new PxSkillRecipeSpec(
            "px-tech-langyong_cebu", "浪涌·侧步", 204, 136, 102, 112, 1.3f,
            PxMotif.Dash, 1, 5829, 0.35f, 28f, 0.35f, 0f, 3,
            11, 11, 0, false);

        public static readonly PxSkillRecipeSpec SLangyongJuanjiao = new PxSkillRecipeSpec(
            "px-tech-langyong_juanjiao", "浪涌·卷脚", 204, 136, 102, 112, 1.6f,
            PxMotif.Chain, 2, 5733, 0.4f, 30f, 0.45f, 0f, 4,
            69, 69, 1, false);

        public static readonly PxSkillRecipeSpec SLangyongTui = new PxSkillRecipeSpec(
            "px-tech-langyong_tui", "浪涌·推前", 204, 136, 102, 112, 1.5f,
            PxMotif.Wave, 1, 5737, 0.38f, 34f, 0.5f, 0f, 5,
            1, 1, 1, false);

        public static readonly PxSkillRecipeSpec SLeihanAnshen = new PxSkillRecipeSpec(
            "px-tech-leihan_anshen", "泪痕·收绪", 180, 124, 90, 102, 1.7f,
            PxMotif.Heal, 3, 6266, 0.44f, 32f, 0.5f, 0f, 5,
            157, 157, 2, false);

        public static readonly PxSkillRecipeSpec SLeihanQianhen = new PxSkillRecipeSpec(
            "px-tech-leihan_qianhen", "泪痕·牵痕", 180, 124, 90, 102, 1.6f,
            PxMotif.Mark, 1, 6296, 0.4f, 30f, 0.42f, 0f, 4,
            101, 101, 2, false);

        public static readonly PxSkillRecipeSpec SLiaoxinCaiwang = new PxSkillRecipeSpec(
            "px-tech-liaoxin_caiwang", "燎薪·踩旺", 180, 124, 90, 102, 2.6f,
            PxMotif.Field, 0, 3090, 0.34f, 52f, 0.65f, 0f, 8,
            158, 158, 2, false);

        public static readonly PxSkillRecipeSpec SLiaoxinHuolu = new PxSkillRecipeSpec(
            "px-tech-liaoxin_huolu", "燎薪·火路", 180, 124, 90, 102, 1.9f,
            PxMotif.Wave, 2, 3021, 0.38f, 46f, 0.6f, 0f, 7,
            159, 159, 1, false);

        public static readonly PxSkillRecipeSpec SLiaoyuBowen = new PxSkillRecipeSpec(
            "px-tech-liaoyu_bowen", "燎宇·波纹", 252, 166, 126, 138, 1.8f,
            PxMotif.Wave, 2, 1827, 0.34f, 50f, 0.6f, 0f, 6,
            160, 160, 2, false);

        public static readonly PxSkillRecipeSpec SLiaoyuGaoyue = new PxSkillRecipeSpec(
            "px-tech-liaoyu_gaoyue", "燎宇·高跃", 252, 166, 126, 138, 1.6f,
            PxMotif.Dash, 4, 1943, 0.34f, 46f, 0.5f, 0f, 5,
            161, 161, 1, false);

        public static readonly PxSkillRecipeSpec SLiaoyuHuoqiang = new PxSkillRecipeSpec(
            "px-tech-liaoyu_huoqiang", "燎宇·火墙", 252, 166, 126, 138, 2.4f,
            PxMotif.Cage, 4, 1875, 0.42f, 52f, 0.6f, 0f, 7,
            162, 162, 2, false);

        public static readonly PxSkillRecipeSpec SLiaoyuPenkou = new PxSkillRecipeSpec(
            "px-tech-liaoyu_penkou", "燎宇·喷口", 252, 166, 126, 138, 2.6f,
            PxMotif.Field, 5, 1844, 0.38f, 56f, 0.65f, 0f, 9,
            163, 163, 3, false);

        public static readonly PxSkillRecipeSpec SLiaoyuYuwa = new PxSkillRecipeSpec(
            "px-tech-liaoyu_yuwa", "燎宇·雨瓦", 252, 166, 126, 138, 2.6f,
            PxMotif.Rain, 0, 1952, 0.44f, 52f, 0.6f, 0f, 8,
            164, 164, 2, false);

        public static readonly PxSkillRecipeSpec SLieyangGuangya = new PxSkillRecipeSpec(
            "px-tech-lieyang_guangya", "烈阳·光压", 204, 136, 102, 112, 2.6f,
            PxMotif.Field, 2, 7565, 0.4f, 58f, 0.6f, 0f, 7,
            165, 165, 1, false);

        public static readonly PxSkillRecipeSpec SLieyangRipan = new PxSkillRecipeSpec(
            "px-tech-lieyang_ripan", "烈阳·日盘", 204, 136, 102, 112, 2.9f,
            PxMotif.Corona, 0, 7482, 0.38f, 45.614f, 0.6f, 0f, 9,
            166, 166, 2, false);

        public static readonly PxSkillRecipeSpec SLieyangRizhu = new PxSkillRecipeSpec(
            "px-tech-lieyang_rizhu", "烈阳·直射", 204, 136, 102, 112, 1.7f,
            PxMotif.Beam, 0, 7482, 0.36f, 50f, 0.4f, 0f, 4,
            167, 167, 2, false);

        public static readonly PxSkillRecipeSpec SLiuhuoCuirou = new PxSkillRecipeSpec(
            "px-tech-liuhuo_cuirou", "流火·催软", 204, 136, 102, 112, 2.3f,
            PxMotif.Chain, 1, 3384, 0.4f, 40f, 0.5f, 0f, 6,
            168, 168, 1, false);

        public static readonly PxSkillRecipeSpec SLiuhuoSongjian = new PxSkillRecipeSpec(
            "px-tech-liuhuo_songjian", "流火·游缝", 204, 136, 102, 112, 2.4f,
            PxMotif.Beam, 4, 3346, 0.42f, 42f, 0.5f, 0f, 7,
            42, 42, 2, false);

        public static readonly PxSkillRecipeSpec SLiuhuoXixian = new PxSkillRecipeSpec(
            "px-tech-liuhuo_xixian", "流火·走线", 204, 136, 102, 112, 1.7f,
            PxMotif.Beam, 0, 3285, 0.38f, 38f, 0.35f, 0f, 4,
            169, 169, 1, false);

        public static readonly PxSkillRecipeSpec SLouyuChilin = new PxSkillRecipeSpec(
            "px-tech-louyu_chilin", "漏雨·沾湿", 180, 124, 90, 102, 2.2f,
            PxMotif.Rain, 3, 3674, 0.34f, 38f, 0.6f, 0f, 6,
            147, 147, 1, false);

        public static readonly PxSkillRecipeSpec SLouyuDiduo = new PxSkillRecipeSpec(
            "px-tech-louyu_diduo", "漏雨·滴落", 180, 124, 90, 102, 1.3f,
            PxMotif.Projectile, 4, 3602, 0.36f, 30f, 0.4f, 0f, 4,
            99, 99, 0, false);

        public static readonly PxSkillRecipeSpec SLubiHewei = new PxSkillRecipeSpec(
            "px-tech-lubi_hewei", "炉壁·合围", 252, 166, 126, 138, 3.2f,
            PxMotif.Wall, 4, 6293, 0.46f, 60f, 0.8f, 0f, 8,
            170, 170, 3, false);

        public static readonly PxSkillRecipeSpec SLubiHongbi = new PxSkillRecipeSpec(
            "px-tech-lubi_hongbi", "炉壁·红壁", 252, 166, 126, 138, 3f,
            PxMotif.Wall, 1, 6223, 0.42f, 56f, 0.5f, 0f, 8,
            171, 171, 2, false);

        public static readonly PxSkillRecipeSpec SLubiJialu = new PxSkillRecipeSpec(
            "px-tech-lubi_jialu", "炉壁·夹路", 252, 166, 126, 138, 2.4f,
            PxMotif.Cage, 4, 6274, 0.4f, 54f, 0.5f, 0f, 4,
            172, 172, 2, false);

        public static readonly PxSkillRecipeSpec SLubiLinjia = new PxSkillRecipeSpec(
            "px-tech-lubi_linjia", "炉壁·鳞甲", 252, 166, 126, 138, 2.6f,
            PxMotif.Shield, 1, 6240, 0.36f, 52f, 0.5f, 0f, 6,
            173, 173, 1, false);

        public static readonly PxSkillRecipeSpec SLubiTuibi = new PxSkillRecipeSpec(
            "px-tech-lubi_tuibi", "炉壁·推壁", 252, 166, 126, 138, 1.6f,
            PxMotif.Wall, 0, 6178, 0.38f, 50f, 0.5f, 0f, 6,
            174, 174, 1, false);

        public static readonly PxSkillRecipeSpec SLuchaoJulang = new PxSkillRecipeSpec(
            "px-tech-luchao_julang", "炉潮·巨浪", 252, 166, 126, 138, 3.4f,
            PxMotif.Wave, 5, 6608, 0.5f, 55f, 1.1f, 0f, 12,
            175, 175, 3, false);

        public static readonly PxSkillRecipeSpec SLuchaoPifeng = new PxSkillRecipeSpec(
            "px-tech-luchao_pifeng", "炉潮·披风", 252, 166, 126, 138, 2.6f,
            PxMotif.Shield, 2, 6492, 0.36f, 52f, 0.5f, 0f, 6,
            176, 176, 1, false);

        public static readonly PxSkillRecipeSpec SLuchaoSanyong = new PxSkillRecipeSpec(
            "px-tech-luchao_sanyong", "炉潮·三涌", 252, 166, 126, 138, 3f,
            PxMotif.Wave, 1, 6489, 0.42f, 58f, 0.7f, 0f, 8,
            177, 177, 2, false);

        public static readonly PxSkillRecipeSpec SLuchaoYuebo = new PxSkillRecipeSpec(
            "px-tech-luchao_yuebo", "炉潮·月波", 252, 166, 126, 138, 1.8f,
            PxMotif.Wave, 0, 6461, 0.36f, 52f, 0.6f, 0f, 6,
            178, 178, 1, false);

        public static readonly PxSkillRecipeSpec SLuchaoZhoushui = new PxSkillRecipeSpec(
            "px-tech-luchao_zhoushui", "炉潮·滞水", 252, 166, 126, 138, 2.4f,
            PxMotif.Wave, 2, 6470, 0.4f, 56f, 0.6f, 0f, 7,
            170, 170, 1, false);

        public static readonly PxSkillRecipeSpec SLuhouHongliu = new PxSkillRecipeSpec(
            "px-tech-luhou_hongliu", "炉喉·洪流", 252, 166, 126, 138, 3.2f,
            PxMotif.Beam, 4, 6408, 0.5f, 60f, 0.9f, 0f, 8,
            179, 179, 3, false);

        public static readonly PxSkillRecipeSpec SLuhouJianpen = new PxSkillRecipeSpec(
            "px-tech-luhou_jianpen", "炉喉·喷喉", 252, 166, 126, 138, 2.6f,
            PxMotif.Beam, 1, 6291, 0.42f, 56f, 0.7f, 0f, 6,
            180, 180, 2, false);

        public static readonly PxSkillRecipeSpec SLuhouShanxian = new PxSkillRecipeSpec(
            "px-tech-luhou_shanxian", "炉喉·闪现", 252, 166, 126, 138, 1.4f,
            PxMotif.Dash, 3, 6428, 0.32f, 41f, 0.5f, 0f, 5,
            181, 181, 2, false);

        public static readonly PxSkillRecipeSpec SLuhouXili = new PxSkillRecipeSpec(
            "px-tech-luhou_xili", "炉喉·吸力", 252, 166, 126, 138, 2.2f,
            PxMotif.Vortex, 3, 6396, 0.44f, 54f, 0.6f, 0f, 7,
            182, 182, 1, false);

        public static readonly PxSkillRecipeSpec SLuhouXisu = new PxSkillRecipeSpec(
            "px-tech-luhou_xisu", "炉喉·细吐", 252, 166, 126, 138, 1.6f,
            PxMotif.Beam, 0, 6260, 0.36f, 52f, 0.3f, 0f, 4,
            183, 183, 1, false);

        public static readonly PxSkillRecipeSpec SLuluJuanqi = new PxSkillRecipeSpec(
            "px-tech-lulu_juanqi", "辘轳·卷提", 180, 124, 90, 102, 1.7f,
            PxMotif.Chain, 1, 8061, 0.38f, 34f, 0.5f, 0f, 6,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SLuluTiaoshui = new PxSkillRecipeSpec(
            "px-tech-lulu_tiaoshui", "辘轳·吊水", 180, 124, 90, 102, 1.8f,
            PxMotif.Shield, 2, 8093, 0.42f, 32f, 0.45f, 0f, 6,
            47, 47, 2, false);

        public static readonly PxSkillRecipeSpec SLumingDiming = new PxSkillRecipeSpec(
            "px-tech-luming_diming", "炉鸣·低鸣", 252, 166, 126, 138, 1.8f,
            PxMotif.Roar, 0, 6712, 0.38f, 50f, 0.7f, 0f, 6,
            184, 184, 1, false);

        public static readonly PxSkillRecipeSpec SLumingDuanli = new PxSkillRecipeSpec(
            "px-tech-luming_duanli", "炉鸣·断力", 252, 166, 126, 138, 2.4f,
            PxMotif.Roar, 3, 6733, 0.4f, 54f, 0.6f, 0f, 5,
            185, 185, 1, false);

        public static readonly PxSkillRecipeSpec SLumingXinmai = new PxSkillRecipeSpec(
            "px-tech-luming_xinmai", "炉鸣·心脉", 252, 166, 126, 138, 2.6f,
            PxMotif.BuffAura, 2, 6760, 0.36f, 50f, 0.5f, 0f, 6,
            186, 186, 1, false);

        public static readonly PxSkillRecipeSpec SLumingZhendi = new PxSkillRecipeSpec(
            "px-tech-luming_zhendi", "炉鸣·震地", 252, 166, 126, 138, 3.2f,
            PxMotif.Roar, 5, 6864, 0.5f, 62f, 1f, 0f, 12,
            187, 187, 3, false);

        public static readonly PxSkillRecipeSpec SLumingZhongming = new PxSkillRecipeSpec(
            "px-tech-luming_zhongming", "炉鸣·钟鸣", 252, 166, 126, 138, 3f,
            PxMotif.Roar, 1, 6700, 0.42f, 58f, 0.9f, 0f, 8,
            188, 188, 2, false);

        public static readonly PxSkillRecipeSpec SLunlunJiaobian = new PxSkillRecipeSpec(
            "px-tech-lunlun_jiaobian", "涡轮·绞边", 204, 136, 102, 112, 1.6f,
            PxMotif.Slash, 2, 5291, 0.4f, 32f, 0.4f, 0f, 6,
            66, 66, 2, false);
    }
}
