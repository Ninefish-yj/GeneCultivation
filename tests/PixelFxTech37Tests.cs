#if UNIT_TESTS
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 本轮 37 条技巧自绘特效的自检薄类：只挂 TechId，判据全在基类（Meta 在、整段有像素、无偏蓝残留、活动段不夹空帧）。
    /// 逐条的美术判据（现象/四拍/密度/相似度）见 verification/tech37/report_*.md 与 render_tech37.sh 的 JSON。
    /// </summary>
    public class PixelFxHuozhongTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-huozhong";
    }

    public class PixelFxWenyangTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-wenyang";
    }

    public class PixelFxLiuwenTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-liuwen";
    }

    public class PixelFxTianxinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-tianxin";
    }

    public class PixelFxShouxinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-shouxin";
    }

    public class PixelFxYaxinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yaxin";
    }

    public class PixelFxChouxinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-chouxin";
    }

    public class PixelFxXuxinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-xuxin";
    }

    public class PixelFxFengyinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-fengyin";
    }

    public class PixelFxFengkouTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-fengkou";
    }

    public class PixelFxFenglieTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-fenglie";
    }

    public class PixelFxNifengTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-nifeng";
    }

    public class PixelFxJiaofengTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-jiaofeng";
    }

    public class PixelFxCuiguTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-cuigu";
    }

    public class PixelFxTieshuiTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-tieshui";
    }

    public class PixelFxXiaoguTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-xiaogu";
    }

    public class PixelFxRongkuTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-rongku";
    }

    public class PixelFxBohuoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-bohuo";
    }

    public class PixelFxYanshaoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yanshao";
    }

    public class PixelFxShaohuangTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-shaohuang";
    }

    public class PixelFxYehuoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yehuo";
    }

    public class PixelFxYuanhuoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yuanhuo";
    }

    public class PixelFxXinyanTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-xinyan";
    }

    public class PixelFxXuefeiTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-xuefei";
    }

    public class PixelFxPingxinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-pingxin";
    }

    public class PixelFxFennianTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-fennian";
    }

    public class PixelFxXinluTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-xinlu";
    }

    public class PixelFxRizhuoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-rizhuo";
    }

    public class PixelFxYunfenTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yunfen";
    }

    public class PixelFxTianfenTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-tianfen";
    }

    public class PixelFxMaihuiTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-maihui";
    }

    public class PixelFxBohuiTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-bohui";
    }

    public class PixelFxShijinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-shijin";
    }

    public class PixelFxBuxiTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-buxi";
    }

    public class PixelFxHuishengTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-huisheng";
    }

    public class PixelFxFenshenTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-fenshen";
    }

    public class PixelFxGuiweiTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-guiwei";
    }

}
#endif
