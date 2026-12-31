// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧配方规格表（第 1 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxRecipeSpecTable
    {
        public static readonly PxSkillRecipeSpec SAnjiaoBanjiao = new PxSkillRecipeSpec(
            "px-tech-anjiao_banjiao", "暗礁·绊足", 204, 136, 102, 112, 1.8f,
            PxMotif.Cage, 1, 6149, 0.42f, 32f, 0.45f, 0f, 5,
            0, 0, 2, false);

        public static readonly PxSkillRecipeSpec SAnjiaoHuanxing = new PxSkillRecipeSpec(
            "px-tech-anjiao_huanxing", "暗礁·滑行", 204, 136, 102, 112, 1.8f,
            PxMotif.BuffAura, 1, 6171, 0.45f, 34f, 0.5f, 0f, 5,
            1, 1, 2, false);

        public static readonly PxSkillRecipeSpec SAnjiaoZhanshui = new PxSkillRecipeSpec(
            "px-tech-anjiao_zhanshui", "暗礁·障水", 204, 136, 102, 112, 1.7f,
            PxMotif.Projectile, 2, 6100, 0.4f, 34f, 0.5f, 0f, 6,
            2, 2, 1, false);

        public static readonly PxSkillRecipeSpec SCanjinBuxiao = new PxSkillRecipeSpec(
            "px-tech-canjin_buxiao", "残烬·余印", 180, 124, 90, 102, 2.2f,
            PxMotif.Mark, 3, 2675, 0.4f, 34f, 0.4f, 0f, 4,
            3, 3, 2, false);

        public static readonly PxSkillRecipeSpec SCanjinZhuoyin = new PxSkillRecipeSpec(
            "px-tech-canjin_zhuoyin", "残烬·灼痕", 180, 124, 90, 102, 1.8f,
            PxMotif.Burst, 2, 2597, 0.42f, 36f, 0.5f, 0f, 5,
            4, 4, 1, false);

        public static readonly PxSkillRecipeSpec SCanyanCu = new PxSkillRecipeSpec(
            "px-tech-canyan_cu", "残焰·余扑", 180, 124, 90, 102, 2.4f,
            PxMotif.Burst, 1, 4874, 0.42f, 46f, 0.55f, 0f, 8,
            5, 5, 2, false);

        public static readonly PxSkillRecipeSpec SCanyanPu = new PxSkillRecipeSpec(
            "px-tech-canyan_pu", "残焰·扑出", 180, 124, 90, 102, 1.6f,
            PxMotif.Burst, 2, 4852, 0.38f, 44f, 0.5f, 0f, 7,
            5, 5, 2, false);

        public static readonly PxSkillRecipeSpec SChamoPaomo = new PxSkillRecipeSpec(
            "px-tech-chamo_paomo", "茶沫·浮泡", 180, 124, 90, 102, 1.6f,
            PxMotif.Shield, 2, 6922, 0.4f, 34f, 0.5f, 0f, 5,
            6, 6, 2, false);

        public static readonly PxSkillRecipeSpec SChamoPiemo = new PxSkillRecipeSpec(
            "px-tech-chamo_piemo", "茶沫·撇沫", 180, 124, 90, 102, 1.3f,
            PxMotif.Projectile, 2, 6951, 0.35f, 30f, 0.42f, 0f, 4,
            7, 7, 1, false);

        public static readonly PxSkillRecipeSpec SChangmingShouguang = new PxSkillRecipeSpec(
            "px-tech-changming_shouguang", "长明·守光", 180, 124, 90, 102, 2.6f,
            PxMotif.Field, 1, 2505, 0.34f, 48f, 0.6f, 0f, 8,
            8, 8, 2, false);

        public static readonly PxSkillRecipeSpec SChangmingYinran = new PxSkillRecipeSpec(
            "px-tech-changming_yinran", "长明·引燃", 180, 124, 90, 102, 1.7f,
            PxMotif.Projectile, 0, 2460, 0.38f, 38f, 0.45f, 0f, 5,
            9, 9, 1, false);

        public static readonly PxSkillRecipeSpec SChaoxinChengshi = new PxSkillRecipeSpec(
            "px-tech-chaoxin_chengshi", "潮信·趁势", 204, 136, 102, 112, 1.6f,
            PxMotif.Wave, 1, 5417, 0.38f, 34f, 0.5f, 0f, 6,
            10, 10, 1, false);

        public static readonly PxSkillRecipeSpec SChaoxinTinghou = new PxSkillRecipeSpec(
            "px-tech-chaoxin_tinghou", "潮信·听候", 204, 136, 102, 112, 1.6f,
            PxMotif.Mark, 1, 5307, 0.4f, 28f, 0.5f, 0f, 4,
            11, 11, 1, false);

        public static readonly PxSkillRecipeSpec SChaoxinXuxi = new PxSkillRecipeSpec(
            "px-tech-chaoxin_xuxi", "潮信·蓄息", 204, 136, 102, 112, 1.7f,
            PxMotif.Heal, 2, 5377, 0.45f, 30f, 0.5f, 0f, 5,
            12, 12, 2, false);

        public static readonly PxSkillRecipeSpec SChenzuTuocha = new PxSkillRecipeSpec(
            "px-tech-chenzu_tuocha", "沉足·拖沉", 180, 124, 90, 102, 1.3f,
            PxMotif.Wave, 1, 2790, 0.42f, 36f, 0.6f, 0f, 6,
            13, 13, 1, false);

        public static readonly PxSkillRecipeSpec SChenzuXiachen = new PxSkillRecipeSpec(
            "px-tech-chenzu_xiachen", "沉足·下陷", 180, 124, 90, 102, 2.8f,
            PxMotif.Vortex, 2, 2725, 0.36f, 44f, 0.7f, 0f, 8,
            14, 14, 2, false);

        public static readonly PxSkillRecipeSpec SChilianLezhi = new PxSkillRecipeSpec(
            "px-tech-chilian_lezhi", "赤练·勒滞", 204, 136, 102, 112, 2.2f,
            PxMotif.Mark, 5, 6618, 0.44f, 38f, 0.5f, 0f, 5,
            15, 15, 1, false);

        public static readonly PxSkillRecipeSpec SChilianRaochuan = new PxSkillRecipeSpec(
            "px-tech-chilian_raochuan", "赤练·绕缠", 204, 136, 102, 112, 2.8f,
            PxMotif.Chain, 2, 6601, 0.42f, 48f, 0.55f, 0f, 8,
            16, 16, 2, false);

        public static readonly PxSkillRecipeSpec SChilianShuaibian = new PxSkillRecipeSpec(
            "px-tech-chilian_shuaibian", "赤练·甩鞭", 204, 136, 102, 112, 1.8f,
            PxMotif.Chain, 4, 6512, 0.38f, 42f, 0.55f, 10f, 6,
            17, 17, 2, false);

        public static readonly PxSkillRecipeSpec SChimuFengmenqiang = new PxSkillRecipeSpec(
            "px-tech-chimu_fengmenqiang", "炽幕·封门墙", 228, 150, 114, 124, 2.4f,
            PxMotif.Wall, 4, 4943, 0.4f, 56f, 0.6f, 0f, 8,
            18, 18, 1, false);

        public static readonly PxSkillRecipeSpec SChimuHengyanmu = new PxSkillRecipeSpec(
            "px-tech-chimu_hengyanmu", "炽幕·横焰幕", 228, 150, 114, 124, 2.8f,
            PxMotif.Wall, 0, 4897, 0.38f, 58f, 0.6f, 0f, 10,
            19, 19, 2, false);

        public static readonly PxSkillRecipeSpec SChimuLvemu = new PxSkillRecipeSpec(
            "px-tech-chimu_lvemu", "炽幕·掠幕", 228, 150, 114, 124, 1.7f,
            PxMotif.Projectile, 3, 4801, 0.36f, 54f, 0.7f, 0f, 6,
            20, 20, 2, false);

        public static readonly PxSkillRecipeSpec SChimuZhanghuopifeng = new PxSkillRecipeSpec(
            "px-tech-chimu_zhanghuopifeng", "炽幕·障火披风", 228, 150, 114, 124, 2.4f,
            PxMotif.Shield, 2, 4987, 0.36f, 48f, 0.55f, 0f, 6,
            21, 21, 2, false);

        public static readonly PxSkillRecipeSpec SChiyanguanJiaguan = new PxSkillRecipeSpec(
            "px-tech-chiyanguan_jiaguan", "炽焰冠·加冠怒", 228, 150, 114, 124, 2.6f,
            PxMotif.BuffAura, 1, 5032, 0.4f, 52f, 0.55f, 0f, 8,
            22, 22, 2, false);

        public static readonly PxSkillRecipeSpec SChiyanguanMianguanghu = new PxSkillRecipeSpec(
            "px-tech-chiyanguan_mianguanghu", "炽焰冠·冕光护", 228, 150, 114, 124, 2.6f,
            PxMotif.Corona, 1, 5070, 0.38f, 50.877f, 0.6f, 0f, 8,
            23, 23, 2, false);

        public static readonly PxSkillRecipeSpec SChiyanguanWeiya = new PxSkillRecipeSpec(
            "px-tech-chiyanguan_weiya", "炽焰冠·威压", 228, 150, 114, 124, 2f,
            PxMotif.Mark, 1, 5059, 0.38f, 44f, 0.5f, 0f, 5,
            24, 24, 1, false);

        public static readonly PxSkillRecipeSpec SChiyanguanZhuoji = new PxSkillRecipeSpec(
            "px-tech-chiyanguan_zhuoji", "炽焰冠·灼击", 228, 150, 114, 124, 1.6f,
            PxMotif.Slash, 0, 4960, 0.36f, 46f, 0.5f, 0f, 6,
            25, 25, 1, false);

        public static readonly PxSkillRecipeSpec SChiyuChizhan = new PxSkillRecipeSpec(
            "px-tech-chiyu_chizhan", "赤羽·赤斩", 228, 150, 114, 124, 1.5f,
            PxMotif.Slash, 0, 7882, 0.34f, 48f, 0.55f, 0f, 5,
            26, 26, 2, false);

        public static readonly PxSkillRecipeSpec SChiyuLinpi = new PxSkillRecipeSpec(
            "px-tech-chiyu_linpi", "赤羽·鳞披", 228, 150, 114, 124, 3f,
            PxMotif.Shield, 1, 7999, 0.34f, 50f, 0.55f, 0f, 7,
            27, 27, 1, false);

        public static readonly PxSkillRecipeSpec SChiyuTiebei = new PxSkillRecipeSpec(
            "px-tech-chiyu_tiebei", "赤羽·贴背", 228, 150, 114, 124, 2.8f,
            PxMotif.BuffAura, 1, 7891, 0.36f, 50f, 0.55f, 0f, 7,
            28, 28, 2, false);

        public static readonly PxSkillRecipeSpec SChiyuYubian = new PxSkillRecipeSpec(
            "px-tech-chiyu_yubian", "赤羽·羽鞭", 228, 150, 114, 124, 2.3f,
            PxMotif.Chain, 4, 7882, 0.4f, 49.362f, 0.5f, 0f, 6,
            29, 29, 2, false);

        public static readonly PxSkillRecipeSpec SChuanchengChenli = new PxSkillRecipeSpec(
            "px-tech-chuancheng_chenli", "沉船·沉力", 204, 136, 102, 112, 1.8f,
            PxMotif.Burst, 2, 6947, 0.42f, 38f, 0.6f, 0f, 8,
            30, 30, 1, false);

        public static readonly PxSkillRecipeSpec SChuanchengDuiwei = new PxSkillRecipeSpec(
            "px-tech-chuancheng_duiwei", "沉船·堆尾", 204, 136, 102, 112, 1.6f,
            PxMotif.Slash, 3, 7037, 0.45f, 38f, 0.5f, 0f, 5,
            2, 2, 2, true);

        public static readonly PxSkillRecipeSpec SChuanchengTuoluo = new PxSkillRecipeSpec(
            "px-tech-chuancheng_tuoluo", "沉船·拖物", 204, 136, 102, 112, 2f,
            PxMotif.Chain, 4, 6915, 0.42f, 36f, 0.5f, 0f, 7,
            31, 31, 1, false);

        public static readonly PxSkillRecipeSpec SChuyanHuochi = new PxSkillRecipeSpec(
            "px-tech-chuyan_huochi", "初炎·火池", 252, 166, 126, 138, 2.4f,
            PxMotif.Field, 1, 1690, 0.38f, 52f, 0.6f, 0f, 7,
            32, 32, 2, false);

        public static readonly PxSkillRecipeSpec SChuyanJinguang = new PxSkillRecipeSpec(
            "px-tech-chuyan_jinguang", "初炎·金冠", 252, 166, 126, 138, 2.8f,
            PxMotif.Corona, 1, 1828, 0.48f, 54f, 0.6f, 0f, 8,
            33, 33, 2, false);

        public static readonly PxSkillRecipeSpec SChuyanSuohe = new PxSkillRecipeSpec(
            "px-tech-chuyan_suohe", "初炎·锁核", 252, 166, 126, 138, 2.2f,
            PxMotif.Mark, 2, 1761, 0.4f, 46f, 0.5f, 0f, 5,
            34, 34, 1, false);

        public static readonly PxSkillRecipeSpec SChuyanXuanzhang = new PxSkillRecipeSpec(
            "px-tech-chuyan_xuanzhang", "初炎·旋障", 252, 166, 126, 138, 2.4f,
            PxMotif.Shield, 3, 1806, 0.38f, 48f, 0.55f, 0f, 6,
            35, 35, 2, false);

        public static readonly PxSkillRecipeSpec SChuyuNuanzhao = new PxSkillRecipeSpec(
            "px-tech-chuyu_nuanzhao", "雏羽·暖罩", 228, 150, 114, 124, 2.8f,
            PxMotif.Shield, 0, 7722, 0.34f, 48f, 0.5f, 0f, 6,
            36, 36, 1, false);

        public static readonly PxSkillRecipeSpec SChuyuQibu = new PxSkillRecipeSpec(
            "px-tech-chuyu_qibu", "雏羽·轻步", 228, 150, 114, 124, 1.6f,
            PxMotif.Dash, 0, 7628, 0.32f, 42f, 0.5f, 0f, 5,
            37, 37, 1, false);

        public static readonly PxSkillRecipeSpec SChuyuRongguang = new PxSkillRecipeSpec(
            "px-tech-chuyu_rongguang", "雏羽·绒光", 228, 150, 114, 124, 2.4f,
            PxMotif.BuffAura, 0, 7674, 0.34f, 46f, 0.5f, 0f, 6,
            38, 38, 1, false);

        public static readonly PxSkillRecipeSpec SChuyuZhanyu = new PxSkillRecipeSpec(
            "px-tech-chuyu_zhanyu", "雏羽·沾羽", 228, 150, 114, 124, 1.4f,
            PxMotif.Projectile, 0, 7592, 0.34f, 40f, 0.5f, 0f, 4,
            32, 32, 1, false);

        public static readonly PxSkillRecipeSpec SCuihuoBengxing = new PxSkillRecipeSpec(
            "px-tech-cuihuo_bengxing", "淬火·迸星", 204, 136, 102, 112, 2.4f,
            PxMotif.Burst, 1, 5621, 0.42f, 42f, 0.7f, 0f, 9,
            39, 39, 2, false);

        public static readonly PxSkillRecipeSpec SCuihuoMaimu = new PxSkillRecipeSpec(
            "px-tech-cuihuo_maimu", "淬火·迷雾", 204, 136, 102, 112, 2.3f,
            PxMotif.Wall, 2, 5736, 0.44f, 42f, 0.6f, 0f, 7,
            40, 40, 1, false);

        public static readonly PxSkillRecipeSpec SCuihuoZhuangqi = new PxSkillRecipeSpec(
            "px-tech-cuihuo_zhuangqi", "淬火·撞汽", 204, 136, 102, 112, 1.6f,
            PxMotif.Burst, 0, 5664, 0.38f, 40f, 0.6f, 0f, 6,
            41, 41, 2, false);

        public static readonly PxSkillRecipeSpec SCuiyanChanyou = new PxSkillRecipeSpec(
            "px-tech-cuiyan_chanyou", "淬焰·缠游", 204, 136, 102, 112, 2.8f,
            PxMotif.Chain, 1, 5819, 0.42f, 46f, 0.55f, 0f, 7,
            42, 42, 2, false);

        public static readonly PxSkillRecipeSpec SCuiyanCuijia = new PxSkillRecipeSpec(
            "px-tech-cuiyan_cuijia", "淬焰·脆甲", 204, 136, 102, 112, 2.2f,
            PxMotif.Mark, 1, 5832, 0.42f, 38f, 0.5f, 0f, 5,
            43, 43, 1, false);

        public static readonly PxSkillRecipeSpec SCuiyanPafeng = new PxSkillRecipeSpec(
            "px-tech-cuiyan_pafeng", "淬焰·爬缝", 204, 136, 102, 112, 1.8f,
            PxMotif.Beam, 0, 5717, 0.36f, 40f, 0.4f, 0f, 5,
            44, 44, 2, false);

        public static readonly PxSkillRecipeSpec SDaohaiFanju = new PxSkillRecipeSpec(
            "px-tech-daohai_fanju", "倒海·翻举", 228, 150, 114, 124, 1.9f,
            PxMotif.Burst, 2, 1056, 0.4f, 46f, 0.7f, 0f, 7,
            45, 45, 1, false);

        public static readonly PxSkillRecipeSpec SDaohaiSiwei = new PxSkillRecipeSpec(
            "px-tech-daohai_siwei", "倒海·四围", 228, 150, 114, 124, 2f,
            PxMotif.Cage, 0, 1024, 0.42f, 42f, 0.6f, 0f, 6,
            46, 46, 1, false);

        public static readonly PxSkillRecipeSpec SDaohaiTuojia = new PxSkillRecipeSpec(
            "px-tech-daohai_tuojia", "倒海·托甲", 228, 150, 114, 124, 2f,
            PxMotif.Shield, 1, 1073, 0.45f, 40f, 0.55f, 0f, 6,
            47, 47, 2, false);

        public static readonly PxSkillRecipeSpec SDaohaiXiaodiao = new PxSkillRecipeSpec(
            "px-tech-daohai_xiaodiao", "倒海·下钓", 228, 150, 114, 124, 2.2f,
            PxMotif.Vortex, 0, 1105, 0.46f, 52f, 0.7f, 0f, 8,
            48, 48, 2, false);

        public static readonly PxSkillRecipeSpec SDenghuaJiehua = new PxSkillRecipeSpec(
            "px-tech-denghua_jiehua", "灯花·结花", 180, 124, 90, 102, 1.8f,
            PxMotif.BuffAura, 0, 7816, 0.36f, 46f, 0.5f, 0f, 5,
            49, 49, 2, false);

        public static readonly PxSkillRecipeSpec SDenghuaTiemei = new PxSkillRecipeSpec(
            "px-tech-denghua_tiemei", "灯花·贴眉", 180, 124, 90, 102, 2.6f,
            PxMotif.BuffAura, 1, 7889, 0.38f, 52f, 0.6f, 0f, 6,
            50, 50, 2, false);

        public static readonly PxSkillRecipeSpec SDengxinDianzhang = new PxSkillRecipeSpec(
            "px-tech-dengxin_dianzhang", "灯芯·点掌", 180, 124, 90, 102, 1.6f,
            PxMotif.Projectile, 1, 2375, 0.38f, 36f, 0.45f, 0f, 4,
            51, 51, 1, false);
    }
}
