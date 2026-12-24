namespace Code.Combat.Fx.PixelFx
{
    /// <summary>像素场景排序槽（实际 Unity sortingLayer ID 由 PxStage 解析；Ground = World.world / 低于 Objects 的层）。</summary>
    public enum PxSortingSlot
    {
        /// <summary>地表层（World.world 地图排序层，低于 Objects 单位层）：压在真实地表上、单位/树/建筑精灵之下。</summary>
        Ground = 0,
        /// <summary>单位层（Objects）：真实单位/单位特效所在层，仅作相对顺序参照。</summary>
        Units = 1,
        /// <summary>屏幕覆盖层（MapOverlay，缺失时退化到 EffectsTop/Objects）：技巧主体/命中/贴身/顶层所在层，画在单位之上。</summary>
        Screen = 2
    }

    /// <summary>各语义层的默认锚点口径（调用方据此选锚点，不再各自散写偏移/魔法值）。</summary>
    public enum PxAnchorRule
    {
        /// <summary>施法者脚底地面点（current_position，不取胸腹 +0.35、不随跳跃/飞行上浮，逐帧跟随）。</summary>
        FootGround,
        /// <summary>地面落点/目标脚下地面点。</summary>
        GroundPoint,
        /// <summary>自身（自施者/受击者身体点）。</summary>
        SelfBody,
        /// <summary>自身或目标点（按技巧 Anchor 决定）。</summary>
        SelfOrTarget,
        /// <summary>屏幕/顶层，不贴世界单位。</summary>
        Screen
    }

    /// <summary>像素特效语义层：集中定义「排序层槽位 + order 区间 + 默认 order + 默认锚点」，调用方只选语义层。</summary>
    public enum PxRenderLayer
    {
        /// <summary>领域场：地表层、单位之下（世界地图层 order 30000..30019），锚点 = 施法者脚底地面。</summary>
        Field = 0,
        /// <summary>地面落点/AoE/大范围爆炸：地表层、单位/树/建筑之下（世界地图层 order 30020..30059），锚点 = 地面落点。</summary>
        UnitGround = 1,
        /// <summary>被动常驻后层（角色身后/护盾背面）：屏幕层低 order，画在单位之上。</summary>
        PassiveBack = 2,
        /// <summary>被动常驻前层（身周微粒/体表光）：屏幕层低 order，画在单位之上。</summary>
        Passive = 3,
        /// <summary>技巧辅助/命中反馈/瞬间被动层：屏幕层 20..39。</summary>
        Overlay = 4,
        /// <summary>技巧主体（贴身斩击/投射物/光束/搏斗）：屏幕层 20..39。</summary>
        Main = 5,
        /// <summary>顶层（屏幕叠加/顶层特效，SpriteRenderer，永远在 IMGUI 面板之下）：屏幕层 1000..1099。</summary>
        Top = 6
    }

    /// <summary>
    /// 像素特效呈现层统一口径（唯一事实来源）：
    ///   · 排序层：地面类 Field / UnitGround 走 <see cref="PxSortingSlot.Ground"/>（WorldBox 世界地图层 = World.world 的 sortingLayerID，
    ///     压在真实地表之上、Objects 单位/树/建筑之下）；其余语义层走 <see cref="PxSortingSlot.Screen"/>（MapOverlay，缺失时退化 EffectsTop/Objects，单位之上）。
    ///     反编译核实：WorldBox 地图 SpriteRenderer 的排序层（MapLayer.create 复制 World.world 层）低于 Objects；
    ///     实际运行只确认存在 Objects / MapOverlay / Debug（EffectsBack/EffectsTop 仅部分原版路径按名尝试），
    ///     因此 Ground 槽直接取 World.world 的地图层（保证不落到默认 layer 0），Screen 槽优先 MapOverlay。
    ///   · order：Ground 槽沿用既有 FxLayer.Ground 地表基准 30000+order（实测高于地形像素、低于 Objects）：
    ///     Field 30000..30019（默认 30008），UnitGround 30020..30059（默认 30024，高于领域、仍在单位之下）；
    ///     Screen 槽：PassiveBack 0..19（默认 5）/ Passive 0..19（默认 6）/ Overlay 20..39（默认 30）/ Main 20..39（默认 34）/ Top 1000..1099（默认 1000）。
    ///   · 相对顺序（跨槽 rank = 槽位*SlotStride + order）：
    ///       地形 &lt; Field(30008) &lt; UnitGround(30024) &lt; 单位/树/建筑(Objects, 1,000,000) &lt; PassiveBack(1,000,005) &lt; Passive(1,000,006)
    ///       &lt; Overlay(1,000,030) &lt; Main(1,000,034) &lt; Top(1,001,000) &lt; IMGUI 面板（SpriteRenderer 永不越过 Canvas）。
    ///   · 辉光层：与底色同排序层、order = 底色 order + 1（成对，绝不分离）；见 <see cref="LightOrderAfter"/>。
    ///   · 兜底：若运行时找不到任何低于 Objects 的排序层，Ground 槽退化到 Objects 并用负 order（FallbackOrderOf：Field -220 / UnitGround -200），
    ///     仍贴在真实单位之下；正常世界不会走到该分支。
    ///   · 锚点：Field = 施法者脚底地面且逐帧跟随；UnitGround = 地面落点/目标脚下；其余按 SelfBody/SelfOrTarget/Screen。
    /// </summary>
    public static class PxRenderLayers
    {
        /// <summary>与 CombatFxCore FxLayer.Ground 相同的地表层 order 基准（高于地形像素）。</summary>
        public const int GroundOrderBase = 30000;
        /// <summary>UnitGround 的地表层 order 基准（高于 Field，仍低于 Objects）。</summary>
        public const int UnitGroundOrderBase = 30020;
        /// <summary>跨槽位比较时每个排序槽占的 order 跨度（大于任何层内 order 区间）。</summary>
        public const int SlotStride = 1000000;

        /// <summary>Ground 槽退化到 Objects 时 Field 用的负 order（低于真实单位）。</summary>
        public const int FallbackFieldOrder = -220;
        /// <summary>Ground 槽退化到 Objects 时 UnitGround 用的负 order（高于 Field、低于真实单位）。</summary>
        public const int FallbackUnitGroundOrder = -200;

        public static PxSortingSlot SlotOf(PxRenderLayer pLayer)
        {
            switch (pLayer)
            {
                case PxRenderLayer.Field:
                case PxRenderLayer.UnitGround:
                    return PxSortingSlot.Ground;
                default:
                    return PxSortingSlot.Screen;
            }
        }

        /// <summary>该语义槽期望的原版排序层名称（Ground 槽实际优先取 World.world 的地图排序层；Screen 槽优先 MapOverlay）。</summary>
        public static string SortingLayerNameOf(PxSortingSlot pSlot)
        {
            switch (pSlot)
            {
                case PxSortingSlot.Ground: return "world/map (World.world SpriteRenderer sortingLayer)";
                case PxSortingSlot.Units: return "Objects";
                default: return "MapOverlay";
            }
        }

        public static int DefaultOrderOf(PxRenderLayer pLayer)
        {
            switch (pLayer)
            {
                case PxRenderLayer.Field: return GroundOrderBase + 8;
                case PxRenderLayer.UnitGround: return UnitGroundOrderBase + 4;
                case PxRenderLayer.PassiveBack: return 5;
                case PxRenderLayer.Passive: return 6;
                case PxRenderLayer.Overlay: return 30;
                case PxRenderLayer.Main: return 34;
                default: return 1000;
            }
        }

        /// <summary>Ground 槽退化到 Objects 时用的负 order（正常世界不会用到）。</summary>
        public static int FallbackOrderOf(PxRenderLayer pLayer)
        {
            switch (pLayer)
            {
                case PxRenderLayer.Field: return FallbackFieldOrder;
                case PxRenderLayer.UnitGround: return FallbackUnitGroundOrder;
                default: return 0;
            }
        }

        public static int MinOrderOf(PxRenderLayer pLayer)
        {
            switch (pLayer)
            {
                case PxRenderLayer.Field: return GroundOrderBase;
                case PxRenderLayer.UnitGround: return UnitGroundOrderBase;
                case PxRenderLayer.PassiveBack: return 0;
                case PxRenderLayer.Passive: return 0;
                case PxRenderLayer.Overlay: return 20;
                case PxRenderLayer.Main: return 20;
                default: return 1000;
            }
        }

        public static int MaxOrderOf(PxRenderLayer pLayer)
        {
            switch (pLayer)
            {
                case PxRenderLayer.Field: return GroundOrderBase + 19;
                case PxRenderLayer.UnitGround: return UnitGroundOrderBase + 39;
                case PxRenderLayer.PassiveBack: return 19;
                case PxRenderLayer.Passive: return 19;
                case PxRenderLayer.Overlay: return 39;
                case PxRenderLayer.Main: return 39;
                default: return 1099;
            }
        }

        public static PxAnchorRule AnchorOf(PxRenderLayer pLayer)
        {
            switch (pLayer)
            {
                case PxRenderLayer.Field: return PxAnchorRule.FootGround;
                case PxRenderLayer.UnitGround: return PxAnchorRule.GroundPoint;
                case PxRenderLayer.PassiveBack:
                case PxRenderLayer.Passive: return PxAnchorRule.SelfBody;
                case PxRenderLayer.Overlay: return PxAnchorRule.SelfOrTarget;
                case PxRenderLayer.Main: return PxAnchorRule.SelfOrTarget;
                default: return PxAnchorRule.Screen;
            }
        }

        /// <summary>辉光层与底色层成对：order 恒等于底色 order + 1（同排序层）。</summary>
        public static int LightOrderAfter(int pBaseOrder)
        {
            return pBaseOrder + 1;
        }

        /// <summary>默认底色 order 对应的辉光 order（+1，仍在层区间内）。</summary>
        public static int LightOrderOf(PxRenderLayer pLayer)
        {
            return LightOrderAfter(DefaultOrderOf(pLayer));
        }

        /// <summary>跨排序槽的可比值：槽位 * SlotStride + order。</summary>
        public static int CrossRankOf(PxRenderLayer pLayer)
        {
            return (int)SlotOf(pLayer) * SlotStride + DefaultOrderOf(pLayer);
        }

        /// <summary>真实单位（Objects 槽、order 0）的可比参照值。</summary>
        public static int UnitsCrossRank
        {
            get { return (int)PxSortingSlot.Units * SlotStride; }
        }

        /// <summary>该语义层是否画在真实单位之下（Field 领域场 + UnitGround 地面落点/AoE/爆炸，以及退化 order）。</summary>
        public static bool IsBelowUnits(PxRenderLayer pLayer)
        {
            return (int)SlotOf(pLayer) < (int)PxSortingSlot.Units;
        }
    }
}
