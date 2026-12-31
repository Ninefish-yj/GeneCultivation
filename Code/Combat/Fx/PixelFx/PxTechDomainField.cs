using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 六阶纯领域场 · WorldBox 原版像素画风 · 共用基类（全程序化像素绘制，不依赖帧书）。
    ///
    /// 用户 2026-12-24 三轮拍板：
    ///   ① 「我不要法相了」——无角色、无动物、无神兽/法相立绘；领域本身即主角：一片铺在地面上的大范围领域场。
    ///   ② 「和世界盒子画风不对」——不要高精玄幻网游式的写实地面贴图/细密符文带/柔滑渐变，要 WorldBox 原版像素画风：
    ///      低分辨率逻辑像素网格（96×72 格，1 逻辑像素 = 4×4 画布像素，最近邻整数放大到 384×288），
    ///      全程硬边分阶平涂：无抗锯齿、无渐变、无半透明柔光、无 dither 网点；
    ///      限量同系色板（<see cref="Pal"/> 14 色：白热 → 亮阶 → 主色 → 暗阶 → 底色 3 阶 → 近黑描底），
    ///      轮廓/圆环/焰舌/阵纹一律按整格阶梯走；粗颗粒像素图腾代替细密字形；
    ///      余烬是 1~2 逻辑格亮方块颗粒。
    ///   ③ 「把超能的领域都做好」——同一套逻辑格 + 三段节拍铺到全 435 条领域技（每个超能条目一条专属领域场：
    ///      <see cref="Code.Realm.AbilityCodex.Technique.AbilityDomainRegistry"/> 435 条合成领域 px-tech-dm_sprite_XXX，都算领域技）；领域技为战斗释放招式，不再自动开域。
    ///
    /// 构图分四层（全部在 96×72 逻辑格上画，最后由 <see cref="Draw"/> 整格 4×4 复合到画布）：
    ///   ① 盘面底（<see cref="GroundStyle"/> 3 阶块状拼花）→ 盘沿亮边三阶环 → 内环线；
    ///   ② 盘沿之上：<see cref="Rim"/> 专属边界装饰（焰舌 / 凤羽 / 斜切 / 骨脊 / 连波 / 莲瓣 / 星芒 / 灰堆 / 金芒 / 钟纹 / 轮齿 / 三环 / 厚火墙 / 方框火墙 / 八柱 / 裂口）；
    ///   ③ 盘内：<see cref="Motif"/> 阵纹主题（环带 12 位阵纹 + 内场装饰）→ 盘心 <see cref="Emblem"/> 像素徽记（子类给 11×13 上下字符画）；
    ///   ④ 气象：<see cref="Weather"/> 位标志（余烬 / 追逐亮弧 / 涡弧 / 向心续火 / 斜风 / 熔脉 / 连波 / 心脉 / 火雨 / 飘灰 / 伏火 / 火柱 / 顶闪 / 环波 / 轮旋 / 泻釜 / 凤羽 / 热涡 / 四柱 / 八柱 / 三环 / 光雨 / 俯首）。
    /// 三段生命（周期函数，首尾无缝；缩放 k 即「领域展开 / 收域」）：
    ///   ① 展开（<see cref="OpenDur"/>）：领域场自盘心按 k=0.30→1.00 胀开（OutCubic）+ 盘心白闪 + 外扩阶梯冲击环 + 沿盘沿「刻界」亮弧绕场一周；
    ///   ② 存续循环（常驻层在领域状态期间一直走；离线 / 一次性播走满 <see cref="SustainDur"/>）：各律专属气象 + 呼吸明灭（1.25s，整阶上移一档）；
    ///   ③ 收域（<see cref="CloseDur"/>）：按 k=1→0.38 向心收束，亮环随盘收拢后散尽（末帧仍留可见亮环，不夹空帧）。
    ///
    /// 常驻语义（<see cref="IPxPersistentEffect"/>）与尺度契约（<see cref="IPxDomainFieldEffect"/>）：
    /// 战斗释放：施放即起常驻层（PxDomainFieldFx.BeginCast → PxStage 置 Held=true），展开 1.05s 后持续呼吸循环，不固定时长、不按名义 4.2s 自动收；
    /// 收域由 DomainSustain 运行时条件触发（死亡/失能/离场/脱战/维持耗尽/被压制/覆盖/驱散）→ PxDomainFieldFx.Close 发 RequestClose → 播收域散尽 0.65s 后摘层。
    /// 离线渲染 / 一次性播（Held=false）仍按名义 4.2s 走「展开 → 存续 → 收域」整段。层尺度按 <see cref="DiskRadiusPx"/> 对齐判定半径。
    /// </summary>
    public abstract partial class PxTechDomainField : IPxEffect, IPxPersistentEffect, IPxDomainFieldEffect
    {
        // ---- 画布 / 逻辑像素网格（96×72 格，1 格 = 4×4 画布像素，最近邻整数放大）----
        public const int CanvasW = 384;
        public const int CanvasH = 288;
        public const int CenterX = 192;
        public const int CenterY = 148;
        public const int GridW = 96;
        public const int GridH = 72;
        public const int Block = 4;
        /// <summary>阵心（施法者脚下）所在的逻辑格 = 画布 (CenterX, CenterY)。</summary>
        public const int GridCx = 48;
        public const int GridCy = 37;
        /// <summary>领域圈（主环 ρ=1）椭圆半轴，逻辑格：横向 43.5 格（环宽 87 格 ≈ 画幅 90.6%，含装饰 92.7%）。</summary>
        public const float RX = 43.5f;
        public const float RY = 22.5f;
        public const int Fps = 30;

        public const float OpenDur = 1.05f;
        public const float CloseDur = 0.65f;
        /// <summary>名义时长 = 展开 1.05 + 存续 2.5 + 收域 0.65 = 4.2s（离线板图 / 一次性播整段）。</summary>
        public const float NominalDuration = 4.2f;
        public const float SustainDur = NominalDuration - OpenDur - CloseDur;

        private const float Tau = 6.2831853f;
        private const float Pi = 3.14159265f;
        private const float BreathRate = 0.8f;     // 呼吸：1.25s 一周期

        // 色板下标（语义名；实际 RGB 由子类 Pal 给出，14 色同系；7..13 必须逐级变亮以支持整阶 PulseUp）
        private const int CiSoilD = 1;       // 底色暗
        private const int CiSoil = 2;        // 底色中
        private const int CiSoilL = 3;       // 底色亮
        private const int CiDim = 4;         // 底色点缀（浅灰 / 金屑 / 铁铆）
        private const int CiRed = 5;         // 暗阶
        private const int CiVerm = 6;        // 朱 / 暗主色
        private const int CiOrangeRed = 7;   // 橙红主色
        private const int CiOrange = 8;      // 橙 / 主亮
        private const int CiAmber = 9;       // 琥珀
        private const int CiYellow = 10;     // 黄
        private const int CiLyel = 11;       // 亮黄
        private const int CiPale = 12;       // 浅黄 / 浅白
        private const int CiWhite = 13;      // 白热

        private float _t;
        private bool _closing;
        private float _closeAt;
        private readonly int[] _grid = new int[GridW * GridH];

        /// <summary>14 色同系色板（下标 0 最深 → 13 白热），子类给具体 RGB。</summary>
        protected abstract uint[] Pal { get; }
        /// <summary>余烬 / 相位种子（各律不同，避免同步）。</summary>
        protected abstract int Seed { get; }
        /// <summary>余烬颗数（默认 24）。</summary>
        protected virtual int EmberCount { get { return 24; } }

        // ---- 主题钩子（子类覆写；不覆写 = 引火·留温的既有画法）----
        /// <summary>盘沿边界装饰式样。</summary>
        protected virtual PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        /// <summary>盘内阵纹主题。</summary>
        protected virtual PxMotifStyle Motif { get { return PxMotifStyle.Glyphs; } }
        /// <summary>盘内气象 / 专属动态。</summary>
        protected virtual PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Vortex; } }
        /// <summary>盘面底纹式样。</summary>
        protected virtual PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        /// <summary>盘心像素徽记（字符画：`.` 空，`0`-`9`/`A`-`D` = 色板下标 0..13；各行长度可不等，最宽列数为徽记宽）。</summary>
        protected virtual string[] Emblem { get { return EmblemFlame; } }

        /// <summary>是否画盘内环线（ρ 0.775~0.800）；阵纹占满内场时可关。</summary>
        protected virtual bool InnerRingLine { get { return true; } }
        /// <summary>峰值辉光：呼吸峰（hot）时盘面底纹整阶提亮一档、气象色阶同享 hot；留温样板为 false（已验收样板逐像素不变），其余 135 域为 true。</summary>
        protected virtual bool PeakGlow { get { return false; } }
        /// <summary>气象元素（余烬 / 飘灰 / 火雨 / 飘羽 / 光雨）不得高于的逻辑行：低于各盘沿装饰的顶沿，保顶沿只由静态盘装饰决定（防顶沿漂移）。留温样板为 0（不裁）。</summary>
        protected virtual int SkyClip { get { return 0; } }

        /// <summary>领域圈（主环 ρ=1）在画布上的水平半径 px：= RX × Block = 174。</summary>
        public float DiskRadiusPx { get { return RX * Block; } }

        public bool Held { get; set; }
        public bool CloseDone { get { return _closing && _t - _closeAt >= CloseDur; } }
        public float Elapsed { get { return _t; } }

        public void RequestClose()
        {
            if (_closing) return;
            _closing = true;
            _closeAt = _t;
        }

        public void Update(float dt)
        {
            _t += dt;
            // 非驻留（离线渲染 / 一次性播）：走到「名义时长 - 收域时长」自动进入收域，末帧正好收尽。
            if (!_closing && !Held && _t >= NominalDuration - CloseDur)
            {
                _closing = true;
                _closeAt = NominalDuration - CloseDur;
            }
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            uint[] pal = Pal;
            if (pal == null || pal.Length < 14) return;
            float t = _t;
            float openQ = PxMath.Seg(t, 0f, OpenDur);
            float openE = 1f - (1f - openQ) * (1f - openQ) * (1f - openQ);       // OutCubic：由 30% 胀到满幅
            float closeQ = _closing ? PxMath.Seg(t, _closeAt, _closeAt + CloseDur) : 0f;
            float closeIn = closeQ * closeQ;
            float k = (0.30f + 0.70f * openE) * (1f - 0.62f * closeIn);          // 当前盘面尺度（收域缩到 38%）
            if (k <= 0.04f) return;
            float bt = Math.Max(0f, t - OpenDur);
            float breath = 0.5f - 0.5f * (float)Math.Cos(Tau * BreathRate * bt); // 开完 0 → 1 → 0 循环
            bool hot = breath > 0.5f && t >= OpenDur * 0.85f;                    // 呼吸峰：装饰 / 阵纹 / 徽记整阶提亮（盘沿亮环不参与）

            for (int i = 0; i < _grid.Length; i++) _grid[i] = -1;
            PaintBase(k, hot);
            PaintRim(k, hot);
            PaintMotif(k, hot);
            PaintThunderInner(k, hot);
            PaintCore(k, hot);

            // 逻辑格 → 画布：每格 4×4 实心块（最近邻整数放大；不透明直写，不混色、不抖动）。
            for (int gy = 0; gy < GridH; gy++)
            {
                int row = gy * GridW;
                for (int gx = 0; gx < GridW; gx++)
                {
                    int ci = _grid[row + gx];
                    if (ci >= 0) Blk(p, gx, gy, pal[ci]);
                }
            }

            // ---- 动效层（同样是逻辑格整块）----
            DrawWeather(p, pal, t, k, hot, closeQ);

            float sustainK = PxMath.Seg(t, OpenDur * 0.75f, OpenDur * 1.1f);
            if (sustainK > 0f && closeQ < 1f) DrawSustainArcs(p, pal, t, k);

            if (openQ < 1f) DrawOpenFx(p, pal, t, k);
            if (closeQ > 0f) DrawCloseFx(p, pal, closeQ, k);
        }

        /// <summary>存续亮弧：默认 = 盘沿两道追逐弧 + 盘心三道涡弧；三环式样（<see cref="PxWeather.TriArcs"/>）改为三环各自追逐。</summary>
        private void DrawSustainArcs(PxPainter p, uint[] pal, float t, float k)
        {
            if ((Weather & PxWeather.TriArcs) != 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    float rho = i == 0 ? 1.000f : i == 1 ? 0.780f : 0.560f;
                    float baseAng = Tau * 0.8f * (i % 2 == 0 ? 1f : -1f) * t + i * 1.7f;
                    Arc(p, pal, rho, baseAng, 0.56f - 0.08f * i, k, i == 0);
                    Arc(p, pal, rho, baseAng + Pi, 0.30f - 0.04f * i, k, false);
                }
                return;
            }
            if ((Weather & PxWeather.ChaseArcs) != 0)
            {
                float baseAng = Tau * 0.8f * t;
                Arc(p, pal, 1.000f, baseAng, 0.62f, k, true);                    // 主追逐弧（走盘沿最外环带）
                Arc(p, pal, 1.000f, baseAng + Pi, 0.38f, k, false);              // 对侧短弧
            }
            if ((Weather & PxWeather.Vortex) != 0)
            {
                float rot = Tau * 0.72f * t;
                for (int i = 0; i < 3; i++)
                    Arc(p, pal, 0.365f, rot + Tau * i / 3f, 0.80f, k, false, 8, 10, 11, 12);
            }
        }

        // ================= 底图：盘面 + 盘沿亮边三阶环（逐逻辑格） =================

        private void PaintBase(float k, bool hot)
        {
            for (int gy = 0; gy < GridH; gy++)
            {
                float ly = (gy - GridCy) / k;
                int row = gy * GridW;
                for (int gx = 0; gx < GridW; gx++)
                {
                    float lx = (gx - GridCx) / k;
                    float nx = lx / RX, ny = ly / RY;
                    float rho2 = nx * nx + ny * ny;
                    if (rho2 > 1.024f) continue;                                  // 1.012²
                    float rho = (float)Math.Sqrt(rho2);
                    int ci;
                    if (rho >= 0.988f) ci = CiOrangeRed;                          // 最外一脚
                    else if (rho >= 0.968f) ci = CiAmber;                         // 盘沿亮环（中阶）
                    else if (rho >= 0.944f) ci = CiLyel;                          // 盘沿亮环（内阶）
                    else if (InnerRingLine && rho >= 0.775f && rho < 0.800f) ci = CiOrange;   // 盘内环线
                    else
                    {
                        ci = GroundCell(gx, gy, rho);
                        if (PeakGlow && hot) ci = BreathGround(ci);       // 峰值辉光：底纹整阶提亮一档（1→2→3→4）
                    }
                    // 盘沿亮环不随呼吸提亮：留出亮度差给沿环奔跑的追逐亮弧（白热/浅黄）当跑道。
                    _grid[row + gx] = ci;
                }
            }
        }

        /// <summary>峰值辉光下的底纹提亮：暗阶 → 中阶 → 亮阶 → 点缀阶（只动底色 1~3，不动深黑 0 与火色）。</summary>
        private static int BreathGround(int ci)
        {
            switch (ci)
            {
                case CiSoilD: return CiSoil;
                case CiSoil: return CiSoilL;
                case CiSoilL: return CiDim;
                default: return ci;
            }
        }

        /// <summary>盘面底纹（按 <see cref="GroundStyle"/> 选拼花）。</summary>
        private int GroundCell(int gx, int gy, float rho)
        {
            switch (GroundStyle)
            {
                case PxGroundStyle.Ash: return GroundAsh(gx, gy, rho);
                case PxGroundStyle.Crack: return GroundCrack(gx, gy, rho);
                case PxGroundStyle.Scorch: return GroundScorch(gx, gy, rho);
                case PxGroundStyle.Iron: return GroundIron(gx, gy, rho);
                case PxGroundStyle.GoldDust: return GroundGoldDust(gx, gy, rho);
                case PxGroundStyle.Water: return GroundWater(gx, gy, rho);
                default: return Soil(gx, gy, rho);
            }
        }

        /// <summary>焦土像素块：4×3 逻辑格一单元的粗颗粒拼花（3 阶深褐），靠外缘压暗一档。</summary>
        private static int Soil(int gx, int gy, float rho)
        {
            int cx = (gx + 100) / 4, cy = (gy + 100) / 3;
            float v = H2(cx, cy);
            if (rho > 0.78f) return v < 0.45f ? CiSoilD : (v < 0.88f ? CiSoil : CiSoilL);
            if (v < 0.18f) return CiSoilD;
            if (v < 0.66f) return CiSoil;
            return CiSoilL;
        }

        /// <summary>灰烬底：3×3 一单元的灰白块状拼花 + 零星浅灰飘屑点。</summary>
        private static int GroundAsh(int gx, int gy, float rho)
        {
            int cx = (gx + 100) / 3, cy = (gy + 100) / 3;
            float v = H2(cx + 5, cy + 9);
            int ci = rho > 0.78f ? (v < 0.5f ? CiSoilD : (v < 0.9f ? CiSoil : CiSoilL))
                : (v < 0.26f ? CiSoilD : (v < 0.74f ? CiSoil : CiSoilL));
            if (rho < 0.80f && H2(gx * 3 + 2, gy * 5 + 1) < 0.022f) ci = CiDim;
            return ci;
        }

        /// <summary>裂土底：焦土拼花 + 粗颗粒裂纹火斑（3×3 单元里按哈希挑单元开缝，缝里泛橙红）。</summary>
        private static int GroundCrack(int gx, int gy, float rho)
        {
            int cx = (gx + 100) / 3, cy = (gy + 100) / 3;
            float v = H2(cx + 11, cy + 3);
            int ci = rho > 0.78f ? (v < 0.5f ? CiSoilD : (v < 0.9f ? CiSoil : CiSoilL))
                : (v < 0.30f ? CiSoilD : (v < 0.80f ? CiSoil : CiSoilL));
            if (rho < 0.86f && v > 0.87f)
            {
                // 单元缝：横/竖取一条，缝上泛橙红，隔格暗一档
                float w = H2(cx * 7 + 3, cy * 5 + 1);
                bool onSeam = w < 0.5f ? ((gx + 100) % 3 == 1) : ((gy + 100) % 3 == 1);
                if (onSeam) ci = H2(gx * 3 + 7, gy * 3 + 2) < 0.55f ? CiOrangeRed : CiOrange;
            }
            return ci;
        }

        /// <summary>焦土底：压暗一档的焦土拼花 + 零星灰白灰屑点。</summary>
        private static int GroundScorch(int gx, int gy, float rho)
        {
            int cx = (gx + 100) / 4, cy = (gy + 100) / 3;
            float v = H2(cx + 7, cy + 13);
            int ci = v < 0.48f ? CiSoilD : (v < 0.9f ? CiSoil : CiSoilL);
            if (rho > 0.80f) ci = CiSoilD;
            if (rho < 0.82f && H2(gx * 5 + 3, gy * 3 + 6) < 0.018f) ci = CiDim;
            return ci;
        }

        /// <summary>炉铁底：6×4 一单元的暗铁板块 + 板角铆钉点。</summary>
        private static int GroundIron(int gx, int gy, float rho)
        {
            int px = (gx + 100) / 6, py = (gy + 100) / 4;
            float v = H2(px + 3, py + 17);
            int ci = v < 0.42f ? CiSoilD : (v < 0.9f ? CiSoil : CiSoilL);
            if ((gx + 100) % 6 == 0 && (gy + 100) % 4 == 0) ci = CiRed;
            if (rho > 0.82f) ci = CiSoilD;
            return ci;
        }

        /// <summary>金尘底：偏亮的暖色拼花 + 细碎金屑点。</summary>
        private static int GroundGoldDust(int gx, int gy, float rho)
        {
            int cx = (gx + 100) / 4, cy = (gy + 100) / 3;
            float v = H2(cx + 9, cy + 4);
            int ci = rho > 0.78f ? (v < 0.42f ? CiSoilD : (v < 0.86f ? CiSoil : CiSoilL))
                : (v < 0.2f ? CiSoilD : (v < 0.56f ? CiSoil : CiSoilL));
            if (rho < 0.82f && H2(gx * 7 + 3, gy * 3 + 5) < 0.034f) ci = CiDim;
            return ci;
        }

        /// <summary>水底：4×3 一单元的水纹拼花（横向波纹条带）+ 零星亮鳞点，靠外缘压暗一档。</summary>
        private static int GroundWater(int gx, int gy, float rho)
        {
            int cx = (gx + 100) / 4, cy = (gy + 100) / 3;
            float v = H2(cx + 13, cy + 5);
            int band = (gy + 100) % 3;
            int ci;
            if (rho > 0.80f) ci = band == 0 ? CiSoilD : (band == 1 ? CiSoil : CiSoilL);
            else if (v < 0.22f) ci = CiSoilD;
            else if (v < 0.68f) ci = band == 1 ? CiSoil : CiSoilL;
            else ci = CiSoilL;
            if (rho < 0.80f && H2(gx * 5 + 1, gy * 7 + 4) < 0.028f) ci = CiDim;
            return ci;
        }

        // ================= 盘心：像素徽记（字符画，最近邻随 k 张缩） =================

        /// <summary>默认徽记：火焰（留温）。</summary>
        private static readonly string[] EmblemFlame =
        {
            ".....6.....",
            "....66.....",
            "....676....",
            "...67776...",
            "...67887...",
            "..66789876.",
            "..6789A976.",
            ".6789AAA876",
            ".678AACAA86",
            ".678ACCCCA7",
            "..678AACCA7",
            "..6678AAA76",
            "...6677776.",
        };

        private void PaintCore(float k, bool hot)
        {
            string[] rows = Emblem;
            if (rows == null || rows.Length == 0) return;
            int h = rows.Length;
            int w = 0;
            for (int i = 0; i < h; i++)
                if (rows[i] != null && rows[i].Length > w) w = rows[i].Length;
            if (w == 0) return;
            // 徽记随盘面一起张缩：按 k 对字符画做最近邻取样（k=1 时逐格原样）。
            int cw = Math.Max(5, (int)Math.Round(w * k));
            int ch = Math.Max(6, (int)Math.Round(h * k));
            int x0 = GridCx - cw / 2, y0 = GridCy - ch / 2 - (int)Math.Round(2f * k);
            for (int j = 0; j < ch; j++)
            {
                int sj = Math.Min(h - 1, j * h / ch);
                string row = rows[sj];
                if (row == null || row.Length == 0) continue;
                for (int i = 0; i < cw; i++)
                {
                    int si = Math.Min(row.Length - 1, i * row.Length / cw);
                    char c = row[si];
                    if (c == '.' || c == ' ') continue;
                    int ci = c <= '9' ? c - '0' : (c <= 'F' ? c - 'A' + 10 : c - 'a' + 10);
                    if (ci < 0 || ci > 13) continue;
                    if (hot) ci = PulseUp(ci);
                    Put(x0 + i, y0 + j, ci);
                }
            }
        }

        // ================= 动效：沿椭圆的整块亮弧 =================

        /// <summary>沿椭圆 ρ=<paramref name="rho"/> 的一段亮弧（整格点阵）：u 0 尾 → 1 头，头端更亮更粗（与盘面同步 k）。</summary>
        private static void Arc(PxPainter p, uint[] pal, float rho, float angMid, float span, float k, bool thickHead)
        {
            Arc(p, pal, rho, angMid, span, k, thickHead, CiOrangeRed, CiAmber, CiLyel, CiWhite);
        }

        private static void Arc(PxPainter p, uint[] pal, float rho, float angMid, float span, float k, bool thickHead,
            int cTail, int cLow, int cMid, int cHead)
        {
            int n = Math.Max(6, (int)(span * RX * k * rho * 1.2f));
            for (int j = 0; j <= n; j++)
            {
                float u = (float)j / n;
                float ang = angMid + (u - 0.5f) * span;
                int ci = u > 0.84f ? cHead : u > 0.60f ? cMid : u > 0.34f ? cLow : cTail;
                int gx = (int)Math.Round(GridCx + Math.Cos(ang) * RX * rho * k);
                int gy = (int)Math.Round(GridCy + Math.Sin(ang) * RY * rho * k);
                Blk(p, gx, gy, pal[ci]);
                if (thickHead && u > 0.70f)
                {
                    int gx2 = (int)Math.Round(GridCx + Math.Cos(ang) * RX * (rho - 0.032f) * k);
                    int gy2 = (int)Math.Round(GridCy + Math.Sin(ang) * RY * (rho - 0.032f) * k);
                    Blk(p, gx2, gy2, pal[ci]);
                }
            }
        }

        // ================= 动效：展开（白闪 / 冲击环 / 刻界弧） =================

        private void DrawOpenFx(PxPainter p, uint[] pal, float t, float k)
        {
            // 盘心白闪：由大到小的菱形白块
            float oflash = 1f - PxMath.Seg(t, 0f, OpenDur * 0.30f);
            if (oflash > 0.02f)
            {
                int r = oflash > 0.66f ? 3 : oflash > 0.38f ? 2 : 1;
                for (int dy = -r; dy <= r; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        int m = Math.Abs(dx) + Math.Abs(dy);
                        if (m <= r) Blk(p, GridCx + dx, GridCy + dy, pal[m <= r - 1 ? CiWhite : CiPale]);
                    }
            }
            // 外扩阶梯冲击环（1 格厚；随盘面同步 k，不冲出画幅）
            float rq = PxMath.OutQuad(PxMath.Seg(t, 0.02f, OpenDur * 0.92f));
            if (rq > 0f && rq < 1f)
            {
                float rr = 0.32f + 0.72f * rq;
                int ci = rq < 0.35f ? CiPale : rq < 0.70f ? CiLyel : CiAmber;
                for (int gy = 0; gy < GridH; gy++)
                    for (int gx = 0; gx < GridW; gx++)
                    {
                        if (OnRing(gx - GridCx, gy - GridCy, rr, k, 0.55f))
                            Blk(p, gx, gy, pal[ci]);
                    }
            }
            // 刻界亮弧：贴着盘沿（ρ=0.978）绕场一周
            float pen = PxMath.InOutQuad(PxMath.Seg(t, OpenDur * 0.20f, OpenDur * 0.85f));
            if (pen > 0f && pen < 1f)
            {
                float head = -Pi * 0.5f + Tau * pen;
                const int n = 26;
                for (int j = 0; j <= n; j++)
                {
                    float u = (float)j / n;
                    float ang = head - (1f - u) * 0.70f;
                    int ci = u > 0.82f ? CiWhite : u > 0.60f ? CiPale : u > 0.40f ? CiLyel : u > 0.20f ? CiYellow : CiAmber;
                    int gx = (int)Math.Round(GridCx + Math.Cos(ang) * RX * 0.978f * k);
                    int gy = (int)Math.Round(GridCy + Math.Sin(ang) * RY * 0.978f * k);
                    Blk(p, gx, gy, pal[ci]);
                    if (u > 0.75f)
                    {
                        int gx2 = (int)Math.Round(GridCx + Math.Cos(ang) * RX * 1.020f * k);
                        int gy2 = (int)Math.Round(GridCy + Math.Sin(ang) * RY * 1.020f * k);
                        Blk(p, gx2, gy2, pal[ci]);
                    }
                }
            }
        }

        // ================= 动效：收域（亮环随盘面向心收拢） =================

        private void DrawCloseFx(PxPainter p, uint[] pal, float closeQ, float k)
        {
            int ci = closeQ < 0.45f ? CiLyel : closeQ < 0.80f ? CiAmber : CiYellow;
            for (int gy = 0; gy < GridH; gy++)
                for (int gx = 0; gx < GridW; gx++)
                {
                    if (OnRing(gx - GridCx, gy - GridCy, 0.985f, k, 0.55f))
                        Blk(p, gx, gy, pal[ci]);
                }
        }

        /// <summary>逻辑格 (lx,ly)（相对阵心）是否落在椭圆 ρ=<paramref name="rr"/>（按尺度 k）的 ±halfPx 格环带上。</summary>
        private static bool OnRing(float lx, float ly, float rr, float k, float halfPx)
        {
            float u = lx / (RX * k), v = ly / (RY * k);
            float rho = (float)Math.Sqrt(u * u + v * v);
            if (rho < 1e-3f) return false;
            float gx = u / (RX * k), gy = v / (RY * k);
            float grad = (float)Math.Sqrt(gx * gx + gy * gy) / rho;   // |∇ρ|（逻辑格单位）
            return Math.Abs(rho - rr) <= halfPx * grad;
        }

        // ================= 基础工具 =================

        private void Put(int gx, int gy, int ci)
        {
            if ((uint)gx >= (uint)GridW || (uint)gy >= (uint)GridH) return;
            _grid[gy * GridW + gx] = ci;
        }

        /// <summary>按「逻辑格坐标可能是小数」写格（四舍五入到整格）。</summary>
        private void PutF(float fx, float fy, int ci)
        {
            Put((int)Math.Round(fx), (int)Math.Round(fy), ci);
        }

        /// <summary>把逻辑格 (gx,gy) 画成画布上的 4×4 实心块（硬边、不透明、无抗锯齿）。</summary>
        private static void Blk(PxPainter p, int gx, int gy, uint col)
        {
            int x0 = gx * Block, y0 = gy * Block;
            for (int j = 0; j < Block; j++)
                for (int i = 0; i < Block; i++)
                    p.Put(x0 + i, y0 + j, col, 1f);
        }

        /// <summary>呼吸提亮：色阶整体上移一档（整阶跳变，不做半透明渐变）。</summary>
        private static int PulseUp(int ci)
        {
            switch (ci)
            {
                case CiOrangeRed: return CiOrange;
                case CiOrange: return CiAmber;
                case CiAmber: return CiYellow;
                case CiYellow: return CiLyel;
                case CiLyel: return CiPale;
                case CiPale: return CiWhite;
                default: return ci;
            }
        }

        /// <summary>呼吸提亮后的色号（hot 为假时原样返回）。</summary>
        private static int Hot(int ci, bool hot)
        {
            return hot ? PulseUp(ci) : ci;
        }

        /// <summary>是否在椭圆盘内（逻辑格坐标相对阵心，按尺度 k；rhoLimit 为归一化半径上限）。</summary>
        private static bool InEllipse(float lx, float ly, float k, float rhoLimit)
        {
            float u = lx / (RX * k), v = ly / (RY * k);
            return u * u + v * v <= rhoLimit * rhoLimit;
        }

        private static float Frac(float v) { return v - (float)Math.Floor(v); }

        private static float H1(float n)
        {
            float x = (float)Math.Sin(n * 12.9898 + 4.1) * 43758.5453f;
            return x - (float)Math.Floor(x);
        }

        private static float H2(int a, int b)
        {
            float x = (float)Math.Sin(a * 127.1f + b * 311.7f + 1.3f) * 43758.5453f;
            return x - (float)Math.Floor(x);
        }
    }
}