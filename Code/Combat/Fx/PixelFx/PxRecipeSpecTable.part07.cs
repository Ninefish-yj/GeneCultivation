// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 7 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SPaianZhuangAn = new PxSkillRecipeSpec(
            "px-tech-paian_zhuang_an", "拍岸·撞壁", 204, 136, 102, 112, 1.7f,
            PxMotif.Wave, 2, 5985, 0.4f, 38f, 0.55f, 0f, 6,
            0, 0, 1, false);

        public static readonly PxSkillRecipeSpec SPaojiaRuanmian = new PxSkillRecipeSpec(
            "px-tech-paojia_ruanmian", "泡甲·软胄", 180, 124, 90, 102, 1.8f,
            PxMotif.Shield, 2, 1475, 0.42f, 34f, 0.5f, 0f, 6,
            93, 93, 2, false);

        public static readonly PxSkillRecipeSpec SPaojiaShijia = new PxSkillRecipeSpec(
            "px-tech-paojia_shijia", "泡甲·浸铠", 180, 124, 90, 102, 1.7f,
            PxMotif.Cage, 1, 1449, 0.4f, 36f, 0.55f, 0f, 7,
            91, 91, 1, false);

        public static readonly PxSkillRecipeSpec SPaoyingFuzhang = new PxSkillRecipeSpec(
            "px-tech-paoying_fuzhang", "泡影·浮障", 180, 124, 90, 102, 1.4f,
            PxMotif.Burst, 2, 5795, 0.35f, 36f, 0.55f, 0f, 7,
            102, 102, 1, false);

        public static readonly PxSkillRecipeSpec SPaoyingQuanpao = new PxSkillRecipeSpec(
            "px-tech-paoying_quanpao", "泡影·圈泡", 180, 124, 90, 102, 1.7f,
            PxMotif.Shield, 1, 5759, 0.4f, 38f, 0.5f, 0f, 6,
            157, 157, 2, false);

        public static readonly PxSkillRecipeSpec SPentanSa = new PxSkillRecipeSpec(
            "px-tech-pentan_sa", "盆炭·撒炭", 180, 124, 90, 102, 1.8f,
            PxMotif.Field, 5, 2694, 0.36f, 48f, 0.6f, 0f, 9,
            220, 220, 2, false);

        public static readonly PxSkillRecipeSpec SPentanTan = new PxSkillRecipeSpec(
            "px-tech-pentan_tan", "盆炭·踏炭", 180, 124, 90, 102, 3f,
            PxMotif.Field, 0, 2824, 0.4f, 54f, 0.55f, 0f, 8,
            220, 220, 2, false);

        public static readonly PxSkillRecipeSpec SPiyanLiaojin = new PxSkillRecipeSpec(
            "px-tech-piyan_liaojin", "披炎·燎近", 204, 136, 102, 112, 2.2f,
            PxMotif.Mark, 3, 5262, 0.42f, 40f, 0.5f, 0f, 5,
            221, 221, 1, false);

        public static readonly PxSkillRecipeSpec SPiyanTiaopao = new PxSkillRecipeSpec(
            "px-tech-piyan_tiaopao", "披炎·挑袍", 204, 136, 102, 112, 1.7f,
            PxMotif.Slash, 1, 5259, 0.36f, 38f, 0.55f, 12f, 6,
            222, 222, 2, false);

        public static readonly PxSkillRecipeSpec SPiyanZhaopao = new PxSkillRecipeSpec(
            "px-tech-piyan_zhaopao", "披炎·着袍", 204, 136, 102, 112, 2.6f,
            PxMotif.BuffAura, 1, 5294, 0.4f, 52f, 0.6f, 0f, 8,
            223, 223, 2, false);

        public static readonly PxSkillRecipeSpec SPushengMenchao = new PxSkillRecipeSpec(
            "px-tech-pusheng_menchao", "瀑声·闷潮", 204, 136, 102, 112, 1.7f,
            PxMotif.Chain, 1, 4748, 0.4f, 32f, 0.45f, 0f, 7,
            67, 67, 2, false);

        public static readonly PxSkillRecipeSpec SPushengWenxi = new PxSkillRecipeSpec(
            "px-tech-pusheng_wenxi", "瀑声·稳息", 204, 136, 102, 112, 1.7f,
            PxMotif.Heal, 1, 4773, 0.45f, 30f, 0.5f, 0f, 5,
            11, 11, 2, false);

        public static readonly PxSkillRecipeSpec SPushengZhener = new PxSkillRecipeSpec(
            "px-tech-pusheng_zhener", "瀑声·震耳", 204, 136, 102, 112, 1.7f,
            PxMotif.Roar, 1, 4708, 0.4f, 38f, 0.6f, 0f, 7,
            68, 68, 1, false);

        public static readonly PxSkillRecipeSpec SQiangshuiKejian = new PxSkillRecipeSpec(
            "px-tech-qiangshui_kejian", "呛水·溅咽", 180, 124, 90, 102, 1.4f,
            PxMotif.Projectile, 2, 2600, 0.38f, 32f, 0.45f, 0f, 5,
            13, 13, 1, false);

        public static readonly PxSkillRecipeSpec SQiangshuiSaoruan = new PxSkillRecipeSpec(
            "px-tech-qiangshui_saoruan", "呛水·散力", 180, 124, 90, 102, 2.4f,
            PxMotif.Cage, 1, 2616, 0.42f, 38f, 0.6f, 0f, 6,
            91, 91, 1, false);

        public static readonly PxSkillRecipeSpec SQianwoAnzhuai = new PxSkillRecipeSpec(
            "px-tech-qianwo_anzhuai", "潜涡·暗拽", 204, 136, 102, 112, 1.6f,
            PxMotif.Vortex, 2, 4957, 0.38f, 30f, 0.45f, 0f, 6,
            192, 192, 1, false);

        public static readonly PxSkillRecipeSpec SQianwoCangshen = new PxSkillRecipeSpec(
            "px-tech-qianwo_cangshen", "潜涡·藏身", 204, 136, 102, 112, 1.6f,
            PxMotif.BuffAura, 1, 5023, 0.45f, 28f, 0.5f, 0f, 5,
            12, 12, 2, false);

        public static readonly PxSkillRecipeSpec SQianwoXianzu = new PxSkillRecipeSpec(
            "px-tech-qianwo_xianzu", "潜涡·陷足", 204, 136, 102, 112, 1.7f,
            PxMotif.Cage, 1, 4985, 0.4f, 30f, 0.45f, 0f, 6,
            66, 66, 2, false);

        public static readonly PxSkillRecipeSpec SQianxiHuanxi = new PxSkillRecipeSpec(
            "px-tech-qianxi_huanxi", "浅溪·浣息", 180, 124, 90, 102, 1.6f,
            PxMotif.Heal, 2, 7469, 0.45f, 30f, 0.5f, 0f, 5,
            147, 147, 2, false);

        public static readonly PxSkillRecipeSpec SQianxiLiuchong = new PxSkillRecipeSpec(
            "px-tech-qianxi_liuchong", "浅溪·流冲", 180, 124, 90, 102, 1.4f,
            PxMotif.Projectile, 1, 7469, 0.35f, 32f, 0.4f, 0f, 5,
            99, 99, 1, false);

        public static readonly PxSkillRecipeSpec SQinghaiChengbi = new PxSkillRecipeSpec(
            "px-tech-qinghai_chengbi", "倾海·撑壁", 228, 150, 114, 124, 2.1f,
            PxMotif.Wall, 0, 1363, 0.45f, 42f, 0.5f, 0f, 6,
            224, 224, 2, false);

        public static readonly PxSkillRecipeSpec SQinghaiGuanzu = new PxSkillRecipeSpec(
            "px-tech-qinghai_guanzu", "倾海·灌足", 228, 150, 114, 124, 2f,
            PxMotif.Chain, 0, 1358, 0.42f, 42f, 0.6f, 0f, 7,
            225, 225, 1, false);

        public static readonly PxSkillRecipeSpec SQinghaiQingluo = new PxSkillRecipeSpec(
            "px-tech-qinghai_qingluo", "倾海·倾落", 228, 150, 114, 124, 2.4f,
            PxMotif.Burst, 0, 1391, 0.48f, 60f, 0.9f, 0f, 10,
            226, 226, 3, false);

        public static readonly PxSkillRecipeSpec SQinghaiXielin = new PxSkillRecipeSpec(
            "px-tech-qinghai_xielin", "倾海·泻淋", 228, 150, 114, 124, 2f,
            PxMotif.Rain, 0, 1246, 0.38f, 50f, 0.85f, 0f, 10,
            84, 84, 1, false);

        public static readonly PxSkillRecipeSpec SQingpenJiaozhui = new PxSkillRecipeSpec(
            "px-tech-qingpen_jiaozhui", "倾盆·浇落", 204, 136, 102, 112, 1.9f,
            PxMotif.Rain, 1, 6529, 0.38f, 40f, 0.6f, 0f, 9,
            1, 1, 1, false);

        public static readonly PxSkillRecipeSpec SQingpenLianzhu = new PxSkillRecipeSpec(
            "px-tech-qingpen_lianzhu", "倾盆·连珠", 204, 136, 102, 112, 1.8f,
            PxMotif.Chain, 3, 6526, 0.4f, 34f, 0.5f, 0f, 6,
            89, 89, 1, false);

        public static readonly PxSkillRecipeSpec SQingpenShanmu = new PxSkillRecipeSpec(
            "px-tech-qingpen_shanmu", "倾盆·伞幕", 204, 136, 102, 112, 1.8f,
            PxMotif.BuffAura, 2, 6631, 0.45f, 34f, 0.55f, 0f, 6,
            11, 11, 2, false);

        public static readonly PxSkillRecipeSpec SQingyanSong = new PxSkillRecipeSpec(
            "px-tech-qingyan_song", "轻烟·送烟", 180, 124, 90, 102, 1.5f,
            PxMotif.Chain, 1, 3251, 0.34f, 44f, 0.5f, 0f, 5,
            227, 227, 1, false);

        public static readonly PxSkillRecipeSpec SQingyanXunmian = new PxSkillRecipeSpec(
            "px-tech-qingyan_xunmian", "轻烟·熏面", 180, 124, 90, 102, 2.4f,
            PxMotif.Mark, 4, 3349, 0.38f, 42f, 0.45f, 0f, 5,
            227, 227, 1, false);

        public static readonly PxSkillRecipeSpec SRandianBaomang = new PxSkillRecipeSpec(
            "px-tech-randian_baomang", "燃点·爆芒", 228, 150, 114, 124, 1.5f,
            PxMotif.Projectile, 2, 5281, 0.36f, 44f, 0.4f, 0f, 5,
            127, 127, 2, false);

        public static readonly PxSkillRecipeSpec SRandianJingzhuo = new PxSkillRecipeSpec(
            "px-tech-randian_jingzhuo", "燃点·惊灼", 228, 150, 114, 124, 1.8f,
            PxMotif.Roar, 0, 5274, 0.34f, 48f, 0.7f, 0f, 7,
            228, 228, 1, false);

        public static readonly PxSkillRecipeSpec SRandianJizhao = new PxSkillRecipeSpec(
            "px-tech-randian_jizhao", "燃点·即着", 228, 150, 114, 124, 2.2f,
            PxMotif.Burst, 1, 5238, 0.38f, 48f, 0.7f, 0f, 8,
            229, 229, 2, false);

        public static readonly PxSkillRecipeSpec SRandianMandianbao = new PxSkillRecipeSpec(
            "px-tech-randian_mandianbao", "燃点·满点爆", 228, 150, 114, 124, 2.8f,
            PxMotif.Burst, 3, 5340, 0.44f, 52f, 0.75f, 0f, 10,
            230, 230, 3, false);

        public static readonly PxSkillRecipeSpec SRanfuCengliao = new PxSkillRecipeSpec(
            "px-tech-ranfu_cengliao", "燃肤·蹭燎", 204, 136, 102, 112, 1.6f,
            PxMotif.Slash, 0, 5986, 0.36f, 40f, 0.55f, 0f, 6,
            63, 63, 2, false);

        public static readonly PxSkillRecipeSpec SRanfuLiujiao = new PxSkillRecipeSpec(
            "px-tech-ranfu_liujiao", "燃肤·留焦", 204, 136, 102, 112, 2.1f,
            PxMotif.Mark, 4, 6066, 0.42f, 36f, 0.5f, 0f, 5,
            231, 231, 1, false);

        public static readonly PxSkillRecipeSpec SRanfuShenyou = new PxSkillRecipeSpec(
            "px-tech-ranfu_shenyou", "燃肤·渗油", 204, 136, 102, 112, 2.4f,
            PxMotif.Burst, 2, 6092, 0.42f, 40f, 0.6f, 0f, 8,
            232, 232, 2, false);

        public static readonly PxSkillRecipeSpec SRanfuTie = new PxSkillRecipeSpec(
            "px-tech-ranfu_tie", "燃符·贴襟", 180, 124, 90, 102, 2.6f,
            PxMotif.Mark, 2, 4660, 0.4f, 48f, 0.45f, 0f, 6,
            233, 233, 2, false);

        public static readonly PxSkillRecipeSpec SRanfuZhui = new PxSkillRecipeSpec(
            "px-tech-ranfu_zhui", "燃符·追迹", 180, 124, 90, 102, 1.6f,
            PxMotif.Projectile, 2, 4531, 0.36f, 46f, 0.45f, 0f, 5,
            233, 233, 2, false);

        public static readonly PxSkillRecipeSpec SRanguBizhi = new PxSkillRecipeSpec(
            "px-tech-rangu_bizhi", "燃骨·逼指", 204, 136, 102, 112, 1.7f,
            PxMotif.Thrust, 1, 6153, 0.38f, 40f, 0.5f, 0f, 5,
            234, 234, 2, false);

        public static readonly PxSkillRecipeSpec SRanguSuanruan = new PxSkillRecipeSpec(
            "px-tech-rangu_suanruan", "燃骨·酸软", 204, 136, 102, 112, 2.2f,
            PxMotif.Mark, 2, 6229, 0.42f, 38f, 0.5f, 0f, 5,
            235, 235, 1, false);

        public static readonly PxSkillRecipeSpec SRanguZuanfeng = new PxSkillRecipeSpec(
            "px-tech-rangu_zuanfeng", "燃骨·钻缝", 204, 136, 102, 112, 2.8f,
            PxMotif.Chain, 2, 6191, 0.42f, 46f, 0.55f, 0f, 7,
            39, 39, 2, false);

        public static readonly PxSkillRecipeSpec SRanquBitui = new PxSkillRecipeSpec(
            "px-tech-ranqu_bitui", "燃躯·逼退", 204, 136, 102, 112, 2.5f,
            PxMotif.Wave, 4, 6341, 0.44f, 52f, 0.7f, 0f, 9,
            236, 236, 1, false);

        public static readonly PxSkillRecipeSpec SRanquJuanfeng = new PxSkillRecipeSpec(
            "px-tech-ranqu_juanfeng", "燃躯·卷风", 204, 136, 102, 112, 1.9f,
            PxMotif.Wave, 0, 6271, 0.38f, 50f, 0.65f, 0f, 8,
            237, 237, 2, false);

        public static readonly PxSkillRecipeSpec SRanquTatu = new PxSkillRecipeSpec(
            "px-tech-ranqu_tatu", "燃躯·踏土", 204, 136, 102, 112, 3f,
            PxMotif.Field, 1, 6333, 0.44f, 56f, 0.6f, 0f, 10,
            238, 238, 2, false);

        public static readonly PxSkillRecipeSpec SRaoshiMoshun = new PxSkillRecipeSpec(
            "px-tech-raoshi_moshun", "绕石·磨棱", 180, 124, 90, 102, 1.8f,
            PxMotif.Shield, 2, 7604, 0.42f, 34f, 0.5f, 0f, 6,
            99, 99, 2, false);

        public static readonly PxSkillRecipeSpec SRaoshiRaoquan = new PxSkillRecipeSpec(
            "px-tech-raoshi_raoquan", "绕石·绕圈", 180, 124, 90, 102, 1.6f,
            PxMotif.Chain, 1, 7546, 0.38f, 36f, 0.55f, 0f, 6,
            47, 47, 1, false);

        public static readonly PxSkillRecipeSpec SRehuiMentang = new PxSkillRecipeSpec(
            "px-tech-rehui_mentang", "热灰·闷烫", 180, 124, 90, 102, 2.6f,
            PxMotif.Field, 1, 1224, 0.34f, 47f, 0.6f, 0f, 8,
            239, 239, 1, false);

        public static readonly PxSkillRecipeSpec SRehuiYanghui = new PxSkillRecipeSpec(
            "px-tech-rehui_yanghui", "热灰·扬灰", 180, 124, 90, 102, 1.6f,
            PxMotif.Wave, 0, 1174, 0.34f, 50f, 0.6f, 0f, 7,
            240, 240, 1, false);

        public static readonly PxSkillRecipeSpec SRongdiChenjia = new PxSkillRecipeSpec(
            "px-tech-rongdi_chenjia", "熔滴·沉甲", 204, 136, 102, 112, 2.2f,
            PxMotif.Mark, 2, 3223, 0.4f, 34f, 0.4f, 0f, 5,
            241, 241, 2, false);

        public static readonly PxSkillRecipeSpec SRongdiRuanjia = new PxSkillRecipeSpec(
            "px-tech-rongdi_ruanjia", "熔滴·蚀甲", 204, 136, 102, 112, 2.4f,
            PxMotif.Chain, 2, 3199, 0.42f, 40f, 0.5f, 0f, 6,
            242, 242, 1, false);

        public static readonly PxSkillRecipeSpec SRongheDiechang = new PxSkillRecipeSpec(
            "px-tech-ronghe_diechang", "熔河·叠场", 204, 136, 102, 112, 2.8f,
            PxMotif.Field, 4, 3421, 0.34f, 54f, 0.65f, 0f, 9,
            243, 243, 2, false);

        public static readonly PxSkillRecipeSpec SRongheTangkai = new PxSkillRecipeSpec(
            "px-tech-ronghe_tangkai", "熔河·淌开", 204, 136, 102, 112, 2f,
            PxMotif.Wave, 2, 3378, 0.38f, 48f, 0.6f, 0f, 8,
            244, 244, 1, false);

        public static readonly PxSkillRecipeSpec SRongheXuanwo = new PxSkillRecipeSpec(
            "px-tech-ronghe_xuanwo", "熔河·陷涡", 204, 136, 102, 112, 2.6f,
            PxMotif.Vortex, 3, 3489, 0.42f, 46f, 0.6f, 0f, 7,
            245, 245, 1, false);

        public static readonly PxSkillRecipeSpec SShanlanManwu = new PxSkillRecipeSpec(
            "px-tech-shanlan_manwu", "山岚·漫雾", 180, 124, 90, 102, 1.6f,
            PxMotif.Burst, 1, 8500, 0.35f, 36f, 0.6f, 0f, 7,
            215, 215, 1, false);

        public static readonly PxSkillRecipeSpec SShanlanYanshen = new PxSkillRecipeSpec(
            "px-tech-shanlan_yanshen", "山岚·掩形", 180, 124, 90, 102, 1.6f,
            PxMotif.BuffAura, 2, 8541, 0.42f, 30f, 0.55f, 0f, 5,
            246, 246, 2, false);
    }
}
