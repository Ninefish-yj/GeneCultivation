using System;
using System.Collections.Generic;

// 被动显化演出表：纯数据 + 纯判定，不引 UnityEngine，便于单元测试直接跑。
// 口径（九律被动「三拍演出」）：
//   每条被动 = 3 层内容（起手：该律持有者手/脚下 → 落点：按机制半径铺开 → 余韵：受击者/地面留痕）
//            + 1 层「律名落印」law-seal（余韵拍在落点脚前地面落 1 枚律名小篆：2 字并排、小档 12×14、
//              不铺环不绕圈不压单位本体、微上浮渐淡 1.5s）＝ 每次触发 4 层。
//   单次触发总层数 ≤ MaxLayersPerTrigger(4)；被动层一律不加 highPriority；常驻层一条途径最多 1 层、只贴自己
//   （既有 4 条：003 热尘 / 004 手部热雾 / 006 心口光核 / 008 灰壳）。
//   图元优先复用 PxEffects 既有 id；既有 id 表达不出来的走本目录新增的程序化专属图元（不新造美术、不用帧书）。
//   小篆字形底本崇羲篆體（CC-BY-ND-3.0-TW）二值点阵，见 PxSealGlyphs；火律取域称前 2 字、水律取律名 2 字。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 被动演出锚点（相对「该律持有者 owner」与「受击者 victim」）：
    /// 命中型被动 owner = 施法者；受击型被动 owner = 受击者自身。
    /// </summary>
    public enum PxPassiveAnchor
    {
        /// <summary>受击者脚下落点（地面）。</summary>
        Ground = 0,
        /// <summary>受击者躯干（脚上 0.20 格）。</summary>
        Body = 1,
        /// <summary>受击者胸口（脚上 0.40 格；贴身 overlay）。</summary>
        Chest = 2,
        /// <summary>该律持有者脚下（命中型=施法者脚底；起手层用）。</summary>
        OwnerFoot = 3,
        /// <summary>该律持有者手位（脚 + 朝向目标 0.35 格 / 上 0.55 格；起手层用）。</summary>
        OwnerHand = 4
    }

    /// <summary>一层被动演出的投递规格。</summary>
    public struct PxPassiveFxSpec
    {
        /// <summary>特效 id（必须在 PxEffects 注册表中存在）。</summary>
        public readonly string Fx;
        /// <summary>相对触发帧的延时（秒）。</summary>
        public readonly float T;
        /// <summary>锚点口径。</summary>
        public readonly PxPassiveAnchor Anchor;
        /// <summary>语义排序层。</summary>
        public readonly PxRenderLayer Layer;
        /// <summary>透明度（0~1）。</summary>
        public readonly float Alpha;
        /// <summary>非拟合层的画布缩放系数（WorldTilesOf(画布宽, Scale)）。</summary>
        public readonly float Scale;
        /// <summary>
        /// &gt;0：按格拟合（地面环/铺场的可见半径 = 该格数，走 PxStage.Play 的 pFitRadiusTiles）；
        /// 该层要求 fx 实现 <see cref="IPxDomainFieldEffect"/>（DiskRadiusPx = 画布可见半径 px）。0 = 不拟合。
        /// </summary>
        public readonly float FitRadiusTiles;
        /// <summary>锚点额外 Y 偏移（格，向上为正）。</summary>
        public readonly float OffsetY;
        /// <summary>沿施法者→受击者方向镜像（效果内部 +x 视为朝目标；施法者在目标右侧时翻转）。</summary>
        public readonly bool Mirror;
        /// <summary>跟随锚点单位（PxStage.Play 的 pFollow：贴身裂纹/火核类随单位移动）。</summary>
        public readonly bool Follow;
        /// <summary>本层语义标签（caster/ignite/scorch/gust/slow/mud/tide/trace/recover/rebirth/spike/press 等）。</summary>
        public readonly string[] Tags;

        public PxPassiveFxSpec(string pFx, float pT, PxPassiveAnchor pAnchor, PxRenderLayer pLayer,
            float pAlpha = 1f, float pScale = 1f, float pFitRadiusTiles = 0f,
            float pOffsetY = 0f, bool pMirror = false, bool pFollow = false,
            params string[] pTags)
        {
            Fx = pFx;
            T = pT;
            Anchor = pAnchor;
            Layer = pLayer;
            Alpha = pAlpha;
            Scale = pScale;
            FitRadiusTiles = pFitRadiusTiles;
            OffsetY = pOffsetY;
            Mirror = pMirror;
            Follow = pFollow;
            Tags = pTags ?? Array.Empty<string>();
        }
    }

    /// <summary>律名落印层规格（固定走 law-seal 图元；文本按律在表里写死，运行时不拼字）。</summary>
    public struct PxPassiveSealSpec
    {
        /// <summary>落印文本：固定 2 字（火律 = 域称前 2 字，水律 = 律名），小档 12×14 两字并排。</summary>
        public readonly string Text;
        /// <summary>true = 水律冷青色板；false = 火律暖金色板。</summary>
        public readonly bool Water;
        /// <summary>相对触发帧的延时（秒）：落在余韵拍。</summary>
        public readonly float T;
        /// <summary>锚点口径：恒为落点地面（受击者脚底），字心落在脚前地面一行，不压单位本体。</summary>
        public readonly PxPassiveAnchor Anchor;
        /// <summary>语义排序层：恒为地表层 UnitGround（压在单位精灵之下）。</summary>
        public readonly PxRenderLayer Layer;
        /// <summary>透明度（0~1）。</summary>
        public readonly float Alpha;
        public readonly string[] Tags;

        public PxPassiveSealSpec(string pText, bool pWater,
            float pT, PxPassiveAnchor pAnchor, PxRenderLayer pLayer,
            float pAlpha = 1f, params string[] pTags)
        {
            Text = pText;
            Water = pWater;
            T = pT;
            Anchor = pAnchor;
            Layer = pLayer;
            Alpha = pAlpha;
            Tags = pTags ?? Array.Empty<string>();
        }
    }

    /// <summary>一条途径被动的全部演出规格。</summary>
    public sealed class PxPassiveSpec
    {
        /// <summary>途径入口 id（sprite_001..009 / sprite_137..145）。</summary>
        public readonly string EntryId;
        /// <summary>律名（注释 / 排障 / 预览用，不参与演出）。</summary>
        public readonly string LawName;
        /// <summary>机制半径（格）：对应被动表标称半径；0 = 仅自身（受击型免死）。</summary>
        public readonly float RadiusTiles;
        /// <summary>三拍文字（起手 / 命中或受击 / 余韵；预览卡片与文档共用）。</summary>
        public readonly string[] Beats;
        /// <summary>命中触发演出（命中型，3 层）；空 = 非命中触发。</summary>
        public readonly IReadOnlyList<PxPassiveFxSpec> Hit;
        /// <summary>受击触发演出（受击型：余烬不熄 / 涅槃 / 回澜 / 归墟，3 层）；空 = 非受击触发。</summary>
        public readonly IReadOnlyList<PxPassiveFxSpec> Struck;
        /// <summary>律名落印层（每律必配；计入单次触发 4 层预算）。</summary>
        public readonly PxPassiveSealSpec Seal;
        /// <summary>常驻层规格；null = 无常驻显形。</summary>
        public readonly PxPassiveFxSpec? Live;

        public PxPassiveSpec(string pEntryId, string pLawName, float pRadiusTiles, string[] pBeats,
            PxPassiveFxSpec[] pHit, PxPassiveFxSpec[] pStruck, PxPassiveSealSpec pSeal, PxPassiveFxSpec? pLive)
        {
            EntryId = pEntryId;
            LawName = pLawName;
            RadiusTiles = pRadiusTiles;
            Beats = pBeats ?? Array.Empty<string>();
            Hit = pHit ?? Array.Empty<PxPassiveFxSpec>();
            Struck = pStruck ?? Array.Empty<PxPassiveFxSpec>();
            Seal = pSeal;
            Live = pLive;
        }

        /// <summary>实际触发槽（命中型取 Hit，受击型取 Struck）。</summary>
        public IReadOnlyList<PxPassiveFxSpec> Active { get { return Hit.Count > 0 ? Hit : Struck; } }

        /// <summary>实际触发总层数（内容层 + 落印层）。</summary>
        public int TriggerLayerCount { get { return Active.Count + 1; } }
    }

    /// <summary>
    /// 火/水九律被动显化表（三拍演出 + 律名落印）。
    /// 火 001..009：引火/薪火/焚风/熔骨/燎原/心火/焚天/余烬不熄/涅槃；
    /// 水 137..145：引露/汇流/渗蚀/潜针/漫潮/沉渊/倾天/回澜/归墟。
    /// </summary>
    public static class PxPassiveFxTable
    {
        /// <summary>单次触发的总层数上限（被动演出预算；挤掉可接受，不抬 PxStage.MaxLive）。</summary>
        public const int MaxLayersPerTrigger = 4;
        /// <summary>每条被动实际触发槽的最少层数（三拍：起手 / 落点 / 余韵）。</summary>
        public const int MinLayersPerTrigger = 3;
        /// <summary>内容层上限（3 拍；另 1 层固定给律名落印）。</summary>
        public const int MaxContentLayers = 3;
        /// <summary>常驻层条数上限（既有 4 条：003 热尘 / 004 热雾 / 006 光核 / 008 灰壳）。</summary>
        public const int MaxLiveLayers = 4;
        /// <summary>律名落印图元 id（PxLawSeal）。</summary>
        public const string SealFx = "law-seal";
        /// <summary>落印文本字数：固定 2 字（不铺环、不重复）。</summary>
        public const int SealTextChars = 2;

        /// <summary>
        /// 本次专属演出覆盖的 8 条途径被动：entryId → 语义母题标签（点燃 / 气浪 / 熔痕 / 焦土 / 滞涩 / 水痕 / 淤泥 / 大潮）。
        /// 每条三拍都由「小篆落印起手 + 专属母题主拍 + 余韵留痕」组成；母题图元见 <see cref="DedicatedFx"/>。
        /// </summary>
        public static readonly IReadOnlyDictionary<string, string> TargetPassives =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "sprite_001", "点燃" },
                { "sprite_003", "气浪" },
                { "sprite_004", "熔痕" },
                { "sprite_005", "焦土" },
                { "sprite_137", "滞涩" },
                { "sprite_138", "水痕" },
                { "sprite_141", "淤泥" },
                { "sprite_143", "大潮" }
            };

        /// <summary>
        /// 专属被动母题图元 id 集：命中目标被动三拍所引用的全部程序化母题（含复用既有母题与本次新增）。
        /// 与 <see cref="GenericPlaceholderFx"/> 对照：目标被动不允许只贴现成状态贴图 / 通用命中反馈。
        /// </summary>
        public static readonly IReadOnlyCollection<string> DedicatedFx = new HashSet<string>(StringComparer.Ordinal)
        {
            "ember-motes", "ember-flick", "ember-return",          // 001 引火：火星迸散 / 火舌 / 余温回卷
            "dust-gust", "gust-arc",                              // 003 焚风：热风尘带 / 前推弧状热浪
            "magma-drop", "magma-crack", "fracture-red", "dissolve-burn", // 004 熔骨：熔滴 / 熔裂痕 / 破防红纹 / 熔身余烬
            "scorch-crack",                                       // 005 燎原：焦黑分叉裂纹 + 余烬
            "mist-motes", "stick-thread", "ripples",              // 137 引露：水汽 / 粘滞水丝 / 涟漪
            "flow-line", "ripples",                               // 138 汇流：蜿蜒水线 / 回流涟漪
            "mud-tide", "ripples",                                // 141 漫潮：泥滩漫开 / 回纹
            "wave-fall", "wave-crash"                             // 143 倾天：巨浪拍落 / 破浪退潮
        };

        /// <summary>
        /// 通用占位反馈（原版状态贴图 / 上游通用特效）：目标被动的三拍不得引用这些 id。
        /// </summary>
        public static readonly IReadOnlyCollection<string> GenericPlaceholderFx = new HashSet<string>(StringComparer.Ordinal)
        {
            "burning", "heal", "resurrection"
        };

        private const PxRenderLayer G = PxRenderLayer.UnitGround;
        private const PxRenderLayer O = PxRenderLayer.Overlay;
        private const PxRenderLayer PB = PxRenderLayer.PassiveBack;
        private const PxRenderLayer P = PxRenderLayer.Passive;

        /// <summary>火之九律入口 id。</summary>
        public static readonly string[] FireIds =
        {
            "sprite_001", "sprite_002", "sprite_003", "sprite_004", "sprite_005",
            "sprite_006", "sprite_007", "sprite_008", "sprite_009"
        };

        /// <summary>水之九律入口 id。</summary>
        public static readonly string[] WaterIds =
        {
            "sprite_137", "sprite_138", "sprite_139", "sprite_140", "sprite_141",
            "sprite_142", "sprite_143", "sprite_144", "sprite_145"
        };

        private static readonly Dictionary<string, PxPassiveSpec> Table = Build();

        private static PxPassiveFxSpec L(string pFx, float pT, PxPassiveAnchor pAnchor, PxRenderLayer pLayer,
            float pAlpha, float pScale, float pFit = 0f,
            float pOffsetY = 0f, bool pMirror = false, bool pFollow = false,
            params string[] pTags)
        {
            return new PxPassiveFxSpec(pFx, pT, pAnchor, pLayer, pAlpha, pScale, pFit, pOffsetY, pMirror, pFollow, pTags);
        }

        /// <summary>火律落印：域称前 2 字（余温/续薪/焦风/销骨/原火/心炉/焚天/不熄/归位），落在落点地面。</summary>
        private static PxPassiveSealSpec FireSeal(int pIdx, float pT, float pAlpha = 0.95f)
        {
            string dom = PxSealGlyphs.DomainTexts[pIdx];
            return new PxPassiveSealSpec(dom.Substring(0, 2), false,
                pT, PxPassiveAnchor.Ground, G, pAlpha, "seal");
        }

        /// <summary>水律落印：律名 2 字（引露…归墟），落在落点地面。</summary>
        private static PxPassiveSealSpec WaterSeal(int pIdx, float pT, float pAlpha = 0.95f)
        {
            string law = PxSealGlyphs.WaterTexts[pIdx];
            return new PxPassiveSealSpec(law, true, pT, PxPassiveAnchor.Ground, G, pAlpha, "seal");
        }

        private static Dictionary<string, PxPassiveSpec> Build()
        {
            var map = new Dictionary<string, PxPassiveSpec>(18, StringComparer.Ordinal);

            // ─────────────────────────── 火之九律 ───────────────────────────

            // 001 引火（低量级 0.8 格）：指间火星迸起 → 目标身上细火苗 → 余温火星回卷攻击者 + 落印「余温」
            Add(map, new PxPassiveSpec("sprite_001", "引火", 0.8f,
                new[]
                {
                    "起手：指间火星迸起", "命中：目标身上窜起细火苗", "余韵：余温火星回卷攻击者 + 落印「余温」"
                },
                new[]
                {
                    L("ember-motes", 0f, PxPassiveAnchor.OwnerHand, O, 0.95f, 0.55f, 0f, 0f, true, false, "caster"),
                    L("ember-flick", 0.10f, PxPassiveAnchor.Chest, O, 1f, 0.70f, 0f, 0f, true, false, "ignite"),
                    L("ember-return", 0.45f, PxPassiveAnchor.Ground, O, 0.90f, 0.65f, 0f, 0f, true, false, "residue")
                },
                Array.Empty<PxPassiveFxSpec>(),
                FireSeal(0, 0.50f), null));

            // 002 薪火（火场 3.0 格）：自身脚下火环由内向外铺开（3s 火场）→ 场内目标被点燃 → 烬火升腾；常驻热尘
            Add(map, new PxPassiveSpec("sprite_002", "薪火", 3.0f,
                new[]
                {
                    "起手：自身脚下火环由内向外铺开（3s 火场）", "命中：场内目标被点燃", "余韵：烬火升腾 + 落印「续薪」（常驻热尘）"
                },
                new[]
                {
                    L("fire-ring", 0f, PxPassiveAnchor.OwnerFoot, G, 0.80f, 1f, 3.0f, 0f, false, false, "field"),
                    L("burning", 0.22f, PxPassiveAnchor.Chest, O, 0.95f, 0.65f, 0f, 0f, false, false, "ignite"),
                    L("ember-motes", 0.55f, PxPassiveAnchor.Ground, G, 0.75f, 0.70f, 0f, 0f, true, false, "residue")
                },
                Array.Empty<PxPassiveFxSpec>(),
                FireSeal(1, 0.60f),
                L("fireflies", 0f, PxPassiveAnchor.Body, P, 0.45f, 0.35f, 0f, 0.2f, false, false)));

            // 003 焚风（1.8 格）：脚下热风尘带掀出 → 落点前推弧状气浪（目标被推 1 格）→ 残尘夹火星；常驻热尘
            Add(map, new PxPassiveSpec("sprite_003", "焚风", 1.8f,
                new[]
                {
                    "起手：脚下热风尘带朝目标掀出", "命中：落点前推弧状热浪掀起（目标被推 1 格）", "余韵：残尘夹火星散尽 + 落印「焦风」"
                },
                new[]
                {
                    L("dust-gust", 0f, PxPassiveAnchor.OwnerFoot, G, 0.95f, 0.70f, 0f, 0f, true, false, "caster"),
                    L("gust-arc", 0.08f, PxPassiveAnchor.Ground, G, 0.95f, 1f, 1.8f, 0f, true, false, "gust"),
                    L("ember-motes", 0.55f, PxPassiveAnchor.Ground, G, 0.80f, 0.65f, 0f, 0f, true, false, "residue")
                },
                Array.Empty<PxPassiveFxSpec>(),
                FireSeal(2, 0.60f), null));

            // 004 熔骨（1.4 格）：指间熔滴坠落 → 地面熔裂痕 + 破防泛红裂纹 → 熔渣余火 + 落印「销骨」；常驻手部热雾
            Add(map, new PxPassiveSpec("sprite_004", "熔骨", 1.4f,
                new[]
                {
                    "起手：指间熔滴坠落", "命中：地面熔裂痕 + 目标身上破防泛红裂纹", "余韵：熔渣余火 + 落印「销骨」（常驻手部热雾）"
                },
                new[]
                {
                    L("magma-drop", 0f, PxPassiveAnchor.OwnerHand, O, 1f, 0.60f, 0f, 0f, false, false, "caster"),
                    L("magma-crack", 0.08f, PxPassiveAnchor.Ground, G, 1f, 1f, 1.4f, 0f, false, false, "scorch"),
                    L("fracture-red", 0.16f, PxPassiveAnchor.Chest, O, 0.95f, 0.70f, 0f, 0f, false, true, "break")
                },
                Array.Empty<PxPassiveFxSpec>(),
                FireSeal(3, 0.45f),
                L("dissolve-burn", 0f, PxPassiveAnchor.Body, P, 0.50f, 0.40f, 0f, 0f, false, false)));

            // 005 燎原（4.5 格）：脚下火星燎起 → 落点焦黑裂纹向外铺开（4s 火场）→ 燎原余烬升腾 + 落印「原火」
            Add(map, new PxPassiveSpec("sprite_005", "燎原", 4.5f,
                new[]
                {
                    "起手：脚下火星燎起", "命中：地面焦黑裂纹向外铺开（4s 火场）", "余韵：燎原余烬升腾 + 落印「原火」"
                },
                new[]
                {
                    L("ember-motes", 0f, PxPassiveAnchor.OwnerFoot, G, 0.90f, 0.75f, 0f, 0f, true, false, "caster", "scorch"),
                    L("scorch-crack", 0.08f, PxPassiveAnchor.Ground, G, 0.85f, 1f, 4.5f, 0f, false, false, "scorch"),
                    L("ember-motes", 0.90f, PxPassiveAnchor.Ground, G, 0.75f, 0.90f, 0f, 0f, true, false, "residue")
                },
                Array.Empty<PxPassiveFxSpec>(),
                FireSeal(4, 0.90f), null));

            // 006 心火（1.4 格）：指尖凝出深红火种 → 目标胸口火芯亮起（小而深）→ 暗红内烧脉动 + 落印「心炉」；常驻心口光核
            Add(map, new PxPassiveSpec("sprite_006", "心火", 1.4f,
                new[]
                {
                    "起手：指尖凝出深红火种", "命中：目标胸口一簇火芯亮起（小而深）", "余韵：暗红内烧脉动 + 落印「心炉」（常驻心口光核）"
                },
                new[]
                {
                    L("fire-seed", 0f, PxPassiveAnchor.OwnerHand, O, 1f, 0.60f, 0f, 0f, false, false, "caster"),
                    L("heart-core", 0.10f, PxPassiveAnchor.Chest, O, 1f, 0.80f, 0f, 0f, false, true, "core"),
                    L("inner-burn", 0.40f, PxPassiveAnchor.Chest, O, 0.95f, 0.80f, 0f, 0f, false, true, "inner")
                },
                Array.Empty<PxPassiveFxSpec>(),
                FireSeal(5, 0.50f),
                L("fire-core", 0f, PxPassiveAnchor.Body, P, 0.85f, 0.40f, 0f, 0f, false, false)));

            // 007 焚天（2.5 格）：高空光柱垂直劈下 → 落点大爆 → 余火环 + 落印「焚天」
            Add(map, new PxPassiveSpec("sprite_007", "焚天", 2.5f,
                new[]
                {
                    "起手：高空光柱垂直劈下", "命中：落点大爆", "余韵：余火环贴地烧开 + 落印「焚天」"
                },
                new[]
                {
                    L("flame-pillar", 0.10f, PxPassiveAnchor.Ground, G, 0.95f, 0.80f, 0f, 0f, false, false, "pillar"),
                    L("fire-burst", 0.42f, PxPassiveAnchor.Ground, G, 1f, 0.90f, 0f, 0f, false, false, "burst"),
                    L("fire-ring", 0.75f, PxPassiveAnchor.Ground, G, 0.80f, 1f, 2.5f, 0f, false, false, "scorch")
                },
                Array.Empty<PxPassiveFxSpec>(),
                FireSeal(6, 0.80f), null));

            // 008 余烬不熄（受击型，仅自身）：灰壳碎裂 → 余烬自四周聚回胸口 → 回血暖光 + 落印「不熄」；常驻灰壳
            Add(map, new PxPassiveSpec("sprite_008", "余烬不熄", 0f,
                new[]
                {
                    "受击：灰壳碎裂", "回聚：余烬自四周聚回胸口", "余韵：回血暖光 + 落印「不熄」（常驻灰壳）"
                },
                Array.Empty<PxPassiveFxSpec>(),
                new[]
                {
                    L("ash-shell", 0f, PxPassiveAnchor.Chest, O, 1f, 0.80f, 0f, 0f, false, true, "shell"),
                    L("ember-gather", 0.45f, PxPassiveAnchor.Chest, O, 1f, 0.80f, 0f, 0f, false, true, "gather"),
                    L("heal", 0.95f, PxPassiveAnchor.Chest, O, 0.85f, 0.75f, 0f, 0f, false, false, "recover")
                },
                FireSeal(7, 1.00f),
                L("fire-shield", 0f, PxPassiveAnchor.Body, PB, 0.45f, 0.50f, 0f, 0f, false, false)));

            // 009 涅槃（受击型，火环 5.0 格）：火焰自足底卷起包住全身 → 重生光翼展开 → 火环外扩 + 落印「归位」
            Add(map, new PxPassiveSpec("sprite_009", "涅槃", 5.0f,
                new[]
                {
                    "受击：火焰自足底卷起包住全身", "展开：重生光翼展开", "余韵：火环外扩（5 格） + 落印「归位」"
                },
                Array.Empty<PxPassiveFxSpec>(),
                new[]
                {
                    L("flame-curl", 0f, PxPassiveAnchor.Ground, G, 1f, 0.85f, 0f, 0f, false, false, "wrap"),
                    L("phoenix-wings", 0.60f, PxPassiveAnchor.Chest, O, 1f, 0.90f, 0f, 0f, false, false, "wings"),
                    L("fire-ring", 0.95f, PxPassiveAnchor.Ground, G, 0.85f, 1f, 5.0f, 0f, false, false, "rebirth")
                },
                FireSeal(8, 1.00f), null));

            // ─────────────────────────── 水之九律 ───────────────────────────

            // 137 引露（低量级 1.2 格）：指间水汽凝珠 → 粘滞水丝贴身垂落拖拽 → 涟漪荡开 + 滞涩水痕 + 落印「引露」
            Add(map, new PxPassiveSpec("sprite_137", "引露", 1.2f,
                new[]
                {
                    "起手：指间水汽凝珠", "命中：粘滞水丝贴身垂落拖拽", "余韵：涟漪荡开 + 滞涩水痕 + 落印「引露」"
                },
                new[]
                {
                    L("mist-motes", 0f, PxPassiveAnchor.OwnerHand, O, 0.90f, 0.55f, 0f, 0f, true, false, "caster"),
                    L("stick-thread", 0.12f, PxPassiveAnchor.Body, O, 1f, 0.80f, 0f, 0f, false, false, "drop", "slow"),
                    L("ripples", 0.32f, PxPassiveAnchor.Ground, G, 0.85f, 1f, 1.2f, 0f, false, false, "trace", "slow")
                },
                Array.Empty<PxPassiveFxSpec>(),
                WaterSeal(0, 0.45f), null));

            // 138 汇流（1.6 格）：脚下水线向目标淌出 → 落点水线自脚下向外汇入成流 → 涟漪 + 滞涩 + 落印「汇流」
            Add(map, new PxPassiveSpec("sprite_138", "汇流", 1.6f,
                new[]
                {
                    "起手：脚下水线向目标淌出", "命中：水线自脚下向外汇入成流", "余韵：涟漪荡开 + 滞涩 + 落印「汇流」"
                },
                new[]
                {
                    L("flow-line", 0f, PxPassiveAnchor.OwnerFoot, G, 0.85f, 1f, 1.0f, 0f, true, false, "caster"),
                    L("flow-line", 0.12f, PxPassiveAnchor.Ground, G, 0.95f, 1f, 1.6f, 0f, false, false, "field"),
                    L("ripples", 0.45f, PxPassiveAnchor.Ground, G, 0.70f, 1f, 1.4f, 0f, false, false, "trace", "slow")
                },
                Array.Empty<PxPassiveFxSpec>(),
                WaterSeal(1, 0.50f), null));

            // 139 渗蚀（1.8 格）：指尖酸雾涌出 → 酸雾水汽从落点渗开 → 毒潭酸泡留着 + 滞涩 + 落印「渗蚀」
            Add(map, new PxPassiveSpec("sprite_139", "渗蚀", 1.8f,
                new[]
                {
                    "起手：指尖酸雾涌出", "命中：酸雾水汽从落点渗开", "余韵：毒潭酸泡留着 + 滞涩 + 落印「渗蚀」"
                },
                new[]
                {
                    L("mist-motes", 0f, PxPassiveAnchor.OwnerHand, O, 0.90f, 0.55f, 0f, 0f, true, false, "caster"),
                    L("acid-seep", 0.08f, PxPassiveAnchor.Ground, G, 0.95f, 1f, 1.8f, 0f, false, false, "acid", "slow"),
                    L("toxic-puddle", 0.30f, PxPassiveAnchor.Ground, G, 0.90f, 1f, 1.4f, 0f, false, false, "acid", "bubbles")
                },
                Array.Empty<PxPassiveFxSpec>(),
                WaterSeal(2, 0.45f), null));

            // 140 潜针（1.4 格）：指间水汽凝针 → 地面下斜刺针状水柱 → 水痕涟漪 + 落印「潜针」
            Add(map, new PxPassiveSpec("sprite_140", "潜针", 1.4f,
                new[]
                {
                    "起手：指间水汽凝针", "命中：地面下斜刺出针状水柱", "余韵：水痕涟漪 + 落印「潜针」"
                },
                new[]
                {
                    L("mist-motes", 0f, PxPassiveAnchor.OwnerHand, O, 0.90f, 0.50f, 0f, 0f, true, false, "caster"),
                    L("water-spike", 0.10f, PxPassiveAnchor.Ground, G, 1f, 1f, 1.4f, 0f, true, false, "spike", "slow"),
                    L("ripples", 0.50f, PxPassiveAnchor.Ground, G, 0.75f, 1f, 1.4f, 0f, false, false, "trace")
                },
                Array.Empty<PxPassiveFxSpec>(),
                WaterSeal(3, 0.55f), null));

            // 141 漫潮（1.6 格）：指间水汽 → 淤泥/浅水滩自落点漫开 → 浅水回纹 + 落印「漫潮」
            Add(map, new PxPassiveSpec("sprite_141", "漫潮", 1.6f,
                new[]
                {
                    "起手：指间水汽", "命中：淤泥/浅水滩自落点漫开", "余韵：浅水回纹 + 落印「漫潮」"
                },
                new[]
                {
                    L("mist-motes", 0f, PxPassiveAnchor.OwnerHand, O, 0.85f, 0.50f, 0f, 0f, true, false, "caster"),
                    L("mud-tide", 0.10f, PxPassiveAnchor.Ground, G, 0.95f, 1f, 1.6f, 0f, false, false, "mud", "slow"),
                    L("ripples", 0.45f, PxPassiveAnchor.Ground, G, 0.85f, 1f, 1.4f, 0f, false, false, "trace", "slow")
                },
                Array.Empty<PxPassiveFxSpec>(),
                WaterSeal(4, 0.50f), null));

            // 142 沉渊（1.4 格）：掌心凝聚水汽 → 水球自头顶下压（垂直压迫）→ 落压涟漪 + 落印「沉渊」
            Add(map, new PxPassiveSpec("sprite_142", "沉渊", 1.4f,
                new[]
                {
                    "起手：掌心凝聚水汽", "命中：水球自头顶下压（垂直压迫）", "余韵：落压涟漪 + 落印「沉渊」"
                },
                new[]
                {
                    L("mist-motes", 0f, PxPassiveAnchor.OwnerHand, O, 0.90f, 0.50f, 0f, 0f, true, false, "caster"),
                    L("water-press", 0.10f, PxPassiveAnchor.Chest, O, 1f, 0.90f, 0f, 0f, false, false, "press", "slow"),
                    L("ripples", 0.55f, PxPassiveAnchor.Ground, G, 0.85f, 1f, 1.4f, 0f, false, false, "trace")
                },
                Array.Empty<PxPassiveFxSpec>(),
                WaterSeal(5, 0.60f), null));

            // 143 倾天（2.5 格）：水汽冲天 → 巨浪自上方拍落（2.5 格）→ 破浪退潮滩涂 + 落印「倾天」
            Add(map, new PxPassiveSpec("sprite_143", "倾天", 2.5f,
                new[]
                {
                    "起手：水汽冲天", "命中：巨浪自上方拍落（2.5 格）", "余韵：破浪退潮 + 滩涂泥沼 + 落印「倾天」"
                },
                new[]
                {
                    L("mist-motes", 0f, PxPassiveAnchor.OwnerHand, O, 0.90f, 0.60f, 0f, 0f, true, false, "caster"),
                    L("wave-fall", 0.10f, PxPassiveAnchor.Ground, O, 1f, 1f, 2.5f, 0f, false, false, "tide"),
                    L("wave-crash", 0.55f, PxPassiveAnchor.Ground, G, 0.90f, 1f, 2.5f, 0f, false, false, "tide", "mud", "slow")
                },
                Array.Empty<PxPassiveFxSpec>(),
                WaterSeal(6, 0.60f), null));

            // 144 回澜（受击型，水幕 1.4 格）：水幕回卷护身 → 水幕落地荡开涟漪 → 回血暖光 + 落印「回澜」（无滞涩）
            Add(map, new PxPassiveSpec("sprite_144", "回澜", 1.4f,
                new[]
                {
                    "受击：水幕回卷护身", "回波：水幕落地荡开涟漪", "余韵：回血暖光 + 落印「回澜」（无滞涩）"
                },
                Array.Empty<PxPassiveFxSpec>(),
                new[]
                {
                    L("water-curl", 0f, PxPassiveAnchor.Body, O, 1f, 0.85f, 0f, 0f, false, true, "guard"),
                    L("ripples", 0.35f, PxPassiveAnchor.Ground, G, 0.80f, 1f, 1.4f, 0f, false, false, "trace"),
                    L("heal", 0.50f, PxPassiveAnchor.Body, O, 0.85f, 0.75f, 0f, 0f, false, false, "recover")
                },
                WaterSeal(7, 0.55f), null));

            // 145 归墟（受击型，潮浪 5.0 格）：漩涡吸入 → 潮浪外扩（5 格）→ 回满重生光 + 落印「归墟」
            Add(map, new PxPassiveSpec("sprite_145", "归墟", 5.0f,
                new[]
                {
                    "受击：漩涡吸入", "潮浪：潮浪外扩（5 格）", "余韵：回满重生光 + 落印「归墟」"
                },
                Array.Empty<PxPassiveFxSpec>(),
                new[]
                {
                    L("whirlpool", 0f, PxPassiveAnchor.Ground, G, 0.95f, 1f, 2.0f, 0f, false, false, "intake"),
                    L("wave-crash", 0.50f, PxPassiveAnchor.Ground, G, 0.90f, 1f, 5.0f, 0f, false, false, "tide", "slow"),
                    L("resurrection", 0.85f, PxPassiveAnchor.Body, O, 0.85f, 0.80f, 0f, 0f, false, false, "rebirth")
                },
                WaterSeal(8, 0.90f), null));

            return map;
        }

        private static void Add(Dictionary<string, PxPassiveSpec> pMap, PxPassiveSpec pSpec)
        {
            pMap[pSpec.EntryId] = pSpec;
        }

        private static bool ValidateSlot(string pEntryId, string pSlot, IReadOnlyList<PxPassiveFxSpec> pSlotSpecs,
            out string pReason)
        {
            var used = new HashSet<string>(StringComparer.Ordinal);
            foreach (var s in pSlotSpecs)
            {
                if (!ValidateOne(pEntryId, pSlot, s, out pReason)) return false;
                string key = s.Fx + "|" + s.Anchor;
                if (!used.Add(key)) { pReason = pEntryId + " " + pSlot + " 同锚点重复 fx: " + s.Fx; return false; }
            }
            pReason = string.Empty;
            return true;
        }

        private static bool ValidateOne(string pEntryId, string pSlot, PxPassiveFxSpec pSpec, out string pReason)
        {
            string tag = pEntryId + " " + pSlot + " " + pSpec.Fx;
            if (string.IsNullOrWhiteSpace(pSpec.Fx)) { pReason = pEntryId + " " + pSlot + " 存在空 fx id"; return false; }
            PxEffectMeta meta = PxEffects.MetaOf(pSpec.Fx);
            if (meta == null) { pReason = tag + " 引用未注册 fx"; return false; }
            if (pSpec.Alpha < 0.05f || pSpec.Alpha > 1f) { pReason = tag + " 透明度越界: " + pSpec.Alpha; return false; }
            if (pSpec.T < 0f) { pReason = tag + " 延时为负: " + pSpec.T; return false; }
            if (pSpec.FitRadiusTiles > 0f)
            {
                if (pSpec.FitRadiusTiles < 0.4f || pSpec.FitRadiusTiles > 6.0f)
                { pReason = tag + " 拟合半径越界: " + pSpec.FitRadiusTiles; return false; }
                if (!(PxEffects.Create(pSpec.Fx) is IPxDomainFieldEffect))
                { pReason = tag + " 拟合层 fx 未实现 IPxDomainFieldEffect"; return false; }
            }
            else
            {
                if (pSpec.Scale < 0.05f || pSpec.Scale > 1.5f) { pReason = tag + " 缩放越界: " + pSpec.Scale; return false; }
            }
            if (pSpec.Anchor == PxPassiveAnchor.OwnerHand && pSpec.Follow)
            { pReason = tag + " OwnerHand 不支持 Follow（手位按触发瞬间定位）"; return false; }
            if (pSpec.Anchor == PxPassiveAnchor.OwnerFoot || pSpec.Anchor == PxPassiveAnchor.OwnerHand)
            {
                // 起手层只允许出现在命中型（受击型没有「出手的人」）。
                if (pSlot != "Hit") { pReason = tag + " 受击槽不得使用施法者锚点"; return false; }
            }
            pReason = string.Empty;
            return true;
        }

        private static bool ValidateSeal(string pEntryId, PxPassiveSealSpec pSeal, bool pWater, out string pReason)
        {
            string tag = pEntryId + " Seal";
            if (PxEffects.MetaOf(SealFx) == null) { pReason = SealFx + " 未注册"; return false; }
            if (!(PxEffects.Create(SealFx) is IPxSealTextEffect)) { pReason = SealFx + " 未实现 IPxSealTextEffect"; return false; }
            if (string.IsNullOrEmpty(pSeal.Text)) { pReason = tag + " 落印文本为空"; return false; }
            if (pSeal.Text.Length != SealTextChars) { pReason = tag + " 落印应为 2 字（一柄小篆，不铺环）"; return false; }
            foreach (char ch in pSeal.Text)
                if (PxSealGlyphs.IndexOf(ch) < 0) { pReason = tag + " 落印缺字: " + ch; return false; }
            if (pSeal.Water != pWater) { pReason = tag + " 色板与水/火律不符"; return false; }
            if (pSeal.T < 0f) { pReason = tag + " 延时为负"; return false; }
            if (pSeal.Alpha < 0.05f || pSeal.Alpha > 1f) { pReason = tag + " 透明度越界"; return false; }
            if (pSeal.Anchor != PxPassiveAnchor.Ground) { pReason = tag + " 落印只能落在落点地面（不压单位本体）"; return false; }
            if (pSeal.Layer != PxRenderLayer.UnitGround) { pReason = tag + " 落印必须在 UnitGround 地表层"; return false; }
            pReason = string.Empty;
            return true;
        }

        /// <summary>全部登记条目。</summary>
        public static IReadOnlyList<PxPassiveSpec> All { get { return new List<PxPassiveSpec>(Table.Values); } }

        /// <summary>按入口 id 取规格；未登记返回 false。</summary>
        public static bool TryGet(string pEntryId, out PxPassiveSpec pSpec)
        {
            if (string.IsNullOrEmpty(pEntryId)) { pSpec = null; return false; }
            return Table.TryGetValue(pEntryId, out pSpec);
        }

        /// <summary>该条目全部演出层（命中 + 受击 + 常驻；不含落印层）。</summary>
        public static IEnumerable<PxPassiveFxSpec> AllSpecs(PxPassiveSpec pSpec)
        {
            if (pSpec == null) yield break;
            foreach (var s in pSpec.Hit) yield return s;
            foreach (var s in pSpec.Struck) yield return s;
            if (pSpec.Live.HasValue) yield return pSpec.Live.Value;
        }

        /// <summary>
        /// 纯逻辑自检：18 条全部登记；每条恰有一个触发槽（命中型 Hit / 受击型 Struck）且恰 3 层内容 + 1 层律名落印
        /// （触发总层数 ∈ [MinLayersPerTrigger, MaxLayersPerTrigger]）；引用 fx 均已在注册表；拟合层实现域场接口且
        /// 拟合半径 ≤ 机制半径；落印 2 字可解 / 色板 / 锚点（落点地面）合法；常驻层不超过 MaxLiveLayers。
        /// </summary>
        public static bool Validate(out string reason)
        {
            var expected = new List<string>();
            expected.AddRange(FireIds);
            expected.AddRange(WaterIds);

            if (Table.Count != expected.Count)
            {
                reason = "登记条目数 = " + Table.Count + "，应为 " + expected.Count;
                return false;
            }
            int liveCount = 0;
            foreach (string id in expected)
            {
                PxPassiveSpec spec;
                if (!Table.TryGetValue(id, out spec)) { reason = "缺条目 " + id; return false; }
                if (spec.Beats.Length != 3) { reason = id + " 三拍文字不是 3 条"; return false; }
                if (spec.Hit.Count > 0 && spec.Struck.Count > 0) { reason = id + " 命中与受击槽同时非空"; return false; }
                if (!ValidateSlot(id, "Hit", spec.Hit, out reason)) return false;
                if (!ValidateSlot(id, "Struck", spec.Struck, out reason)) return false;
                int n = spec.Active.Count;
                if (n != MaxContentLayers) { reason = id + " 内容层 = " + n + "，三拍演出应为 " + MaxContentLayers + " 层"; return false; }
                if (spec.TriggerLayerCount < MinLayersPerTrigger || spec.TriggerLayerCount > MaxLayersPerTrigger)
                { reason = id + " 单次触发总层数 = " + spec.TriggerLayerCount + "，应在 " + MinLayersPerTrigger + "–" + MaxLayersPerTrigger + " 之间"; return false; }
                if (spec.RadiusTiles < 0f) { reason = id + " 机制半径为负"; return false; }
                foreach (var s in spec.Active)
                {
                    if (s.FitRadiusTiles > 0f && s.FitRadiusTiles > spec.RadiusTiles + 0.001f)
                    { reason = id + " 拟合半径 " + s.FitRadiusTiles + " 超过机制半径 " + spec.RadiusTiles; return false; }
                }
                bool water = id == "sprite_137" || id == "sprite_138" || id == "sprite_139" || id == "sprite_140"
                    || id == "sprite_141" || id == "sprite_142" || id == "sprite_143" || id == "sprite_144" || id == "sprite_145";
                if (!ValidateSeal(id, spec.Seal, water, out reason)) return false;
                if (spec.Live.HasValue)
                {
                    if (!ValidateOne(id, "Live", spec.Live.Value, out reason)) return false;
                    liveCount++;
                }
            }
            if (liveCount > MaxLiveLayers) { reason = "常驻层条数 = " + liveCount + "，超出既有常驻预算 " + MaxLiveLayers; return false; }

            reason = string.Empty;
            return true;
        }
    }
}