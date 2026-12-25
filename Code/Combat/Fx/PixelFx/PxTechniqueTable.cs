using System;
using System.Collections.Generic;

// 性能与移植说明：本文件只放技巧演出的序列表与纯判定，不引 UnityEngine，便于单元测试直接跑。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>演出锚点：一次技巧释放里各层贴在哪个位置。</summary>
    public enum PxAnchor
    {
        /// <summary>施法者自身脚下（起手/铺场）。</summary>
        Self = 0,
        /// <summary>落点（命中处）。</summary>
        Target = 1,
        /// <summary>施法者手位（起手聚气、贴手残火）。</summary>
        Hand = 2,
        /// <summary>落点地面（余韵留痕）。</summary>
        Ground = 3
    }

    /// <summary>一层演出：一个已移植特效 + 相对施法帧的延时 + 缩放/色相/透明度。</summary>
    public struct PxLayerSpec
    {
        public readonly string Fx;
        public readonly float T;
        public readonly float Scale;
        public readonly float Hue;
        public readonly float Alpha;
        public readonly PxAnchor Anchor;
        public readonly bool Main;

        public PxLayerSpec(string pFx, float pT, float pScale, float pHue, float pAlpha, PxAnchor pAnchor, bool pMain)
        {
            Fx = pFx;
            T = pT;
            Scale = pScale;
            Hue = pHue;
            Alpha = pAlpha;
            Anchor = pAnchor;
            Main = pMain;
        }
    }

    /// <summary>
    /// 技巧演出表：主键是技巧 id（TechniqueDef.Id，与运行时 ctx.Entry.Id 一致）。
    /// 每条技巧只有一层自绘特效（px-tech-&lt;suffix&gt;），四拍节奏（起手/主体/命中定帧/余韵）
    /// 已经画在该特效类内部，所以这里不再拼装多层库内特效。
    /// 锚点口径：自身增益/身法（Boon/Mobility）贴施法者；贴地铺场（Field/Wave/Dot/Terrain）贴落点地面；
    /// 其余（斩击/穿刺/投射/连线/咒蚀）贴落点。改数据先改 verification/ability/tech_roster.json 再同步这里。
    /// </summary>
    public static class PxTechniqueTable
    {
        private static readonly Dictionary<string, PxLayerSpec[]> Table =
            new Dictionary<string, PxLayerSpec[]>(56, StringComparer.Ordinal)
        {
            // ── 引火 ──
            { "tq_furan", new[] { new PxLayerSpec("px-tech-furan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liaoren", new[] { new PxLayerSpec("px-tech-liaoren", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liushi", new[] { new PxLayerSpec("px-tech-liushi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tuihuo", new[] { new PxLayerSpec("px-tech-tuihuo", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yinran", new[] { new PxLayerSpec("px-tech-yinran", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yuwen", new[] { new PxLayerSpec("px-tech-yuwen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huozhong", new[] { new PxLayerSpec("px-tech-huozhong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_wenyang", new[] { new PxLayerSpec("px-tech-wenyang", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_liuwen", new[] { new PxLayerSpec("px-tech-liuwen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 薪火 ──
            { "tq_yanghuo", new[] { new PxLayerSpec("px-tech-yanghuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tianxin", new[] { new PxLayerSpec("px-tech-tianxin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_shouxin", new[] { new PxLayerSpec("px-tech-shouxin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yaxin", new[] { new PxLayerSpec("px-tech-yaxin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhuohuan", new[] { new PxLayerSpec("px-tech-zhuohuan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_chouxin", new[] { new PxLayerSpec("px-tech-chouxin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xuxin", new[] { new PxLayerSpec("px-tech-xuxin", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 焚风 ──
            { "tq_fenfeng", new[] { new PxLayerSpec("px-tech-fenfeng", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fengren", new[] { new PxLayerSpec("px-tech-fengren", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fengyin", new[] { new PxLayerSpec("px-tech-fengyin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fengkou", new[] { new PxLayerSpec("px-tech-fengkou", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huibu", new[] { new PxLayerSpec("px-tech-huibu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fenglie", new[] { new PxLayerSpec("px-tech-fenglie", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_nifeng", new[] { new PxLayerSpec("px-tech-nifeng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_jiaofeng", new[] { new PxLayerSpec("px-tech-jiaofeng", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 熔骨 ──
            { "tq_ronggu", new[] { new PxLayerSpec("px-tech-ronggu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_cuigu", new[] { new PxLayerSpec("px-tech-cuigu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_hengsao", new[] { new PxLayerSpec("px-tech-hengsao", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_tieshui", new[] { new PxLayerSpec("px-tech-tieshui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xiaogu", new[] { new PxLayerSpec("px-tech-xiaogu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_rongku", new[] { new PxLayerSpec("px-tech-rongku", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 燎原 ──
            { "tq_liaoyuan", new[] { new PxLayerSpec("px-tech-liaoyuan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_bohuo", new[] { new PxLayerSpec("px-tech-bohuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanshao", new[] { new PxLayerSpec("px-tech-yanshao", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_shaohuang", new[] { new PxLayerSpec("px-tech-shaohuang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yehuo", new[] { new PxLayerSpec("px-tech-yehuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yuanhuo", new[] { new PxLayerSpec("px-tech-yuanhuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 心火 ──
            { "tq_xinhuo", new[] { new PxLayerSpec("px-tech-xinhuo", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_xinyan", new[] { new PxLayerSpec("px-tech-xinyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xuefei", new[] { new PxLayerSpec("px-tech-xuefei", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_pingxin", new[] { new PxLayerSpec("px-tech-pingxin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fennian", new[] { new PxLayerSpec("px-tech-fennian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xinlu", new[] { new PxLayerSpec("px-tech-xinlu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 焚天 ──
            { "tq_fentian", new[] { new PxLayerSpec("px-tech-fentian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huozhao", new[] { new PxLayerSpec("px-tech-huozhao", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_rizhuo", new[] { new PxLayerSpec("px-tech-rizhuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yunfen", new[] { new PxLayerSpec("px-tech-yunfen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tianfen", new[] { new PxLayerSpec("px-tech-tianfen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 余烬不熄 ──
            { "tq_yujin", new[] { new PxLayerSpec("px-tech-yujin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_maihui", new[] { new PxLayerSpec("px-tech-maihui", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_bohui", new[] { new PxLayerSpec("px-tech-bohui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_shijin", new[] { new PxLayerSpec("px-tech-shijin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_buxi", new[] { new PxLayerSpec("px-tech-buxi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 涅槃 ──
            { "tq_niepan", new[] { new PxLayerSpec("px-tech-niepan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huisheng", new[] { new PxLayerSpec("px-tech-huisheng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fenshen", new[] { new PxLayerSpec("px-tech-fenshen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_guiwei", new[] { new PxLayerSpec("px-tech-guiwei", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // <<GEN_EXTRA_START>> 其余 126 条超能技巧（gen_tech_126.py 生成，勿手改）
            // ── 其余 126 条超能（gen_tech_126.py） ──
            // ── fire_lampwick ──
            { "tq_dengxin_dianzhang", new[] { new PxLayerSpec("px-tech-dengxin_dianzhang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_dengxin_pingzhang", new[] { new PxLayerSpec("px-tech-dengxin_pingzhang", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_changming_yinran", new[] { new PxLayerSpec("px-tech-changming_yinran", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_changming_shouguang", new[] { new PxLayerSpec("px-tech-changming_shouguang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── fire_ash ──
            { "tq_canjin_zhuoyin", new[] { new PxLayerSpec("px-tech-canjin_zhuoyin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_canjin_buxiao", new[] { new PxLayerSpec("px-tech-canjin_buxiao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── fire_flint ──
            { "tq_suishi_jianxing", new[] { new PxLayerSpec("px-tech-suishi_jianxing", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_suishi_zuansheng", new[] { new PxLayerSpec("px-tech-suishi_zuansheng", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yinxin_chuandao", new[] { new PxLayerSpec("px-tech-yinxin_chuandao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yinxin_lianchuan", new[] { new PxLayerSpec("px-tech-yinxin_lianchuan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_liaoxin_huolu", new[] { new PxLayerSpec("px-tech-liaoxin_huolu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liaoxin_caiwang", new[] { new PxLayerSpec("px-tech-liaoxin_caiwang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── fire_molten ──
            { "tq_rongdi_tanzhuo", new[] { new PxLayerSpec("px-tech-rongdi_tanzhuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_rongdi_chenjia", new[] { new PxLayerSpec("px-tech-rongdi_chenjia", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_rongdi_ruanjia", new[] { new PxLayerSpec("px-tech-rongdi_ruanjia", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liuhuo_xixian", new[] { new PxLayerSpec("px-tech-liuhuo_xixian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liuhuo_songjian", new[] { new PxLayerSpec("px-tech-liuhuo_songjian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liuhuo_cuirou", new[] { new PxLayerSpec("px-tech-liuhuo_cuirou", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_ronghe_tangkai", new[] { new PxLayerSpec("px-tech-ronghe_tangkai", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_ronghe_diechang", new[] { new PxLayerSpec("px-tech-ronghe_diechang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_ronghe_xuanwo", new[] { new PxLayerSpec("px-tech-ronghe_xuanwo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_xiaogu_shuanshu", new[] { new PxLayerSpec("px-tech-xiaogu_shuanshu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xiaogu_guanchuan", new[] { new PxLayerSpec("px-tech-xiaogu_guanchuan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xiaogu_cuijia", new[] { new PxLayerSpec("px-tech-xiaogu_cuijia", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── fire_hell ──
            { "tq_yuhuo_yaqi", new[] { new PxLayerSpec("px-tech-yuhuo_yaqi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yuhuo_danduan", new[] { new PxLayerSpec("px-tech-yuhuo_danduan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yuhuo_zhenshe", new[] { new PxLayerSpec("px-tech-yuhuo_zhenshe", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jiaxian_huanquan", new[] { new PxLayerSpec("px-tech-jiaxian_huanquan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jiaxian_shousuo", new[] { new PxLayerSpec("px-tech-jiaxian_shousuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_jiaxian_manbu", new[] { new PxLayerSpec("px-tech-jiaxian_manbu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlao_humu", new[] { new PxLayerSpec("px-tech-yanlao_humu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlao_hewei", new[] { new PxLayerSpec("px-tech-yanlao_hewei", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanlao_suolian", new[] { new PxLayerSpec("px-tech-yanlao_suolian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yumen_kailang", new[] { new PxLayerSpec("px-tech-yumen_kailang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yumen_repu", new[] { new PxLayerSpec("px-tech-yumen_repu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yumen_zhenshe", new[] { new PxLayerSpec("px-tech-yumen_zhenshe", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanyu_daoguan", new[] { new PxLayerSpec("px-tech-yanyu_daoguan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanyu_zhongyun", new[] { new PxLayerSpec("px-tech-yanyu_zhongyun", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanyu_soulong", new[] { new PxLayerSpec("px-tech-yanyu_soulong", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── fire_blaze ──
            { "tq_douyan_tanpi", new[] { new PxLayerSpec("px-tech-douyan_tanpi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_douyan_zhahen", new[] { new PxLayerSpec("px-tech-douyan_zhahen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_douyan_chanshen", new[] { new PxLayerSpec("px-tech-douyan_chanshen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_douyan_zheke", new[] { new PxLayerSpec("px-tech-douyan_zheke", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_youyan_raoxing", new[] { new PxLayerSpec("px-tech-youyan_raoxing", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_youyan_gundao", new[] { new PxLayerSpec("px-tech-youyan_gundao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_youyan_chanrao", new[] { new PxLayerSpec("px-tech-youyan_chanrao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_youyan_huishen", new[] { new PxLayerSpec("px-tech-youyan_huishen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_dieyan_lvehuo", new[] { new PxLayerSpec("px-tech-dieyan_lvehuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_dieyan_diehuochi", new[] { new PxLayerSpec("px-tech-dieyan_diehuochi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_dieyan_jiaozuosuo", new[] { new PxLayerSpec("px-tech-dieyan_jiaozuosuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_dieyan_sandiefenchang", new[] { new PxLayerSpec("px-tech-dieyan_sandiefenchang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_xuanyan_xuanren", new[] { new PxLayerSpec("px-tech-xuanyan_xuanren", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xuanyan_woxin", new[] { new PxLayerSpec("px-tech-xuanyan_woxin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xuanyan_juanchan", new[] { new PxLayerSpec("px-tech-xuanyan_juanchan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xuanyan_zhuanshenbu", new[] { new PxLayerSpec("px-tech-xuanyan_zhuanshenbu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chimu_lvemu", new[] { new PxLayerSpec("px-tech-chimu_lvemu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chimu_hengyanmu", new[] { new PxLayerSpec("px-tech-chimu_hengyanmu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_chimu_fengmenqiang", new[] { new PxLayerSpec("px-tech-chimu_fengmenqiang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_chimu_zhanghuopifeng", new[] { new PxLayerSpec("px-tech-chimu_zhanghuopifeng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chiyanguan_zhuoji", new[] { new PxLayerSpec("px-tech-chiyanguan_zhuoji", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chiyanguan_jiaguan", new[] { new PxLayerSpec("px-tech-chiyanguan_jiaguan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chiyanguan_weiya", new[] { new PxLayerSpec("px-tech-chiyanguan_weiya", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chiyanguan_mianguanghu", new[] { new PxLayerSpec("px-tech-chiyanguan_mianguanghu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── fire_pyre ──
            { "tq_huozhong_tanhui", new[] { new PxLayerSpec("px-tech-huozhong_tanhui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huozhong_maihuifuran", new[] { new PxLayerSpec("px-tech-huozhong_maihuifuran", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huozhong_yinrong", new[] { new PxLayerSpec("px-tech-huozhong_yinrong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huozhong_liaanyidian", new[] { new PxLayerSpec("px-tech-huozhong_liaanyidian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_randian_baomang", new[] { new PxLayerSpec("px-tech-randian_baomang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_randian_jizhao", new[] { new PxLayerSpec("px-tech-randian_jizhao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_randian_jingzhuo", new[] { new PxLayerSpec("px-tech-randian_jingzhuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_randian_mandianbao", new[] { new PxLayerSpec("px-tech-randian_mandianbao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huituran_tuihuo", new[] { new PxLayerSpec("px-tech-huituran_tuihuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huituran_fanshaolu", new[] { new PxLayerSpec("px-tech-huituran_fanshaolu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huituran_ceishen", new[] { new PxLayerSpec("px-tech-huituran_ceishen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huituran_qianhoujiashao", new[] { new PxLayerSpec("px-tech-huituran_qianhoujiashao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlun_fusao", new[] { new PxLayerSpec("px-tech-yanlun_fusao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlun_nianhuolun", new[] { new PxLayerSpec("px-tech-yanlun_nianhuolun", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlun_juanfu", new[] { new PxLayerSpec("px-tech-yanlun_juanfu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlun_qiannian", new[] { new PxLayerSpec("px-tech-yanlun_qiannian", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fenquan_quanmang", new[] { new PxLayerSpec("px-tech-fenquan_quanmang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fenquan_heihuquan", new[] { new PxLayerSpec("px-tech-fenquan_heihuquan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fenquan_suodi", new[] { new PxLayerSpec("px-tech-fenquan_suodi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fenquan_quanbifenjin", new[] { new PxLayerSpec("px-tech-fenquan_quanbifenjin", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_lunyan_lunren", new[] { new PxLayerSpec("px-tech-lunyan_lunren", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_lunyan_huanneizhuan", new[] { new PxLayerSpec("px-tech-lunyan_huanneizhuan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_lunyan_jiao", new[] { new PxLayerSpec("px-tech-lunyan_jiao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_lunyan_neiwai_tongchi", new[] { new PxLayerSpec("px-tech-lunyan_neiwai_tongchi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jinran_yujinzhi", new[] { new PxLayerSpec("px-tech-jinran_yujinzhi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jinran_ranshenhuozhu", new[] { new PxLayerSpec("px-tech-jinran_ranshenhuozhu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_jinran_bailangre", new[] { new PxLayerSpec("px-tech-jinran_bailangre", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jinran_yunuchenghui", new[] { new PxLayerSpec("px-tech-jinran_yunuchenghui", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── fire_crucible ──
            { "tq_luxing_xingzhao", new[] { new PxLayerSpec("px-tech-luxing_xingzhao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luxing_jiafeng", new[] { new PxLayerSpec("px-tech-luxing_jiafeng", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luxing_chanshi", new[] { new PxLayerSpec("px-tech-luxing_chanshi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luxing_canying", new[] { new PxLayerSpec("px-tech-luxing_canying", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_luxing_jinbao", new[] { new PxLayerSpec("px-tech-luxing_jinbao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_lubi_tuibi", new[] { new PxLayerSpec("px-tech-lubi_tuibi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_lubi_hongbi", new[] { new PxLayerSpec("px-tech-lubi_hongbi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_lubi_jialu", new[] { new PxLayerSpec("px-tech-lubi_jialu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_lubi_linjia", new[] { new PxLayerSpec("px-tech-lubi_linjia", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_lubi_hewei", new[] { new PxLayerSpec("px-tech-lubi_hewei", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_luhou_xisu", new[] { new PxLayerSpec("px-tech-luhou_xisu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luhou_jianpen", new[] { new PxLayerSpec("px-tech-luhou_jianpen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luhou_xili", new[] { new PxLayerSpec("px-tech-luhou_xili", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luhou_shanxian", new[] { new PxLayerSpec("px-tech-luhou_shanxian", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_luhou_hongliu", new[] { new PxLayerSpec("px-tech-luhou_hongliu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luchao_yuebo", new[] { new PxLayerSpec("px-tech-luchao_yuebo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luchao_sanyong", new[] { new PxLayerSpec("px-tech-luchao_sanyong", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_luchao_zhoushui", new[] { new PxLayerSpec("px-tech-luchao_zhoushui", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_luchao_pifeng", new[] { new PxLayerSpec("px-tech-luchao_pifeng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_luchao_julang", new[] { new PxLayerSpec("px-tech-luchao_julang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_luxin_xinzhan", new[] { new PxLayerSpec("px-tech-luxin_xinzhan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luxin_anlu", new[] { new PxLayerSpec("px-tech-luxin_anlu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_luxin_zhendong", new[] { new PxLayerSpec("px-tech-luxin_zhendong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luxin_xuanhuan", new[] { new PxLayerSpec("px-tech-luxin_xuanhuan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_luxin_liepan", new[] { new PxLayerSpec("px-tech-luxin_liepan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_luming_diming", new[] { new PxLayerSpec("px-tech-luming_diming", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luming_zhongming", new[] { new PxLayerSpec("px-tech-luming_zhongming", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luming_duanli", new[] { new PxLayerSpec("px-tech-luming_duanli", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_luming_xinmai", new[] { new PxLayerSpec("px-tech-luming_xinmai", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_luming_zhendi", new[] { new PxLayerSpec("px-tech-luming_zhendi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_luqing_cengre", new[] { new PxLayerSpec("px-tech-luqing_cengre", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luqing_xiefu", new[] { new PxLayerSpec("px-tech-luqing_xiefu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_luqing_suolian", new[] { new PxLayerSpec("px-tech-luqing_suolian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luqing_xiebu", new[] { new PxLayerSpec("px-tech-luqing_xiebu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_luqing_daoguan", new[] { new PxLayerSpec("px-tech-luqing_daoguan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tianlujiangshi_luoguang", new[] { new PxLayerSpec("px-tech-tianlujiangshi_luoguang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tianlujiangshi_koujie", new[] { new PxLayerSpec("px-tech-tianlujiangshi_koujie", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tianlujiangshi_fenglu", new[] { new PxLayerSpec("px-tech-tianlujiangshi_fenglu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tianlujiangshi_shuangceng", new[] { new PxLayerSpec("px-tech-tianlujiangshi_shuangceng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_tianlujiangshi_weiwei", new[] { new PxLayerSpec("px-tech-tianlujiangshi_weiwei", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── f_f_b_cook ──
            { "tq_zaohuo_dianhong", new[] { new PxLayerSpec("px-tech-zaohuo_dianhong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zaohuo_wennuan", new[] { new PxLayerSpec("px-tech-zaohuo_wennuan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── f_f_b_candle ──
            { "tq_zhulei_danlei", new[] { new PxLayerSpec("px-tech-zhulei_danlei", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhulei_zhanjiao", new[] { new PxLayerSpec("px-tech-zhulei_zhanjiao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── f_f_b_charstar ──
            { "tq_tanxing_douxing", new[] { new PxLayerSpec("px-tech-tanxing_douxing", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tanxing_xinghuo", new[] { new PxLayerSpec("px-tech-tanxing_xinghuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── f_f_b_flint ──
            { "tq_huolian_yicuo", new[] { new PxLayerSpec("px-tech-huolian_yicuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huolian_refeng", new[] { new PxLayerSpec("px-tech-huolian_refeng", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── f_f_b_pine ──
            { "tq_songming_juzhao", new[] { new PxLayerSpec("px-tech-songming_juzhao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_songming_sanzhao", new[] { new PxLayerSpec("px-tech-songming_sanzhao", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── f_f_b_paper ──
            { "tq_zhijin_yanghui", new[] { new PxLayerSpec("px-tech-zhijin_yanghui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhijin_miyan", new[] { new PxLayerSpec("px-tech-zhijin_miyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── f_f_b_lampbloom ──
            { "tq_denghua_jiehua", new[] { new PxLayerSpec("px-tech-denghua_jiehua", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_denghua_tiemei", new[] { new PxLayerSpec("px-tech-denghua_tiemei", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── f_f_b_stove ──
            { "tq_nuanlu_tiebi", new[] { new PxLayerSpec("px-tech-nuanlu_tiebi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_nuanlu_lubi", new[] { new PxLayerSpec("px-tech-nuanlu_lubi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── f_f_b_tinder ──
            { "tq_huozhe_kaiyan", new[] { new PxLayerSpec("px-tech-huozhe_kaiyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huozhe_danchui", new[] { new PxLayerSpec("px-tech-huozhe_danchui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── f_f_b_incense ──
            { "tq_xiangtou_anyan", new[] { new PxLayerSpec("px-tech-xiangtou_anyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xiangtou_toudong", new[] { new PxLayerSpec("px-tech-xiangtou_toudong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── f_f_b_slag ──
            { "tq_luzha_sazha", new[] { new PxLayerSpec("px-tech-luzha_sazha", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luzha_tuobu", new[] { new PxLayerSpec("px-tech-luzha_tuobu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── f_f_b_charcloth ──
            { "tq_huorong_tierou", new[] { new PxLayerSpec("px-tech-huorong_tierou", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huorong_cuixue", new[] { new PxLayerSpec("px-tech-huorong_cuixue", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── f_f_b_splinter ──
            { "tq_xinxie_zuanxing", new[] { new PxLayerSpec("px-tech-xinxie_zuanxing", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xinxie_zhashen", new[] { new PxLayerSpec("px-tech-xinxie_zhashen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── f_f_b_coal ──
            { "tq_yanmei_heiyan", new[] { new PxLayerSpec("px-tech-yanmei_heiyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanmei_qiangren", new[] { new PxLayerSpec("px-tech-yanmei_qiangren", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── f_f_b_scorch ──
            { "tq_jiaohen_anxia", new[] { new PxLayerSpec("px-tech-jiaohen_anxia", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jiaohen_jiuchuang", new[] { new PxLayerSpec("px-tech-jiaohen_jiuchuang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── f_f_b_spark ──
            { "tq_xinghuo_cuocuan", new[] { new PxLayerSpec("px-tech-xinghuo_cuocuan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xinghuo_luoduo", new[] { new PxLayerSpec("px-tech-xinghuo_luoduo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── f_f_b_hotash ──
            { "tq_rehui_yanghui", new[] { new PxLayerSpec("px-tech-rehui_yanghui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_rehui_mentang", new[] { new PxLayerSpec("px-tech-rehui_mentang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── e_e_bee ──
            { "tq_fengla_roula", new[] { new PxLayerSpec("px-tech-fengla_roula", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fengla_difeng", new[] { new PxLayerSpec("px-tech-fengla_difeng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_laju_litu", new[] { new PxLayerSpec("px-tech-laju_litu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_laju_wengxin", new[] { new PxLayerSpec("px-tech-laju_wengxin", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── e_coal ──
            { "tq_maitan_yincang", new[] { new PxLayerSpec("px-tech-maitan_yincang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_maitan_tangjiao", new[] { new PxLayerSpec("px-tech-maitan_tangjiao", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_mentan_mengai", new[] { new PxLayerSpec("px-tech-mentan_mengai", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_mentan_relang", new[] { new PxLayerSpec("px-tech-mentan_relang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── e_e_kindle ──
            { "tq_huoyin_tanlian", new[] { new PxLayerSpec("px-tech-huoyin_tanlian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huoyin_sandian", new[] { new PxLayerSpec("px-tech-huoyin_sandian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yinzhi_zhifei", new[] { new PxLayerSpec("px-tech-yinzhi_zhifei", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yinzhi_lianpian", new[] { new PxLayerSpec("px-tech-yinzhi_lianpian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── e_e_stove ──
            { "tq_zaoxin_taohong", new[] { new PxLayerSpec("px-tech-zaoxin_taohong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zaoxin_paichu", new[] { new PxLayerSpec("px-tech-zaoxin_paichu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhaotang_tangmen", new[] { new PxLayerSpec("px-tech-zhaotang_tangmen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_zhaotang_huoshe", new[] { new PxLayerSpec("px-tech-zhaotang_huoshe", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── e_e_oil ──
            { "tq_dengyou_di", new[] { new PxLayerSpec("px-tech-dengyou_di", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_dengyou_huoxian", new[] { new PxLayerSpec("px-tech-dengyou_huoxian", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_youdeng_boyan", new[] { new PxLayerSpec("px-tech-youdeng_boyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_youdeng_tianyan", new[] { new PxLayerSpec("px-tech-youdeng_tianyan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── e_e_brazier ──
            { "tq_huopen_pen", new[] { new PxLayerSpec("px-tech-huopen_pen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huopen_wei", new[] { new PxLayerSpec("px-tech-huopen_wei", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_pentan_sa", new[] { new PxLayerSpec("px-tech-pentan_sa", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_pentan_tan", new[] { new PxLayerSpec("px-tech-pentan_tan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── e_e_beacon ──
            { "tq_fengyan_chong", new[] { new PxLayerSpec("px-tech-fengyan_chong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fengyan_shen", new[] { new PxLayerSpec("px-tech-fengyan_shen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_langyan_juan", new[] { new PxLayerSpec("px-tech-langyan_juan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_langyan_man", new[] { new PxLayerSpec("px-tech-langyan_man", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── e_e_residual ──
            { "tq_yuwen_long", new[] { new PxLayerSpec("px-tech-yuwen_long", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yuwen_anshang", new[] { new PxLayerSpec("px-tech-yuwen_anshang", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            // ── d_smoke ──
            { "tq_qingyan_song", new[] { new PxLayerSpec("px-tech-qingyan_song", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_qingyan_xunmian", new[] { new PxLayerSpec("px-tech-qingyan_xunmian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanmu_pu", new[] { new PxLayerSpec("px-tech-yanmu_pu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanmu_zhang", new[] { new PxLayerSpec("px-tech-yanmu_zhang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanluo_qian", new[] { new PxLayerSpec("px-tech-yanluo_qian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanluo_shou", new[] { new PxLayerSpec("px-tech-yanluo_shou", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── d_firefly ──
            { "tq_yinghuo_dian", new[] { new PxLayerSpec("px-tech-yinghuo_dian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yinghuo_zuanxi", new[] { new PxLayerSpec("px-tech-yinghuo_zuanxi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huoying_san", new[] { new PxLayerSpec("px-tech-huoying_san", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huoying_rao", new[] { new PxLayerSpec("px-tech-huoying_rao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huoyu_luo", new[] { new PxLayerSpec("px-tech-huoyu_luo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huoyu_pang", new[] { new PxLayerSpec("px-tech-huoyu_pang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── d_char ──
            { "tq_tanhuo_an", new[] { new PxLayerSpec("px-tech-tanhuo_an", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tanhuo_lao", new[] { new PxLayerSpec("px-tech-tanhuo_lao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tanhong_ba", new[] { new PxLayerSpec("px-tech-tanhong_ba", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tanhong_huan", new[] { new PxLayerSpec("px-tech-tanhong_huan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tanbao_cai", new[] { new PxLayerSpec("px-tech-tanbao_cai", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tanbao_shen", new[] { new PxLayerSpec("px-tech-tanbao_shen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── d_talisman ──
            { "tq_fuzhi_fei", new[] { new PxLayerSpec("px-tech-fuzhi_fei", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fuzhi_ran", new[] { new PxLayerSpec("px-tech-fuzhi_ran", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_ranfu_zhui", new[] { new PxLayerSpec("px-tech-ranfu_zhui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_ranfu_tie", new[] { new PxLayerSpec("px-tech-ranfu_tie", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fuyan_tui", new[] { new PxLayerSpec("px-tech-fuyan_tui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fuyan_bo", new[] { new PxLayerSpec("px-tech-fuyan_bo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── d_remnant ──
            { "tq_canyan_pu", new[] { new PxLayerSpec("px-tech-canyan_pu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_canyan_cu", new[] { new PxLayerSpec("px-tech-canyan_cu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── c_weave ──
            { "tq_huoyi_mo", new[] { new PxLayerSpec("px-tech-huoyi_mo", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huoyi_pi", new[] { new PxLayerSpec("px-tech-huoyi_pi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huoyi_liao", new[] { new PxLayerSpec("px-tech-huoyi_liao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhiyan_zhi", new[] { new PxLayerSpec("px-tech-zhiyan_zhi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_zhiyan_cheng", new[] { new PxLayerSpec("px-tech-zhiyan_cheng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_zhiyan_jin", new[] { new PxLayerSpec("px-tech-zhiyan_jin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_piyan_tiaopao", new[] { new PxLayerSpec("px-tech-piyan_tiaopao", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_piyan_zhaopao", new[] { new PxLayerSpec("px-tech-piyan_zhaopao", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_piyan_liaojin", new[] { new PxLayerSpec("px-tech-piyan_liaojin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huohuanyi_saojin", new[] { new PxLayerSpec("px-tech-huohuanyi_saojin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huohuanyi_guoshen", new[] { new PxLayerSpec("px-tech-huohuanyi_guoshen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huohuanyi_zhuojin", new[] { new PxLayerSpec("px-tech-huohuanyi_zhuojin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── c_forge ──
            { "tq_duanhuo_tiezhang", new[] { new PxLayerSpec("px-tech-duanhuo_tiezhang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_duanhuo_guanxian", new[] { new PxLayerSpec("px-tech-duanhuo_guanxian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_duanhuo_shijia", new[] { new PxLayerSpec("px-tech-duanhuo_shijia", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_cuihuo_zhuangqi", new[] { new PxLayerSpec("px-tech-cuihuo_zhuangqi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_cuihuo_bengxing", new[] { new PxLayerSpec("px-tech-cuihuo_bengxing", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_cuihuo_maimu", new[] { new PxLayerSpec("px-tech-cuihuo_maimu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_cuiyan_pafeng", new[] { new PxLayerSpec("px-tech-cuiyan_pafeng", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_cuiyan_chanyou", new[] { new PxLayerSpec("px-tech-cuiyan_chanyou", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_cuiyan_cuijia", new[] { new PxLayerSpec("px-tech-cuiyan_cuijia", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhutieyan_menchui", new[] { new PxLayerSpec("px-tech-zhutieyan_menchui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhutieyan_guanliu", new[] { new PxLayerSpec("px-tech-zhutieyan_guanliu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhutieyan_dingshen", new[] { new PxLayerSpec("px-tech-zhutieyan_dingshen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── c_skin ──
            { "tq_ranfu_cengliao", new[] { new PxLayerSpec("px-tech-ranfu_cengliao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_ranfu_shenyou", new[] { new PxLayerSpec("px-tech-ranfu_shenyou", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_ranfu_liujiao", new[] { new PxLayerSpec("px-tech-ranfu_liujiao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_rangu_bizhi", new[] { new PxLayerSpec("px-tech-rangu_bizhi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_rangu_zuanfeng", new[] { new PxLayerSpec("px-tech-rangu_zuanfeng", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_rangu_suanruan", new[] { new PxLayerSpec("px-tech-rangu_suanruan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_ranqu_juanfeng", new[] { new PxLayerSpec("px-tech-ranqu_juanfeng", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_ranqu_tatu", new[] { new PxLayerSpec("px-tech-ranqu_tatu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_ranqu_bitui", new[] { new PxLayerSpec("px-tech-ranqu_bitui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── b_serpent ──
            { "tq_huoshe_cuanyao", new[] { new PxLayerSpec("px-tech-huoshe_cuanyao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huoshe_youwen", new[] { new PxLayerSpec("px-tech-huoshe_youwen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huoshe_chanban", new[] { new PxLayerSpec("px-tech-huoshe_chanban", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chilian_shuaibian", new[] { new PxLayerSpec("px-tech-chilian_shuaibian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chilian_raochuan", new[] { new PxLayerSpec("px-tech-chilian_raochuan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chilian_lezhi", new[] { new PxLayerSpec("px-tech-chilian_lezhi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanmang_puzhuang", new[] { new PxLayerSpec("px-tech-yanmang_puzhuang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanmang_juanshen", new[] { new PxLayerSpec("px-tech-yanmang_juanshen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanmang_yazheng", new[] { new PxLayerSpec("px-tech-yanmang_yazheng", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chimang_zhinian", new[] { new PxLayerSpec("px-tech-chimang_zhinian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chimang_zhalie", new[] { new PxLayerSpec("px-tech-chimang_zhalie", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_chimang_xianfan", new[] { new PxLayerSpec("px-tech-chimang_xianfan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_mangtun_zhangkou", new[] { new PxLayerSpec("px-tech-mangtun_zhangkou", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_mangtun_fulong", new[] { new PxLayerSpec("px-tech-mangtun_fulong", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_mangtun_kunsuo", new[] { new PxLayerSpec("px-tech-mangtun_kunsuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── b_roar ──
            { "tq_yanshao_dunxiao", new[] { new PxLayerSpec("px-tech-yanshao_dunxiao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanshao_huanxiao", new[] { new PxLayerSpec("px-tech-yanshao_huanxiao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanshao_chanjiao", new[] { new PxLayerSpec("px-tech-yanshao_chanjiao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanxiao_cuixiao", new[] { new PxLayerSpec("px-tech-yanxiao_cuixiao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanxiao_huanbo", new[] { new PxLayerSpec("px-tech-yanxiao_huanbo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanxiao_duanchuan", new[] { new PxLayerSpec("px-tech-yanxiao_duanchuan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xiaotianyan_xiaoyu", new[] { new PxLayerSpec("px-tech-xiaotianyan_xiaoyu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xiaotianyan_xuanchang", new[] { new PxLayerSpec("px-tech-xiaotianyan_xuanchang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_xiaotianyan_zhangbi", new[] { new PxLayerSpec("px-tech-xiaotianyan_zhangbi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── b_sun ──
            { "tq_lieyang_rizhu", new[] { new PxLayerSpec("px-tech-lieyang_rizhu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_lieyang_ripan", new[] { new PxLayerSpec("px-tech-lieyang_ripan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_lieyang_guangya", new[] { new PxLayerSpec("px-tech-lieyang_guangya", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── a_phoenix ──
            { "tq_chuyu_zhanyu", new[] { new PxLayerSpec("px-tech-chuyu_zhanyu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chuyu_rongguang", new[] { new PxLayerSpec("px-tech-chuyu_rongguang", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chuyu_qibu", new[] { new PxLayerSpec("px-tech-chuyu_qibu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chuyu_nuanzhao", new[] { new PxLayerSpec("px-tech-chuyu_nuanzhao", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_zhenyu_fengshan", new[] { new PxLayerSpec("px-tech-zhenyu_fengshan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhenyu_shuangzhen", new[] { new PxLayerSpec("px-tech-zhenyu_shuangzhen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_zhenyu_xiebux", new[] { new PxLayerSpec("px-tech-zhenyu_xiebux", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_zhenyu_huanzhang", new[] { new PxLayerSpec("px-tech-zhenyu_huanzhang", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chiyu_chizhan", new[] { new PxLayerSpec("px-tech-chiyu_chizhan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chiyu_tiebei", new[] { new PxLayerSpec("px-tech-chiyu_tiebei", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chiyu_yubian", new[] { new PxLayerSpec("px-tech-chiyu_yubian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chiyu_linpi", new[] { new PxLayerSpec("px-tech-chiyu_linpi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanchi_chilve", new[] { new PxLayerSpec("px-tech-yanchi_chilve", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanchi_reyue", new[] { new PxLayerSpec("px-tech-yanchi_reyue", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanchi_zhexian", new[] { new PxLayerSpec("px-tech-yanchi_zhexian", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanchi_yiguang", new[] { new PxLayerSpec("px-tech-yanchi_yiguang", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fengming_dianming", new[] { new PxLayerSpec("px-tech-fengming_dianming", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fengming_huansheng", new[] { new PxLayerSpec("px-tech-fengming_huansheng", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fengming_xianchan", new[] { new PxLayerSpec("px-tech-fengming_xianchan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fengming_xinmai", new[] { new PxLayerSpec("px-tech-fengming_xinmai", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huofenglin_yilve", new[] { new PxLayerSpec("px-tech-huofenglin_yilve", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huofenglin_fengyi", new[] { new PxLayerSpec("px-tech-huofenglin_fengyi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huofenglin_fengzhu", new[] { new PxLayerSpec("px-tech-huofenglin_fengzhu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huofenglin_fengfu", new[] { new PxLayerSpec("px-tech-huofenglin_fengfu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── a_zenith ──
            { "tq_tianchi_riyan", new[] { new PxLayerSpec("px-tech-tianchi_riyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tianchi_chonghuan", new[] { new PxLayerSpec("px-tech-tianchi_chonghuan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_tianchi_rewo", new[] { new PxLayerSpec("px-tech-tianchi_rewo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tianchi_dingbai", new[] { new PxLayerSpec("px-tech-tianchi_dingbai", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── s_dragon ──
            { "tq_longlin_linchong", new[] { new PxLayerSpec("px-tech-longlin_linchong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_longlin_linpu", new[] { new PxLayerSpec("px-tech-longlin_linpu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_longlin_chanbi", new[] { new PxLayerSpec("px-tech-longlin_chanbi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_longlin_shuangke", new[] { new PxLayerSpec("px-tech-longlin_shuangke", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_longxi_chuxi", new[] { new PxLayerSpec("px-tech-longxi_chuxi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_longxi_xixi", new[] { new PxLayerSpec("px-tech-longxi_xixi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_longxi_rezhang", new[] { new PxLayerSpec("px-tech-longxi_rezhang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_longxi_linwen", new[] { new PxLayerSpec("px-tech-longxi_linwen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_longyin_zhenxiong", new[] { new PxLayerSpec("px-tech-longyin_zhenxiong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_longyin_huanyin", new[] { new PxLayerSpec("px-tech-longyin_huanyin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_longyin_zhenzu", new[] { new PxLayerSpec("px-tech-longyin_zhenzu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_longyin_linhu", new[] { new PxLayerSpec("px-tech-longyin_linhu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_longnu_weisao", new[] { new PxLayerSpec("px-tech-longnu_weisao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_longnu_dilie", new[] { new PxLayerSpec("px-tech-longnu_dilie", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_longnu_fengfeng", new[] { new PxLayerSpec("px-tech-longnu_fengfeng", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_longnu_guanjuan", new[] { new PxLayerSpec("px-tech-longnu_guanjuan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlongjiang_zhuiying", new[] { new PxLayerSpec("px-tech-yanlongjiang_zhuiying", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlongjiang_tianzhu", new[] { new PxLayerSpec("px-tech-yanlongjiang_tianzhu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanlongjiang_suoqiong", new[] { new PxLayerSpec("px-tech-yanlongjiang_suoqiong", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanlongjiang_longkou", new[] { new PxLayerSpec("px-tech-yanlongjiang_longkou", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // ── ss_kalpa ──
            { "tq_jiehui_piaohui", new[] { new PxLayerSpec("px-tech-jiehui_piaohui", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_jiehui_diechang", new[] { new PxLayerSpec("px-tech-jiehui_diechang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_jiehui_longding", new[] { new PxLayerSpec("px-tech-jiehui_longding", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jiehui_huahui", new[] { new PxLayerSpec("px-tech-jiehui_huahui", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_jiehui_liewang", new[] { new PxLayerSpec("px-tech-jiehui_liewang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_jieyan_shiyan", new[] { new PxLayerSpec("px-tech-jieyan_shiyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jieyan_huohuo", new[] { new PxLayerSpec("px-tech-jieyan_huohuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_jieyan_chanshi", new[] { new PxLayerSpec("px-tech-jieyan_chanshi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jieyan_pifeng", new[] { new PxLayerSpec("px-tech-jieyan_pifeng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_jieyan_baipan", new[] { new PxLayerSpec("px-tech-jieyan_baipan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jieyanlinshi_xishu", new[] { new PxLayerSpec("px-tech-jieyanlinshi_xishu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jieyanlinshi_sanhuan", new[] { new PxLayerSpec("px-tech-jieyanlinshi_sanhuan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_jieyanlinshi_chendian", new[] { new PxLayerSpec("px-tech-jieyanlinshi_chendian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jieyanlinshi_baqi", new[] { new PxLayerSpec("px-tech-jieyanlinshi_baqi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_jieyanlinshi_tianlu", new[] { new PxLayerSpec("px-tech-jieyanlinshi_tianlu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── sss_prime ──
            { "tq_yanpei_danpei", new[] { new PxLayerSpec("px-tech-yanpei_danpei", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanpei_jujin", new[] { new PxLayerSpec("px-tech-yanpei_jujin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanpei_chanpei", new[] { new PxLayerSpec("px-tech-yanpei_chanpei", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanpei_paozhao", new[] { new PxLayerSpec("px-tech-yanpei_paozhao", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanpei_kongbao", new[] { new PxLayerSpec("px-tech-yanpei_kongbao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chuyan_kuaishi", new[] { new PxLayerSpec("px-tech-chuyan_kuaishi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chuyan_huochi", new[] { new PxLayerSpec("px-tech-chuyan_huochi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_chuyan_suohe", new[] { new PxLayerSpec("px-tech-chuyan_suohe", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chuyan_xuanzhang", new[] { new PxLayerSpec("px-tech-chuyan_xuanzhang", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chuyan_jinguang", new[] { new PxLayerSpec("px-tech-chuyan_jinguang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liaoyu_bowen", new[] { new PxLayerSpec("px-tech-liaoyu_bowen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liaoyu_penkou", new[] { new PxLayerSpec("px-tech-liaoyu_penkou", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_liaoyu_huoqiang", new[] { new PxLayerSpec("px-tech-liaoyu_huoqiang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_liaoyu_gaoyue", new[] { new PxLayerSpec("px-tech-liaoyu_gaoyue", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_liaoyu_yuwa", new[] { new PxLayerSpec("px-tech-liaoyu_yuwa", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanhe_yueya", new[] { new PxLayerSpec("px-tech-yanhe_yueya", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanhe_gunlun", new[] { new PxLayerSpec("px-tech-yanhe_gunlun", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanhe_chanmai", new[] { new PxLayerSpec("px-tech-yanhe_chanmai", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanhe_nuansheng", new[] { new PxLayerSpec("px-tech-yanhe_nuansheng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanhe_langyong", new[] { new PxLayerSpec("px-tech-yanhe_langyong", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanlun_tuilun", new[] { new PxLayerSpec("px-tech-yanlun_tuilun", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlun_huanzhuan", new[] { new PxLayerSpec("px-tech-yanlun_huanzhuan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yanlun_suolun", new[] { new PxLayerSpec("px-tech-yanlun_suolun", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanlun_hulun", new[] { new PxLayerSpec("px-tech-yanlun_hulun", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanlun_huori", new[] { new PxLayerSpec("px-tech-yanlun_huori", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fenjie_dianhuo", new[] { new PxLayerSpec("px-tech-fenjie_dianhuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fenjie_huojie", new[] { new PxLayerSpec("px-tech-fenjie_huojie", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fenjie_fengjie", new[] { new PxLayerSpec("px-tech-fenjie_fengjie", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fenjie_yijie", new[] { new PxLayerSpec("px-tech-fenjie_yijie", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fenjie_shaojie", new[] { new PxLayerSpec("px-tech-fenjie_shaojie", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanhuang_yuhuo", new[] { new PxLayerSpec("px-tech-yanhuang_yuhuo", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanhuang_huangqi", new[] { new PxLayerSpec("px-tech-yanhuang_huangqi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanhuang_yahuo", new[] { new PxLayerSpec("px-tech-yanhuang_yahuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanhuang_diping", new[] { new PxLayerSpec("px-tech-yanhuang_diping", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yanhuang_wanfu", new[] { new PxLayerSpec("px-tech-yanhuang_wanfu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_wanyan_sanxing", new[] { new PxLayerSpec("px-tech-wanyan_sanxing", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_wanyan_guiyu", new[] { new PxLayerSpec("px-tech-wanyan_guiyu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_wanyan_chanxing", new[] { new PxLayerSpec("px-tech-wanyan_chanxing", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_wanyan_huanwei", new[] { new PxLayerSpec("px-tech-wanyan_huanwei", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_wanyan_guizong", new[] { new PxLayerSpec("px-tech-wanyan_guizong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhongyan_yubai", new[] { new PxLayerSpec("px-tech-zhongyan_yubai", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhongyan_jinlu", new[] { new PxLayerSpec("px-tech-zhongyan_jinlu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_zhongyan_fengbu", new[] { new PxLayerSpec("px-tech-zhongyan_fengbu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhongyan_yuke", new[] { new PxLayerSpec("px-tech-zhongyan_yuke", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_zhongyan_huojin", new[] { new PxLayerSpec("px-tech-zhongyan_huojin", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── sss_lone ──
            { "tq_fenshi_yuhuo", new[] { new PxLayerSpec("px-tech-fenshi_yuhuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fenshi_jiaotu", new[] { new PxLayerSpec("px-tech-fenshi_jiaotu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fenshi_jinlong", new[] { new PxLayerSpec("px-tech-fenshi_jinlong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fenshi_canwen", new[] { new PxLayerSpec("px-tech-fenshi_canwen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fenshi_guijin", new[] { new PxLayerSpec("px-tech-fenshi_guijin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            // <<GEN_EXTRA_END>>
            // ── 水之九律（sprite_137~145）──
            { "tq_yinlu", new[] { new PxLayerSpec("px-tech-yinlu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huiliu", new[] { new PxLayerSpec("px-tech-huiliu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_shenshi", new[] { new PxLayerSpec("px-tech-shenshi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_qianzhen", new[] { new PxLayerSpec("px-tech-qianzhen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_manchao", new[] { new PxLayerSpec("px-tech-manchao", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_chenyuan", new[] { new PxLayerSpec("px-tech-chenyuan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_qingtian", new[] { new PxLayerSpec("px-tech-qingtian", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huilan", new[] { new PxLayerSpec("px-tech-huilan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_guiyu", new[] { new PxLayerSpec("px-tech-guiyu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_ninglu", new[] { new PxLayerSpec("px-tech-ninglu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhuiyu", new[] { new PxLayerSpec("px-tech-zhuiyu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_luyin", new[] { new PxLayerSpec("px-tech-luyin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_hanlu", new[] { new PxLayerSpec("px-tech-hanlu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_hanzhu", new[] { new PxLayerSpec("px-tech-hanzhu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_lianzhu", new[] { new PxLayerSpec("px-tech-lianzhu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_manlu", new[] { new PxLayerSpec("px-tech-manlu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huiqu", new[] { new PxLayerSpec("px-tech-huiqu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yinqu", new[] { new PxLayerSpec("px-tech-yinqu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_quanchong", new[] { new PxLayerSpec("px-tech-quanchong", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_shuixi", new[] { new PxLayerSpec("px-tech-shuixi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chengxi", new[] { new PxLayerSpec("px-tech-chengxi", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_zhuiliu", new[] { new PxLayerSpec("px-tech-zhuiliu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_zhanshi", new[] { new PxLayerSpec("px-tech-zhanshi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_jinshi", new[] { new PxLayerSpec("px-tech-jinshi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_shiruan", new[] { new PxLayerSpec("px-tech-shiruan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fushi", new[] { new PxLayerSpec("px-tech-fushi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_shenlu", new[] { new PxLayerSpec("px-tech-shenlu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_shigu", new[] { new PxLayerSpec("px-tech-shigu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_pokou", new[] { new PxLayerSpec("px-tech-pokou", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_shuizhen", new[] { new PxLayerSpec("px-tech-shuizhen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tiezhen", new[] { new PxLayerSpec("px-tech-tiezhen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chuanzhen", new[] { new PxLayerSpec("px-tech-chuanzhen", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_niying", new[] { new PxLayerSpec("px-tech-niying", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_qianci", new[] { new PxLayerSpec("px-tech-qianci", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chaoqi", new[] { new PxLayerSpec("px-tech-chaoqi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yonglang", new[] { new PxLayerSpec("px-tech-yonglang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_paiang", new[] { new PxLayerSpec("px-tech-paiang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tuichao", new[] { new PxLayerSpec("px-tech-tuichao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fanchao", new[] { new PxLayerSpec("px-tech-fanchao", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yuanzhuo", new[] { new PxLayerSpec("px-tech-yuanzhuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhuiyuan", new[] { new PxLayerSpec("px-tech-zhuiyuan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yuanwo", new[] { new PxLayerSpec("px-tech-yuanwo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yuanlan", new[] { new PxLayerSpec("px-tech-yuanlan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_chenjian", new[] { new PxLayerSpec("px-tech-chenjian", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_pangtuo", new[] { new PxLayerSpec("px-tech-pangtuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yumu", new[] { new PxLayerSpec("px-tech-yumu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tianxie", new[] { new PxLayerSpec("px-tech-tianxie", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yushou", new[] { new PxLayerSpec("px-tech-yushou", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huilang", new[] { new PxLayerSpec("px-tech-huilang", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fanlan", new[] { new PxLayerSpec("px-tech-fanlan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tuilan", new[] { new PxLayerSpec("px-tech-tuilan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_chenglan", new[] { new PxLayerSpec("px-tech-chenglan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_guichao", new[] { new PxLayerSpec("px-tech-guichao", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_xuyuan", new[] { new PxLayerSpec("px-tech-xuyuan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_guiyuan", new[] { new PxLayerSpec("px-tech-guiyuan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
        };

        /// <summary>已接线的技巧 id（顺序稳定，供 UI/诊断列举）。</summary>
        public static IReadOnlyCollection<string> Ids
        {
            get { return Table.Keys; }
        }

        public static bool TryGet(string pTechniqueId, out PxLayerSpec[] pLayers)
        {
            pLayers = null;
            return !string.IsNullOrEmpty(pTechniqueId) && Table.TryGetValue(pTechniqueId, out pLayers);
        }

        /// <summary>该技巧演出的总时长（秒）= max(t + 该层时长)，由 meta 折算；表里没有返回 0。</summary>
        public static float TotalOf(string pTechniqueId)
        {
            PxLayerSpec[] layers;
            if (!TryGet(pTechniqueId, out layers)) return 0f;
            float end = 0f;
            for (int i = 0; i < layers.Length; i++)
            {
                PxEffectMeta meta = PxEffects.MetaOf(layers[i].Fx);
                if (meta == null) continue;
                float e = layers[i].T + meta.Duration;
                if (e > end) end = e;
            }
            return end;
        }

        /// <summary>
        /// 表自检：每条引用都必须真在 244 条注册集里、t 非负、缩放为正、透明度在 (0,1]、主层恰好一个。
        /// 返回 false 时 reason 写明第一处问题——用来在冒烟里替代「看起来没问题」。
        /// </summary>
        public static bool Validate(out string pReason)
        {
            pReason = null;
            foreach (KeyValuePair<string, PxLayerSpec[]> kv in Table)
            {
                PxLayerSpec[] layers = kv.Value;
                if (layers == null || layers.Length == 0)
                {
                    pReason = kv.Key + ": 空编排";
                    return false;
                }
                int mains = 0;
                for (int i = 0; i < layers.Length; i++)
                {
                    PxLayerSpec s = layers[i];
                    if (string.IsNullOrEmpty(s.Fx) || PxEffects.MetaOf(s.Fx) == null)
                    {
                        pReason = kv.Key + ": 未注册的特效 id " + s.Fx;
                        return false;
                    }
                    if (s.T < 0f)
                    {
                        pReason = kv.Key + ": 负延时 " + s.Fx;
                        return false;
                    }
                    if (!(s.Scale > 0f) || s.Scale > 8f)
                    {
                        pReason = kv.Key + ": 缩放越界 " + s.Fx;
                        return false;
                    }
                    if (!(s.Alpha > 0f) || s.Alpha > 1f)
                    {
                        pReason = kv.Key + ": 透明度越界 " + s.Fx;
                        return false;
                    }
                    if (s.Hue < -180f || s.Hue > 180f)
                    {
                        pReason = kv.Key + ": 色相偏移越界 " + s.Fx;
                        return false;
                    }
                    if (s.Main) mains++;
                }
                if (mains != 1)
                {
                    pReason = kv.Key + ": 主层数量 " + mains + "（应恰好 1）";
                    return false;
                }
            }
            return true;
        }
    }
}
