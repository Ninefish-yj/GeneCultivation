// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 4 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SHuorongCuixue = new PxSkillRecipeSpec(
            "px-tech-huorong_cuixue", "火绒·催血", 180, 124, 90, 102, 2.6f,
            PxMotif.BuffAura, 0, 8550, 0.38f, 52f, 0.6f, 0f, 6,
            115, 115, 2, false);

        public static readonly PxSkillRecipeSpec SHuorongTierou = new PxSkillRecipeSpec(
            "px-tech-huorong_tierou", "火绒·贴肉", 180, 124, 90, 102, 1.8f,
            PxMotif.BuffAura, 2, 8548, 0.36f, 46f, 0.5f, 0f, 5,
            116, 116, 2, false);

        public static readonly PxSkillRecipeSpec SHuoyiLiao = new PxSkillRecipeSpec(
            "px-tech-huoyi_liao", "火衣·撩边", 204, 136, 102, 112, 2.2f,
            PxMotif.Mark, 0, 5091, 0.38f, 44f, 0.45f, 0f, 5,
            117, 117, 2, false);

        public static readonly PxSkillRecipeSpec SHuoyiPi = new PxSkillRecipeSpec(
            "px-tech-huoyi_pi", "火衣·贴身", 204, 136, 102, 112, 3f,
            PxMotif.Shield, 1, 4998, 0.4f, 50f, 0.55f, 0f, 8,
            117, 117, 2, false);

        public static readonly PxSkillRecipeSpec SHuoyinSandian = new PxSkillRecipeSpec(
            "px-tech-huoyin_sandian", "火引·散点", 180, 124, 90, 102, 2.2f,
            PxMotif.Projectile, 3, 1837, 0.38f, 52f, 0.6f, 0f, 8,
            118, 118, 2, false);

        public static readonly PxSkillRecipeSpec SHuoyinTanlian = new PxSkillRecipeSpec(
            "px-tech-huoyin_tanlian", "火引·弹捻", 180, 124, 90, 102, 1.5f,
            PxMotif.Projectile, 1, 1780, 0.36f, 46f, 0.4f, 0f, 5,
            119, 119, 2, false);

        public static readonly PxSkillRecipeSpec SHuoyingRao = new PxSkillRecipeSpec(
            "px-tech-huoying_rao", "火萤·围旋", 180, 124, 90, 102, 2.8f,
            PxMotif.Projectile, 3, 3831, 0.4f, 52f, 0.7f, 0f, 10,
            120, 120, 2, false);

        public static readonly PxSkillRecipeSpec SHuoyingSan = new PxSkillRecipeSpec(
            "px-tech-huoying_san", "火萤·撒群", 180, 124, 90, 102, 1.8f,
            PxMotif.Wave, 0, 3784, 0.36f, 46f, 0.6f, 0f, 8,
            120, 120, 2, false);

        public static readonly PxSkillRecipeSpec SHuoyuLuo = new PxSkillRecipeSpec(
            "px-tech-huoyu_luo", "火雨·落雨", 180, 124, 90, 102, 1.8f,
            PxMotif.Rain, 0, 3945, 0.36f, 56f, 0.7f, 0f, 10,
            121, 121, 2, false);

        public static readonly PxSkillRecipeSpec SHuoyuPang = new PxSkillRecipeSpec(
            "px-tech-huoyu_pang", "火雨·滂落", 180, 124, 90, 102, 3f,
            PxMotif.Rain, 4, 4001, 0.42f, 60f, 0.8f, 0f, 12,
            121, 121, 2, false);

        public static readonly PxSkillRecipeSpec SHuozheDanchui = new PxSkillRecipeSpec(
            "px-tech-huozhe_danchui", "火折·短吹", 180, 124, 90, 102, 2.4f,
            PxMotif.Beam, 1, 8185, 0.38f, 54f, 0.6f, 0f, 7,
            122, 122, 2, false);

        public static readonly PxSkillRecipeSpec SHuozheKaiyan = new PxSkillRecipeSpec(
            "px-tech-huozhe_kaiyan", "火折·开焰", 180, 124, 90, 102, 1.4f,
            PxMotif.Projectile, 1, 8167, 0.34f, 46f, 0.35f, 0f, 5,
            123, 123, 2, false);

        public static readonly PxSkillRecipeSpec SHuozhongLiaanyidian = new PxSkillRecipeSpec(
            "px-tech-huozhong_liaanyidian", "火种·燎原一点", 228, 150, 114, 124, 2.6f,
            PxMotif.Burst, 0, 5199, 0.42f, 52f, 0.7f, 0f, 9,
            124, 124, 3, false);

        public static readonly PxSkillRecipeSpec SHuozhongMaihuifuran = new PxSkillRecipeSpec(
            "px-tech-huozhong_maihuifuran", "火种·埋灰复燃", 228, 150, 114, 124, 2.4f,
            PxMotif.Field, 0, 5183, 0.34f, 48f, 0.55f, 0f, 7,
            125, 125, 2, false);

        public static readonly PxSkillRecipeSpec SHuozhongTanhui = new PxSkillRecipeSpec(
            "px-tech-huozhong_tanhui", "火种·弹灰", 228, 150, 114, 124, 1.4f,
            PxMotif.Projectile, 0, 5071, 0.34f, 40f, 0.4f, 8f, 4,
            126, 126, 2, false);

        public static readonly PxSkillRecipeSpec SHuozhongYinrong = new PxSkillRecipeSpec(
            "px-tech-huozhong_yinrong", "火种·引绒", 228, 150, 114, 124, 1.8f,
            PxMotif.Mark, 3, 5170, 0.36f, 40f, 0.45f, 0f, 4,
            127, 127, 1, false);

        public static readonly PxSkillRecipeSpec SHuqiShengshin = new PxSkillRecipeSpec(
            "px-tech-huqi_shengshin", "壶汽·升身", 180, 124, 90, 102, 1.4f,
            PxMotif.Dash, 3, 6862, 0.35f, 34f, 0.48f, 0f, 4,
            6, 6, 2, false);

        public static readonly PxSkillRecipeSpec SHuqiTuqi = new PxSkillRecipeSpec(
            "px-tech-huqi_tuqi", "壶汽·吐汽", 180, 124, 90, 102, 1.6f,
            PxMotif.Wave, 2, 6833, 0.38f, 38f, 0.5f, 0f, 5,
            102, 102, 1, false);

        public static readonly PxSkillRecipeSpec SJiangheDaoliu = new PxSkillRecipeSpec(
            "px-tech-jianghe_daoliu", "江河·导流", 204, 136, 102, 112, 1.5f,
            PxMotif.Wave, 1, 3777, 0.38f, 34f, 0.5f, 0f, 6,
            68, 68, 1, false);

        public static readonly PxSkillRecipeSpec SJiangheJuansha = new PxSkillRecipeSpec(
            "px-tech-jianghe_juansha", "江河·卷沙", 204, 136, 102, 112, 1.6f,
            PxMotif.Chain, 1, 3793, 0.4f, 30f, 0.45f, 0f, 5,
            67, 67, 2, false);

        public static readonly PxSkillRecipeSpec SJiangheWenan = new PxSkillRecipeSpec(
            "px-tech-jianghe_wenan", "江河·稳岸", 204, 136, 102, 112, 1.6f,
            PxMotif.Shield, 1, 3834, 0.45f, 32f, 0.5f, 0f, 5,
            11, 11, 2, false);

        public static readonly PxSkillRecipeSpec SJianlangFeijian = new PxSkillRecipeSpec(
            "px-tech-jianlang_feijian", "溅浪·飞沫", 180, 124, 90, 102, 1.5f,
            PxMotif.Burst, 1, 1582, 0.38f, 38f, 0.6f, 0f, 8,
            128, 128, 1, false);

        public static readonly PxSkillRecipeSpec SJianlangHualuo = new PxSkillRecipeSpec(
            "px-tech-jianlang_hualuo", "溅浪·回落", 180, 124, 90, 102, 1.5f,
            PxMotif.Dash, 2, 1558, 0.35f, 30f, 0.45f, 0f, 4,
            129, 129, 2, false);

        public static readonly PxSkillRecipeSpec SJiaohenAnxia = new PxSkillRecipeSpec(
            "px-tech-jiaohen_anxia", "焦痕·摁痕", 180, 124, 90, 102, 1.8f,
            PxMotif.Mark, 3, 8939, 0.4f, 44f, 0.5f, 0f, 4,
            130, 130, 1, false);

        public static readonly PxSkillRecipeSpec SJiaohenJiuchuang = new PxSkillRecipeSpec(
            "px-tech-jiaohen_jiuchuang", "焦痕·旧创", 180, 124, 90, 102, 2.6f,
            PxMotif.Mark, 2, 8952, 0.42f, 50f, 0.55f, 0f, 5,
            131, 131, 1, false);

        public static readonly PxSkillRecipeSpec SJiaoshuiHuijuan = new PxSkillRecipeSpec(
            "px-tech-jiaoshui_huijuan", "绞水·回卷", 204, 136, 102, 112, 1.5f,
            PxMotif.Dash, 2, 5175, 0.35f, 28f, 0.4f, 0f, 4,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SJiaoshuiNingsheng = new PxSkillRecipeSpec(
            "px-tech-jiaoshui_ningsheng", "绞水·拧绳", 204, 136, 102, 112, 1.5f,
            PxMotif.Chain, 3, 5125, 0.42f, 30f, 0.4f, 0f, 6,
            68, 68, 1, false);

        public static readonly PxSkillRecipeSpec SJiaoshuiShushen = new PxSkillRecipeSpec(
            "px-tech-jiaoshui_shushen", "绞水·束身", 204, 136, 102, 112, 1.8f,
            PxMotif.Cage, 2, 5140, 0.4f, 32f, 0.45f, 0f, 7,
            67, 67, 2, false);

        public static readonly PxSkillRecipeSpec SJiaxianHuanquan = new PxSkillRecipeSpec(
            "px-tech-jiaxian_huanquan", "枷焰·火环", 204, 136, 102, 112, 1.8f,
            PxMotif.Burst, 0, 3838, 0.4f, 40f, 0.55f, 0f, 6,
            132, 132, 1, false);

        public static readonly PxSkillRecipeSpec SJiaxianManbu = new PxSkillRecipeSpec(
            "px-tech-jiaxian_manbu", "枷焰·滞步", 204, 136, 102, 112, 2.4f,
            PxMotif.Chain, 2, 3838, 0.42f, 42f, 0.5f, 0f, 6,
            133, 133, 1, false);

        public static readonly PxSkillRecipeSpec SJiaxianShousuo = new PxSkillRecipeSpec(
            "px-tech-jiaxian_shousuo", "枷焰·收枷", 204, 136, 102, 112, 2.6f,
            PxMotif.Cage, 0, 3840, 0.38f, 46f, 0.5f, 0f, 4,
            134, 134, 2, false);

        public static readonly PxSkillRecipeSpec SJiehuiHuahui = new PxSkillRecipeSpec(
            "px-tech-jiehui_huahui", "劫灰·化灰", 252, 166, 126, 138, 1.6f,
            PxMotif.Dash, 3, 1241, 0.32f, 42f, 0.5f, 0f, 5,
            135, 135, 1, false);

        public static readonly PxSkillRecipeSpec SJiehuiLiewang = new PxSkillRecipeSpec(
            "px-tech-jiehui_liewang", "劫灰·裂网", 252, 166, 126, 138, 3f,
            PxMotif.Burst, 4, 1261, 0.48f, 60f, 0.65f, 0f, 10,
            136, 136, 3, false);

        public static readonly PxSkillRecipeSpec SJiehuiLongding = new PxSkillRecipeSpec(
            "px-tech-jiehui_longding", "劫灰·笼顶", 252, 166, 126, 138, 2.4f,
            PxMotif.Cage, 1, 1281, 0.42f, 54f, 0.6f, 0f, 8,
            137, 137, 1, false);

        public static readonly PxSkillRecipeSpec SJiehuiPiaohui = new PxSkillRecipeSpec(
            "px-tech-jiehui_piaohui", "劫灰·飘灰", 252, 166, 126, 138, 1.8f,
            PxMotif.Rain, 3, 1196, 0.34f, 50f, 0.6f, 0f, 7,
            138, 138, 1, false);

        public static readonly PxSkillRecipeSpec SJieyanBaipan = new PxSkillRecipeSpec(
            "px-tech-jieyan_baipan", "劫焰·白盘", 252, 166, 126, 138, 3.2f,
            PxMotif.Corona, 0, 1443, 0.5f, 57.018f, 0.6f, 0f, 10,
            139, 139, 3, false);

        public static readonly PxSkillRecipeSpec SJieyanChanshi = new PxSkillRecipeSpec(
            "px-tech-jieyan_chanshi", "劫焰·缠时", 252, 166, 126, 138, 2.6f,
            PxMotif.Chain, 2, 1352, 0.42f, 54f, 0.55f, 0f, 7,
            140, 140, 2, false);

        public static readonly PxSkillRecipeSpec SJieyanPifeng = new PxSkillRecipeSpec(
            "px-tech-jieyan_pifeng", "劫焰·披风", 252, 166, 126, 138, 2.6f,
            PxMotif.Shield, 2, 1389, 0.38f, 50f, 0.55f, 0f, 7,
            141, 141, 2, false);

        public static readonly PxSkillRecipeSpec SJieyanShiyan = new PxSkillRecipeSpec(
            "px-tech-jieyan_shiyan", "劫焰·矢焰", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 1, 1303, 0.36f, 48f, 0.4f, 0f, 5,
            142, 142, 2, false);

        public static readonly PxSkillRecipeSpec SJieyanlinshiBaqi = new PxSkillRecipeSpec(
            "px-tech-jieyanlinshi_baqi", "劫炎临世·拔起", 252, 166, 126, 138, 1.6f,
            PxMotif.Dash, 4, 1537, 0.34f, 46f, 0.5f, 0f, 5,
            143, 143, 1, false);

        public static readonly PxSkillRecipeSpec SJieyanlinshiChendian = new PxSkillRecipeSpec(
            "px-tech-jieyanlinshi_chendian", "劫炎临世·沉点", 252, 166, 126, 138, 2.6f,
            PxMotif.Cage, 3, 1459, 0.42f, 54f, 0.6f, 0f, 7,
            144, 144, 2, false);

        public static readonly PxSkillRecipeSpec SJieyanlinshiTianlu = new PxSkillRecipeSpec(
            "px-tech-jieyanlinshi_tianlu", "劫炎临世·天炉", 252, 166, 126, 138, 3.2f,
            PxMotif.Rain, 5, 1572, 0.5f, 62f, 0.7f, 0f, 12,
            145, 145, 3, false);

        public static readonly PxSkillRecipeSpec SJieyanlinshiXishu = new PxSkillRecipeSpec(
            "px-tech-jieyanlinshi_xishu", "劫炎临世·细束", 252, 166, 126, 138, 1.6f,
            PxMotif.Beam, 0, 1405, 0.36f, 48f, 0.35f, 0f, 5,
            146, 146, 2, false);

        public static readonly PxSkillRecipeSpec SJiliuChongchu = new PxSkillRecipeSpec(
            "px-tech-jiliu_chongchu", "激流·直冲", 180, 124, 90, 102, 1.4f,
            PxMotif.Projectile, 1, 1652, 0.36f, 34f, 0.4f, 0f, 5,
            1, 1, 1, false);

        public static readonly PxSkillRecipeSpec SJiliuJieliu = new PxSkillRecipeSpec(
            "px-tech-jiliu_jieliu", "激流·借流", 180, 124, 90, 102, 1.2f,
            PxMotif.Dash, 0, 1731, 0.3f, 28f, 0.5f, 0f, 3,
            147, 147, 0, false);

        public static readonly PxSkillRecipeSpec SJinbuRuntie = new PxSkillRecipeSpec(
            "px-tech-jinbu_runtie", "浸布·润贴", 180, 124, 90, 102, 1.6f,
            PxMotif.Heal, 2, 1294, 0.45f, 30f, 0.5f, 0f, 5,
            86, 86, 2, false);

        public static readonly PxSkillRecipeSpec SJinbuTiefu = new PxSkillRecipeSpec(
            "px-tech-jinbu_tiefu", "浸布·贴缚", 180, 124, 90, 102, 1.6f,
            PxMotif.Cage, 1, 1325, 0.38f, 34f, 0.5f, 0f, 6,
            85, 85, 1, false);

        public static readonly PxSkillRecipeSpec SJingshuiDanshui = new PxSkillRecipeSpec(
            "px-tech-jingshui_danshui", "井水·弹泉", 180, 124, 90, 102, 1.4f,
            PxMotif.Projectile, 3, 5612, 0.37f, 32f, 0.42f, 0f, 4,
            69, 69, 1, false);

        public static readonly PxSkillRecipeSpec SJingshuiFujing = new PxSkillRecipeSpec(
            "px-tech-jingshui_fujing", "井水·敷井", 180, 124, 90, 102, 1.6f,
            PxMotif.Heal, 2, 5620, 0.45f, 34f, 0.5f, 0f, 5,
            148, 148, 2, false);

        public static readonly PxSkillRecipeSpec SJinranBailangre = new PxSkillRecipeSpec(
            "px-tech-jinran_bailangre", "尽燃·白热浪", 228, 150, 114, 124, 2.6f,
            PxMotif.Roar, 5, 5986, 0.42f, 60f, 0.75f, 0f, 10,
            149, 149, 2, false);

        public static readonly PxSkillRecipeSpec SJinranRanshenhuozhu = new PxSkillRecipeSpec(
            "px-tech-jinran_ranshenhuozhu", "尽燃·燃身火柱", 228, 150, 114, 124, 2.8f,
            PxMotif.Rain, 2, 5931, 0.4f, 62f, 0.5f, 0f, 9,
            145, 145, 2, false);

        public static readonly PxSkillRecipeSpec SJinranYujinzhi = new PxSkillRecipeSpec(
            "px-tech-jinran_yujinzhi", "尽燃·余烬掷", 228, 150, 114, 124, 1.8f,
            PxMotif.Projectile, 5, 5874, 0.38f, 56f, 0.6f, 0f, 8,
            150, 150, 2, false);

        public static readonly PxSkillRecipeSpec SJinranYunuchenghui = new PxSkillRecipeSpec(
            "px-tech-jinran_yunuchenghui", "尽燃·一怒成灰", 228, 150, 114, 124, 3.2f,
            PxMotif.Corona, 3, 5995, 0.48f, 50.877f, 1f, 0f, 12,
            151, 151, 3, false);

        public static readonly PxSkillRecipeSpec SJuediKuailan = new PxSkillRecipeSpec(
            "px-tech-juedi_kuailan", "决堤·溃拦", 204, 136, 102, 112, 2f,
            PxMotif.Chain, 5, 7257, 0.42f, 38f, 0.55f, 0f, 7,
            0, 0, 1, false);

        public static readonly PxSkillRecipeSpec SJuediPiheng = new PxSkillRecipeSpec(
            "px-tech-juedi_piheng", "决堤·劈横", 204, 136, 102, 112, 1.6f,
            PxMotif.Slash, 4, 7232, 0.45f, 38f, 0.55f, 0f, 5,
            30, 30, 2, false);
    }
}
