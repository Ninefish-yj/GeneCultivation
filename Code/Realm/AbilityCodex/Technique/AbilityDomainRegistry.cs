using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 一条超能的领域规格（纯数据）。现役 435 个超能条目 sprite_001…sprite_435 每条一条领域规格；全 435 条领域技统一由本注册表合成，
    /// 技法 id 一律 dm_sprite_XXX、常驻领域场 fx 一律 px-tech-dm_sprite_XXX（见 <see cref="AbilityDomainRegistry.All"/>）。
    /// 合成领域技法只进 TechniqueDb 的 Get 索引（不进 1444 条名册、不另占技巧栏口径），由 TechniqueDomainRule.ResolveSpec 解析后交 TechniqueCaster.Cast 战斗释放。
    /// ThemeTag 四段 = 盘沿/阵纹/气象/底纹；PaletteKey 为 14 色同系色族（火系 A~N 暖色族，水系 O~W 冷色族，见 PxTechDomainField 派生类 Pal14）。
    /// </summary>
    public sealed class AbilityDomainSpec
    {
        public readonly string EntryId;
        public readonly string EntryNameZh;
        public readonly string DomainNameZh;
        public readonly string DomainNameEn;
        public readonly string TechniqueId;
        public readonly string FxId;
        public readonly int Gate;
        public readonly string PaletteKey;
        public readonly string ThemeTag;
        public readonly string ThemeNote;
        public readonly float RadiusTiles;

        public AbilityDomainSpec(string pEntryId, string pEntryNameZh, string pDomainNameZh, string pDomainNameEn,
            string pTechniqueId, string pFxId, int pGate, string pPaletteKey, string pThemeTag,
            string pThemeNote, float pRadiusTiles)
        {
            EntryId = pEntryId; EntryNameZh = pEntryNameZh; DomainNameZh = pDomainNameZh; DomainNameEn = pDomainNameEn;
            TechniqueId = pTechniqueId; FxId = pFxId; Gate = pGate;
            PaletteKey = pPaletteKey; ThemeTag = pThemeTag; ThemeNote = pThemeNote; RadiusTiles = pRadiusTiles;
        }
    }

    /// <summary>
    /// 全 435 条领域技注册表（2026-12-24 火 136 条；2026-12-25 水九律 9 条；2026-12-26 水主 1 条 + 泉脉 6 条；2026-12-28 雷系样板 9 条 sprite_282..290；2026-12-29 雷系补满 291..426 + 驭火链 427..435）。
    /// 口径：435 个超能条目 sprite_001…sprite_435 各由本注册表合成一条真领域技法 dm_sprite_XXX + 独立 px-tech-dm_sprite_XXX 领域场，
    /// 逐条按超能名/描述/技巧族语义定主题；领域技白名单唯一入口见 <see cref="TechniqueDomainScope"/>，名册一般技巧一律不算领域。
    /// 领域四元组（色族/盘沿/阵纹/气象|底纹/徽记）两两不同，无重复视觉组合。
    /// </summary>
    public static partial class AbilityDomainRegistry
    {
        public static int Count { get { return All.Length; } }

        public static readonly AbilityDomainSpec[] All = Build();

        private static AbilityDomainSpec[] Build()
        {
            AbilityDomainSpec[] baseSpecs = new AbilityDomainSpec[]
            {
                new AbilityDomainSpec("sprite_001", "引火", "留温", "Lingering Heat", "dm_sprite_001", "px-tech-dm_sprite_001", 6, "A", "Flame/Glyphs/Embers|ChaseArcs|Vortex/Soil", "脚下焦土盘+边沿焰墙+余温图腾，站在火边被一直烘着", 4.76f),
                new AbilityDomainSpec("sprite_002", "薪火", "续薪", "Sustain the Hearth", "dm_sprite_002", "px-tech-dm_sprite_002", 6, "A", "Flame/Meander/Embers|ChaseArcs|Inward/Soil", "焦土盘回纹+向心续火箭+柴堆新焰徽；外圈火往里续", 4.92f),
                new AbilityDomainSpec("sprite_003", "焚风", "焦风", "Scorch Wind", "dm_sprite_003", "px-tech-dm_sprite_003", 6, "A", "Slash/Slash/Wind|ChaseArcs/Soil", "斜切锐焰盘沿+斜切风符+斜风束横掠；地皮被抽干压实的场", 5.08f),
                new AbilityDomainSpec("sprite_004", "熔骨", "熔窟", "Molten Hollow", "dm_sprite_004", "px-tech-dm_sprite_004", 6, "A", "Rib/Bone/Veins|Embers/Crack", "裂土底+骨脊盘沿+骨节阵纹+熔脉流光；骨白焦土盘渗熔线", 5.24f),
                new AbilityDomainSpec("sprite_005", "燎原", "原火", "Prairie Flame", "dm_sprite_005", "px-tech-dm_sprite_005", 6, "A", "Wave/Wave/Embers|Tide|ChaseArcs/Soil", "连波火浪盘沿+锯齿波纹+一浪接一浪外压原盘", 5.40f),
                new AbilityDomainSpec("sprite_006", "心火", "心炉", "Heart Furnace", "dm_sprite_006", "px-tech-dm_sprite_006", 6, "B", "Petal/Lotus/Heart|Embers/Soil", "莲瓣盘沿+莲阵+心灯脉环；深红火收在盘心一胀一缩", 5.56f),
                new AbilityDomainSpec("sprite_007", "焚天", "天烬垂幕", "Sky Ash Veil", "dm_sprite_007", "px-tech-dm_sprite_007", 6, "L", "Spike/Rain/SkyRain|Embers|TopFlash/Scorch", "天幕被烧裂后垂落的余烬长幕（不是一次性天降火雨）：星芒盘沿+天雨阵纹+垂烬气象；天焚本行的火雨属于大范围 AoE，故另立真领域", 5.72f),
                new AbilityDomainSpec("sprite_008", "余烬不熄", "不熄", "Unquenched", "dm_sprite_008", "px-tech-dm_sprite_008", 6, "D", "Ash/Ash/AshFall|Hidden|Embers/Ash", "灰烬底+灰堆断环+灰丘阵纹+灰下伏火明灭；看着像灭其实一直在烧", 5.88f),
                new AbilityDomainSpec("sprite_009", "涅槃", "归位", "Return to Place", "dm_sprite_009", "px-tech-dm_sprite_009", 6, "C", "GoldRay/Gold/ChaseArcs|Inward/GoldDust", "金尘底+金芒盘沿+金珠金辐+向心归位；一圈金白盘亮而不烫", 6.04f),
                new AbilityDomainSpec("sprite_010", "灯芯", "一豆灯域", "Bean-Light Lamp Field", "dm_sprite_010", "px-tech-dm_sprite_010", 6, "G", "Ring/Rings/Embers|Heart/Soil", "一豆灯火只照方寸：细环盘沿+灯盏环纹+暖芯脉动；豆灯贴掌不向外舔", 4.76f),
                new AbilityDomainSpec("sprite_011", "长明", "不灭暖光域", "Everlasting Glow Field", "dm_sprite_011", "px-tech-dm_sprite_011", 6, "G", "Petal/Gold/Embers|ChaseArcs|Inward/Soil", "一室不灭暖光：莲瓣盘沿+金盏阵纹+向心暖光；离室即散", 4.92f),
                new AbilityDomainSpec("sprite_012", "残烬", "未死红痕域", "Dying Ember Field", "dm_sprite_012", "px-tech-dm_sprite_012", 6, "D", "Ash/Rings/Embers|Hidden/Ash", "冷灰下藏一星未死红：灰堆盘沿+环状暗痕+灰下伏火", 4.76f),
                new AbilityDomainSpec("sprite_013", "燧石", "溅火星域", "Flint Spark Field", "dm_sprite_013", "px-tech-dm_sprite_013", 6, "A", "Slash/Star/Embers|ChaseArcs/Crack", "两指一错溅火星：斜切盘沿+星点阵纹+石裂底", 4.76f),
                new AbilityDomainSpec("sprite_014", "引薪", "沿线引火域", "Kindle Trail Field", "dm_sprite_014", "px-tech-dm_sprite_014", 6, "G", "Flame/Meander/Embers|Inward|ChaseArcs/Soil", "火星贴干物铺成一路：焰沿+回纹路径+向心接力", 4.92f),
                new AbilityDomainSpec("sprite_015", "燎薪", "火星路域", "Firepath Field", "dm_sprite_015", "px-tech-dm_sprite_015", 6, "A", "Flame/Wave/Tide|Embers/Soil", "先铺一道薄火星路，脚踩上去自己烧旺：焰沿+浪路阵纹+外推火势", 5.08f),
                new AbilityDomainSpec("sprite_016", "熔滴", "蚀甲滴熔域", "Molten Drop Field", "dm_sprite_016", "px-tech-dm_sprite_016", 6, "E", "Crack/Pour/Embers|Pour/Iron", "暗红熔滴蚀甲成口：裂口盘沿+滴熔阵纹+铁底", 4.76f),
                new AbilityDomainSpec("sprite_017", "流火", "甲缝流焰域", "Flowing Flame Field", "dm_sprite_017", "px-tech-dm_sprite_017", 6, "E", "Slash/Pour/Embers|ChaseArcs/Iron", "熔滴拉成一线贴甲缝游走：斜切沿+流线纹+铁底", 4.92f),
                new AbilityDomainSpec("sprite_018", "熔河", "赤河漫地域", "Molten River Field", "dm_sprite_018", "px-tech-dm_sprite_018", 6, "K", "Wave/Pour/Tide|Embers/Crack", "赤红熔河慢慢淌开：连波盘沿+流注阵纹+裂地底", 5.08f),
                new AbilityDomainSpec("sprite_019", "销骨熔流", "熔流一线域", "Bonewarm Torrent Field", "dm_sprite_019", "px-tech-dm_sprite_019", 6, "K", "Rib/Pour/Veins|Embers/Iron", "整条熔河收束为一束贯骨：骨脊沿+流注纹+铁底", 5.24f),
                new AbilityDomainSpec("sprite_020", "狱火", "暗焰压气域", "Hell Ember Field", "dm_sprite_020", "px-tech-dm_sprite_020", 6, "B", "Flame/Rings/Embers|Hidden/Scorch", "暗焰压气力不烧皮肉：焰沿+环扣纹+焦底", 4.76f),
                new AbilityDomainSpec("sprite_021", "枷焰", "收枷火环域", "Shackle Flame Field", "dm_sprite_021", "px-tech-dm_sprite_021", 6, "I", "Ring/Rings/ChaseArcs|Inward|Embers/Soil", "火落地成环一点点收紧：细环沿+环阵+向心收枷", 4.92f),
                new AbilityDomainSpec("sprite_022", "炎牢", "四面火墙域", "Hell Cage Field", "dm_sprite_022", "px-tech-dm_sprite_022", 6, "L", "Wall4/Web/Embers|Ripples/Crack", "四面火墙合围成牢：方墙盘沿+围网纹+环波", 5.08f),
                new AbilityDomainSpec("sprite_023", "狱门", "热浪门域", "Gate of Thirst Field", "dm_sprite_023", "px-tech-dm_sprite_023", 6, "B", "Wall4/Glyphs/Embers|ChaseArcs/Scorch", "狱门洞开热浪常涌：方墙门沿+图腾阵+焦底", 5.24f),
                new AbilityDomainSpec("sprite_024", "炎狱降临", "三晕炉底域", "Hell Descent Field", "dm_sprite_024", "px-tech-dm_sprite_024", 6, "L", "Triple/Strata/Embers|Tide|Ripples/Scorch", "三重赤光叠起、炉底整片压住：三重环沿+层叠纹+热浪环波", 5.40f),
                new AbilityDomainSpec("sprite_025", "豆焰", "沾物引燃域", "Bean Flame Field", "dm_sprite_025", "px-tech-dm_sprite_025", 6, "G", "Petal/Rings/Embers|ChaseArcs/Soil", "豆大焰粘物不灭：莲瓣沿+小环纹+追逐余火", 4.76f),
                new AbilityDomainSpec("sprite_026", "游焰", "绕身游走域", "Wandering Flame Field", "dm_sprite_026", "px-tech-dm_sprite_026", 6, "J", "Flame/Rings/Embers|WheelSpin/Soil", "一点火绕着人打转：焰沿+游环纹+旋走气象", 4.92f),
                new AbilityDomainSpec("sprite_027", "叠焰", "三层叠压域", "Stacking Flame Field", "dm_sprite_027", "px-tech-dm_sprite_027", 6, "L", "Triple/Strata/Embers|Tide/Soil", "一层烫皮二层灼肉三层烤骨：三重环+层纹+热浪", 5.08f),
                new AbilityDomainSpec("sprite_028", "旋焰", "火涡域", "Whirl Flame Field", "dm_sprite_028", "px-tech-dm_sprite_028", 6, "I", "Wheel/Vortex/Spiral|Embers/Soil", "火随旋转成涡、涡心最烫：轮齿轮沿+涡纹+螺旋臂", 5.24f),
                new AbilityDomainSpec("sprite_029", "炽幕", "横焰幕域", "Blaze Curtain Field", "dm_sprite_029", "px-tech-dm_sprite_029", 6, "B", "Wall4/Strata/Embers|Tide|Ripples/Scorch", "一幕炽焰横在敌我之间：方墙沿+幕纹+环波", 5.40f),
                new AbilityDomainSpec("sprite_030", "炽焰冠", "灼冕加身域", "Corona of Blaze Field", "dm_sprite_030", "px-tech-dm_sprite_030", 6, "C", "GoldRay/Gold/Embers|ChaseArcs|Bow/GoldDust", "一圈炽焰凝成冠冕：金芒沿+金珠纹+俯首弯弧", 5.56f),
                new AbilityDomainSpec("sprite_031", "火种", "埋灰伏火域", "Kindling Seed Field", "dm_sprite_031", "px-tech-dm_sprite_031", 6, "D", "Ash/Ash/Embers|Hidden/Ash", "一粒火种埋灰里伏着：灰堆沿+灰丘纹+伏火明灭", 4.76f),
                new AbilityDomainSpec("sprite_032", "燃点", "一触即燃域", "Flashpoint Field", "dm_sprite_032", "px-tech-dm_sprite_032", 6, "L", "Spike/Star/TopFlash|Embers/Scorch", "一点就着的一瞬被压成常燃点：星芒沿+星点纹+顶闪", 4.92f),
                new AbilityDomainSpec("sprite_033", "回燃", "退路回烧域", "Backburn Field", "dm_sprite_033", "px-tech-dm_sprite_033", 6, "A", "Triple/Rings/ChaseArcs|Embers/Soil", "三重环依次亮起、火顺着退路回头烧：三重环沿+环纹+追逐弧", 5.08f),
                new AbilityDomainSpec("sprite_034", "焰轮", "滚轮碾场域", "Flame Wheel Field", "dm_sprite_034", "px-tech-dm_sprite_034", 6, "A", "Wheel/Wheel/WheelSpin|Embers/Soil", "火凝成滚轮在场上碾：轮齿轮沿+轮辐阵+轮转", 5.24f),
                new AbilityDomainSpec("sprite_035", "焚圈", "内收火圈域", "Pyre Ring Field", "dm_sprite_035", "px-tech-dm_sprite_035", 6, "L", "Triple/Rings/ChaseArcs|Inward|Embers/Soil", "火圈只缩不放：三重环沿+环阵+向心收", 5.40f),
                new AbilityDomainSpec("sprite_036", "轮焰", "环内转", "Turning Blaze", "dm_sprite_036", "px-tech-dm_sprite_036", 6, "A", "Wheel/Wheel/WheelSpin|ChaseArcs/Soil", "轮在圈里转、圈跟着轮收", 5.56f),
                new AbilityDomainSpec("sprite_037", "尽燃", "白烬焚身域", "Full Burn White Ash Field", "dm_sprite_037", "px-tech-dm_sprite_037", 6, "H", "Flame/Strata/Embers|Hidden|TopFlash/Scorch", "尽燃之后余烬长冷：白热余烬叠层铺开（燃身火柱/一怒成灰属一次性 AoE，另立常燃白烬场）", 5.72f),
                new AbilityDomainSpec("sprite_038", "炉星", "钻缝星火域", "Furnace Spark Field", "dm_sprite_038", "px-tech-dm_sprite_038", 6, "E", "Spike/Star/Embers|ChaseArcs/Iron", "暗金星火专钻甲缝：星芒沿+星点纹+铁底", 4.76f),
                new AbilityDomainSpec("sprite_039", "炉壁", "烧红壁域", "Furnace Wall Field", "dm_sprite_039", "px-tech-dm_sprite_039", 6, "E", "Wall4/Strata/ChaseArcs|Embers/Iron", "身前立起一层烧红炉壁：方墙沿+图腾纹+铁底", 4.92f),
                new AbilityDomainSpec("sprite_040", "炉喉", "吞焰喉域", "Furnace Throat Field", "dm_sprite_040", "px-tech-dm_sprite_040", 6, "E", "Ring/Vortex/Inward|Embers/Iron", "炉喉吸气再喷白亮光：环沿+涡纹+向心气流", 5.08f),
                new AbilityDomainSpec("sprite_041", "炉潮", "热潮涨落域", "Crucible Tide Field", "dm_sprite_041", "px-tech-dm_sprite_041", 6, "K", "Wave/Wave/Tide|Ripples|Embers/Iron", "炉里热潮一波接一波：连波沿+浪纹+涨落环波", 5.24f),
                new AbilityDomainSpec("sprite_042", "炉心", "不熄心火域", "Crucible Heart Field", "dm_sprite_042", "px-tech-dm_sprite_042", 6, "E", "Ring/Rings/Heart|Embers/Iron", "胸口安一颗不灭炉心：环沿+环纹+心脉", 5.40f),
                new AbilityDomainSpec("sprite_043", "炉鸣", "沉钟余震域", "Furnace Roar Field", "dm_sprite_043", "px-tech-dm_sprite_043", 6, "E", "Bell/Bell/Ripples|Embers/Iron", "沉钟声在炉域里回荡成常震：钟纹沿+声纹阵+环波（断力 Hex 控制阵不入域）", 5.56f),
                new AbilityDomainSpec("sprite_044", "炉倾", "熔泻余温域", "Furnace Tilt Field", "dm_sprite_044", "px-tech-dm_sprite_044", 6, "K", "Crack/Pour/Pour|Embers/Iron", "倾炉之后熔流漫地成常热场：裂口沿+流注纹+倾泻（泻釜一次性 AoE 不入域）", 5.72f),
                new AbilityDomainSpec("sprite_045", "天炉降世", "扣界", "Sky Furnace Containment", "dm_sprite_045", "px-tech-dm_sprite_045", 8, "E", "Wall4/Glyphs/ChaseArcs|Embers/Iron", "无形天炉扣下、炉身即界炉内自成火界", 5.88f),
                new AbilityDomainSpec("sprite_046", "灶火", "灶膛温火域", "Hearth Ember Field", "dm_sprite_046", "px-tech-dm_sprite_046", 6, "G", "Petal/Rings/Embers|Heart/Soil", "灶膛留红只暖物：莲瓣沿+环纹+暖芯", 4.76f),
                new AbilityDomainSpec("sprite_047", "烛泪", "黏焰滴蜡域", "Candle Tears Field", "dm_sprite_047", "px-tech-dm_sprite_047", 6, "G", "Petal/Pour/Embers|Pour/Soil", "滚烫蜡泪黏着不落：莲瓣沿+滴泪纹+倾滴", 4.76f),
                new AbilityDomainSpec("sprite_048", "炭星", "落火小域", "Charcoal Spark Field", "dm_sprite_048", "px-tech-dm_sprite_048", 6, "A", "Spike/Star/Embers|ChaseArcs/Ash", "袖里抖出炭星落一小撮：星芒沿+星点纹+灰底", 4.76f),
                new AbilityDomainSpec("sprite_049", "火镰", "热锋一线域", "Flint Strike Field", "dm_sprite_049", "px-tech-dm_sprite_049", 6, "L", "Slash/Slash/ChaseArcs|Embers/Crack", "两片火镰磕出一线热锋：斜切沿+斜切纹+石裂", 4.76f),
                new AbilityDomainSpec("sprite_050", "松明", "环照光域", "Pine Torch Field", "dm_sprite_050", "px-tech-dm_sprite_050", 6, "G", "Flame/Rings/Embers|ChaseArcs|Inward/Soil", "松脂一爆亮开一圈黄光：焰沿+环纹+向心光", 4.76f),
                new AbilityDomainSpec("sprite_051", "纸烬", "火星纸灰域", "Paper Ash Field", "dm_sprite_051", "px-tech-dm_sprite_051", 6, "D", "Ash/Ash/AshFall|Hidden/Ash", "带火星的纸灰扬在面前：灰堆沿+灰丘纹+灰落", 4.76f),
                new AbilityDomainSpec("sprite_052", "灯花", "乍明一域", "Lamp Bloom Field", "dm_sprite_052", "px-tech-dm_sprite_052", 6, "G", "Petal/Lotus/Embers|Heart/Soil", "灯芯结朵灯花贴额乍明：莲瓣沿+莲纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_053", "暖炉", "器物余温域", "Warm Stove Field", "dm_sprite_053", "px-tech-dm_sprite_053", 6, "H", "Ring/Gold/Embers|Heart/Soil", "体温渡给冷铁如刚出炉：环沿+金纹+暖芯", 4.76f),
                new AbilityDomainSpec("sprite_054", "火折", "袖中短舌域", "Fire Striker Field", "dm_sprite_054", "px-tech-dm_sprite_054", 6, "A", "Slash/Rings/Embers|ChaseArcs/Soil", "袖里火折吹出一线短舌：斜切沿+环纹+余烬", 4.76f),
                new AbilityDomainSpec("sprite_055", "香头", "暗火烫痕域", "Incense Tip Field", "dm_sprite_055", "px-tech-dm_sprite_055", 6, "J", "Ring/Rings/Embers|Hidden/Ash", "香头按衣暗红烫洞：环沿+环纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_056", "炉渣", "热灰拖步域", "Cinder Slag Field", "dm_sprite_056", "px-tech-dm_sprite_056", 6, "M", "Ash/Strata/AshFall|Embers/Ash", "烧剩炉渣撒地热灰贴脚：灰堆沿+层纹+灰落", 4.76f),
                new AbilityDomainSpec("sprite_057", "火绒", "贴身暖意域", "Char Cloth Field", "dm_sprite_057", "px-tech-dm_sprite_057", 6, "J", "Petal/Rings/Embers|Heart/Soil", "一点火绒贴肉一按血就热：莲瓣沿+环纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_058", "薪屑", "碎火星域", "Splinter Field", "dm_sprite_058", "px-tech-dm_sprite_058", 6, "G", "Spike/Star/Embers|ChaseArcs/Soil", "柴屑攥出火星子往外弹：星芒沿+星点纹+余烬", 4.76f),
                new AbilityDomainSpec("sprite_059", "烟煤", "黑烟呛域", "Coal Smoke Field", "dm_sprite_059", "px-tech-dm_sprite_059", 6, "F", "Ash/Web/Hidden|Wind/Ash", "半块烟煤黑烟滚呛：灰堆沿+烟网纹+暗烟风", 4.76f),
                new AbilityDomainSpec("sprite_060", "焦痕", "不灭印域", "Scorch Mark Field", "dm_sprite_060", "px-tech-dm_sprite_060", 6, "F", "Crack/Strata/Embers|Hidden/Scorch", "在木石皮肉摁下一道焦痕：裂口沿+层纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_061", "星火", "一点明灭域", "Tiny Spark Field", "dm_sprite_061", "px-tech-dm_sprite_061", 6, "C", "Spike/Star/Embers|ChaseArcs/Soil", "指腹一搓一颗星火慢慢亮暗：星芒沿+星点纹+金底", 4.76f),
                new AbilityDomainSpec("sprite_062", "热灰", "闷烫灰域", "Warm Ash Field", "dm_sprite_062", "px-tech-dm_sprite_062", 6, "N", "Ash/Strata/AshFall|Hidden|Embers/Ash", "热灰罩身闷着烫：灰堆沿+层纹+灰落伏火", 4.76f),
                new AbilityDomainSpec("sprite_063", "蜂蜡", "软蜡裹掌域", "Beeswax Glow Field", "dm_sprite_063", "px-tech-dm_sprite_063", 6, "G", "Petal/Gold/Embers|Heart|Inward/Soil", "体温化成软蜡裹掌抵冷：莲瓣沿+莲纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_064", "蜡炬", "短炬稳光域", "Wax Torch Field", "dm_sprite_064", "px-tech-dm_sprite_064", 6, "G", "Ring/Gold/Embers|ChaseArcs|Heart/Soil", "一截黄蜡立地火苗笔直：环沿+金纹+心脉", 4.92f),
                new AbilityDomainSpec("sprite_065", "埋炭", "灰下红炭域", "Buried Ember Field", "dm_sprite_065", "px-tech-dm_sprite_065", 6, "F", "Ash/Rings/Hidden|Embers/Ash", "红炭埋灰面冷脚烫：灰堆沿+环纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_066", "闷炭", "压盖闷火域", "Smothered Coal Field", "dm_sprite_066", "px-tech-dm_sprite_066", 6, "F", "Ash/Vortex/Hidden|Ripples|Embers/Ash", "炭压上盖火闷在下面：灰堆沿+涡纹+伏火环波", 4.92f),
                new AbilityDomainSpec("sprite_067", "火引", "纸捻散火域", "Lit Dispatch Field", "dm_sprite_067", "px-tech-dm_sprite_067", 6, "L", "Slash/Star/Embers|ChaseArcs/Soil", "纸捻火引弹空散成几点：斜切沿+星点纹+余烬", 4.76f),
                new AbilityDomainSpec("sprite_068", "引纸", "纸飞火随域", "Paper Lure Field", "dm_sprite_068", "px-tech-dm_sprite_068", 6, "J", "Flame/Rain/Embers|ChaseArcs|Inward/Soil", "纸片飞火跟着纸找下家：焰沿+雨纸纹+向心", 4.92f),
                new AbilityDomainSpec("sprite_069", "灶心", "一捧红心域", "Stove Core Field", "dm_sprite_069", "px-tech-dm_sprite_069", 6, "E", "Ring/Crater/Embers|Heart/Crack", "灶膛最中心红块拍出去：环沿+火口纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_070", "灶膛", "膛口横焰域", "Stove Chamber Field", "dm_sprite_070", "px-tech-dm_sprite_070", 6, "E", "Flame/Crater/Embers|Tide/Crack", "灶膛一开火舌横卷三尺：焰沿+火口纹+热浪", 4.92f),
                new AbilityDomainSpec("sprite_071", "灯油", "油迹火线域", "Lamp Oil Field", "dm_sprite_071", "px-tech-dm_sprite_071", 6, "G", "Flame/Pour/Embers|Pour/Soil", "灯油滴地火顺油迹爬：焰沿+流注纹+倾滴", 4.76f),
                new AbilityDomainSpec("sprite_072", "油灯", "寿油灯域", "Filling Lamp Field", "dm_sprite_072", "px-tech-dm_sprite_072", 6, "G", "Ring/Gold/Embers|Heart|Inward/Soil", "往灯里添寿油灯下暖亮稳：环沿+金纹+向心", 4.92f),
                new AbilityDomainSpec("sprite_073", "火盆", "围坐暖圈域", "Brazier Field", "dm_sprite_073", "px-tech-dm_sprite_073", 6, "J", "Ring/Rings/Embers|Heart/Soil", "盆沿一圈红火围坐两三人：环沿+环纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_074", "盆炭", "散炭火点域", "Brazier Coal Field", "dm_sprite_074", "px-tech-dm_sprite_074", 6, "J", "Spike/Star/Embers|Ripples/Ash", "一盆红炭泼地星星点点：星芒沿+星点纹+环波", 4.92f),
                new AbilityDomainSpec("sprite_075", "烽烟", "直烟域", "Beacon Smoke Field", "dm_sprite_075", "px-tech-dm_sprite_075", 6, "F", "Pillar8/Rain/Hidden|Wind/Ash", "湿柴浓烟直上如柱：八柱沿+烟雨纹+暗烟风", 4.76f),
                new AbilityDomainSpec("sprite_076", "狼烟", "贴地烟域", "Wolf Smoke Field", "dm_sprite_076", "px-tech-dm_sprite_076", 6, "F", "Wave/Web/Hidden|Wind|Ripples/Ash", "狼烟压低贴地一卷：连波沿+烟网纹+暗烟风缚", 4.92f),
                new AbilityDomainSpec("sprite_077", "余温", "掌心暖意域", "Lingering Warmth Field", "dm_sprite_077", "px-tech-dm_sprite_077", 6, "H", "Ring/Lotus/Embers|Heart/GoldDust", "死灰最後余温暖伤：环沿+莲纹+金屑心脉", 4.92f),
                new AbilityDomainSpec("sprite_078", "轻烟", "缕烟呛眼域", "Light Smoke Field", "dm_sprite_078", "px-tech-dm_sprite_078", 6, "D", "Wave/Rings/Hidden|Wind/Ash", "一撮烟火拢成轻烟：连波沿+环纹+暗烟风", 4.76f),
                new AbilityDomainSpec("sprite_079", "烟幕", "三步遮幕域", "Smoke Screen Field", "dm_sprite_079", "px-tech-dm_sprite_079", 6, "M", "Wall4/Web/Hidden|Ripples/Ash", "浓烟铺成幕三步不见人：方墙沿+烟网纹+环波", 4.92f),
                new AbilityDomainSpec("sprite_080", "烟罗", "烟网域", "Smoke Weave Field", "dm_sprite_080", "px-tech-dm_sprite_080", 6, "I", "Crack/Web/Hidden|Embers/Ash", "浓烟搓成罗网网眼藏火屑：裂口沿+网纹+伏火", 5.08f),
                new AbilityDomainSpec("sprite_081", "萤火", "流萤星域", "Firefly Glow Field", "dm_sprite_081", "px-tech-dm_sprite_081", 6, "C", "Spike/Star/Embers|ChaseArcs/GoldDust", "一点萤火飘忽专钻空处：星芒沿+星点纹+金屑", 4.76f),
                new AbilityDomainSpec("sprite_082", "火萤", "群萤绕身域", "Ember Swarm Field", "dm_sprite_082", "px-tech-dm_sprite_082", 6, "G", "Spike/Star/Embers|Spiral/Soil", "指头大火萤绕人打转：星芒沿+星点纹+螺旋", 4.92f),
                new AbilityDomainSpec("sprite_083", "火雨", "满天花点域", "Spark Shower Field", "dm_sprite_083", "px-tech-dm_sprite_083", 6, "L", "Spike/Rain/SkyRain|Embers/Scorch", "大片火星扬天纷纷落下：星芒沿+雨纹+焦底", 5.08f),
                new AbilityDomainSpec("sprite_084", "炭火", "闷烫炭域", "Charcoal Fire Field", "dm_sprite_084", "px-tech-dm_sprite_084", 6, "B", "Ash/Rings/Embers|Hidden/Ash", "烧透炭块闷着烫：灰堆沿+环纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_085", "炭红", "围圈暗火域", "Glowing Coal Field", "dm_sprite_085", "px-tech-dm_sprite_085", 6, "L", "Ring/Rings/Embers|ChaseArcs/Ash", "一捧炭红围人摆一圈：环沿+环纹+追逐余火", 4.92f),
                new AbilityDomainSpec("sprite_086", "炭爆", "踩裂红点域", "Coal Burst Field", "dm_sprite_086", "px-tech-dm_sprite_086", 6, "A", "Spike/Star/TopFlash|Embers|Ripples/Scorch", "闷到极处一脚踩裂红点满天：星芒沿+星点纹+顶闪环波", 5.08f),
                new AbilityDomainSpec("sprite_087", "符纸", "飞火符域", "Charm Paper Field", "dm_sprite_087", "px-tech-dm_sprite_087", 6, "C", "Ring/Glyphs/Embers|ChaseArcs/Soil", "画火纹黄纸一折飞空自燃：环沿+符纹+追逐火", 4.76f),
                new AbilityDomainSpec("sprite_088", "燃符", "追身符域", "Burning Talisman Field", "dm_sprite_088", "px-tech-dm_sprite_088", 6, "C", "Flame/Glyphs/Embers|ChaseArcs|Inward/Soil", "符尾点寿火贴地追人：焰沿+符纹+向心", 4.92f),
                new AbilityDomainSpec("sprite_089", "符焰", "半圆推焰域", "Talisman Flame Field", "dm_sprite_089", "px-tech-dm_sprite_089", 6, "C", "GoldRay/Glyphs/Embers|Tide/GoldDust", "并指画符化半圆火焰外推：金芒沿+符纹+热浪", 5.08f),
                new AbilityDomainSpec("sprite_090", "残焰", "风里残红域", "Fading Flame Field", "dm_sprite_090", "px-tech-dm_sprite_090", 6, "N", "Flame/Rings/Embers|Wind/Scorch", "不知哪场大火剩的残焰忽明忽暗：焰沿+环纹+暗风", 5.08f),
                new AbilityDomainSpec("sprite_091", "火衣", "热膜护身域", "Ember Cloak Field", "dm_sprite_091", "px-tech-dm_sprite_091", 6, "J", "Petal/Scales/Embers|Hidden/Soil", "皮肤浮出暗红热膜隔冷：莲瓣沿+鳞膜纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_092", "织焰", "织丝成衣域", "Weaving Flame Field", "dm_sprite_092", "px-tech-dm_sprite_092", 6, "J", "Feather/Feathers/Embers|ChaseArcs/Soil", "火衣丝随心跳织进衣料：羽沿+丝羽纹+余烬", 4.92f),
                new AbilityDomainSpec("sprite_093", "披炎", "流炎披域", "Mantle of Flame Field", "dm_sprite_093", "px-tech-dm_sprite_093", 6, "B", "Flame/Feathers/Embers|Tide/Soil", "肩背披一层流动的炎色：焰沿+流羽纹+热浪", 5.08f),
                new AbilityDomainSpec("sprite_094", "火浣衣", "自燃外袍域", "Fire-Rinsed Robe Field", "dm_sprite_094", "px-tech-dm_sprite_094", 6, "H", "Wave/Scales/Embers|ChaseArcs|Inward/GoldDust", "披炎洗进衣料成自燃外袍：连波沿+鳞衣纹+向心", 5.24f),
                new AbilityDomainSpec("sprite_095", "锻火", "硬热传接域", "Forge Heat Field", "dm_sprite_095", "px-tech-dm_sprite_095", 6, "E", "Spike/Pour/Embers|Veins/Iron", "掌心一层锻炉硬热贴物即传：星芒沿+流注纹+熔脉", 4.76f),
                new AbilityDomainSpec("sprite_096", "淬火", "白汽淬焰域", "Quenching Flash Field", "dm_sprite_096", "px-tech-dm_sprite_096", 6, "K", "Slash/Pour/Ripples|Embers/Crack", "冷热在掌缘一撞炸白汽：斜切沿+流注纹+环波", 4.92f),
                new AbilityDomainSpec("sprite_097", "淬焰", "甲缝淬线域", "Tempered Flame Field", "dm_sprite_097", "px-tech-dm_sprite_097", 6, "K", "Rib/Pour/Embers|ChaseArcs/Iron", "淬过的火凝成一线贴甲缝游：骨脊沿+流注纹+追逐", 5.08f),
                new AbilityDomainSpec("sprite_098", "铸铁焰", "定身铁焰域", "Cast Flame Field", "dm_sprite_098", "px-tech-dm_sprite_098", 6, "E", "Wall4/Rings/Embers|Inward/Iron", "淬焰压成实心铁焰定身：方墙沿+环纹+向心", 5.24f),
                new AbilityDomainSpec("sprite_099", "燃肤", "皮面薄火域", "Skin Ignite Field", "dm_sprite_099", "px-tech-dm_sprite_099", 6, "B", "Flame/Scales/Embers|ChaseArcs/Scorch", "皮肤渗薄油热气沾火星便烧：焰沿+鳞肤纹+追逐", 4.92f),
                new AbilityDomainSpec("sprite_100", "燃骨", "骨缝炭响域", "Bone Burn Field", "dm_sprite_100", "px-tech-dm_sprite_100", 6, "H", "Rib/Bone/Embers|Veins/Scorch", "热气顺骨缝钻骨头里像炭响：骨脊沿+骨纹+熔脉", 5.08f),
                new AbilityDomainSpec("sprite_101", "燃躯", "焦履域", "Frame Ablaze Field", "dm_sprite_101", "px-tech-dm_sprite_101", 6, "B", "Wave/Rings/Embers|Tide/Scorch", "整副身架从里到外点着走过留焦履：连波沿+环纹+热浪", 5.24f),
                new AbilityDomainSpec("sprite_102", "火蛇", "臂纹游蛇域", "Fire Serpent Field", "dm_sprite_102", "px-tech-dm_sprite_102", 6, "A", "Wave/Scales/Embers|Spiral/Soil", "小臂红纹化火蛇蹿出咬一口：连波沿+鳞纹+螺旋", 4.76f),
                new AbilityDomainSpec("sprite_103", "赤练", "缠身赤绳域", "Chain of Scarlet Field", "dm_sprite_103", "px-tech-dm_sprite_103", 6, "L", "Ring/Scales/Embers|WheelSpin/Soil", "火蛇长出赤练色蹿道人身上绕两圈：环沿+鳞纹+旋缠", 4.92f),
                new AbilityDomainSpec("sprite_104", "炎蟒", "卷身蟒域", "Flame Python Field", "dm_sprite_104", "px-tech-dm_sprite_104", 6, "K", "Wave/Scales/Embers|Tide|Spiral/Crack", "粗如火蟒从背后钻出整段卷进热里：连波沿+鳞纹+热浪螺旋", 5.08f),
                new AbilityDomainSpec("sprite_105", "炽蟒", "白蟒横域", "Blazing Python Field", "dm_sprite_105", "px-tech-dm_sprite_105", 6, "L", "Slash/Scales/Embers|ChaseArcs|Tide/Scorch", "炎蟒转白只沿一个方向碾：斜切沿+鳞纹+热浪", 5.24f),
                new AbilityDomainSpec("sprite_106", "蟒吞", "腹笼火域", "Serpent Devour Field", "dm_sprite_106", "px-tech-dm_sprite_106", 6, "B", "Wall4/Scales/Embers|Inward|Ripples/Scorch", "炽蟒张口一合整片地界吞进腹里闷到熄：方墙沿+鳞纹+向心环波", 5.40f),
                new AbilityDomainSpec("sprite_107", "焰啸", "夺气声域", "Flame Howl Field", "dm_sprite_107", "px-tech-dm_sprite_107", 6, "J", "Bell/Rings/Ripples|Wind|Embers/Soil", "喉间冲出裹热浪长啸：钟纹沿+声环纹+声波暗风", 5.08f),
                new AbilityDomainSpec("sprite_108", "炎啸", "热浪声域", "Blaze Howl Field", "dm_sprite_108", "px-tech-dm_sprite_108", 6, "L", "Bell/Rings/Ripples|Embers|Wind/Scorch", "热浪带火星扑出前排后退：钟纹沿+声环纹+声波余烬", 5.24f),
                new AbilityDomainSpec("sprite_109", "啸天炎", "天压热域", "Skyhowl Flame Field", "dm_sprite_109", "px-tech-dm_sprite_109", 6, "L", "Spike/Vortex/Embers|Ripples|Tide/Soil", "热浪冲到高处再压下整片天：星芒沿+涡纹+热浪环波", 5.40f),
                new AbilityDomainSpec("sprite_110", "烈阳", "悬日灼域", "Blazing Sun Field", "dm_sprite_110", "px-tech-dm_sprite_110", 6, "C", "GoldRay/Star/Embers|TopFlash|ChaseArcs/GoldDust", "身后悬一轮小烈阳照得睁不开眼：金芒沿+日星纹+顶闪", 5.40f),
                new AbilityDomainSpec("sprite_111", "雏羽", "绒光护域", "Fledgling Feather Field", "dm_sprite_111", "px-tech-dm_sprite_111", 6, "H", "Feather/Feathers/Embers|FeatherDrift/Soil", "肩胛透绒羽暖光挡寒风：羽沿+羽纹+飘羽", 4.76f),
                new AbilityDomainSpec("sprite_112", "振羽", "短羽振域", "First Flap Field", "dm_sprite_112", "px-tech-dm_sprite_112", 6, "G", "Feather/Feathers/FeatherDrift|Wind/Soil", "短羽一震扇开寒气火星：羽沿+羽纹+飘羽暗风", 4.92f),
                new AbilityDomainSpec("sprite_113", "赤羽", "赤羽贴臂域", "Scarlet Plumes Field", "dm_sprite_113", "px-tech-dm_sprite_113", 6, "B", "Feather/Feathers/Embers|FeatherDrift|ChaseArcs/Soil", "短羽烧赤贴臂与脊：羽沿+羽纹+飘羽追逐", 5.08f),
                new AbilityDomainSpec("sprite_114", "焰翅", "滑翔火翼域", "Flame Wings Field", "dm_sprite_114", "px-tech-dm_sprite_114", 6, "A", "Feather/Feathers/FeatherDrift|Embers|Wind/Soil", "赤羽连成焰翅借热风掠远：羽沿+羽纹+飘羽暗风", 5.24f),
                new AbilityDomainSpec("sprite_115", "凤鸣", "清啸压气域", "Phoenix Cry Field", "dm_sprite_115", "px-tech-dm_sprite_115", 6, "C", "Feather/Feathers/Ripples|Bow|Embers/GoldDust", "清越长啸压人勇气：羽沿+羽纹+环波俯首", 5.40f),
                new AbilityDomainSpec("sprite_116", "火凤临", "凤羽垂天域", "Phoenix Descends Field", "dm_sprite_116", "px-tech-dm_sprite_116", 6, "A", "Feather/Feathers/FeatherDrift|Embers|Bow/Scorch", "火凤临后凤羽仍垂天覆地：羽沿+羽纹+飘羽俯首（封柱 Hex 不入域）", 5.56f),
                new AbilityDomainSpec("sprite_117", "天炽", "热涡灼域", "Zenith Blaze Field", "dm_sprite_117", "px-tech-dm_sprite_117", 6, "L", "Wheel/Vortex/Spiral|Embers/Scorch", "天炽白光退后地面留下热涡：轮齿轮沿+涡纹+螺旋", 5.56f),
                new AbilityDomainSpec("sprite_118", "龙鳞", "赤鳞护体域", "Dragon Scales Field", "dm_sprite_118", "px-tech-dm_sprite_118", 6, "B", "Rib/Scales/Embers|Hidden/Crack", "皮肉下浮细密赤鳞硬过铁：骨脊沿+鳞纹+伏火", 5.08f),
                new AbilityDomainSpec("sprite_119", "龙息", "滚烫雾池域", "Dragon Breath Field", "dm_sprite_119", "px-tech-dm_sprite_119", 6, "K", "Wave/Scales/Embers|Tide|Hidden/Crack", "鳞缝热气凝长息罩下滚烫雾池：连波沿+鳞纹+热浪伏火", 5.24f),
                new AbilityDomainSpec("sprite_120", "龙吟", "骨鸣压域", "Dragon Croon Field", "dm_sprite_120", "px-tech-dm_sprite_120", 6, "I", "Bell/Scales/Ripples|Embers/Crack", "龙鳞龙息齐鸣骨里长吟：钟纹沿+鳞纹+声波", 5.40f),
                new AbilityDomainSpec("sprite_121", "龙怒", "逆鳞灼域", "Dragon Wrath Field", "dm_sprite_121", "px-tech-dm_sprite_121", 6, "B", "Spike/Scales/Embers|Tide|Ripples/Crack", "鳞片倒竖热意冲破皮肉成常燃逆鳞区：星芒沿+鳞纹+热浪环波", 5.56f),
                new AbilityDomainSpec("sprite_122", "炎龙降", "龙影焦域", "Dragon Descent Field", "dm_sprite_122", "px-tech-dm_sprite_122", 6, "L", "Spike/Scales/Embers|SkyRain|Tide/Crack", "炎龙降后龙影散入火光的焦场：星芒沿+鳞纹+热浪（天柱/锁穹不入域）", 5.72f),
                new AbilityDomainSpec("sprite_123", "劫灰", "叠场", "Kalpa Ash Stratum", "dm_sprite_123", "px-tech-dm_sprite_123", 6, "D", "Triple/Strata/AshFall|Ripples|Hidden/Ash", "热意摊成三层叠场灰薄一层压一层", 5.56f),
                new AbilityDomainSpec("sprite_124", "劫焰", "环火", "Kalpa Flame Ring", "dm_sprite_124", "px-tech-dm_sprite_124", 7, "A", "Flame/Rings/ChaseArcs|Embers/Soil", "劫焰摊成外环火舌不分昼夜烧", 5.72f),
                new AbilityDomainSpec("sprite_125", "劫炎临世", "三环", "Kalpa Descends Tri-Ring", "dm_sprite_125", "px-tech-dm_sprite_125", 8, "A", "Triple/Rings/TriArcs|Embers/Soil", "一整个纪元浓缩成三重赤红环场", 5.88f),
                new AbilityDomainSpec("sprite_126", "焰胚", "先天炉息域", "Flame Embryo Field", "dm_sprite_126", "px-tech-dm_sprite_126", 6, "G", "Petal/Lotus/Heart|Embers/Soil", "丹田先天焰胚自转体温如炉火呼吸：莲瓣沿+莲纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_127", "初炎", "金核火域", "First Flame Field", "dm_sprite_127", "px-tech-dm_sprite_127", 6, "C", "Petal/Star/Embers|Heart/GoldDust", "掌心金黄初炎留烧不尽的核：莲瓣沿+星纹+心脉", 4.92f),
                new AbilityDomainSpec("sprite_128", "燎宇", "檐上烧域", "Roof Blaze Field", "dm_sprite_128", "px-tech-dm_sprite_128", 6, "L", "Spike/Star/Embers|SkyRain|ChaseArcs/Scorch", "火沿屋檐梁顶往高处铺不落地：星芒沿+星点纹+天雨", 5.08f),
                new AbilityDomainSpec("sprite_129", "焰河", "奔流火河域", "River of Flame Field", "dm_sprite_129", "px-tech-dm_sprite_129", 6, "C", "Wave/Wave/Tide|Embers|Inward/GoldDust", "焰胚长成奔流火河自足下漫开：连波沿+浪纹+向心", 5.24f),
                new AbilityDomainSpec("sprite_130", "炎轮", "火日环域", "Wheel of Flame Field", "dm_sprite_130", "px-tech-dm_sprite_130", 6, "C", "Wheel/Wheel/WheelSpin|Embers|ChaseArcs/GoldDust", "焰河成环在身后缓缓转如一轮火日：轮齿轮沿+轮辐+轮转", 5.40f),
                new AbilityDomainSpec("sprite_131", "焚界", "火界", "Realm Burn", "dm_sprite_131", "px-tech-dm_sprite_131", 6, "A", "Flame/Crater/Embers|Tide/Crack", "火意铺开成一片火界所见皆燃", 5.56f),
                new AbilityDomainSpec("sprite_132", "炎皇", "万火俯首", "Sovereign Flame", "dm_sprite_132", "px-tech-dm_sprite_132", 7, "C", "GoldRay/Throne/ChaseArcs|Bow/GoldDust", "皇气铺开成一片御火之场万火俯首", 5.72f),
                new AbilityDomainSpec("sprite_133", "万炎", "四方归火域", "Myriad Flames Return Field", "dm_sprite_133", "px-tech-dm_sprite_133", 6, "C", "GoldRay/Star/Inward|LightRain|ChaseArcs|Embers/GoldDust", "万点星火自四方归来落成无声光雨常润之场（归雨一击属 AoE，不入域）", 5.88f),
                new AbilityDomainSpec("sprite_134", "终炎", "尽路", "Last Flame", "dm_sprite_134", "px-tech-dm_sprite_134", 9, "H", "Triple/Voids/TriArcs/GoldDust", "余白铺成一片尽路之场三重环光层层压过", 6.04f),
                new AbilityDomainSpec("sprite_135", "焚世", "劫余焦土", "World-Burning Scorched Earth", "dm_sprite_135", "px-tech-dm_sprite_135", 9, "F", "Crack/Crater/Embers|Hidden|Ripples/Scorch", "把余温按进地面焦土裂开一圈火口", 6.04f),
                new AbilityDomainSpec("sprite_136", "火主", "万火朝宗域", "Fire Lord Sovereign Field", "dm_sprite_136", "px-tech-dm_sprite_136", 6, "H", "GoldRay/Throne/ChaseArcs|Bow|Inward|Embers/GoldDust", "万火之主：金芒盘沿+王座阵纹+万火俯首弯弧向心归朝，统辖全体火系", 6.04f),
                // ── 水系样板 · 水之九律（sprite_137..145，色族 O~W 为水系冷色族；九条均为注册表合成领域）──
                new AbilityDomainSpec("sprite_137", "引露", "凝露", "Dew Bead", "dm_sprite_137", "px-tech-dm_sprite_137", 6, "O", "Ring/Rings/Ripples|Inward/Water", "一指点处凝露成珠：细环盘沿+水纹环阵+凝露向心；露珠聚成盘，滴落即散", 4.76f),
                new AbilityDomainSpec("sprite_138", "汇流", "聚流", "Gathering Stream", "dm_sprite_138", "px-tech-dm_sprite_138", 6, "P", "Wave/Wave/Tide|Ripples/Water", "万流归聚：连波盘沿+水纹阵+浅潮外推；水往低处汇成一片", 4.92f),
                new AbilityDomainSpec("sprite_139", "渗蚀", "蚀流", "Seeping Flow", "dm_sprite_139", "px-tech-dm_sprite_139", 6, "Q", "Slash/Meander/Wind|Ripples/Crack", "水汽沿缝渗蚀：斜切盘沿+回纹渗路+湿风+蚀裂底", 5.08f),
                new AbilityDomainSpec("sprite_140", "潜针", "一线潜流", "Undertow Line", "dm_sprite_140", "px-tech-dm_sprite_140", 6, "R", "Slash/Vortex/Spiral|ChaseArcs/Water", "一线极窄水刃贴地潜行：斜切盘沿+涡纹+旋潜气象", 5.24f),
                new AbilityDomainSpec("sprite_141", "漫潮", "漫潮", "Spreading Tide", "dm_sprite_141", "px-tech-dm_sprite_141", 6, "S", "Triple/Wave/Tide|Ripples|Inward/Water", "三重潮线层层漫开：三重盘沿+浪纹+外推潮", 5.40f),
                new AbilityDomainSpec("sprite_142", "沉渊", "沉渊", "Sunken Abyss", "dm_sprite_142", "px-tech-dm_sprite_142", 6, "T", "Ring/Vortex/Inward|Vortex|Spiral/Water", "沉渊压在盘心：环沿收束+涡纹+向心深压", 5.56f),
                new AbilityDomainSpec("sprite_143", "倾天", "倾潮", "Skyfall Tide", "dm_sprite_143", "px-tech-dm_sprite_143", 6, "U", "Spike/Rain/SkyRain|Tide/Water", "天亦倾潮：星芒盘沿+雨纹+天降潮线", 5.72f),
                new AbilityDomainSpec("sprite_144", "回澜", "回澜", "Returning Wave", "dm_sprite_144", "px-tech-dm_sprite_144", 6, "V", "Petal/Wheel/Spiral|Tide|ChaseArcs/Water", "潮退复回：莲瓣盘沿+轮纹+回旋潮弧", 5.88f),
                new AbilityDomainSpec("sprite_145", "归墟", "归墟", "Return to the Deep", "dm_sprite_145", "px-tech-dm_sprite_145", 6, "W", "Petal/Lotus/Vortex|Inward|Ripples/Water", "万流归墟：莲瓣盘沿+莲阵+涡心归沉", 6.04f),
                // ── 水系样板扩展 · 水主与泉脉链（sprite_146..152，复用 O~W 冷色族；七条均为注册表合成领域）──
                new AbilityDomainSpec("sprite_146", "水主", "万水朝宗域", "Water Lord Sovereign Field", "dm_sprite_146", "px-tech-dm_sprite_146", 6, "W", "GoldRay/Throne/ChaseArcs|Bow|Inward|Tide", "万水之主：金芒盘沿+水纹王座阵纹+万水俯首弯弧向心归朝，统辖全体水系", 6.04f),
                new AbilityDomainSpec("sprite_147", "泉眼", "泌泉", "Seeping Spring", "dm_sprite_147", "px-tech-dm_sprite_147", 6, "O", "Ring/Meander/Ripples|Inward/Water", "石缝一眼细泉：细环盘沿+渗泉回纹+水滴向心；泉眼不枯，细流不断", 4.76f),
                new AbilityDomainSpec("sprite_148", "细涧", "细涧", "Thin Runnel", "dm_sprite_148", "px-tech-dm_sprite_148", 6, "P", "Wave/Meander/Tide|ChaseArcs/Water", "窄涧贴地绕石：连波盘沿+回纹水路+追逐流丝；遇石便拐", 4.92f),
                new AbilityDomainSpec("sprite_149", "深潭", "沉潭", "Deep Basin", "dm_sprite_149", "px-tech-dm_sprite_149", 6, "Q", "Ring/Vortex/Hidden|Inward/Water", "静水深潭：细环盘沿+向心涡纹+水下暗压；潭面不动，潭底越积越深", 5.08f),
                new AbilityDomainSpec("sprite_150", "暗涌", "暗涌", "Undercurrent Field", "dm_sprite_150", "px-tech-dm_sprite_150", 6, "R", "Wave/Vortex/Spiral|ChaseArcs/Water", "表面平静水下暗流：连波盘沿+暗流涡纹+回旋气象；看得见的水不可怕", 5.24f),
                new AbilityDomainSpec("sprite_151", "江潮", "江潮", "River Tide Field", "dm_sprite_151", "px-tech-dm_sprite_151", 6, "S", "Triple/Wave/Tide|Ripples|ChaseArcs/Water", "百流汇江潮头立起：三重盘沿+江浪阵纹+潮线外推", 5.40f),
                new AbilityDomainSpec("sprite_152", "沧海", "沧海", "Boundless Sea Field", "dm_sprite_152", "px-tech-dm_sprite_152", 6, "U", "Wave/Strata/Tide|Ripples/Water", "万水归海层层叠浪：连波盘沿+层澜阵纹+海潮环波", 5.56f),
                // <<WATER_EXTRA_START>>
                new AbilityDomainSpec("sprite_153", "露珠", "露珠·露珠域", "Dewdrop Field", "dm_sprite_153", "px-tech-dm_sprite_153", 6, "O", "Wheel/Voids/Spiral|ChaseArcs/Water", "露珠：轮齿盘沿+空涡阵纹+回旋+追逐流弧；露珠一脉，水势各异", 4.8f),
                new AbilityDomainSpec("sprite_154", "苔痕", "苔痕·苔痕域", "Moss Trace Field", "dm_sprite_154", "px-tech-dm_sprite_154", 6, "O", "GoldRay/Throne/SkyRain|Tide/Crack", "苔痕：金芒盘沿+王座阵纹+天降雨线+潮线；苔痕一脉，水势各异", 4.88f),
                new AbilityDomainSpec("sprite_155", "檐滴", "檐滴·檐滴域", "Eave Drip Field", "dm_sprite_155", "px-tech-dm_sprite_155", 6, "O", "Wave/Lotus/Tide|ChaseArcs/Water", "檐滴：连波盘沿+莲阵阵纹+潮线+追逐流弧；檐滴一脉，水势各异", 4.76f),
                new AbilityDomainSpec("sprite_156", "水洼", "水洼·水洼域", "Puddle Field", "dm_sprite_156", "px-tech-dm_sprite_156", 6, "O", "Rib/Scales/Column|Ripples/Water", "水洼：骨脊盘沿+鳞纹阵纹+水柱+环波外推；水洼一脉，水势各异", 4.84f),
                new AbilityDomainSpec("sprite_157", "井水", "井水·井水域", "Well Water Field", "dm_sprite_157", "px-tech-dm_sprite_157", 6, "O", "Ring/Gold/Spiral|Ripples/Water", "井水：细环盘沿+金纹阵纹+回旋+环波外推；井水一脉，水势各异", 4.92f),
                new AbilityDomainSpec("sprite_158", "泡影", "泡影·泡影域", "Bubble Shade Field", "dm_sprite_158", "px-tech-dm_sprite_158", 6, "O", "Triple/Throne/TopFlash|SkyRain/Water", "泡影：三重盘沿+王座阵纹+压顶白闪+天降雨线；泡影一脉，水势各异", 4.8f),
                new AbilityDomainSpec("sprite_159", "雨丝", "雨丝·雨丝域", "Drizzle Field", "dm_sprite_159", "px-tech-dm_sprite_159", 6, "O", "Ash/Strata/ChaseArcs/Water", "雨丝：灰堆盘沿+层澜阵纹+追逐流弧；雨丝一脉，水势各异", 4.88f),
                new AbilityDomainSpec("sprite_160", "砚池", "砚池·砚池域", "Inkstone Pool Field", "dm_sprite_160", "px-tech-dm_sprite_160", 6, "O", "Pillar8/Feathers/Pillars4|Tide/Crack", "砚池：八柱盘沿+羽纹阵纹+四柱拔起+潮线；砚池一脉，水势各异", 4.76f),
                new AbilityDomainSpec("sprite_161", "汗珠", "汗珠·汗珠域", "Sweat Bead Field", "dm_sprite_161", "px-tech-dm_sprite_161", 6, "O", "Wheel/Gold/TopFlash|SkyRain/Water", "汗珠：轮齿盘沿+金纹阵纹+压顶白闪+天降雨线；汗珠一脉，水势各异", 4.84f),
                new AbilityDomainSpec("sprite_162", "泪痕", "泪痕·泪痕域", "Tear Stain Field", "dm_sprite_162", "px-tech-dm_sprite_162", 6, "O", "GoldRay/Vortex/ChaseArcs/Water", "泪痕：金芒盘沿+涡纹阵纹+追逐流弧；泪痕一脉，水势各异", 4.92f),
                new AbilityDomainSpec("sprite_163", "泥浆", "泥浆·泥浆域", "Mud Slurry Field", "dm_sprite_163", "px-tech-dm_sprite_163", 6, "O", "Wave/Gold/Tide|Inward/Soil", "泥浆：连波盘沿+金纹阵纹+潮线+向心归沉；泥浆一脉，水势各异", 4.8f),
                new AbilityDomainSpec("sprite_164", "雾纱", "雾纱·雾纱域", "Mist Veil Field", "dm_sprite_164", "px-tech-dm_sprite_164", 6, "O", "Rib/Crater/Hidden|Inward/Water", "雾纱：骨脊盘沿+渊口阵纹+水下暗压+向心归沉；雾纱一脉，水势各异", 4.88f),
                new AbilityDomainSpec("sprite_165", "洗尘", "洗尘·洗尘域", "Dust Wash Field", "dm_sprite_165", "px-tech-dm_sprite_165", 6, "O", "Bell/Strata/Column|Ripples/Water", "洗尘：钟纹盘沿+层澜阵纹+水柱+环波外推；洗尘一脉，水势各异", 4.76f),
                new AbilityDomainSpec("sprite_166", "壶汽", "壶汽·壶汽域", "Kettle Steam Field", "dm_sprite_166", "px-tech-dm_sprite_166", 6, "O", "Triple/Crater/Spiral|Ripples/Water", "壶汽：三重盘沿+渊口阵纹+回旋+环波外推；壶汽一脉，水势各异", 4.84f),
                new AbilityDomainSpec("sprite_167", "茶沫", "茶沫·茶沫域", "Tea Froth Field", "dm_sprite_167", "px-tech-dm_sprite_167", 6, "O", "Ash/Glyphs/ChaseArcs|Spiral/Water", "茶沫：灰堆盘沿+符纹阵纹+追逐流弧+回旋；茶沫一脉，水势各异", 4.92f),
                new AbilityDomainSpec("sprite_168", "溪石", "溪石·溪石域", "Stream Stone Field", "dm_sprite_168", "px-tech-dm_sprite_168", 6, "O", "Pillar8/Vortex/Column|Ripples/Water", "溪石：八柱盘沿+涡纹阵纹+水柱+环波外推；溪石一脉，水势各异", 4.8f),
                new AbilityDomainSpec("sprite_169", "湿烟", "湿烟·湿烟域", "Damp Smoke Field", "dm_sprite_169", "px-tech-dm_sprite_169", 6, "O", "Wheel/Feathers/Ripples/Water", "湿烟：轮齿盘沿+羽纹阵纹+环波外推；湿烟一脉，水势各异", 4.88f),
                new AbilityDomainSpec("sprite_170", "水纹", "水纹·水纹域", "Ripple Mark Field", "dm_sprite_170", "px-tech-dm_sprite_170", 6, "O", "GoldRay/Slash/ChaseArcs|Tide/Water", "水纹：金芒盘沿+刃纹阵纹+追逐流弧+潮线；水纹一脉，水势各异", 4.76f),
                new AbilityDomainSpec("sprite_171", "浅溪", "浅溪·浅溪域", "Shallow Brook Field", "dm_sprite_171", "px-tech-dm_sprite_171", 6, "P", "Petal/Star/SkyRain|Tide/Water", "浅溪：莲瓣盘沿+星纹阵纹+天降雨线+潮线；浅溪一脉，水势各异", 5.0f),
                new AbilityDomainSpec("sprite_172", "绕石", "绕石·浅溪域", "Eddy Stone Field", "dm_sprite_172", "px-tech-dm_sprite_172", 6, "P", "Crack/Voids/Ripples|ChaseArcs/Water", "绕石：裂口盘沿+空涡阵纹+环波外推+追逐流弧；浅溪一脉，水势各异", 5.08f),
                new AbilityDomainSpec("sprite_173", "细雨", "细雨·细雨域", "Fine Rain Field", "dm_sprite_173", "px-tech-dm_sprite_173", 6, "P", "GoldRay/Star/TriArcs|Tide/Water", "细雨：金芒盘沿+星纹阵纹+三环逐弧+潮线；细雨一脉，水势各异", 4.96f),
                new AbilityDomainSpec("sprite_174", "檐帘", "檐帘·细雨域", "Eave Curtain Field", "dm_sprite_174", "px-tech-dm_sprite_174", 6, "P", "Spike/Lotus/Ripples|Inward|Tide/Water", "檐帘：星芒盘沿+莲阵阵纹+环波外推+向心归沉+潮线；细雨一脉，水势各异", 5.04f),
                new AbilityDomainSpec("sprite_175", "古井", "古井·古井域", "Old Well Field", "dm_sprite_175", "px-tech-dm_sprite_175", 6, "P", "Bell/Scales/ChaseArcs|Spiral/Water", "古井：钟纹盘沿+鳞纹阵纹+追逐流弧+回旋；古井一脉，水势各异", 4.92f),
                new AbilityDomainSpec("sprite_176", "辘轳", "辘轳·古井域", "Windlass Field", "dm_sprite_176", "px-tech-dm_sprite_176", 6, "P", "Ring/Lotus/ChaseArcs/Water", "辘轳：细环盘沿+莲阵阵纹+追逐流弧；古井一脉，水势各异", 5.0f),
                new AbilityDomainSpec("sprite_177", "荷塘", "荷塘·荷塘域", "Lotus Pond Field", "dm_sprite_177", "px-tech-dm_sprite_177", 6, "P", "Slash/Feathers/Ripples|Inward/Water", "荷塘：斜切盘沿+羽纹阵纹+环波外推+向心归沉；荷塘一脉，水势各异", 5.08f),
                new AbilityDomainSpec("sprite_178", "浮萍", "浮萍·荷塘域", "Duckweed Field", "dm_sprite_178", "px-tech-dm_sprite_178", 6, "P", "Pillar8/Gold/Tide|Ripples/Water", "浮萍：八柱盘沿+金纹阵纹+潮线+环波外推；荷塘一脉，水势各异", 4.96f),
                new AbilityDomainSpec("sprite_179", "山岚", "山岚·岚雾域", "Mountain Haze Field", "dm_sprite_179", "px-tech-dm_sprite_179", 6, "P", "Petal/Glyphs/ChaseArcs/Water", "山岚：莲瓣盘沿+符纹阵纹+追逐流弧；岚雾一脉，水势各异", 5.04f),
                new AbilityDomainSpec("sprite_180", "雾隐", "雾隐·岚雾域", "Mist Step Field", "dm_sprite_180", "px-tech-dm_sprite_180", 6, "P", "Crack/Strata/Ripples|Inward/Water", "雾隐：裂口盘沿+层澜阵纹+环波外推+向心归沉；岚雾一脉，水势各异", 4.92f),
                new AbilityDomainSpec("sprite_181", "山泉", "山泉·山泉域", "Hill Spring Field", "dm_sprite_181", "px-tech-dm_sprite_181", 6, "P", "Wheel/Feathers/Ripples|ChaseArcs/Water", "山泉：轮齿盘沿+羽纹阵纹+环波外推+追逐流弧；山泉一脉，水势各异", 5.0f),
                new AbilityDomainSpec("sprite_182", "石罅", "石罅·山泉域", "Rock Crevice Field", "dm_sprite_182", "px-tech-dm_sprite_182", 6, "P", "Spike/Gold/Wind|Ripples/Water", "石罅：星芒盘沿+金纹阵纹+斜风束+环波外推；山泉一脉，水势各异", 5.08f),
                new AbilityDomainSpec("sprite_183", "濯足", "濯足·濯洗域", "Foot Rinse Field", "dm_sprite_183", "px-tech-dm_sprite_183", 6, "P", "Bell/Vortex/ChaseArcs|Inward/Water", "濯足：钟纹盘沿+涡纹阵纹+追逐流弧+向心归沉；濯洗一脉，水势各异", 4.96f),
                new AbilityDomainSpec("sprite_184", "洗刃", "洗刃·濯洗域", "Blade Wash Field", "dm_sprite_184", "px-tech-dm_sprite_184", 6, "P", "Rib/Strata/ChaseArcs|Spiral/Water", "洗刃：骨脊盘沿+层澜阵纹+追逐流弧+回旋；濯洗一脉，水势各异", 5.04f),
                new AbilityDomainSpec("sprite_185", "浸布", "浸布·浸渍域", "Soaked Cloth Field", "dm_sprite_185", "px-tech-dm_sprite_185", 6, "P", "Slash/Crater/Bow|Inward/Water", "浸布：斜切盘沿+渊口阵纹+万水俯首+向心归沉；浸渍一脉，水势各异", 4.92f),
                new AbilityDomainSpec("sprite_186", "泡甲", "泡甲·浸渍域", "Soaked Armor Field", "dm_sprite_186", "px-tech-dm_sprite_186", 6, "P", "Triple/Strata/Spiral|Ripples/Water", "泡甲：三重盘沿+层澜阵纹+回旋+环波外推；浸渍一脉，水势各异", 5.0f),
                new AbilityDomainSpec("sprite_187", "溅浪", "溅浪·溅浪域", "Splash Field", "dm_sprite_187", "px-tech-dm_sprite_187", 6, "P", "Ash/Crater/ChaseArcs|Spiral/Water", "溅浪：灰堆盘沿+渊口阵纹+追逐流弧+回旋；溅浪一脉，水势各异", 5.08f),
                new AbilityDomainSpec("sprite_188", "激流", "激流·激流域", "Rapid Field", "dm_sprite_188", "px-tech-dm_sprite_188", 6, "Q", "Wave/Pour/Vortex|Spiral/Water", "激流：连波盘沿+泻流阵纹+涡旋+回旋；激流一脉，水势各异", 5.12f),
                new AbilityDomainSpec("sprite_189", "回旋", "回旋·激流域", "Backswirl Field", "dm_sprite_189", "px-tech-dm_sprite_189", 6, "Q", "GoldRay/Ash/ChaseArcs|Inward/Water", "回旋：金芒盘沿+沉灰阵纹+追逐流弧+向心归沉；激流一脉，水势各异", 5.2f),
                new AbilityDomainSpec("sprite_190", "跌水", "跌水·激流域", "Cascade Field", "dm_sprite_190", "px-tech-dm_sprite_190", 6, "Q", "Spike/Wave/Inward|Hidden/Water", "跌水：星芒盘沿+水纹阵纹+向心归沉+水下暗压；激流一脉，水势各异", 5.08f),
                new AbilityDomainSpec("sprite_191", "骤雨", "骤雨·骤雨域", "Cloudburst Field", "dm_sprite_191", "px-tech-dm_sprite_191", 6, "Q", "Triple/Scales/Tide|ChaseArcs/Water", "骤雨：三重盘沿+鳞纹阵纹+潮线+追逐流弧；骤雨一脉，水势各异", 5.16f),
                new AbilityDomainSpec("sprite_192", "雨幕", "雨幕·骤雨域", "Rain Curtain Field", "dm_sprite_192", "px-tech-dm_sprite_192", 6, "Q", "Ring/Voids/Pour|Ripples/Water", "雨幕：细环盘沿+空涡阵纹+泻流下注+环波外推；骤雨一脉，水势各异", 5.24f),
                new AbilityDomainSpec("sprite_193", "檐瀑", "檐瀑·骤雨域", "Eave Fall Field", "dm_sprite_193", "px-tech-dm_sprite_193", 6, "Q", "Slash/Throne/Pillars8|Inward/Water", "檐瀑：斜切盘沿+王座阵纹+八柱环立+向心归沉；骤雨一脉，水势各异", 5.12f),
                new AbilityDomainSpec("sprite_194", "溺息", "溺息·溺域", "Drowning Breath Field", "dm_sprite_194", "px-tech-dm_sprite_194", 6, "Q", "Ash/Lotus/Bow|Inward/Water", "溺息：灰堆盘沿+莲阵阵纹+万水俯首+向心归沉；溺一脉，水势各异", 5.2f),
                new AbilityDomainSpec("sprite_195", "呛水", "呛水·溺域", "Choke Water Field", "dm_sprite_195", "px-tech-dm_sprite_195", 6, "Q", "Petal/Scales/WheelSpin|Tide/Water", "呛水：莲瓣盘沿+鳞纹阵纹+轮辐旋转+潮线；溺一脉，水势各异", 5.08f),
                new AbilityDomainSpec("sprite_196", "沉足", "沉足·溺域", "Sinking Feet Field", "dm_sprite_196", "px-tech-dm_sprite_196", 6, "Q", "Crack/Gold/SkyRain|Tide/Water", "沉足：裂口盘沿+金纹阵纹+天降雨线+潮线；溺一脉，水势各异", 5.16f),
                new AbilityDomainSpec("sprite_197", "泥沼", "泥沼·泥沼域", "Mire Field", "dm_sprite_197", "px-tech-dm_sprite_197", 6, "Q", "GoldRay/Scales/Vortex|Spiral/Soil", "泥沼：金芒盘沿+鳞纹阵纹+涡旋+回旋；泥沼一脉，水势各异", 5.24f),
                new AbilityDomainSpec("sprite_198", "陷足", "陷足·泥沼域", "Sinking Step Field", "dm_sprite_198", "px-tech-dm_sprite_198", 6, "Q", "Spike/Gold/Spiral|ChaseArcs/Soil", "陷足：星芒盘沿+金纹阵纹+回旋+追逐流弧；泥沼一脉，水势各异", 5.12f),
                new AbilityDomainSpec("sprite_199", "淤积", "淤积·泥沼域", "Silt Field", "dm_sprite_199", "px-tech-dm_sprite_199", 6, "Q", "Rib/Throne/Inward|Hidden/Soil", "淤积：骨脊盘沿+王座阵纹+向心归沉+水下暗压；泥沼一脉，水势各异", 5.2f),
                new AbilityDomainSpec("sprite_200", "雾障", "雾障·雾障域", "Fog Bank Field", "dm_sprite_200", "px-tech-dm_sprite_200", 6, "Q", "Ring/Strata/Tide|ChaseArcs/Water", "雾障：细环盘沿+层澜阵纹+潮线+追逐流弧；雾障一脉，水势各异", 5.08f),
                new AbilityDomainSpec("sprite_201", "迷津", "迷津·雾障域", "Lost Ford Field", "dm_sprite_201", "px-tech-dm_sprite_201", 6, "Q", "Slash/Voids/Column|Ripples/Water", "迷津：斜切盘沿+空涡阵纹+水柱+环波外推；雾障一脉，水势各异", 5.16f),
                new AbilityDomainSpec("sprite_202", "水汽", "水汽·雾障域", "Vapor Field", "dm_sprite_202", "px-tech-dm_sprite_202", 6, "Q", "Ash/Gold/Vortex|Ripples/Water", "水汽：灰堆盘沿+金纹阵纹+涡旋+环波外推；雾障一脉，水势各异", 5.24f),
                new AbilityDomainSpec("sprite_203", "漏雨", "漏雨·漏雨域", "Leak Rain Field", "dm_sprite_203", "px-tech-dm_sprite_203", 6, "Q", "Petal/Lotus/TopFlash|SkyRain/Water", "漏雨：莲瓣盘沿+莲阵阵纹+压顶白闪+天降雨线；漏雨一脉，水势各异", 5.12f),
                new AbilityDomainSpec("sprite_204", "江河", "江河·江河域", "Great River Field", "dm_sprite_204", "px-tech-dm_sprite_204", 6, "R", "Slash/Wheel/Inward|Hidden/Water", "江河：斜切盘沿+轮纹阵纹+向心归沉+水下暗压；江河一脉，水势各异", 5.36f),
                new AbilityDomainSpec("sprite_205", "河湾", "河湾·江河域", "River Bend Field", "dm_sprite_205", "px-tech-dm_sprite_205", 6, "R", "Ash/Web/Wind|Ripples/Water", "河湾：灰堆盘沿+网纹阵纹+斜风束+环波外推；江河一脉，水势各异", 5.24f),
                new AbilityDomainSpec("sprite_206", "回水", "回水·江河域", "Backwater Field", "dm_sprite_206", "px-tech-dm_sprite_206", 6, "R", "Petal/Bone/ChaseArcs|Inward/Water", "回水：莲瓣盘沿+骨纹阵纹+追逐流弧+向心归沉；江河一脉，水势各异", 5.32f),
                new AbilityDomainSpec("sprite_207", "渡口", "渡口·江河域", "Ferry Crossing Field", "dm_sprite_207", "px-tech-dm_sprite_207", 6, "R", "Wheel/Web/ChaseArcs|Spiral/Water", "渡口：轮齿盘沿+网纹阵纹+追逐流弧+回旋；江河一脉，水势各异", 5.4f),
                new AbilityDomainSpec("sprite_208", "飞瀑", "飞瀑·飞瀑域", "Plunge Fall Field", "dm_sprite_208", "px-tech-dm_sprite_208", 6, "R", "GoldRay/Bone/LightRain|Ripples/Water", "飞瀑：金芒盘沿+骨纹阵纹+光雨内落+环波外推；飞瀑一脉，水势各异", 5.28f),
                new AbilityDomainSpec("sprite_209", "水帘", "水帘·飞瀑域", "Water Curtain Field", "dm_sprite_209", "px-tech-dm_sprite_209", 6, "R", "Spike/Ash/WheelSpin|Tide/Water", "水帘：星芒盘沿+沉灰阵纹+轮辐旋转+潮线；飞瀑一脉，水势各异", 5.36f),
                new AbilityDomainSpec("sprite_210", "断崖瀑", "断崖瀑·飞瀑域", "Cliff Fall Field", "dm_sprite_210", "px-tech-dm_sprite_210", 6, "R", "Rib/Wheel/ChaseArcs|Tide/Water", "断崖瀑：骨脊盘沿+轮纹阵纹+追逐流弧+潮线；飞瀑一脉，水势各异", 5.24f),
                new AbilityDomainSpec("sprite_211", "瀑声", "瀑声·飞瀑域", "Falls Roar Field", "dm_sprite_211", "px-tech-dm_sprite_211", 6, "R", "Ring/Ash/Vortex|Spiral/Water", "瀑声：细环盘沿+沉灰阵纹+涡旋+回旋；飞瀑一脉，水势各异", 5.32f),
                new AbilityDomainSpec("sprite_212", "涡流", "涡流·涡流域", "Swirl Field", "dm_sprite_212", "px-tech-dm_sprite_212", 6, "R", "Slash/Wave/Spiral|ChaseArcs/Water", "涡流：斜切盘沿+水纹阵纹+回旋+追逐流弧；涡流一脉，水势各异", 5.4f),
                new AbilityDomainSpec("sprite_213", "潜涡", "潜涡·涡流域", "Underwhirl Field", "dm_sprite_213", "px-tech-dm_sprite_213", 6, "R", "Ash/Star/ChaseArcs|Tide/Water", "潜涡：灰堆盘沿+星纹阵纹+追逐流弧+潮线；涡流一脉，水势各异", 5.28f),
                new AbilityDomainSpec("sprite_214", "绞水", "绞水·涡流域", "Twisting Water Field", "dm_sprite_214", "px-tech-dm_sprite_214", 6, "R", "Petal/Pour/Tide|Ripples/Water", "绞水：莲瓣盘沿+泻流阵纹+潮线+环波外推；涡流一脉，水势各异", 5.36f),
                new AbilityDomainSpec("sprite_215", "涡轮", "涡轮·涡流域", "Vortex Wheel Field", "dm_sprite_215", "px-tech-dm_sprite_215", 6, "R", "Wheel/Ash/Tide|Spiral/Water", "涡轮：轮齿盘沿+沉灰阵纹+潮线+回旋；涡流一脉，水势各异", 5.24f),
                new AbilityDomainSpec("sprite_216", "潮信", "潮信·潮汐域", "Tide Signal Field", "dm_sprite_216", "px-tech-dm_sprite_216", 6, "R", "GoldRay/Wave/Vortex|Ripples/Water", "潮信：金芒盘沿+水纹阵纹+涡旋+环波外推；潮汐一脉，水势各异", 5.32f),
                new AbilityDomainSpec("sprite_217", "涨潮", "涨潮·潮汐域", "Rising Tide Field", "dm_sprite_217", "px-tech-dm_sprite_217", 6, "R", "Spike/Scales/SkyRain|Ripples/Water", "涨潮：星芒盘沿+鳞纹阵纹+天降雨线+环波外推；潮汐一脉，水势各异", 5.4f),
                new AbilityDomainSpec("sprite_218", "落潮", "落潮·潮汐域", "Ebb Field", "dm_sprite_218", "px-tech-dm_sprite_218", 6, "R", "Rib/Wave/WheelSpin|Tide/Water", "落潮：骨脊盘沿+水纹阵纹+轮辐旋转+潮线；潮汐一脉，水势各异", 5.28f),
                new AbilityDomainSpec("sprite_219", "浪涌", "浪涌·海浪域", "Swell Field", "dm_sprite_219", "px-tech-dm_sprite_219", 6, "S", "Triple/Vortex/Vortex|Ripples/Water", "浪涌：三重盘沿+涡纹阵纹+涡旋+环波外推；海浪一脉，水势各异", 5.52f),
                new AbilityDomainSpec("sprite_220", "浪峰", "浪峰·海浪域", "Wave Crest Field", "dm_sprite_220", "px-tech-dm_sprite_220", 6, "S", "Slash/Gold/Ripples|ChaseArcs/Water", "浪峰：斜切盘沿+金纹阵纹+环波外推+追逐流弧；海浪一脉，水势各异", 5.4f),
                new AbilityDomainSpec("sprite_221", "拍岸", "拍岸·海浪域", "Shore Break Field", "dm_sprite_221", "px-tech-dm_sprite_221", 6, "S", "Pillar8/Vortex/Wind|Ripples/Water", "拍岸：八柱盘沿+涡纹阵纹+斜风束+环波外推；海浪一脉，水势各异", 5.48f),
                new AbilityDomainSpec("sprite_222", "暗礁", "暗礁·海浪域", "Reef Surge Field", "dm_sprite_222", "px-tech-dm_sprite_222", 6, "S", "Wheel/Feathers/ChaseArcs|Inward/Water", "暗礁：轮齿盘沿+羽纹阵纹+追逐流弧+向心归沉；海浪一脉，水势各异", 5.56f),
                new AbilityDomainSpec("sprite_223", "碎浪", "碎浪·海浪域", "Breaking Wave Field", "dm_sprite_223", "px-tech-dm_sprite_223", 6, "S", "Crack/Crater/ChaseArcs|Spiral/Water", "碎浪：裂口盘沿+渊口阵纹+追逐流弧+回旋；海浪一脉，水势各异", 5.44f),
                new AbilityDomainSpec("sprite_224", "覆舟", "覆舟·覆舟域", "Capsized Boat Field", "dm_sprite_224", "px-tech-dm_sprite_224", 6, "S", "Wave/Rings/Bow|Inward/Water", "覆舟：连波盘沿+环纹阵纹+万水俯首+向心归沉；覆舟一脉，水势各异", 5.52f),
                new AbilityDomainSpec("sprite_225", "倾盆", "倾盆·覆舟域", "Downpour Field", "dm_sprite_225", "px-tech-dm_sprite_225", 6, "S", "Rib/Rain/Pour|Ripples/Water", "倾盆：骨脊盘沿+雨纹阵纹+泻流下注+环波外推；覆舟一脉，水势各异", 5.4f),
                new AbilityDomainSpec("sprite_226", "水漫", "水漫·覆舟域", "Rising Water Field", "dm_sprite_226", "px-tech-dm_sprite_226", 6, "S", "Bell/Web/Tide|Ripples/Water", "水漫：钟纹盘沿+网纹阵纹+潮线+环波外推；覆舟一脉，水势各异", 5.48f),
                new AbilityDomainSpec("sprite_227", "没顶", "没顶·覆舟域", "Overhead Field", "dm_sprite_227", "px-tech-dm_sprite_227", 6, "S", "Triple/Slash/Vortex|Spiral/Water", "没顶：三重盘沿+刃纹阵纹+涡旋+回旋；覆舟一脉，水势各异", 5.56f),
                new AbilityDomainSpec("sprite_228", "沉船", "沉船·覆舟域", "Sunken Hull Field", "dm_sprite_228", "px-tech-dm_sprite_228", 6, "S", "Ring/Rings/Ripples/Water", "沉船：细环盘沿+环纹阵纹+环波外推；覆舟一脉，水势各异", 5.44f),
                new AbilityDomainSpec("sprite_229", "洪水", "洪水·洪域", "Flood Field", "dm_sprite_229", "px-tech-dm_sprite_229", 6, "S", "Pillar8/Rain/ChaseArcs|Tide/Water", "洪水：八柱盘沿+雨纹阵纹+追逐流弧+潮线；洪一脉，水势各异", 5.52f),
                new AbilityDomainSpec("sprite_230", "决堤", "决堤·洪域", "Levee Break Field", "dm_sprite_230", "px-tech-dm_sprite_230", 6, "S", "Wheel/Bell/Tide|ChaseArcs/Water", "决堤：轮齿盘沿+钟阵阵纹+潮线+追逐流弧；洪一脉，水势各异", 5.4f),
                new AbilityDomainSpec("sprite_231", "洪峰", "洪峰·洪域", "Flood Crest Field", "dm_sprite_231", "px-tech-dm_sprite_231", 6, "S", "Petal/Rain/ChaseArcs|Inward/Water", "洪峰：莲瓣盘沿+雨纹阵纹+追逐流弧+向心归沉；洪一脉，水势各异", 5.48f),
                new AbilityDomainSpec("sprite_232", "涡眼", "涡眼·涡眼域", "Whirl Eye Field", "dm_sprite_232", "px-tech-dm_sprite_232", 6, "S", "Wave/Bell/Inward|Hidden/Water", "涡眼：连波盘沿+钟阵阵纹+向心归沉+水下暗压；涡眼一脉，水势各异", 5.56f),
                new AbilityDomainSpec("sprite_233", "渊口", "渊口·渊潮域", "Abyss Mouth Field", "dm_sprite_233", "px-tech-dm_sprite_233", 6, "T", "Petal/Pour/Tide|Inward/Water", "渊口：莲瓣盘沿+泻流阵纹+潮线+向心归沉；渊潮一脉，水势各异", 5.6f),
                new AbilityDomainSpec("sprite_234", "渊流", "渊流·渊潮域", "Abyss Current Field", "dm_sprite_234", "px-tech-dm_sprite_234", 6, "T", "Pillar8/Ash/Inward|Hidden/Water", "渊流：八柱盘沿+沉灰阵纹+向心归沉+水下暗压；渊潮一脉，水势各异", 5.68f),
                new AbilityDomainSpec("sprite_235", "渊压", "渊压·渊潮域", "Abyss Pressure Field", "dm_sprite_235", "px-tech-dm_sprite_235", 6, "T", "GoldRay/Wave/Tide|ChaseArcs/Water", "渊压：金芒盘沿+水纹阵纹+潮线+追逐流弧；渊潮一脉，水势各异", 5.56f),
                new AbilityDomainSpec("sprite_236", "渊涡", "渊涡·渊潮域", "Abyss Whirl Field", "dm_sprite_236", "px-tech-dm_sprite_236", 6, "T", "Crack/Star/ChaseArcs|Inward/Water", "渊涡：裂口盘沿+星纹阵纹+追逐流弧+向心归沉；渊潮一脉，水势各异", 5.64f),
                new AbilityDomainSpec("sprite_237", "渊潮", "渊潮·渊潮域", "Abyss Tide Field", "dm_sprite_237", "px-tech-dm_sprite_237", 6, "T", "Wave/Pour/Pillars8|Inward/Water", "渊潮：连波盘沿+泻流阵纹+八柱环立+向心归沉；渊潮一脉，水势各异", 5.72f),
                new AbilityDomainSpec("sprite_238", "渊海", "渊海·渊潮域", "Abyss Sea Field", "dm_sprite_238", "px-tech-dm_sprite_238", 6, "T", "Ring/Throne/Wind|Tide/Water", "渊海：细环盘沿+王座阵纹+斜风束+潮线；渊潮一脉，水势各异", 5.6f),
                new AbilityDomainSpec("sprite_239", "归流", "归流·归流域", "Homeflow Field", "dm_sprite_239", "px-tech-dm_sprite_239", 6, "T", "Bell/Wave/Pour|Ripples/Water", "归流：钟纹盘沿+水纹阵纹+泻流下注+环波外推；归流一脉，水势各异", 5.68f),
                new AbilityDomainSpec("sprite_240", "狂澜", "狂澜·海啸域", "Raging Billow Field", "dm_sprite_240", "px-tech-dm_sprite_240", 6, "U", "Rib/Meander/Spiral|ChaseArcs/Water", "狂澜：骨脊盘沿+回纹阵纹+回旋+追逐流弧；海啸一脉，水势各异", 5.72f),
                new AbilityDomainSpec("sprite_241", "怒潮", "怒潮·海啸域", "Angry Tide Field", "dm_sprite_241", "px-tech-dm_sprite_241", 6, "U", "Bell/Bone/Inward|Hidden/Water", "怒潮：钟纹盘沿+骨纹阵纹+向心归沉+水下暗压；海啸一脉，水势各异", 5.8f),
                new AbilityDomainSpec("sprite_242", "啸浪", "啸浪·海啸域", "Howling Wave Field", "dm_sprite_242", "px-tech-dm_sprite_242", 6, "U", "Triple/Meander/Tide|ChaseArcs/Water", "啸浪：三重盘沿+回纹阵纹+潮线+追逐流弧；海啸一脉，水势各异", 5.88f),
                new AbilityDomainSpec("sprite_243", "海啸", "海啸·海啸域", "Tsunami Field", "dm_sprite_243", "px-tech-dm_sprite_243", 6, "U", "Ash/Pour/TriArcs|Tide/Water", "海啸：灰堆盘沿+泻流阵纹+三环逐弧+潮线；海啸一脉，水势各异", 5.76f),
                new AbilityDomainSpec("sprite_244", "倒海", "倒海·海啸域", "Sea Inversion Field", "dm_sprite_244", "px-tech-dm_sprite_244", 6, "U", "Pillar8/Bell/Pillars8|Inward/Water", "倒海：八柱盘沿+钟阵阵纹+八柱环立+向心归沉；海啸一脉，水势各异", 5.84f),
                new AbilityDomainSpec("sprite_245", "吞天", "吞天·海啸域", "Sky Swallow Field", "dm_sprite_245", "px-tech-dm_sprite_245", 6, "U", "Wheel/Wave/Wind|Tide/Water", "吞天：轮齿盘沿+水纹阵纹+斜风束+潮线；海啸一脉，水势各异", 5.72f),
                new AbilityDomainSpec("sprite_246", "倾海", "倾海·海啸域", "Sea Overturn Field", "dm_sprite_246", "px-tech-dm_sprite_246", 6, "U", "GoldRay/Wheel/Ripples/Water", "倾海：金芒盘沿+轮纹阵纹+环波外推；海啸一脉，水势各异", 5.8f),
                new AbilityDomainSpec("sprite_247", "星瀑", "星瀑·天河域", "Starfall Cascade Field", "dm_sprite_247", "px-tech-dm_sprite_247", 6, "U", "Wave/Pour/Pillars4|Tide/Water", "星瀑：连波盘沿+泻流阵纹+四柱拔起+潮线；天河一脉，水势各异", 5.88f),
                new AbilityDomainSpec("sprite_248", "云河", "云河·天河域", "Cloud River Field", "dm_sprite_248", "px-tech-dm_sprite_248", 6, "U", "Rib/Bone/TopFlash|SkyRain/Water", "云河：骨脊盘沿+骨纹阵纹+压顶白闪+天降雨线；天河一脉，水势各异", 5.76f),
                new AbilityDomainSpec("sprite_249", "银汉", "银汉·天河域", "Silver Stream Field", "dm_sprite_249", "px-tech-dm_sprite_249", 6, "U", "Bell/Wave/Spiral|ChaseArcs/Water", "银汉：钟纹盘沿+水纹阵纹+回旋+追逐流弧；天河一脉，水势各异", 5.84f),
                new AbilityDomainSpec("sprite_250", "星潮", "星潮·天河域", "Star Tide Field", "dm_sprite_250", "px-tech-dm_sprite_250", 6, "U", "Triple/Wheel/SkyRain|Tide/Water", "星潮：三重盘沿+轮纹阵纹+天降雨线+潮线；天河一脉，水势各异", 5.72f),
                new AbilityDomainSpec("sprite_251", "天流", "天流·天河域", "Celestial Flow Field", "dm_sprite_251", "px-tech-dm_sprite_251", 6, "U", "GoldRay/Rings/Spiral|Ripples/Water", "天流：金芒盘沿+环纹阵纹+回旋+环波外推；天河一脉，水势各异", 5.8f),
                new AbilityDomainSpec("sprite_252", "天渊", "天渊·天渊域", "Sky Abyss Field", "dm_sprite_252", "px-tech-dm_sprite_252", 6, "V", "Spike/Pour/Inward|Hidden/Water", "天渊：星芒盘沿+泻流阵纹+向心归沉+水下暗压；天渊一脉，水势各异", 6.04f),
                new AbilityDomainSpec("sprite_253", "渊门", "渊门·天渊域", "Abyss Gate Field", "dm_sprite_253", "px-tech-dm_sprite_253", 6, "V", "Bell/Throne/SkyRain|Ripples/Water", "渊门：钟纹盘沿+王座阵纹+天降雨线+环波外推；天渊一脉，水势各异", 5.92f),
                new AbilityDomainSpec("sprite_254", "天潮", "天潮·天渊域", "Sky Tide Field", "dm_sprite_254", "px-tech-dm_sprite_254", 6, "V", "Ring/Wave/Tide|Spiral/Water", "天潮：细环盘沿+水纹阵纹+潮线+回旋；天渊一脉，水势各异", 6.0f),
                new AbilityDomainSpec("sprite_255", "海立", "海立·天渊域", "Standing Sea Field", "dm_sprite_255", "px-tech-dm_sprite_255", 6, "V", "Slash/Scales/Vortex|Ripples/Water", "海立：斜切盘沿+鳞纹阵纹+涡旋+环波外推；天渊一脉，水势各异", 5.88f),
                new AbilityDomainSpec("sprite_256", "渊怒", "渊怒·天渊域", "Abyss Wrath Field", "dm_sprite_256", "px-tech-dm_sprite_256", 6, "V", "Pillar8/Gold/SkyRain|Ripples/Water", "渊怒：八柱盘沿+金纹阵纹+天降雨线+环波外推；天渊一脉，水势各异", 5.96f),
                new AbilityDomainSpec("sprite_257", "覆海", "覆海·天渊域", "Sea Cover Field", "dm_sprite_257", "px-tech-dm_sprite_257", 6, "V", "Petal/Throne/WheelSpin|Tide/Water", "覆海：莲瓣盘沿+王座阵纹+轮辐旋转+潮线；天渊一脉，水势各异", 6.04f),
                new AbilityDomainSpec("sprite_258", "天瀑", "天瀑·天渊域", "Sky Fall Field", "dm_sprite_258", "px-tech-dm_sprite_258", 6, "V", "Crack/Strata/Pillars4|Tide/Water", "天瀑：裂口盘沿+层澜阵纹+四柱拔起+潮线；天渊一脉，水势各异", 5.92f),
                new AbilityDomainSpec("sprite_259", "渊爆", "渊爆·天渊域", "Abyss Burst Field", "dm_sprite_259", "px-tech-dm_sprite_259", 6, "V", "Wave/Voids/TopFlash|SkyRain/Water", "渊爆：连波盘沿+空涡阵纹+压顶白闪+天降雨线；天渊一脉，水势各异", 6.0f),
                new AbilityDomainSpec("sprite_260", "冥河", "冥河·冥河域", "Styx Field", "dm_sprite_260", "px-tech-dm_sprite_260", 6, "V", "Spike/Gold/Inward|Vortex/Water", "冥河：星芒盘沿+金纹阵纹+向心归沉+涡旋；冥河一脉，水势各异", 5.88f),
                new AbilityDomainSpec("sprite_261", "忘川", "忘川·冥河域", "Forgetting River Field", "dm_sprite_261", "px-tech-dm_sprite_261", 6, "V", "Bell/Lotus/Tide|Inward/Water", "忘川：钟纹盘沿+莲阵阵纹+潮线+向心归沉；冥河一脉，水势各异", 5.96f),
                new AbilityDomainSpec("sprite_262", "黄泉", "黄泉·冥河域", "Underworld Spring Field", "dm_sprite_262", "px-tech-dm_sprite_262", 6, "V", "Ring/Gold/Tide|Ripples/Water", "黄泉：细环盘沿+金纹阵纹+潮线+环波外推；冥河一脉，水势各异", 6.04f),
                new AbilityDomainSpec("sprite_263", "原水", "原水·太一域", "Primordial Water Field", "dm_sprite_263", "px-tech-dm_sprite_263", 6, "W", "Triple/Voids/Vortex|Spiral/Water", "原水：三重盘沿+空涡阵纹+涡旋+回旋；太一一脉，水势各异", 6.08f),
                new AbilityDomainSpec("sprite_264", "万川", "万川·太一域", "Myriad Streams Field", "dm_sprite_264", "px-tech-dm_sprite_264", 6, "W", "Ash/Feathers/TriArcs|Tide/Water", "万川：灰堆盘沿+羽纹阵纹+三环逐弧+潮线；太一一脉，水势各异", 6.16f),
                new AbilityDomainSpec("sprite_265", "归海", "归海·太一域", "Sea Return Field", "dm_sprite_265", "px-tech-dm_sprite_265", 6, "W", "Pillar8/Lotus/Inward|Hidden/Water", "归海：八柱盘沿+莲阵阵纹+向心归沉+水下暗压；太一一脉，水势各异", 6.04f),
                new AbilityDomainSpec("sprite_266", "造化水", "造化水·太一域", "Creative Water Field", "dm_sprite_266", "px-tech-dm_sprite_266", 6, "W", "Wheel/Feathers/SkyRain|Ripples/Water", "造化水：轮齿盘沿+羽纹阵纹+天降雨线+环波外推；太一一脉，水势各异", 6.12f),
                new AbilityDomainSpec("sprite_267", "先天水", "先天水·太一域", "Innate Water Field", "dm_sprite_267", "px-tech-dm_sprite_267", 6, "W", "GoldRay/Gold/Column|Ripples/Water", "先天水：金芒盘沿+金纹阵纹+水柱+环波外推；太一一脉，水势各异", 6.2f),
                new AbilityDomainSpec("sprite_268", "万象流", "万象流·太一域", "All-Form Flow Field", "dm_sprite_268", "px-tech-dm_sprite_268", 6, "W", "Wave/Glyphs/Pillars4|Tide/Water", "万象流：连波盘沿+符纹阵纹+四柱拔起+潮线；太一一脉，水势各异", 6.08f),
                new AbilityDomainSpec("sprite_269", "水祖", "水祖·太一域", "Water Ancestor Field", "dm_sprite_269", "px-tech-dm_sprite_269", 6, "W", "Rib/Strata/TopFlash|SkyRain/Water", "水祖：骨脊盘沿+层澜阵纹+压顶白闪+天降雨线；太一一脉，水势各异", 6.16f),
                new AbilityDomainSpec("sprite_270", "源海", "源海·太一域", "Sea of Origin Field", "dm_sprite_270", "px-tech-dm_sprite_270", 6, "W", "Bell/Feathers/WheelSpin|Tide/Water", "源海：钟纹盘沿+羽纹阵纹+轮辐旋转+潮线；太一一脉，水势各异", 6.04f),
                new AbilityDomainSpec("sprite_271", "太一", "太一·太一域", "Taiyi Field", "dm_sprite_271", "px-tech-dm_sprite_271", 6, "W", "Triple/Gold/SkyRain|Tide/Water", "太一：三重盘沿+金纹阵纹+天降雨线+潮线；太一一脉，水势各异", 6.12f),
                new AbilityDomainSpec("sprite_272", "无尽海", "无尽海·无尽海域", "Endless Sea Field", "dm_sprite_272", "px-tech-dm_sprite_272", 6, "W", "Ash/Vortex/Ripples|ChaseArcs/Water", "无尽海：灰堆盘沿+涡纹阵纹+环波外推+追逐流弧；无尽海一脉，水势各异", 6.2f),
                new AbilityDomainSpec("sprite_273", "水鞭", "水鞭域", "Water Whip Field", "dm_sprite_273", "px-tech-dm_sprite_273", 6, "W", "GoldRay/Meander/Ripples/Water", "水鞭：金芒盘沿+回纹阵纹+环波外推；驭水一脉，水势各异", 6.08f),
                new AbilityDomainSpec("sprite_274", "水蛇", "水蛇域", "Water Serpent Field", "dm_sprite_274", "px-tech-dm_sprite_274", 6, "W", "Spike/Web/ChaseArcs|Tide/Water", "水蛇：星芒盘沿+网纹阵纹+追逐流弧+潮线；驭水一脉，水势各异", 6.16f),
                new AbilityDomainSpec("sprite_275", "水蟒", "水蟒域", "Water Python Field", "dm_sprite_275", "px-tech-dm_sprite_275", 6, "W", "Wave/Meander/Wind|Ripples/Water", "水蟒：连波盘沿+回纹阵纹+斜风束+环波外推；驭水一脉，水势各异", 6.04f),
                new AbilityDomainSpec("sprite_276", "水蛟", "水蛟域", "Water Jiao Field", "dm_sprite_276", "px-tech-dm_sprite_276", 6, "W", "Ring/Web/ChaseArcs|Inward/Water", "水蛟：细环盘沿+网纹阵纹+追逐流弧+向心归沉；驭水一脉，水势各异", 6.12f),
                new AbilityDomainSpec("sprite_277", "水轮", "水轮域", "Water Wheel Field", "dm_sprite_277", "px-tech-dm_sprite_277", 6, "W", "Slash/Bone/Inward|Hidden/Water", "水轮：斜切盘沿+骨纹阵纹+向心归沉+水下暗压；驭水一脉，水势各异", 6.2f),
                new AbilityDomainSpec("sprite_278", "水翼", "水翼域", "Water Wing Field", "dm_sprite_278", "px-tech-dm_sprite_278", 6, "W", "Triple/Rings/Bow|Inward/Water", "水翼：三重盘沿+环纹阵纹+万水俯首+向心归沉；驭水一脉，水势各异", 6.08f),
                new AbilityDomainSpec("sprite_279", "水幕", "水幕域", "Water Curtain Field", "dm_sprite_279", "px-tech-dm_sprite_279", 6, "W", "Petal/Wheel/WheelSpin|Tide/Water", "水幕：莲瓣盘沿+轮纹阵纹+轮辐旋转+潮线；驭水一脉，水势各异", 6.16f),
                new AbilityDomainSpec("sprite_280", "水牢", "水牢域", "Water Prison Field", "dm_sprite_280", "px-tech-dm_sprite_280", 6, "W", "Crack/Bell/Pillars4|Tide/Water", "水牢：裂口盘沿+钟阵阵纹+四柱拔起+潮线；驭水一脉，水势各异", 6.04f),
                new AbilityDomainSpec("sprite_281", "万水听令", "万水听令域", "All Waters Obey Field", "dm_sprite_281", "px-tech-dm_sprite_281", 6, "W", "Wheel/Bone/LightRain|Ripples/Water", "万水听令：轮齿盘沿+骨纹阵纹+光雨内落+环波外推；驭水一脉，水势各异", 6.12f),
                // <<WATER_EXTRA_END>>
            };
            AbilityDomainSpec[] thunder = ThunderSpecs();
            AbilityDomainSpec[] thunderExp = ThunderExpansionSpecs();
            AbilityDomainSpec[] fireDrive = FireDriveSpecs();
            var all = new AbilityDomainSpec[baseSpecs.Length + thunder.Length + thunderExp.Length + fireDrive.Length];
            System.Array.Copy(baseSpecs, 0, all, 0, baseSpecs.Length);
            System.Array.Copy(thunder, 0, all, baseSpecs.Length, thunder.Length);
            System.Array.Copy(thunderExp, 0, all, baseSpecs.Length + thunder.Length, thunderExp.Length);
            System.Array.Copy(fireDrive, 0, all, baseSpecs.Length + thunder.Length + thunderExp.Length, fireDrive.Length);
            return all;
        }

        private static readonly Dictionary<string, AbilityDomainSpec> ByEntry = BuildByEntry();
        private static readonly Dictionary<string, AbilityDomainSpec> ByTechnique = BuildByTechnique();
        private static readonly Dictionary<string, AbilityDomainSpec> ByFx = BuildByFx();

        private static Dictionary<string, AbilityDomainSpec> BuildByEntry()
        {
            var m = new Dictionary<string, AbilityDomainSpec>(All.Length, StringComparer.Ordinal);
            for (int i = 0; i < All.Length; i++) m[All[i].EntryId] = All[i];
            return m;
        }

        private static Dictionary<string, AbilityDomainSpec> BuildByTechnique()
        {
            var m = new Dictionary<string, AbilityDomainSpec>(All.Length, StringComparer.Ordinal);
            for (int i = 0; i < All.Length; i++) m[All[i].TechniqueId] = All[i];
            return m;
        }

        private static Dictionary<string, AbilityDomainSpec> BuildByFx()
        {
            var m = new Dictionary<string, AbilityDomainSpec>(All.Length, StringComparer.Ordinal);
            for (int i = 0; i < All.Length; i++) m[All[i].FxId] = All[i];
            return m;
        }

        /// <summary>按超能条目 id 取领域规格（sprite_001…sprite_152）；取不到返回 null。</summary>
        public static AbilityDomainSpec Get(string pEntryId)
        {
            if (string.IsNullOrEmpty(pEntryId)) return null;
            AbilityDomainSpec s;
            return ByEntry.TryGetValue(pEntryId, out s) ? s : null;
        }

        public static AbilityDomainSpec ByTechniqueId(string pTechniqueId)
        {
            if (string.IsNullOrEmpty(pTechniqueId)) return null;
            AbilityDomainSpec s;
            return ByTechnique.TryGetValue(pTechniqueId, out s) ? s : null;
        }

        /// <summary>该域技 id 对应的常驻领域场 fx id（注册表合成领域 → px-tech-dm_sprite_XXX）。</summary>
        public static bool TryGetFx(string pTechniqueId, out string pFxId)
        {
            pFxId = null;
            AbilityDomainSpec s = ByTechniqueId(pTechniqueId);
            if (s == null) return false;
            pFxId = s.FxId;
            return true;
        }

        public static bool IsDomainFx(string pFxId)
        {
            return !string.IsNullOrEmpty(pFxId) && ByFx.ContainsKey(pFxId);
        }
    }
}
