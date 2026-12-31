// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 2 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SDengxinPingzhang = new PxSkillRecipeSpec(
            "px-tech-dengxin_pingzhang", "灯芯·掌灯", 180, 124, 90, 102, 2.4f,
            PxMotif.Shield, 0, 2396, 0.36f, 40f, 0.5f, 0f, 6,
            9, 9, 2, false);

        public static readonly PxSkillRecipeSpec SDengyouDi = new PxSkillRecipeSpec(
            "px-tech-dengyou_di", "灯油·滴线", 180, 124, 90, 102, 1.6f,
            PxMotif.Projectile, 1, 2315, 0.36f, 46f, 0.45f, 0f, 5,
            52, 52, 2, false);

        public static readonly PxSkillRecipeSpec SDengyouHuoxian = new PxSkillRecipeSpec(
            "px-tech-dengyou_huoxian", "灯油·走线", 180, 124, 90, 102, 2.4f,
            PxMotif.Chain, 1, 2407, 0.4f, 50f, 0.55f, 0f, 7,
            52, 52, 2, false);

        public static readonly PxSkillRecipeSpec SDieshuiLuoxia = new PxSkillRecipeSpec(
            "px-tech-dieshui_luoxia", "跌水·落下", 180, 124, 90, 102, 1.6f,
            PxMotif.Beam, 1, 1977, 0.42f, 38f, 0.35f, 0f, 4,
            53, 53, 2, false);

        public static readonly PxSkillRecipeSpec SDieshuiPengji = new PxSkillRecipeSpec(
            "px-tech-dieshui_pengji", "跌水·碰击", 180, 124, 90, 102, 1.3f,
            PxMotif.Wave, 0, 2018, 0.4f, 36f, 0.6f, 0f, 6,
            54, 54, 1, false);

        public static readonly PxSkillRecipeSpec SDieyanDiehuochi = new PxSkillRecipeSpec(
            "px-tech-dieyan_diehuochi", "叠焰·叠层火池", 228, 150, 114, 124, 2.6f,
            PxMotif.Field, 1, 4642, 0.34f, 56f, 0.55f, 0f, 8,
            55, 55, 2, false);

        public static readonly PxSkillRecipeSpec SDieyanJiaozuosuo = new PxSkillRecipeSpec(
            "px-tech-dieyan_jiaozuosuo", "叠焰·焦足锁", 228, 150, 114, 124, 2.2f,
            PxMotif.Cage, 3, 4623, 0.4f, 52f, 0.5f, 0f, 4,
            56, 56, 1, false);

        public static readonly PxSkillRecipeSpec SDieyanLvehuo = new PxSkillRecipeSpec(
            "px-tech-dieyan_lvehuo", "叠焰·掠火", 228, 150, 114, 124, 1.6f,
            PxMotif.Projectile, 1, 4586, 0.36f, 50f, 0.45f, 0f, 6,
            57, 57, 2, false);

        public static readonly PxSkillRecipeSpec SDieyanSandiefenchang = new PxSkillRecipeSpec(
            "px-tech-dieyan_sandiefenchang", "叠焰·三叠焚场", 228, 150, 114, 124, 3f,
            PxMotif.Field, 4, 4716, 0.44f, 60f, 0.6f, 0f, 10,
            58, 58, 3, false);

        public static readonly PxSkillRecipeSpec SDouyanChanshen = new PxSkillRecipeSpec(
            "px-tech-douyan_chanshen", "豆焰·缠身", 228, 150, 114, 124, 2.3f,
            PxMotif.Chain, 1, 4363, 0.42f, 38f, 0.5f, 0f, 5,
            59, 59, 1, false);

        public static readonly PxSkillRecipeSpec SDouyanTanpi = new PxSkillRecipeSpec(
            "px-tech-douyan_tanpi", "豆焰·弹皮", 228, 150, 114, 124, 1.5f,
            PxMotif.Projectile, 0, 4288, 0.36f, 34f, 0.45f, 0f, 4,
            60, 60, 1, false);

        public static readonly PxSkillRecipeSpec SDouyanZhahen = new PxSkillRecipeSpec(
            "px-tech-douyan_zhahen", "豆焰·沾痕", 228, 150, 114, 124, 2.2f,
            PxMotif.Mark, 3, 4376, 0.4f, 34f, 0.4f, 0f, 4,
            61, 61, 2, false);

        public static readonly PxSkillRecipeSpec SDouyanZheke = new PxSkillRecipeSpec(
            "px-tech-douyan_zheke", "豆焰·薄壳", 228, 150, 114, 124, 2.6f,
            PxMotif.Shield, 1, 4406, 0.36f, 40f, 0.5f, 0f, 6,
            62, 62, 2, false);

        public static readonly PxSkillRecipeSpec SDuanhuoGuanxian = new PxSkillRecipeSpec(
            "px-tech-duanhuo_guanxian", "锻火·贯线", 204, 136, 102, 112, 2.2f,
            PxMotif.Beam, 0, 5566, 0.38f, 38f, 0.4f, 0f, 5,
            63, 63, 2, false);

        public static readonly PxSkillRecipeSpec SDuanhuoShijia = new PxSkillRecipeSpec(
            "px-tech-duanhuo_shijia", "锻火·蚀甲", 204, 136, 102, 112, 1.9f,
            PxMotif.Mark, 3, 5545, 0.42f, 34f, 0.5f, 0f, 4,
            64, 64, 1, false);

        public static readonly PxSkillRecipeSpec SDuanhuoTiezhang = new PxSkillRecipeSpec(
            "px-tech-duanhuo_tiezhang", "锻火·贴掌", 204, 136, 102, 112, 1.4f,
            PxMotif.Thrust, 0, 5494, 0.36f, 36f, 0.45f, 0f, 4,
            65, 65, 2, false);

        public static readonly PxSkillRecipeSpec SDuanyaChongya = new PxSkillRecipeSpec(
            "px-tech-duanya_chongya", "断崖瀑·冲压", 204, 136, 102, 112, 1.8f,
            PxMotif.Burst, 2, 4614, 0.4f, 38f, 0.55f, 0f, 8,
            66, 66, 2, false);

        public static readonly PxSkillRecipeSpec SDuanyaPanxuan = new PxSkillRecipeSpec(
            "px-tech-duanya_panxuan", "断崖瀑·悬坠", 204, 136, 102, 112, 1.6f,
            PxMotif.Beam, 2, 4536, 0.4f, 36f, 0.35f, 0f, 5,
            67, 67, 1, false);

        public static readonly PxSkillRecipeSpec SDuanyaPiliu = new PxSkillRecipeSpec(
            "px-tech-duanya_piliu", "断崖瀑·劈流", 204, 136, 102, 112, 1.4f,
            PxMotif.Slash, 1, 4613, 0.42f, 30f, 0.4f, 0f, 4,
            68, 68, 1, false);

        public static readonly PxSkillRecipeSpec SDukouHengshui = new PxSkillRecipeSpec(
            "px-tech-dukou_hengshui", "渡口·横水", 204, 136, 102, 112, 1.7f,
            PxMotif.Wave, 1, 4250, 0.4f, 36f, 0.5f, 0f, 7,
            67, 67, 2, false);

        public static readonly PxSkillRecipeSpec SDukouJieyin = new PxSkillRecipeSpec(
            "px-tech-dukou_jieyin", "渡口·接引", 204, 136, 102, 112, 1.5f,
            PxMotif.Dash, 2, 4159, 0.35f, 30f, 0.4f, 0f, 4,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SDukouQianliu = new PxSkillRecipeSpec(
            "px-tech-dukou_qianliu", "渡口·牵流", 204, 136, 102, 112, 1.5f,
            PxMotif.Beam, 1, 4196, 0.4f, 38f, 0.35f, 0f, 5,
            10, 10, 1, false);

        public static readonly PxSkillRecipeSpec SFeipuChuiluo = new PxSkillRecipeSpec(
            "px-tech-feipu_chuiluo", "飞瀑·垂落", 204, 136, 102, 112, 1.5f,
            PxMotif.Rain, 1, 4318, 0.38f, 30f, 0.45f, 0f, 5,
            69, 69, 1, false);

        public static readonly PxSkillRecipeSpec SFeipuLianhu = new PxSkillRecipeSpec(
            "px-tech-feipu_lianhu", "飞瀑·帘护", 204, 136, 102, 112, 1.6f,
            PxMotif.Wall, 1, 4339, 0.45f, 30f, 0.5f, 0f, 5,
            11, 11, 2, false);

        public static readonly PxSkillRecipeSpec SFeipuZhawu = new PxSkillRecipeSpec(
            "px-tech-feipu_zhawu", "飞瀑·砸雾", 204, 136, 102, 112, 1.6f,
            PxMotif.Burst, 1, 4300, 0.4f, 32f, 0.55f, 0f, 6,
            68, 68, 2, false);

        public static readonly PxSkillRecipeSpec SFenglaDifeng = new PxSkillRecipeSpec(
            "px-tech-fengla_difeng", "蜂蜡·避风", 180, 124, 90, 102, 2.6f,
            PxMotif.Shield, 3, 1296, 0.38f, 43f, 0.6f, 0f, 6,
            70, 70, 1, false);

        public static readonly PxSkillRecipeSpec SFenglaRoula = new PxSkillRecipeSpec(
            "px-tech-fengla_roula", "蜂蜡·软蜡", 180, 124, 90, 102, 1.8f,
            PxMotif.Shield, 0, 1346, 0.36f, 43f, 0.5f, 0f, 5,
            71, 71, 1, false);

        public static readonly PxSkillRecipeSpec SFengyanChong = new PxSkillRecipeSpec(
            "px-tech-fengyan_chong", "烽烟·起烟", 180, 124, 90, 102, 1.6f,
            PxMotif.Burst, 1, 2870, 0.34f, 40f, 0.5f, 0f, 6,
            72, 72, 1, false);

        public static readonly PxSkillRecipeSpec SFengyanShen = new PxSkillRecipeSpec(
            "px-tech-fengyan_shen", "烽烟·直烟", 180, 124, 90, 102, 2.8f,
            PxMotif.Wall, 2, 2923, 0.4f, 48f, 0.5f, 0f, 7,
            72, 72, 1, false);

        public static readonly PxSkillRecipeSpec SFenjieDianhuo = new PxSkillRecipeSpec(
            "px-tech-fenjie_dianhuo", "焚界·点火", 252, 166, 126, 138, 1.6f,
            PxMotif.Beam, 0, 2236, 0.36f, 52f, 0.4f, 0f, 5,
            73, 73, 2, false);

        public static readonly PxSkillRecipeSpec SFenjieFengjie = new PxSkillRecipeSpec(
            "px-tech-fenjie_fengjie", "焚界·封界", 252, 166, 126, 138, 2.4f,
            PxMotif.Cage, 0, 2272, 0.4f, 56f, 0.5f, 0f, 4,
            74, 74, 2, false);

        public static readonly PxSkillRecipeSpec SFenjieShaojie = new PxSkillRecipeSpec(
            "px-tech-fenjie_shaojie", "焚界·烧界", 252, 166, 126, 138, 3.2f,
            PxMotif.Corona, 4, 2316, 0.42f, 57.018f, 1f, 0f, 12,
            75, 75, 3, false);

        public static readonly PxSkillRecipeSpec SFenjieYijie = new PxSkillRecipeSpec(
            "px-tech-fenjie_yijie", "焚界·移界", 252, 166, 126, 138, 1.6f,
            PxMotif.Dash, 3, 2280, 0.32f, 41f, 0.5f, 0f, 5,
            76, 76, 1, false);

        public static readonly PxSkillRecipeSpec SFenquanHeihuquan = new PxSkillRecipeSpec(
            "px-tech-fenquan_heihuquan", "焚圈·合围火圈", 228, 150, 114, 124, 2.8f,
            PxMotif.Field, 5, 5629, 0.38f, 60f, 0.6f, 0f, 10,
            77, 77, 2, false);

        public static readonly PxSkillRecipeSpec SFenquanQuanbifenjin = new PxSkillRecipeSpec(
            "px-tech-fenquan_quanbifenjin", "焚圈·圈闭焚尽", 228, 150, 114, 124, 3.2f,
            PxMotif.Corona, 2, 5736, 0.44f, 50.877f, 0.8f, 0f, 11,
            78, 78, 3, false);

        public static readonly PxSkillRecipeSpec SFenquanQuanmang = new PxSkillRecipeSpec(
            "px-tech-fenquan_quanmang", "焚圈·圈芒", 228, 150, 114, 124, 1.7f,
            PxMotif.Projectile, 4, 5640, 0.36f, 52f, 0.6f, 0f, 6,
            79, 79, 1, false);

        public static readonly PxSkillRecipeSpec SFenquanSuodi = new PxSkillRecipeSpec(
            "px-tech-fenquan_suodi", "焚圈·缩地", 228, 150, 114, 124, 2.4f,
            PxMotif.Cage, 0, 5691, 0.4f, 56f, 0.55f, 0f, 6,
            80, 80, 1, false);

        public static readonly PxSkillRecipeSpec SFenshiCanwen = new PxSkillRecipeSpec(
            "px-tech-fenshi_canwen", "焚世·残温护世", 252, 166, 126, 138, 2.4f,
            PxMotif.Shield, 4, 2796, 0.36f, 52f, 0.5f, 0f, 6,
            81, 81, 2, false);

        public static readonly PxSkillRecipeSpec SFenshiJinlong = new PxSkillRecipeSpec(
            "px-tech-fenshi_jinlong", "焚世·烬笼", 252, 166, 126, 138, 2.2f,
            PxMotif.Cage, 5, 2810, 0.4f, 56f, 0.5f, 0f, 4,
            82, 82, 1, false);

        public static readonly PxSkillRecipeSpec SFenshiYuhuo = new PxSkillRecipeSpec(
            "px-tech-fenshi_yuhuo", "焚世·余火", 252, 166, 126, 138, 1.8f,
            PxMotif.Projectile, 1, 2690, 0.46f, 54f, 0.45f, -4f, 6,
            83, 83, 2, false);

        public static readonly PxSkillRecipeSpec SFuhaiChenbu = new PxSkillRecipeSpec(
            "px-tech-fuhai_chenbu", "覆海·沉步", 252, 166, 126, 138, 1.2f,
            PxMotif.Dash, 3, 2795, 0.3f, 30f, 0.4f, 0f, 3,
            84, 84, 1, false);

        public static readonly PxSkillRecipeSpec SFuhaiDaokou = new PxSkillRecipeSpec(
            "px-tech-fuhai_daokou", "覆海·倒扣", 252, 166, 126, 138, 1.5f,
            PxMotif.Beam, 2, 2753, 0.38f, 38f, 0.4f, 0f, 5,
            84, 84, 1, false);

        public static readonly PxSkillRecipeSpec SFuhaiJinzu = new PxSkillRecipeSpec(
            "px-tech-fuhai_jinzu", "覆海·浸足", 252, 166, 126, 138, 1.8f,
            PxMotif.Chain, 3, 2769, 0.35f, 44f, 0.5f, 0f, 6,
            84, 84, 2, false);

        public static readonly PxSkillRecipeSpec SFuhaiYaze = new PxSkillRecipeSpec(
            "px-tech-fuhai_yaze", "覆海·压泽", 252, 166, 126, 138, 2.8f,
            PxMotif.Vortex, 3, 2848, 0.42f, 56f, 0.7f, 0f, 10,
            84, 84, 3, true);

        public static readonly PxSkillRecipeSpec SFuhaiZaichen = new PxSkillRecipeSpec(
            "px-tech-fuhai_zaichen", "覆海·载身", 252, 166, 126, 138, 2f,
            PxMotif.BuffAura, 3, 2784, 0.45f, 38f, 0.55f, 0f, 6,
            84, 84, 2, false);

        public static readonly PxSkillRecipeSpec SFupingLianfu = new PxSkillRecipeSpec(
            "px-tech-fuping_lianfu", "浮萍·联浮", 180, 124, 90, 102, 1.7f,
            PxMotif.Corona, 1, 8346, 0.36f, 36f, 0.55f, 0f, 8,
            85, 85, 1, false);

        public static readonly PxSkillRecipeSpec SFupingPiaoshen = new PxSkillRecipeSpec(
            "px-tech-fuping_piaoshen", "浮萍·漂身", 180, 124, 90, 102, 1.6f,
            PxMotif.BuffAura, 2, 8413, 0.4f, 30f, 0.5f, 0f, 5,
            86, 86, 2, false);

        public static readonly PxSkillRecipeSpec SFuyanBo = new PxSkillRecipeSpec(
            "px-tech-fuyan_bo", "符焰·圆推", 180, 124, 90, 102, 2.8f,
            PxMotif.Wave, 1, 4736, 0.42f, 53f, 0.65f, 0f, 10,
            87, 87, 2, false);

        public static readonly PxSkillRecipeSpec SFuyanTui = new PxSkillRecipeSpec(
            "px-tech-fuyan_tui", "符焰·推轮", 180, 124, 90, 102, 1.8f,
            PxMotif.Wave, 0, 4716, 0.36f, 50f, 0.6f, 0f, 9,
            87, 87, 2, false);

        public static readonly PxSkillRecipeSpec SFuzhiRan = new PxSkillRecipeSpec(
            "px-tech-fuzhi_ran", "符纸·自燃", 180, 124, 90, 102, 2.2f,
            PxMotif.Projectile, 0, 4460, 0.38f, 46f, 0.5f, 0f, 5,
            88, 88, 2, false);

        public static readonly PxSkillRecipeSpec SFuzhouHuashui = new PxSkillRecipeSpec(
            "px-tech-fuzhou_huashui", "覆舟·滑身", 204, 136, 102, 112, 1.3f,
            PxMotif.Dash, 2, 6443, 0.35f, 28f, 0.35f, 0f, 3,
            11, 11, 0, true);

        public static readonly PxSkillRecipeSpec SFuzhouQingshui = new PxSkillRecipeSpec(
            "px-tech-fuzhou_qingshui", "覆舟·呛水", 204, 136, 102, 112, 1.6f,
            PxMotif.Chain, 2, 6418, 0.4f, 30f, 0.4f, 0f, 4,
            1, 1, 1, false);

        public static readonly PxSkillRecipeSpec SFuzhouXieshan = new PxSkillRecipeSpec(
            "px-tech-fuzhou_xieshan", "覆舟·斜掀", 204, 136, 102, 112, 1.5f,
            PxMotif.Projectile, 3, 6372, 0.38f, 32f, 0.45f, 8f, 5,
            89, 89, 1, false);

        public static readonly PxSkillRecipeSpec SGuihaiChenbu = new PxSkillRecipeSpec(
            "px-tech-guihai_chenbu", "归海·沉步", 252, 166, 126, 138, 1.6f,
            PxMotif.Slash, 1, 3852, 0.42f, 34f, 0.4f, 0f, 4,
            90, 90, 1, false);

        public static readonly PxSkillRecipeSpec SGuihaiFuliu = new PxSkillRecipeSpec(
            "px-tech-guihai_fuliu", "归海·赴流", 252, 166, 126, 138, 1.7f,
            PxMotif.Projectile, 3, 3803, 0.38f, 38f, 0.5f, 0f, 6,
            91, 91, 1, false);
    }
}
