namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域圈外沿式样：定义盘沿亮环之上长出来的那一圈专属边界装饰（焰舌 / 凤羽 / 斜切 / 骨脊 / 连波 / 莲瓣 / 星芒 / 灰堆 / 金芒 / 钟纹 / 轮齿 / 三环 / 厚火墙 / 方框火墙 / 八柱 / 裂口）。</summary>
    public enum PxRimStyle
    {
        Flame = 0,
        Feather = 1,
        Slash = 2,
        Rib = 3,
        Wave = 4,
        Petal = 5,
        Spike = 6,
        Ash = 7,
        GoldRay = 8,
        Bell = 9,
        Wheel = 10,
        Triple = 11,
        Ring = 12,
        Wall4 = 13,
        Pillar8 = 14,
        Crack = 15,
    }

    /// <summary>盘内阵纹主题：环带 12 位阵纹 + 内场装饰（辐条 / 菱形钉 / 莲瓣 / 鳞纹 / 网纹 / 火口…）。</summary>
    public enum PxMotifStyle
    {
        Glyphs = 0,
        Meander = 1,
        Slash = 2,
        Bone = 3,
        Wave = 4,
        Lotus = 5,
        Star = 6,
        Ash = 7,
        Gold = 8,
        Wheel = 9,
        Scales = 10,
        Feathers = 11,
        Web = 12,
        Strata = 13,
        Pour = 14,
        Throne = 15,
        Rain = 16,
        Voids = 17,
        Crater = 18,
        Rings = 19,
        Bell = 20,
        Vortex = 21,
    }

    /// <summary>盘面底纹式样（3 阶硬边块状拼花）。</summary>
    public enum PxGroundStyle
    {
        Soil = 0,
        Ash = 1,
        Crack = 2,
        Scorch = 3,
        Iron = 4,
        GoldDust = 5,
        /// <summary>水底：横向水纹拼花 + 亮鳞点（水系九律领域场用）。</summary>
        Water = 6,
    }

    /// <summary>盘内气象 / 专属动态（位标志，可并置；全部画在 96×72 逻辑格上，整格硬边）。</summary>
    [System.Flags]
    public enum PxWeather
    {
        None = 0,
        /// <summary>余烬亮方块自盘面升起（逐阶变暗）。</summary>
        Embers = 1 << 0,
        /// <summary>盘沿两道追逐亮弧。</summary>
        ChaseArcs = 1 << 1,
        /// <summary>盘心三道短涡弧。</summary>
        Vortex = 1 << 2,
        /// <summary>向心续火亮块（外圈火被往里续）。</summary>
        Inward = 1 << 3,
        /// <summary>斜向风束条掠过盘面。</summary>
        Wind = 1 << 4,
        /// <summary>熔脉流光沿裂隙逐段游走。</summary>
        Veins = 1 << 5,
        /// <summary>连波火浪一圈圈向外推。</summary>
        Tide = 1 << 6,
        /// <summary>心灯脉环：两道向外的脉动环 + 盘心亮核。</summary>
        Heart = 1 << 7,
        /// <summary>天火垂落（竖向火雨条）。</summary>
        SkyRain = 1 << 8,
        /// <summary>劫灰飘落。</summary>
        AshFall = 1 << 9,
        /// <summary>灰下伏火明灭。</summary>
        Hidden = 1 << 10,
        /// <summary>中央火柱 / 天柱。</summary>
        Column = 1 << 11,
        /// <summary>压顶白闪（天顶菱形亮斑）。</summary>
        TopFlash = 1 << 12,
        /// <summary>扩散冲击环波。</summary>
        Ripples = 1 << 13,
        /// <summary>轮辐旋转。</summary>
        WheelSpin = 1 << 14,
        /// <summary>泻釜流光沿流道下泻。</summary>
        Pour = 1 << 15,
        /// <summary>凤羽飘焰。</summary>
        FeatherDrift = 1 << 16,
        /// <summary>热涡旋臂旋转。</summary>
        Spiral = 1 << 17,
        /// <summary>四柱拔起。</summary>
        Pillars4 = 1 << 18,
        /// <summary>八柱环立。</summary>
        Pillars8 = 1 << 19,
        /// <summary>三环同心追逐弧。</summary>
        TriArcs = 1 << 20,
        /// <summary>光雨自四方向内坠落。</summary>
        LightRain = 1 << 21,
        /// <summary>万火俯首：内场小火向内倾伏。</summary>
        Bow = 1 << 22,
    }
}