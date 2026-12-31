namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 留温·Lingering Heat（px-tech-dm_sprite_001）：六阶域技·纯领域场（引火「留温」样板，WorldBox 像素画风）。
    /// 96×72 逻辑像素网格（1 格 = 4×4 画布像素，最近邻放大到 384×288）上全程序化硬边平涂的一片「余烬环」领域场：
    /// 焦土盘面底（深褐 3 阶块状拼花）→ 外沿焰墙（亮黄/琥珀/橙红三阶亮环 + 粗笔触台阶像素焰舌）→
    /// 12 个粗颗粒像素图腾（菱形钉 / 方块阵 / 十字星 / 符点阵 轮换）→ 内环线 → 8 根放射辐条（刻度）→
    /// 内场 8 颗大菱形钉 → 盘心像素火焰徽记。无角色、无动物、无法相立绘（见 PxTechDomainField）。
    /// 名义 4.2s = 展开 1.05 + 存续 2.5 + 收域 0.65，30fps；实机为战斗释放领域层：一次施放演完三段
    /// 一直在「存续呼吸循环」，收域（死亡/失身份/降阶/换律）时播「收域散尽」。
    /// </summary>
    public sealed class PxTechLiuwen : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_001", "留温·Lingering Heat", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        /// <summary>余温 14 色同系色板（0 最深 → 13 白热；火属暖色，蓝通道恒不超红）。</summary>
        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140806"), PxColor.Hex("#2B0F08"), PxColor.Hex("#45170B"), PxColor.Hex("#632010"),
            PxColor.Hex("#872B10"), PxColor.Hex("#B53A0E"), PxColor.Hex("#DE4E12"), PxColor.Hex("#FA6A16"),
            PxColor.Hex("#FF8A20"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FFC840"), PxColor.Hex("#FFE472"),
            PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 11; } }
    }
}