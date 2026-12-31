// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 9 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec STianliuGuanxia = new PxSkillRecipeSpec(
            "px-tech-tianliu_guanxia", "天流·贯下", 228, 150, 114, 124, 2f,
            PxMotif.Beam, 1, 1919, 0.4f, 48f, 0.5f, 0f, 6,
            273, 273, 1, false);

        public static readonly PxSkillRecipeSpec STianliuHaohuan = new PxSkillRecipeSpec(
            "px-tech-tianliu_haohuan", "天流·浩涣", 228, 150, 114, 124, 2.4f,
            PxMotif.Corona, 0, 2084, 0.47f, 50.88f, 0.85f, 0f, 10,
            259, 259, 3, false);

        public static readonly PxSkillRecipeSpec STianliuLiusi = new PxSkillRecipeSpec(
            "px-tech-tianliu_liusi", "天流·流丝", 228, 150, 114, 124, 2f,
            PxMotif.Chain, 2, 1964, 0.42f, 42f, 0.55f, 0f, 7,
            274, 274, 1, false);

        public static readonly PxSkillRecipeSpec STianlujiangshiFenglu = new PxSkillRecipeSpec(
            "px-tech-tianlujiangshi_fenglu", "天炉降世·封路", 252, 166, 126, 138, 2.6f,
            PxMotif.Cage, 1, 7011, 0.4f, 60f, 0.6f, 0f, 6,
            275, 275, 1, false);

        public static readonly PxSkillRecipeSpec STianlujiangshiLuoguang = new PxSkillRecipeSpec(
            "px-tech-tianlujiangshi_luoguang", "天炉降世·炉光", 252, 166, 126, 138, 1.8f,
            PxMotif.Projectile, 5, 6970, 0.4f, 50f, 0.5f, 0f, 6,
            276, 276, 2, false);

        public static readonly PxSkillRecipeSpec STianlujiangshiShuangceng = new PxSkillRecipeSpec(
            "px-tech-tianlujiangshi_shuangceng", "天炉降世·双层", 252, 166, 126, 138, 3f,
            PxMotif.Shield, 4, 7016, 0.36f, 54f, 0.5f, 0f, 6,
            270, 270, 2, false);

        public static readonly PxSkillRecipeSpec STianpuChuanliu = new PxSkillRecipeSpec(
            "px-tech-tianpu_chuanliu", "天瀑·穿流", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 4, 3002, 0.3f, 30f, 0.4f, 0f, 3,
            277, 277, 1, false);

        public static readonly PxSkillRecipeSpec STianpuDingzu = new PxSkillRecipeSpec(
            "px-tech-tianpu_dingzu", "天瀑·钉足", 252, 166, 126, 138, 1.8f,
            PxMotif.Cage, 1, 2900, 0.35f, 44f, 0.5f, 0f, 6,
            277, 277, 2, false);

        public static readonly PxSkillRecipeSpec STianpuLianmo = new PxSkillRecipeSpec(
            "px-tech-tianpu_lianmo", "天瀑·帘膜", 252, 166, 126, 138, 2f,
            PxMotif.Shield, 4, 2900, 0.45f, 38f, 0.55f, 0f, 6,
            277, 277, 2, false);

        public static readonly PxSkillRecipeSpec STianpuSuiyong = new PxSkillRecipeSpec(
            "px-tech-tianpu_suiyong", "天瀑·碎涌", 252, 166, 126, 138, 2.8f,
            PxMotif.Burst, 2, 3036, 0.42f, 56f, 0.7f, 0f, 10,
            277, 277, 3, true);

        public static readonly PxSkillRecipeSpec STianpuZailuo = new PxSkillRecipeSpec(
            "px-tech-tianpu_zailuo", "天瀑·栽落", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 4, 2871, 0.38f, 38f, 0.45f, 0f, 5,
            277, 277, 1, false);

        public static readonly PxSkillRecipeSpec STianyuanChenxian = new PxSkillRecipeSpec(
            "px-tech-tianyuan_chenxian", "天渊·沉线", 252, 166, 126, 138, 1.5f,
            PxMotif.Projectile, 1, 2069, 0.38f, 34f, 0.45f, 0f, 5,
            2, 2, 1, false);

        public static readonly PxSkillRecipeSpec STianyuanHuaying = new PxSkillRecipeSpec(
            "px-tech-tianyuan_huaying", "天渊·滑影", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 1, 2144, 0.3f, 30f, 0.4f, 0f, 3,
            2, 2, 1, false);

        public static readonly PxSkillRecipeSpec STianyuanXuanmo = new PxSkillRecipeSpec(
            "px-tech-tianyuan_xuanmo", "天渊·玄膜", 252, 166, 126, 138, 2f,
            PxMotif.Shield, 1, 2135, 0.45f, 36f, 0.55f, 0f, 6,
            2, 2, 2, false);

        public static readonly PxSkillRecipeSpec STianyuanYading = new PxSkillRecipeSpec(
            "px-tech-tianyuan_yading", "天渊·压顶", 252, 166, 126, 138, 2.6f,
            PxMotif.Vortex, 1, 2234, 0.42f, 52f, 0.7f, 0f, 9,
            2, 2, 3, true);

        public static readonly PxSkillRecipeSpec STianyuanZhuibu = new PxSkillRecipeSpec(
            "px-tech-tianyuan_zhuibu", "天渊·坠步", 252, 166, 126, 138, 1.8f,
            PxMotif.Cage, 1, 2137, 0.35f, 40f, 0.5f, 0f, 6,
            2, 2, 2, false);

        public static readonly PxSkillRecipeSpec STuntianHekou = new PxSkillRecipeSpec(
            "px-tech-tuntian_hekou", "吞天·合口", 228, 150, 114, 124, 2f,
            PxMotif.Wave, 1, 1182, 0.4f, 54f, 0.8f, 0f, 8,
            277, 277, 1, false);

        public static readonly PxSkillRecipeSpec STuntianJuanjin = new PxSkillRecipeSpec(
            "px-tech-tuntian_juanjin", "吞天·卷尽", 228, 150, 114, 124, 2.3f,
            PxMotif.Vortex, 1, 1255, 0.47f, 56f, 0.75f, 0f, 9,
            278, 278, 3, false);

        public static readonly PxSkillRecipeSpec STuntianShendu = new PxSkillRecipeSpec(
            "px-tech-tuntian_shendu", "吞天·遁流", 228, 150, 114, 124, 1.5f,
            PxMotif.Dash, 1, 1225, 0.36f, 36f, 0.45f, 0f, 5,
            279, 279, 1, false);

        public static readonly PxSkillRecipeSpec STuntianYamen = new PxSkillRecipeSpec(
            "px-tech-tuntian_yamen", "吞天·压门", 228, 150, 114, 124, 2f,
            PxMotif.Cage, 1, 1146, 0.43f, 44f, 0.6f, 0f, 7,
            84, 84, 2, false);

        public static readonly PxSkillRecipeSpec SWanchuanChuanfeng = new PxSkillRecipeSpec(
            "px-tech-wanchuan_chuanfeng", "万川·穿缝", 252, 166, 126, 138, 1.8f,
            PxMotif.Chain, 1, 3698, 0.38f, 38f, 0.5f, 0f, 5,
            47, 47, 1, false);

        public static readonly PxSkillRecipeSpec SWanchuanFenlv = new PxSkillRecipeSpec(
            "px-tech-wanchuan_fenlv", "万川·分缕", 252, 166, 126, 138, 1.6f,
            PxMotif.Projectile, 2, 3614, 0.36f, 36f, 0.6f, 0f, 7,
            85, 85, 1, false);

        public static readonly PxSkillRecipeSpec SWanchuanGuicha = new PxSkillRecipeSpec(
            "px-tech-wanchuan_guicha", "万川·归汊", 252, 166, 126, 138, 2.2f,
            PxMotif.Summon, 2, 3814, 0.38f, 44f, 0.6f, 0f, 8,
            280, 280, 2, false);

        public static readonly PxSkillRecipeSpec SWanchuanHuizu = new PxSkillRecipeSpec(
            "px-tech-wanchuan_huizu", "万川·汇足", 252, 166, 126, 138, 1.5f,
            PxMotif.Thrust, 1, 3744, 0.4f, 32f, 0.4f, 0f, 4,
            152, 152, 1, false);

        public static readonly PxSkillRecipeSpec SWanchuanRaoshen = new PxSkillRecipeSpec(
            "px-tech-wanchuan_raoshen", "万川·绕身", 252, 166, 126, 138, 1.6f,
            PxMotif.Wave, 1, 3703, 0.35f, 38f, 0.55f, 0f, 6,
            147, 147, 1, false);

        public static readonly PxSkillRecipeSpec SWangchuanChuanhu = new PxSkillRecipeSpec(
            "px-tech-wangchuan_chuanhu", "忘川·川护", 252, 166, 126, 138, 2f,
            PxMotif.BuffAura, 5, 3332, 0.45f, 38f, 0.55f, 0f, 6,
            281, 281, 2, false);

        public static readonly PxSkillRecipeSpec SWangchuanSanyi = new PxSkillRecipeSpec(
            "px-tech-wangchuan_sanyi", "忘川·散忆", 252, 166, 126, 138, 2.8f,
            PxMotif.Wave, 3, 3363, 0.42f, 56f, 0.7f, 0f, 10,
            281, 281, 3, true);

        public static readonly PxSkillRecipeSpec SWangchuanSuiliu = new PxSkillRecipeSpec(
            "px-tech-wangchuan_suiliu", "忘川·随流", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 5, 3395, 0.3f, 30f, 0.4f, 0f, 3,
            281, 281, 1, false);

        public static readonly PxSkillRecipeSpec SWangchuanWuman = new PxSkillRecipeSpec(
            "px-tech-wangchuan_wuman", "忘川·雾漫", 252, 166, 126, 138, 1.5f,
            PxMotif.Beam, 4, 3243, 0.38f, 38f, 0.4f, 0f, 5,
            281, 281, 1, false);

        public static readonly PxSkillRecipeSpec SWangchuanXinian = new PxSkillRecipeSpec(
            "px-tech-wangchuan_xinian", "忘川·洗念", 252, 166, 126, 138, 1.8f,
            PxMotif.Chain, 5, 3290, 0.35f, 44f, 0.5f, 0f, 6,
            281, 281, 2, false);

        public static readonly PxSkillRecipeSpec SWanxiangliuBaizhuang = new PxSkillRecipeSpec(
            "px-tech-wanxiangliu_baizhuang", "万象流·百状", 252, 166, 126, 138, 2.6f,
            PxMotif.Roar, 1, 4337, 0.4f, 52f, 0.65f, 0f, 10,
            252, 252, 2, false);

        public static readonly PxSkillRecipeSpec SWanxiangliuDieqiang = new PxSkillRecipeSpec(
            "px-tech-wanxiangliu_dieqiang", "万象流·叠墙", 252, 166, 126, 138, 2.4f,
            PxMotif.Wall, 1, 4246, 0.4f, 46f, 0.55f, 0f, 8,
            272, 272, 2, false);

        public static readonly PxSkillRecipeSpec SWanxiangliuFuren = new PxSkillRecipeSpec(
            "px-tech-wanxiangliu_furen", "万象流·赋刃", 252, 166, 126, 138, 1.7f,
            PxMotif.Slash, 2, 4197, 0.42f, 36f, 0.45f, 0f, 5,
            282, 282, 2, false);

        public static readonly PxSkillRecipeSpec SWanxiangliuHuanshen = new PxSkillRecipeSpec(
            "px-tech-wanxiangliu_huanshen", "万象流·幻形", 252, 166, 126, 138, 1.5f,
            PxMotif.Dash, 3, 4237, 0.32f, 32f, 0.4f, 0f, 5,
            283, 283, 1, false);

        public static readonly PxSkillRecipeSpec SWanxiangliuSuosuo = new PxSkillRecipeSpec(
            "px-tech-wanxiangliu_suosuo", "万象流·缠索", 252, 166, 126, 138, 2.2f,
            PxMotif.Chain, 3, 4211, 0.4f, 42f, 0.5f, 0f, 7,
            274, 274, 1, false);

        public static readonly PxSkillRecipeSpec SWanyanChanxing = new PxSkillRecipeSpec(
            "px-tech-wanyan_chanxing", "万炎·缠星", 252, 166, 126, 138, 2.4f,
            PxMotif.Chain, 2, 2559, 0.4f, 54f, 0.5f, 0f, 8,
            284, 284, 1, false);

        public static readonly PxSkillRecipeSpec SWanyanGuiyu = new PxSkillRecipeSpec(
            "px-tech-wanyan_guiyu", "万炎·归雨", 252, 166, 126, 138, 2.8f,
            PxMotif.Rain, 4, 2554, 0.38f, 60f, 0.7f, 0f, 12,
            285, 285, 2, false);

        public static readonly PxSkillRecipeSpec SWanyanGuizong = new PxSkillRecipeSpec(
            "px-tech-wanyan_guizong", "万炎·归宗", 252, 166, 126, 138, 3.2f,
            PxMotif.Rain, 1, 2656, 0.42f, 62f, 0.9f, 0f, 14,
            286, 286, 3, false);

        public static readonly PxSkillRecipeSpec SWanyanHuanwei = new PxSkillRecipeSpec(
            "px-tech-wanyan_huanwei", "万炎·换位", 252, 166, 126, 138, 1.6f,
            PxMotif.Dash, 0, 2623, 0.32f, 48f, 0.5f, 0f, 5,
            287, 287, 1, false);

        public static readonly PxSkillRecipeSpec SWanyanSanxing = new PxSkillRecipeSpec(
            "px-tech-wanyan_sanxing", "万炎·散星", 252, 166, 126, 138, 1.6f,
            PxMotif.Projectile, 3, 2427, 0.36f, 52f, 0.6f, 0f, 7,
            288, 288, 2, false);

        public static readonly PxSkillRecipeSpec SWoyanMushi = new PxSkillRecipeSpec(
            "px-tech-woyan_mushi", "涡眼·目识", 204, 136, 102, 112, 1.7f,
            PxMotif.Mark, 1, 7519, 0.45f, 30f, 0.4f, 0f, 4,
            31, 31, 2, false);

        public static readonly PxSkillRecipeSpec SWoyanXiandiao = new PxSkillRecipeSpec(
            "px-tech-woyan_xiandiao", "涡眼·吸边", 204, 136, 102, 112, 2.1f,
            PxMotif.Vortex, 4, 7455, 0.45f, 34f, 0.5f, 0f, 7,
            30, 30, 2, false);

        public static readonly PxSkillRecipeSpec SWoyanZhuanjiao = new PxSkillRecipeSpec(
            "px-tech-woyan_zhuanjiao", "涡眼·转搅", 204, 136, 102, 112, 2f,
            PxMotif.Vortex, 3, 7477, 0.42f, 36f, 0.55f, 0f, 8,
            103, 103, 1, false);

        public static readonly PxSkillRecipeSpec SWujinhaiDielang = new PxSkillRecipeSpec(
            "px-tech-wujinhai_dielang", "无尽海·叠浪", 252, 166, 126, 138, 2.6f,
            PxMotif.Wave, 4, 4645, 0.38f, 56f, 0.65f, 0f, 12,
            289, 289, 3, false);

        public static readonly PxSkillRecipeSpec SWujinhaiFushen = new PxSkillRecipeSpec(
            "px-tech-wujinhai_fushen", "无尽海·浮身", 252, 166, 126, 138, 2.7f,
            PxMotif.Shield, 4, 4766, 0.42f, 48f, 0.6f, 0f, 10,
            290, 290, 3, false);

        public static readonly PxSkillRecipeSpec SWujinhaiLiantian = new PxSkillRecipeSpec(
            "px-tech-wujinhai_liantian", "无尽海·连天", 252, 166, 126, 138, 3f,
            PxMotif.Rain, 1, 4833, 0.38f, 64f, 0.7f, 0f, 16,
            260, 260, 3, true);

        public static readonly PxSkillRecipeSpec SWujinhaiWuya = new PxSkillRecipeSpec(
            "px-tech-wujinhai_wuya", "无尽海·无涯", 252, 166, 126, 138, 2f,
            PxMotif.Slash, 3, 4727, 0.42f, 44f, 0.45f, 0f, 8,
            216, 216, 2, false);

        public static readonly PxSkillRecipeSpec SWujinhaiYanmai = new PxSkillRecipeSpec(
            "px-tech-wujinhai_yanmai", "无尽海·延脉", 252, 166, 126, 138, 2.8f,
            PxMotif.Chain, 4, 4763, 0.38f, 50f, 0.55f, 0f, 10,
            291, 291, 2, false);

        public static readonly PxSkillRecipeSpec SWushaMisha = new PxSkillRecipeSpec(
            "px-tech-wusha_misha", "雾纱·迷纱", 180, 124, 90, 102, 1.6f,
            PxMotif.Wave, 1, 6591, 0.36f, 38f, 0.5f, 0f, 5,
            102, 102, 1, false);

        public static readonly PxSkillRecipeSpec SWushaPisha = new PxSkillRecipeSpec(
            "px-tech-wusha_pisha", "雾纱·披纱", 180, 124, 90, 102, 1.8f,
            PxMotif.BuffAura, 2, 6506, 0.38f, 40f, 0.55f, 0f, 6,
            157, 157, 2, false);

        public static readonly PxSkillRecipeSpec SWuyinFuying = new PxSkillRecipeSpec(
            "px-tech-wuyin_fuying", "雾隐·伏影", 180, 124, 90, 102, 1.8f,
            PxMotif.Shield, 2, 8685, 0.42f, 32f, 0.5f, 0f, 6,
            215, 215, 2, false);

        public static readonly PxSkillRecipeSpec SWuyinWubu = new PxSkillRecipeSpec(
            "px-tech-wuyin_wubu", "雾隐·移步", 180, 124, 90, 102, 1.5f,
            PxMotif.Dash, 1, 8630, 0.34f, 34f, 0.45f, 0f, 5,
            93, 93, 1, false);

        public static readonly PxSkillRecipeSpec SWuzhangLongzhao = new PxSkillRecipeSpec(
            "px-tech-wuzhang_longzhao", "雾障·笼罩", 180, 124, 90, 102, 2.6f,
            PxMotif.BuffAura, 0, 3283, 0.45f, 36f, 0.55f, 0f, 6,
            215, 215, 2, false);

        public static readonly PxSkillRecipeSpec SWuzhangMihui = new PxSkillRecipeSpec(
            "px-tech-wuzhang_mihui", "雾障·迷昧", 180, 124, 90, 102, 2.6f,
            PxMotif.Corona, 0, 3300, 0.34f, 41.23f, 0.7f, 0f, 8,
            246, 246, 1, false);

        public static readonly PxSkillRecipeSpec SXiangtouAnyan = new PxSkillRecipeSpec(
            "px-tech-xiangtou_anyan", "香头·暗按", 180, 124, 90, 102, 1.8f,
            PxMotif.Mark, 3, 8217, 0.4f, 44f, 0.5f, 0f, 4,
            292, 292, 1, false);
    }
}
