using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 一条超能的领域规格（纯数据）。全 145 个超能条目 sprite_001…sprite_145 每条一条（火系 136 + 水系九律样板 9），见 <see cref="AbilityDomainRegistry.All"/>。
    /// - FromRoster=true：该条目名册里已有经严格裁定为「真领域」的六阶域技行（TechniqueRow.IsDomain），沿用其行 id 与已验收的 PxTech&lt;术&gt; 领域场；
    /// - FromRoster=false：该条目没有真域技行（原本只有 AoE/Hex 或没有六阶行），本注册表为它合成一条真领域技法 dm_sprite_XXX（字段全齐：Kind=Field、Pattern=Field、门槛 6、Duration&gt;0），对应 PxTechDomainField 子类 px-tech-dm_sprite_XXX；
    ///   合成行只进 TechniqueDb 的 Get 索引（不进 450 条技巧名册、不占技巧栏、不改 56 条 UI 口径），由 TechniqueDomainAuto 经 TechniqueDomainRule.ResolveSpec 解析自动开域。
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
        public readonly bool FromRoster;
        public readonly string PaletteKey;
        public readonly string ThemeTag;
        public readonly string ThemeNote;
        public readonly float RadiusTiles;

        public AbilityDomainSpec(string pEntryId, string pEntryNameZh, string pDomainNameZh, string pDomainNameEn,
            string pTechniqueId, string pFxId, int pGate, bool pFromRoster, string pPaletteKey, string pThemeTag,
            string pThemeNote, float pRadiusTiles)
        {
            EntryId = pEntryId; EntryNameZh = pEntryNameZh; DomainNameZh = pDomainNameZh; DomainNameEn = pDomainNameEn;
            TechniqueId = pTechniqueId; FxId = pFxId; Gate = pGate; FromRoster = pFromRoster;
            PaletteKey = pPaletteKey; ThemeTag = pThemeTag; ThemeNote = pThemeNote; RadiusTiles = pRadiusTiles;
        }
    }

    /// <summary>
    /// 全 145 超能领域注册表（2026-12-24 用户拍板「把 136 个超能的领域都做好」；2026-12-25 追加水系九律样板 9 条）。
    /// 口径分两层：
    ///   ① 名册层「真领域技」严格认定见 <see cref="TechniqueDomainScope"/>：Kind=Field + Pattern=Field + RequireRealmTier≥6 + Duration&gt;0 + 语义剔除表（大范围 AoE/Hex 控制阵不算），
    ///      名册 34 条 Pattern=Field 的六阶行里只有 17 条是真领域（对应 17 个超能条目：001-006/008/009/036/045/123/124/125/131/132/134/135）；
    ///   ② 其余 119 个超能条目由本注册表各立一条真领域（合成行 dm_sprite_XXX + 独立 px-tech-dm_sprite_XXX 领域场），逐条按超能名/描述/技巧族语义定主题；
    ///      136 条领域四元组（色族/盘沿/阵纹/气象|底纹/徽记）两两不同，无重复视觉组合。
    /// </summary>
    public static class AbilityDomainRegistry
    {
        public const int Count = 145;

        public static readonly AbilityDomainSpec[] All = Build();

        private static AbilityDomainSpec[] Build()
        {
            return new AbilityDomainSpec[]
            {
                new AbilityDomainSpec("sprite_001", "引火", "留温", "Lingering Heat", "tq_liuwen", "px-tech-liuwen", 6, true, "A", "Flame/Glyphs/Embers|ChaseArcs|Vortex/Soil", "脚下焦土盘+边沿焰墙+余温图腾，站在火边被一直烘着；沿用真域技 tq_liuwen（留温样板逐像素不变）", 4.76f),
                new AbilityDomainSpec("sprite_002", "薪火", "续薪", "Sustain the Hearth", "tq_xuxin", "px-tech-xuxin", 6, true, "A", "Flame/Meander/Embers|ChaseArcs|Inward/Soil", "焦土盘回纹+向心续火箭+柴堆新焰徽；外圈火往里续，真域技 tq_xuxin", 4.92f),
                new AbilityDomainSpec("sprite_003", "焚风", "焦风", "Scorch Wind", "tq_jiaofeng", "px-tech-jiaofeng", 6, true, "A", "Slash/Slash/Wind|ChaseArcs/Soil", "斜切锐焰盘沿+斜切风符+斜风束横掠；地皮被抽干压实的场，真域技 tq_jiaofeng", 5.08f),
                new AbilityDomainSpec("sprite_004", "熔骨", "熔窟", "Molten Hollow", "tq_rongku", "px-tech-rongku", 6, true, "A", "Rib/Bone/Veins|Embers/Crack", "裂土底+骨脊盘沿+骨节阵纹+熔脉流光；骨白焦土盘渗熔线，真域技 tq_rongku", 5.24f),
                new AbilityDomainSpec("sprite_005", "燎原", "原火", "Prairie Flame", "tq_yuanhuo", "px-tech-yuanhuo", 6, true, "A", "Wave/Wave/Embers|Tide|ChaseArcs/Soil", "连波火浪盘沿+锯齿波纹+一浪接一浪外压原盘；真域技 tq_yuanhuo", 5.40f),
                new AbilityDomainSpec("sprite_006", "心火", "心炉", "Heart Furnace", "tq_xinlu", "px-tech-xinlu", 6, true, "B", "Petal/Lotus/Heart|Embers/Soil", "莲瓣盘沿+莲阵+心灯脉环；深红火收在盘心一胀一缩，真域技 tq_xinlu", 5.56f),
                new AbilityDomainSpec("sprite_007", "焚天", "天烬垂幕", "Sky Ash Veil", "dm_sprite_007", "px-tech-dm_sprite_007", 6, false, "L", "Spike/Rain/SkyRain|Embers|TopFlash/Scorch", "天幕被烧裂后垂落的余烬长幕（不是一次性天降火雨）：星芒盘沿+天雨阵纹+垂烬气象；天焚本行的火雨属于大范围 AoE，故另立真领域", 5.72f),
                new AbilityDomainSpec("sprite_008", "余烬不熄", "不熄", "Unquenched", "tq_buxi", "px-tech-buxi", 6, true, "D", "Ash/Ash/AshFall|Hidden|Embers/Ash", "灰烬底+灰堆断环+灰丘阵纹+灰下伏火明灭；看着像灭其实一直在烧，真域技 tq_buxi", 5.88f),
                new AbilityDomainSpec("sprite_009", "涅槃", "归位", "Return to Place", "tq_guiwei", "px-tech-guiwei", 6, true, "C", "GoldRay/Gold/ChaseArcs|Inward/GoldDust", "金尘底+金芒盘沿+金珠金辐+向心归位；一圈金白盘亮而不烫，真域技 tq_guiwei", 6.04f),
                new AbilityDomainSpec("sprite_010", "灯芯", "一豆灯域", "Bean-Light Lamp Field", "dm_sprite_010", "px-tech-dm_sprite_010", 6, false, "G", "Ring/Rings/Embers|Heart/Soil", "一豆灯火只照方寸：细环盘沿+灯盏环纹+暖芯脉动；豆灯贴掌不向外舔", 4.76f),
                new AbilityDomainSpec("sprite_011", "长明", "不灭暖光域", "Everlasting Glow Field", "dm_sprite_011", "px-tech-dm_sprite_011", 6, false, "G", "Petal/Gold/Embers|ChaseArcs|Inward/Soil", "一室不灭暖光：莲瓣盘沿+金盏阵纹+向心暖光；离室即散", 4.92f),
                new AbilityDomainSpec("sprite_012", "残烬", "未死红痕域", "Dying Ember Field", "dm_sprite_012", "px-tech-dm_sprite_012", 6, false, "D", "Ash/Rings/Embers|Hidden/Ash", "冷灰下藏一星未死红：灰堆盘沿+环状暗痕+灰下伏火", 4.76f),
                new AbilityDomainSpec("sprite_013", "燧石", "溅火星域", "Flint Spark Field", "dm_sprite_013", "px-tech-dm_sprite_013", 6, false, "A", "Slash/Star/Embers|ChaseArcs/Crack", "两指一错溅火星：斜切盘沿+星点阵纹+石裂底", 4.76f),
                new AbilityDomainSpec("sprite_014", "引薪", "沿线引火域", "Kindle Trail Field", "dm_sprite_014", "px-tech-dm_sprite_014", 6, false, "G", "Flame/Meander/Embers|Inward|ChaseArcs/Soil", "火星贴干物铺成一路：焰沿+回纹路径+向心接力", 4.92f),
                new AbilityDomainSpec("sprite_015", "燎薪", "火星路域", "Firepath Field", "dm_sprite_015", "px-tech-dm_sprite_015", 6, false, "A", "Flame/Wave/Tide|Embers/Soil", "先铺一道薄火星路，脚踩上去自己烧旺：焰沿+浪路阵纹+外推火势", 5.08f),
                new AbilityDomainSpec("sprite_016", "熔滴", "蚀甲滴熔域", "Molten Drop Field", "dm_sprite_016", "px-tech-dm_sprite_016", 6, false, "E", "Crack/Pour/Embers|Pour/Iron", "暗红熔滴蚀甲成口：裂口盘沿+滴熔阵纹+铁底", 4.76f),
                new AbilityDomainSpec("sprite_017", "流火", "甲缝流焰域", "Flowing Flame Field", "dm_sprite_017", "px-tech-dm_sprite_017", 6, false, "E", "Slash/Pour/Embers|ChaseArcs/Iron", "熔滴拉成一线贴甲缝游走：斜切沿+流线纹+铁底", 4.92f),
                new AbilityDomainSpec("sprite_018", "熔河", "赤河漫地域", "Molten River Field", "dm_sprite_018", "px-tech-dm_sprite_018", 6, false, "K", "Wave/Pour/Tide|Embers/Crack", "赤红熔河慢慢淌开：连波盘沿+流注阵纹+裂地底", 5.08f),
                new AbilityDomainSpec("sprite_019", "销骨熔流", "熔流一线域", "Bonewarm Torrent Field", "dm_sprite_019", "px-tech-dm_sprite_019", 6, false, "K", "Rib/Pour/Veins|Embers/Iron", "整条熔河收束为一束贯骨：骨脊沿+流注纹+铁底", 5.24f),
                new AbilityDomainSpec("sprite_020", "狱火", "暗焰压气域", "Hell Ember Field", "dm_sprite_020", "px-tech-dm_sprite_020", 6, false, "B", "Flame/Rings/Embers|Hidden/Scorch", "暗焰压气力不烧皮肉：焰沿+环扣纹+焦底", 4.76f),
                new AbilityDomainSpec("sprite_021", "枷焰", "收枷火环域", "Shackle Flame Field", "dm_sprite_021", "px-tech-dm_sprite_021", 6, false, "I", "Ring/Rings/ChaseArcs|Inward|Embers/Soil", "火落地成环一点点收紧：细环沿+环阵+向心收枷", 4.92f),
                new AbilityDomainSpec("sprite_022", "炎牢", "四面火墙域", "Hell Cage Field", "dm_sprite_022", "px-tech-dm_sprite_022", 6, false, "L", "Wall4/Web/Embers|Ripples/Crack", "四面火墙合围成牢：方墙盘沿+围网纹+环波", 5.08f),
                new AbilityDomainSpec("sprite_023", "狱门", "热浪门域", "Gate of Thirst Field", "dm_sprite_023", "px-tech-dm_sprite_023", 6, false, "B", "Wall4/Glyphs/Embers|ChaseArcs/Scorch", "狱门洞开热浪常涌：方墙门沿+图腾阵+焦底", 5.24f),
                new AbilityDomainSpec("sprite_024", "炎狱降临", "三晕炉底域", "Hell Descent Field", "dm_sprite_024", "px-tech-dm_sprite_024", 6, false, "L", "Triple/Strata/Embers|Tide|Ripples/Scorch", "三重赤光叠起、炉底整片压住：三重环沿+层叠纹+热浪环波", 5.40f),
                new AbilityDomainSpec("sprite_025", "豆焰", "沾物引燃域", "Bean Flame Field", "dm_sprite_025", "px-tech-dm_sprite_025", 6, false, "G", "Petal/Rings/Embers|ChaseArcs/Soil", "豆大焰粘物不灭：莲瓣沿+小环纹+追逐余火", 4.76f),
                new AbilityDomainSpec("sprite_026", "游焰", "绕身游走域", "Wandering Flame Field", "dm_sprite_026", "px-tech-dm_sprite_026", 6, false, "J", "Flame/Rings/Embers|WheelSpin/Soil", "一点火绕着人打转：焰沿+游环纹+旋走气象", 4.92f),
                new AbilityDomainSpec("sprite_027", "叠焰", "三层叠压域", "Stacking Flame Field", "dm_sprite_027", "px-tech-dm_sprite_027", 6, false, "L", "Triple/Strata/Embers|Tide/Soil", "一层烫皮二层灼肉三层烤骨：三重环+层纹+热浪", 5.08f),
                new AbilityDomainSpec("sprite_028", "旋焰", "火涡域", "Whirl Flame Field", "dm_sprite_028", "px-tech-dm_sprite_028", 6, false, "I", "Wheel/Vortex/Spiral|Embers/Soil", "火随旋转成涡、涡心最烫：轮齿轮沿+涡纹+螺旋臂", 5.24f),
                new AbilityDomainSpec("sprite_029", "炽幕", "横焰幕域", "Blaze Curtain Field", "dm_sprite_029", "px-tech-dm_sprite_029", 6, false, "B", "Wall4/Strata/Embers|Tide|Ripples/Scorch", "一幕炽焰横在敌我之间：方墙沿+幕纹+环波", 5.40f),
                new AbilityDomainSpec("sprite_030", "炽焰冠", "灼冕加身域", "Corona of Blaze Field", "dm_sprite_030", "px-tech-dm_sprite_030", 6, false, "C", "GoldRay/Gold/Embers|ChaseArcs|Bow/GoldDust", "一圈炽焰凝成冠冕：金芒沿+金珠纹+俯首弯弧", 5.56f),
                new AbilityDomainSpec("sprite_031", "火种", "埋灰伏火域", "Kindling Seed Field", "dm_sprite_031", "px-tech-dm_sprite_031", 6, false, "D", "Ash/Ash/Embers|Hidden/Ash", "一粒火种埋灰里伏着：灰堆沿+灰丘纹+伏火明灭", 4.76f),
                new AbilityDomainSpec("sprite_032", "燃点", "一触即燃域", "Flashpoint Field", "dm_sprite_032", "px-tech-dm_sprite_032", 6, false, "L", "Spike/Star/TopFlash|Embers/Scorch", "一点就着的一瞬被压成常燃点：星芒沿+星点纹+顶闪", 4.92f),
                new AbilityDomainSpec("sprite_033", "回燃", "退路回烧域", "Backburn Field", "dm_sprite_033", "px-tech-dm_sprite_033", 6, false, "A", "Triple/Rings/ChaseArcs|Embers/Soil", "三重环依次亮起、火顺着退路回头烧：三重环沿+环纹+追逐弧", 5.08f),
                new AbilityDomainSpec("sprite_034", "焰轮", "滚轮碾场域", "Flame Wheel Field", "dm_sprite_034", "px-tech-dm_sprite_034", 6, false, "A", "Wheel/Wheel/WheelSpin|Embers/Soil", "火凝成滚轮在场上碾：轮齿轮沿+轮辐阵+轮转", 5.24f),
                new AbilityDomainSpec("sprite_035", "焚圈", "内收火圈域", "Pyre Ring Field", "dm_sprite_035", "px-tech-dm_sprite_035", 6, false, "L", "Triple/Rings/ChaseArcs|Inward|Embers/Soil", "火圈只缩不放：三重环沿+环阵+向心收", 5.40f),
                new AbilityDomainSpec("sprite_036", "轮焰", "环内转", "Turning Blaze", "tq_lunyan_huanneizhuan", "px-tech-lunyan_huanneizhuan", 6, true, "A", "Wheel/Wheel/WheelSpin|ChaseArcs/Soil", "轮在圈里转、圈跟着轮收；真域技 tq_lunyan_huanneizhuan", 5.56f),
                new AbilityDomainSpec("sprite_037", "尽燃", "白烬焚身域", "Full Burn White Ash Field", "dm_sprite_037", "px-tech-dm_sprite_037", 6, false, "H", "Flame/Strata/Embers|Hidden|TopFlash/Scorch", "尽燃之后余烬长冷：白热余烬叠层铺开（燃身火柱/一怒成灰属一次性 AoE，另立常燃白烬场）", 5.72f),
                new AbilityDomainSpec("sprite_038", "炉星", "钻缝星火域", "Furnace Spark Field", "dm_sprite_038", "px-tech-dm_sprite_038", 6, false, "E", "Spike/Star/Embers|ChaseArcs/Iron", "暗金星火专钻甲缝：星芒沿+星点纹+铁底", 4.76f),
                new AbilityDomainSpec("sprite_039", "炉壁", "烧红壁域", "Furnace Wall Field", "dm_sprite_039", "px-tech-dm_sprite_039", 6, false, "E", "Wall4/Strata/ChaseArcs|Embers/Iron", "身前立起一层烧红炉壁：方墙沿+图腾纹+铁底", 4.92f),
                new AbilityDomainSpec("sprite_040", "炉喉", "吞焰喉域", "Furnace Throat Field", "dm_sprite_040", "px-tech-dm_sprite_040", 6, false, "E", "Ring/Vortex/Inward|Embers/Iron", "炉喉吸气再喷白亮光：环沿+涡纹+向心气流", 5.08f),
                new AbilityDomainSpec("sprite_041", "炉潮", "热潮涨落域", "Crucible Tide Field", "dm_sprite_041", "px-tech-dm_sprite_041", 6, false, "K", "Wave/Wave/Tide|Ripples|Embers/Iron", "炉里热潮一波接一波：连波沿+浪纹+涨落环波", 5.24f),
                new AbilityDomainSpec("sprite_042", "炉心", "不熄心火域", "Crucible Heart Field", "dm_sprite_042", "px-tech-dm_sprite_042", 6, false, "E", "Ring/Rings/Heart|Embers/Iron", "胸口安一颗不灭炉心：环沿+环纹+心脉", 5.40f),
                new AbilityDomainSpec("sprite_043", "炉鸣", "沉钟余震域", "Furnace Roar Field", "dm_sprite_043", "px-tech-dm_sprite_043", 6, false, "E", "Bell/Bell/Ripples|Embers/Iron", "沉钟声在炉域里回荡成常震：钟纹沿+声纹阵+环波（断力 Hex 控制阵不入域）", 5.56f),
                new AbilityDomainSpec("sprite_044", "炉倾", "熔泻余温域", "Furnace Tilt Field", "dm_sprite_044", "px-tech-dm_sprite_044", 6, false, "K", "Crack/Pour/Pour|Embers/Iron", "倾炉之后熔流漫地成常热场：裂口沿+流注纹+倾泻（泻釜一次性 AoE 不入域）", 5.72f),
                new AbilityDomainSpec("sprite_045", "天炉降世", "扣界", "Sky Furnace Containment", "tq_tianlujiangshi_koujie", "px-tech-tianlujiangshi_koujie", 8, true, "E", "Wall4/Glyphs/ChaseArcs|Embers/Iron", "无形天炉扣下、炉身即界炉内自成火界；真域技 tq_tianlujiangshi_koujie（封路 Hex 不入域）", 5.88f),
                new AbilityDomainSpec("sprite_046", "灶火", "灶膛温火域", "Hearth Ember Field", "dm_sprite_046", "px-tech-dm_sprite_046", 6, false, "G", "Petal/Rings/Embers|Heart/Soil", "灶膛留红只暖物：莲瓣沿+环纹+暖芯", 4.76f),
                new AbilityDomainSpec("sprite_047", "烛泪", "黏焰滴蜡域", "Candle Tears Field", "dm_sprite_047", "px-tech-dm_sprite_047", 6, false, "G", "Petal/Pour/Embers|Pour/Soil", "滚烫蜡泪黏着不落：莲瓣沿+滴泪纹+倾滴", 4.76f),
                new AbilityDomainSpec("sprite_048", "炭星", "落火小域", "Charcoal Spark Field", "dm_sprite_048", "px-tech-dm_sprite_048", 6, false, "A", "Spike/Star/Embers|ChaseArcs/Ash", "袖里抖出炭星落一小撮：星芒沿+星点纹+灰底", 4.76f),
                new AbilityDomainSpec("sprite_049", "火镰", "热锋一线域", "Flint Strike Field", "dm_sprite_049", "px-tech-dm_sprite_049", 6, false, "L", "Slash/Slash/ChaseArcs|Embers/Crack", "两片火镰磕出一线热锋：斜切沿+斜切纹+石裂", 4.76f),
                new AbilityDomainSpec("sprite_050", "松明", "环照光域", "Pine Torch Field", "dm_sprite_050", "px-tech-dm_sprite_050", 6, false, "G", "Flame/Rings/Embers|ChaseArcs|Inward/Soil", "松脂一爆亮开一圈黄光：焰沿+环纹+向心光", 4.76f),
                new AbilityDomainSpec("sprite_051", "纸烬", "火星纸灰域", "Paper Ash Field", "dm_sprite_051", "px-tech-dm_sprite_051", 6, false, "D", "Ash/Ash/AshFall|Hidden/Ash", "带火星的纸灰扬在面前：灰堆沿+灰丘纹+灰落", 4.76f),
                new AbilityDomainSpec("sprite_052", "灯花", "乍明一域", "Lamp Bloom Field", "dm_sprite_052", "px-tech-dm_sprite_052", 6, false, "G", "Petal/Lotus/Embers|Heart/Soil", "灯芯结朵灯花贴额乍明：莲瓣沿+莲纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_053", "暖炉", "器物余温域", "Warm Stove Field", "dm_sprite_053", "px-tech-dm_sprite_053", 6, false, "H", "Ring/Gold/Embers|Heart/Soil", "体温渡给冷铁如刚出炉：环沿+金纹+暖芯", 4.76f),
                new AbilityDomainSpec("sprite_054", "火折", "袖中短舌域", "Fire Striker Field", "dm_sprite_054", "px-tech-dm_sprite_054", 6, false, "A", "Slash/Rings/Embers|ChaseArcs/Soil", "袖里火折吹出一线短舌：斜切沿+环纹+余烬", 4.76f),
                new AbilityDomainSpec("sprite_055", "香头", "暗火烫痕域", "Incense Tip Field", "dm_sprite_055", "px-tech-dm_sprite_055", 6, false, "J", "Ring/Rings/Embers|Hidden/Ash", "香头按衣暗红烫洞：环沿+环纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_056", "炉渣", "热灰拖步域", "Cinder Slag Field", "dm_sprite_056", "px-tech-dm_sprite_056", 6, false, "M", "Ash/Strata/AshFall|Embers/Ash", "烧剩炉渣撒地热灰贴脚：灰堆沿+层纹+灰落", 4.76f),
                new AbilityDomainSpec("sprite_057", "火绒", "贴身暖意域", "Char Cloth Field", "dm_sprite_057", "px-tech-dm_sprite_057", 6, false, "J", "Petal/Rings/Embers|Heart/Soil", "一点火绒贴肉一按血就热：莲瓣沿+环纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_058", "薪屑", "碎火星域", "Splinter Field", "dm_sprite_058", "px-tech-dm_sprite_058", 6, false, "G", "Spike/Star/Embers|ChaseArcs/Soil", "柴屑攥出火星子往外弹：星芒沿+星点纹+余烬", 4.76f),
                new AbilityDomainSpec("sprite_059", "烟煤", "黑烟呛域", "Coal Smoke Field", "dm_sprite_059", "px-tech-dm_sprite_059", 6, false, "F", "Ash/Web/Hidden|Wind/Ash", "半块烟煤黑烟滚呛：灰堆沿+烟网纹+暗烟风", 4.76f),
                new AbilityDomainSpec("sprite_060", "焦痕", "不灭印域", "Scorch Mark Field", "dm_sprite_060", "px-tech-dm_sprite_060", 6, false, "F", "Crack/Strata/Embers|Hidden/Scorch", "在木石皮肉摁下一道焦痕：裂口沿+层纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_061", "星火", "一点明灭域", "Tiny Spark Field", "dm_sprite_061", "px-tech-dm_sprite_061", 6, false, "C", "Spike/Star/Embers|ChaseArcs/Soil", "指腹一搓一颗星火慢慢亮暗：星芒沿+星点纹+金底", 4.76f),
                new AbilityDomainSpec("sprite_062", "热灰", "闷烫灰域", "Warm Ash Field", "dm_sprite_062", "px-tech-dm_sprite_062", 6, false, "N", "Ash/Strata/AshFall|Hidden|Embers/Ash", "热灰罩身闷着烫：灰堆沿+层纹+灰落伏火", 4.76f),
                new AbilityDomainSpec("sprite_063", "蜂蜡", "软蜡裹掌域", "Beeswax Glow Field", "dm_sprite_063", "px-tech-dm_sprite_063", 6, false, "G", "Petal/Gold/Embers|Heart|Inward/Soil", "体温化成软蜡裹掌抵冷：莲瓣沿+莲纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_064", "蜡炬", "短炬稳光域", "Wax Torch Field", "dm_sprite_064", "px-tech-dm_sprite_064", 6, false, "G", "Ring/Gold/Embers|ChaseArcs|Heart/Soil", "一截黄蜡立地火苗笔直：环沿+金纹+心脉", 4.92f),
                new AbilityDomainSpec("sprite_065", "埋炭", "灰下红炭域", "Buried Ember Field", "dm_sprite_065", "px-tech-dm_sprite_065", 6, false, "F", "Ash/Rings/Hidden|Embers/Ash", "红炭埋灰面冷脚烫：灰堆沿+环纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_066", "闷炭", "压盖闷火域", "Smothered Coal Field", "dm_sprite_066", "px-tech-dm_sprite_066", 6, false, "F", "Ash/Vortex/Hidden|Ripples|Embers/Ash", "炭压上盖火闷在下面：灰堆沿+涡纹+伏火环波", 4.92f),
                new AbilityDomainSpec("sprite_067", "火引", "纸捻散火域", "Lit Dispatch Field", "dm_sprite_067", "px-tech-dm_sprite_067", 6, false, "L", "Slash/Star/Embers|ChaseArcs/Soil", "纸捻火引弹空散成几点：斜切沿+星点纹+余烬", 4.76f),
                new AbilityDomainSpec("sprite_068", "引纸", "纸飞火随域", "Paper Lure Field", "dm_sprite_068", "px-tech-dm_sprite_068", 6, false, "J", "Flame/Rain/Embers|ChaseArcs|Inward/Soil", "纸片飞火跟着纸找下家：焰沿+雨纸纹+向心", 4.92f),
                new AbilityDomainSpec("sprite_069", "灶心", "一捧红心域", "Stove Core Field", "dm_sprite_069", "px-tech-dm_sprite_069", 6, false, "E", "Ring/Crater/Embers|Heart/Crack", "灶膛最中心红块拍出去：环沿+火口纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_070", "灶膛", "膛口横焰域", "Stove Chamber Field", "dm_sprite_070", "px-tech-dm_sprite_070", 6, false, "E", "Flame/Crater/Embers|Tide/Crack", "灶膛一开火舌横卷三尺：焰沿+火口纹+热浪", 4.92f),
                new AbilityDomainSpec("sprite_071", "灯油", "油迹火线域", "Lamp Oil Field", "dm_sprite_071", "px-tech-dm_sprite_071", 6, false, "G", "Flame/Pour/Embers|Pour/Soil", "灯油滴地火顺油迹爬：焰沿+流注纹+倾滴", 4.76f),
                new AbilityDomainSpec("sprite_072", "油灯", "寿油灯域", "Filling Lamp Field", "dm_sprite_072", "px-tech-dm_sprite_072", 6, false, "G", "Ring/Gold/Embers|Heart|Inward/Soil", "往灯里添寿油灯下暖亮稳：环沿+金纹+向心", 4.92f),
                new AbilityDomainSpec("sprite_073", "火盆", "围坐暖圈域", "Brazier Field", "dm_sprite_073", "px-tech-dm_sprite_073", 6, false, "J", "Ring/Rings/Embers|Heart/Soil", "盆沿一圈红火围坐两三人：环沿+环纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_074", "盆炭", "散炭火点域", "Brazier Coal Field", "dm_sprite_074", "px-tech-dm_sprite_074", 6, false, "J", "Spike/Star/Embers|Ripples/Ash", "一盆红炭泼地星星点点：星芒沿+星点纹+环波", 4.92f),
                new AbilityDomainSpec("sprite_075", "烽烟", "直烟域", "Beacon Smoke Field", "dm_sprite_075", "px-tech-dm_sprite_075", 6, false, "F", "Pillar8/Rain/Hidden|Wind/Ash", "湿柴浓烟直上如柱：八柱沿+烟雨纹+暗烟风", 4.76f),
                new AbilityDomainSpec("sprite_076", "狼烟", "贴地烟域", "Wolf Smoke Field", "dm_sprite_076", "px-tech-dm_sprite_076", 6, false, "F", "Wave/Web/Hidden|Wind|Ripples/Ash", "狼烟压低贴地一卷：连波沿+烟网纹+暗烟风缚", 4.92f),
                new AbilityDomainSpec("sprite_077", "余温", "掌心暖意域", "Lingering Warmth Field", "dm_sprite_077", "px-tech-dm_sprite_077", 6, false, "H", "Ring/Lotus/Embers|Heart/GoldDust", "死灰最後余温暖伤：环沿+莲纹+金屑心脉", 4.92f),
                new AbilityDomainSpec("sprite_078", "轻烟", "缕烟呛眼域", "Light Smoke Field", "dm_sprite_078", "px-tech-dm_sprite_078", 6, false, "D", "Wave/Rings/Hidden|Wind/Ash", "一撮烟火拢成轻烟：连波沿+环纹+暗烟风", 4.76f),
                new AbilityDomainSpec("sprite_079", "烟幕", "三步遮幕域", "Smoke Screen Field", "dm_sprite_079", "px-tech-dm_sprite_079", 6, false, "M", "Wall4/Web/Hidden|Ripples/Ash", "浓烟铺成幕三步不见人：方墙沿+烟网纹+环波", 4.92f),
                new AbilityDomainSpec("sprite_080", "烟罗", "烟网域", "Smoke Weave Field", "dm_sprite_080", "px-tech-dm_sprite_080", 6, false, "I", "Crack/Web/Hidden|Embers/Ash", "浓烟搓成罗网网眼藏火屑：裂口沿+网纹+伏火", 5.08f),
                new AbilityDomainSpec("sprite_081", "萤火", "流萤星域", "Firefly Glow Field", "dm_sprite_081", "px-tech-dm_sprite_081", 6, false, "C", "Spike/Star/Embers|ChaseArcs/GoldDust", "一点萤火飘忽专钻空处：星芒沿+星点纹+金屑", 4.76f),
                new AbilityDomainSpec("sprite_082", "火萤", "群萤绕身域", "Ember Swarm Field", "dm_sprite_082", "px-tech-dm_sprite_082", 6, false, "G", "Spike/Star/Embers|Spiral/Soil", "指头大火萤绕人打转：星芒沿+星点纹+螺旋", 4.92f),
                new AbilityDomainSpec("sprite_083", "火雨", "满天花点域", "Spark Shower Field", "dm_sprite_083", "px-tech-dm_sprite_083", 6, false, "L", "Spike/Rain/SkyRain|Embers/Scorch", "大片火星扬天纷纷落下：星芒沿+雨纹+焦底", 5.08f),
                new AbilityDomainSpec("sprite_084", "炭火", "闷烫炭域", "Charcoal Fire Field", "dm_sprite_084", "px-tech-dm_sprite_084", 6, false, "B", "Ash/Rings/Embers|Hidden/Ash", "烧透炭块闷着烫：灰堆沿+环纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_085", "炭红", "围圈暗火域", "Glowing Coal Field", "dm_sprite_085", "px-tech-dm_sprite_085", 6, false, "L", "Ring/Rings/Embers|ChaseArcs/Ash", "一捧炭红围人摆一圈：环沿+环纹+追逐余火", 4.92f),
                new AbilityDomainSpec("sprite_086", "炭爆", "踩裂红点域", "Coal Burst Field", "dm_sprite_086", "px-tech-dm_sprite_086", 6, false, "A", "Spike/Star/TopFlash|Embers|Ripples/Scorch", "闷到极处一脚踩裂红点满天：星芒沿+星点纹+顶闪环波", 5.08f),
                new AbilityDomainSpec("sprite_087", "符纸", "飞火符域", "Charm Paper Field", "dm_sprite_087", "px-tech-dm_sprite_087", 6, false, "C", "Ring/Glyphs/Embers|ChaseArcs/Soil", "画火纹黄纸一折飞空自燃：环沿+符纹+追逐火", 4.76f),
                new AbilityDomainSpec("sprite_088", "燃符", "追身符域", "Burning Talisman Field", "dm_sprite_088", "px-tech-dm_sprite_088", 6, false, "C", "Flame/Glyphs/Embers|ChaseArcs|Inward/Soil", "符尾点寿火贴地追人：焰沿+符纹+向心", 4.92f),
                new AbilityDomainSpec("sprite_089", "符焰", "半圆推焰域", "Talisman Flame Field", "dm_sprite_089", "px-tech-dm_sprite_089", 6, false, "C", "GoldRay/Glyphs/Embers|Tide/GoldDust", "并指画符化半圆火焰外推：金芒沿+符纹+热浪", 5.08f),
                new AbilityDomainSpec("sprite_090", "残焰", "风里残红域", "Fading Flame Field", "dm_sprite_090", "px-tech-dm_sprite_090", 6, false, "N", "Flame/Rings/Embers|Wind/Scorch", "不知哪场大火剩的残焰忽明忽暗：焰沿+环纹+暗风", 5.08f),
                new AbilityDomainSpec("sprite_091", "火衣", "热膜护身域", "Ember Cloak Field", "dm_sprite_091", "px-tech-dm_sprite_091", 6, false, "J", "Petal/Scales/Embers|Hidden/Soil", "皮肤浮出暗红热膜隔冷：莲瓣沿+鳞膜纹+伏火", 4.76f),
                new AbilityDomainSpec("sprite_092", "织焰", "织丝成衣域", "Weaving Flame Field", "dm_sprite_092", "px-tech-dm_sprite_092", 6, false, "J", "Feather/Feathers/Embers|ChaseArcs/Soil", "火衣丝随心跳织进衣料：羽沿+丝羽纹+余烬", 4.92f),
                new AbilityDomainSpec("sprite_093", "披炎", "流炎披域", "Mantle of Flame Field", "dm_sprite_093", "px-tech-dm_sprite_093", 6, false, "B", "Flame/Feathers/Embers|Tide/Soil", "肩背披一层流动的炎色：焰沿+流羽纹+热浪", 5.08f),
                new AbilityDomainSpec("sprite_094", "火浣衣", "自燃外袍域", "Fire-Rinsed Robe Field", "dm_sprite_094", "px-tech-dm_sprite_094", 6, false, "H", "Wave/Scales/Embers|ChaseArcs|Inward/GoldDust", "披炎洗进衣料成自燃外袍：连波沿+鳞衣纹+向心", 5.24f),
                new AbilityDomainSpec("sprite_095", "锻火", "硬热传接域", "Forge Heat Field", "dm_sprite_095", "px-tech-dm_sprite_095", 6, false, "E", "Spike/Pour/Embers|Veins/Iron", "掌心一层锻炉硬热贴物即传：星芒沿+流注纹+熔脉", 4.76f),
                new AbilityDomainSpec("sprite_096", "淬火", "白汽淬焰域", "Quenching Flash Field", "dm_sprite_096", "px-tech-dm_sprite_096", 6, false, "K", "Slash/Pour/Ripples|Embers/Crack", "冷热在掌缘一撞炸白汽：斜切沿+流注纹+环波", 4.92f),
                new AbilityDomainSpec("sprite_097", "淬焰", "甲缝淬线域", "Tempered Flame Field", "dm_sprite_097", "px-tech-dm_sprite_097", 6, false, "K", "Rib/Pour/Embers|ChaseArcs/Iron", "淬过的火凝成一线贴甲缝游：骨脊沿+流注纹+追逐", 5.08f),
                new AbilityDomainSpec("sprite_098", "铸铁焰", "定身铁焰域", "Cast Flame Field", "dm_sprite_098", "px-tech-dm_sprite_098", 6, false, "E", "Wall4/Rings/Embers|Inward/Iron", "淬焰压成实心铁焰定身：方墙沿+环纹+向心", 5.24f),
                new AbilityDomainSpec("sprite_099", "燃肤", "皮面薄火域", "Skin Ignite Field", "dm_sprite_099", "px-tech-dm_sprite_099", 6, false, "B", "Flame/Scales/Embers|ChaseArcs/Scorch", "皮肤渗薄油热气沾火星便烧：焰沿+鳞肤纹+追逐", 4.92f),
                new AbilityDomainSpec("sprite_100", "燃骨", "骨缝炭响域", "Bone Burn Field", "dm_sprite_100", "px-tech-dm_sprite_100", 6, false, "H", "Rib/Bone/Embers|Veins/Scorch", "热气顺骨缝钻骨头里像炭响：骨脊沿+骨纹+熔脉", 5.08f),
                new AbilityDomainSpec("sprite_101", "燃躯", "焦履域", "Frame Ablaze Field", "dm_sprite_101", "px-tech-dm_sprite_101", 6, false, "B", "Wave/Rings/Embers|Tide/Scorch", "整副身架从里到外点着走过留焦履：连波沿+环纹+热浪", 5.24f),
                new AbilityDomainSpec("sprite_102", "火蛇", "臂纹游蛇域", "Fire Serpent Field", "dm_sprite_102", "px-tech-dm_sprite_102", 6, false, "A", "Wave/Scales/Embers|Spiral/Soil", "小臂红纹化火蛇蹿出咬一口：连波沿+鳞纹+螺旋", 4.76f),
                new AbilityDomainSpec("sprite_103", "赤练", "缠身赤绳域", "Chain of Scarlet Field", "dm_sprite_103", "px-tech-dm_sprite_103", 6, false, "L", "Ring/Scales/Embers|WheelSpin/Soil", "火蛇长出赤练色蹿道人身上绕两圈：环沿+鳞纹+旋缠", 4.92f),
                new AbilityDomainSpec("sprite_104", "炎蟒", "卷身蟒域", "Flame Python Field", "dm_sprite_104", "px-tech-dm_sprite_104", 6, false, "K", "Wave/Scales/Embers|Tide|Spiral/Crack", "粗如火蟒从背后钻出整段卷进热里：连波沿+鳞纹+热浪螺旋", 5.08f),
                new AbilityDomainSpec("sprite_105", "炽蟒", "白蟒横域", "Blazing Python Field", "dm_sprite_105", "px-tech-dm_sprite_105", 6, false, "L", "Slash/Scales/Embers|ChaseArcs|Tide/Scorch", "炎蟒转白只沿一个方向碾：斜切沿+鳞纹+热浪", 5.24f),
                new AbilityDomainSpec("sprite_106", "蟒吞", "腹笼火域", "Serpent Devour Field", "dm_sprite_106", "px-tech-dm_sprite_106", 6, false, "B", "Wall4/Scales/Embers|Inward|Ripples/Scorch", "炽蟒张口一合整片地界吞进腹里闷到熄：方墙沿+鳞纹+向心环波", 5.40f),
                new AbilityDomainSpec("sprite_107", "焰啸", "夺气声域", "Flame Howl Field", "dm_sprite_107", "px-tech-dm_sprite_107", 6, false, "J", "Bell/Rings/Ripples|Wind|Embers/Soil", "喉间冲出裹热浪长啸：钟纹沿+声环纹+声波暗风", 5.08f),
                new AbilityDomainSpec("sprite_108", "炎啸", "热浪声域", "Blaze Howl Field", "dm_sprite_108", "px-tech-dm_sprite_108", 6, false, "L", "Bell/Rings/Ripples|Embers|Wind/Scorch", "热浪带火星扑出前排后退：钟纹沿+声环纹+声波余烬", 5.24f),
                new AbilityDomainSpec("sprite_109", "啸天炎", "天压热域", "Skyhowl Flame Field", "dm_sprite_109", "px-tech-dm_sprite_109", 6, false, "L", "Spike/Vortex/Embers|Ripples|Tide/Soil", "热浪冲到高处再压下整片天：星芒沿+涡纹+热浪环波", 5.40f),
                new AbilityDomainSpec("sprite_110", "烈阳", "悬日灼域", "Blazing Sun Field", "dm_sprite_110", "px-tech-dm_sprite_110", 6, false, "C", "GoldRay/Star/Embers|TopFlash|ChaseArcs/GoldDust", "身后悬一轮小烈阳照得睁不开眼：金芒沿+日星纹+顶闪", 5.40f),
                new AbilityDomainSpec("sprite_111", "雏羽", "绒光护域", "Fledgling Feather Field", "dm_sprite_111", "px-tech-dm_sprite_111", 6, false, "H", "Feather/Feathers/Embers|FeatherDrift/Soil", "肩胛透绒羽暖光挡寒风：羽沿+羽纹+飘羽", 4.76f),
                new AbilityDomainSpec("sprite_112", "振羽", "短羽振域", "First Flap Field", "dm_sprite_112", "px-tech-dm_sprite_112", 6, false, "G", "Feather/Feathers/FeatherDrift|Wind/Soil", "短羽一震扇开寒气火星：羽沿+羽纹+飘羽暗风", 4.92f),
                new AbilityDomainSpec("sprite_113", "赤羽", "赤羽贴臂域", "Scarlet Plumes Field", "dm_sprite_113", "px-tech-dm_sprite_113", 6, false, "B", "Feather/Feathers/Embers|FeatherDrift|ChaseArcs/Soil", "短羽烧赤贴臂与脊：羽沿+羽纹+飘羽追逐", 5.08f),
                new AbilityDomainSpec("sprite_114", "焰翅", "滑翔火翼域", "Flame Wings Field", "dm_sprite_114", "px-tech-dm_sprite_114", 6, false, "A", "Feather/Feathers/FeatherDrift|Embers|Wind/Soil", "赤羽连成焰翅借热风掠远：羽沿+羽纹+飘羽暗风", 5.24f),
                new AbilityDomainSpec("sprite_115", "凤鸣", "清啸压气域", "Phoenix Cry Field", "dm_sprite_115", "px-tech-dm_sprite_115", 6, false, "C", "Feather/Feathers/Ripples|Bow|Embers/GoldDust", "清越长啸压人勇气：羽沿+羽纹+环波俯首", 5.40f),
                new AbilityDomainSpec("sprite_116", "火凤临", "凤羽垂天域", "Phoenix Descends Field", "dm_sprite_116", "px-tech-dm_sprite_116", 6, false, "A", "Feather/Feathers/FeatherDrift|Embers|Bow/Scorch", "火凤临后凤羽仍垂天覆地：羽沿+羽纹+飘羽俯首（封柱 Hex 不入域）", 5.56f),
                new AbilityDomainSpec("sprite_117", "天炽", "热涡灼域", "Zenith Blaze Field", "dm_sprite_117", "px-tech-dm_sprite_117", 6, false, "L", "Wheel/Vortex/Spiral|Embers/Scorch", "天炽白光退后地面留下热涡：轮齿轮沿+涡纹+螺旋", 5.56f),
                new AbilityDomainSpec("sprite_118", "龙鳞", "赤鳞护体域", "Dragon Scales Field", "dm_sprite_118", "px-tech-dm_sprite_118", 6, false, "B", "Rib/Scales/Embers|Hidden/Crack", "皮肉下浮细密赤鳞硬过铁：骨脊沿+鳞纹+伏火", 5.08f),
                new AbilityDomainSpec("sprite_119", "龙息", "滚烫雾池域", "Dragon Breath Field", "dm_sprite_119", "px-tech-dm_sprite_119", 6, false, "K", "Wave/Scales/Embers|Tide|Hidden/Crack", "鳞缝热气凝长息罩下滚烫雾池：连波沿+鳞纹+热浪伏火", 5.24f),
                new AbilityDomainSpec("sprite_120", "龙吟", "骨鸣压域", "Dragon Croon Field", "dm_sprite_120", "px-tech-dm_sprite_120", 6, false, "I", "Bell/Scales/Ripples|Embers/Crack", "龙鳞龙息齐鸣骨里长吟：钟纹沿+鳞纹+声波", 5.40f),
                new AbilityDomainSpec("sprite_121", "龙怒", "逆鳞灼域", "Dragon Wrath Field", "dm_sprite_121", "px-tech-dm_sprite_121", 6, false, "B", "Spike/Scales/Embers|Tide|Ripples/Crack", "鳞片倒竖热意冲破皮肉成常燃逆鳞区：星芒沿+鳞纹+热浪环波", 5.56f),
                new AbilityDomainSpec("sprite_122", "炎龙降", "龙影焦域", "Dragon Descent Field", "dm_sprite_122", "px-tech-dm_sprite_122", 6, false, "L", "Spike/Scales/Embers|SkyRain|Tide/Crack", "炎龙降后龙影散入火光的焦场：星芒沿+鳞纹+热浪（天柱/锁穹不入域）", 5.72f),
                new AbilityDomainSpec("sprite_123", "劫灰", "叠场", "Kalpa Ash Stratum", "tq_jiehui_diechang", "px-tech-jiehui_diechang", 6, true, "D", "Triple/Strata/AshFall|Ripples|Hidden/Ash", "热意摊成三层叠场灰薄一层压一层；真域技 tq_jiehui_diechang", 5.56f),
                new AbilityDomainSpec("sprite_124", "劫焰", "环火", "Kalpa Flame Ring", "tq_jieyan_huohuo", "px-tech-jieyan_huohuo", 7, true, "A", "Flame/Rings/ChaseArcs|Embers/Soil", "劫焰摊成外环火舌不分昼夜烧；真域技 tq_jieyan_huohuo", 5.72f),
                new AbilityDomainSpec("sprite_125", "劫炎临世", "三环", "Kalpa Descends Tri-Ring", "tq_jieyanlinshi_sanhuan", "px-tech-jieyanlinshi_sanhuan", 8, true, "A", "Triple/Rings/TriArcs|Embers/Soil", "一整个纪元浓缩成三重赤红环场；真域技 tq_jieyanlinshi_sanhuan", 5.88f),
                new AbilityDomainSpec("sprite_126", "焰胚", "先天炉息域", "Flame Embryo Field", "dm_sprite_126", "px-tech-dm_sprite_126", 6, false, "G", "Petal/Lotus/Heart|Embers/Soil", "丹田先天焰胚自转体温如炉火呼吸：莲瓣沿+莲纹+心脉", 4.76f),
                new AbilityDomainSpec("sprite_127", "初炎", "金核火域", "First Flame Field", "dm_sprite_127", "px-tech-dm_sprite_127", 6, false, "C", "Petal/Star/Embers|Heart/GoldDust", "掌心金黄初炎留烧不尽的核：莲瓣沿+星纹+心脉", 4.92f),
                new AbilityDomainSpec("sprite_128", "燎宇", "檐上烧域", "Roof Blaze Field", "dm_sprite_128", "px-tech-dm_sprite_128", 6, false, "L", "Spike/Star/Embers|SkyRain|ChaseArcs/Scorch", "火沿屋檐梁顶往高处铺不落地：星芒沿+星点纹+天雨", 5.08f),
                new AbilityDomainSpec("sprite_129", "焰河", "奔流火河域", "River of Flame Field", "dm_sprite_129", "px-tech-dm_sprite_129", 6, false, "C", "Wave/Wave/Tide|Embers|Inward/GoldDust", "焰胚长成奔流火河自足下漫开：连波沿+浪纹+向心", 5.24f),
                new AbilityDomainSpec("sprite_130", "炎轮", "火日环域", "Wheel of Flame Field", "dm_sprite_130", "px-tech-dm_sprite_130", 6, false, "C", "Wheel/Wheel/WheelSpin|Embers|ChaseArcs/GoldDust", "焰河成环在身后缓缓转如一轮火日：轮齿轮沿+轮辐+轮转", 5.40f),
                new AbilityDomainSpec("sprite_131", "焚界", "火界", "Realm Burn", "tq_fenjie_huojie", "px-tech-fenjie_huojie", 6, true, "A", "Flame/Crater/Embers|Tide/Crack", "火意铺开成一片火界所见皆燃；真域技 tq_fenjie_huojie", 5.56f),
                new AbilityDomainSpec("sprite_132", "炎皇", "万火俯首", "Sovereign Flame", "tq_yanhuang_wanfu", "px-tech-yanhuang_wanfu", 7, true, "C", "GoldRay/Throne/ChaseArcs|Bow/GoldDust", "皇气铺开成一片御火之场万火俯首；真域技 tq_yanhuang_wanfu", 5.72f),
                new AbilityDomainSpec("sprite_133", "万炎", "四方归火域", "Myriad Flames Return Field", "dm_sprite_133", "px-tech-dm_sprite_133", 6, false, "C", "GoldRay/Star/Inward|LightRain|ChaseArcs|Embers/GoldDust", "万点星火自四方归来落成无声光雨常润之场（归雨一击属 AoE，不入域）", 5.88f),
                new AbilityDomainSpec("sprite_134", "终炎", "尽路", "Last Flame", "tq_zhongyan_jinlu", "px-tech-zhongyan_jinlu", 9, true, "H", "Triple/Voids/TriArcs/GoldDust", "余白铺成一片尽路之场三重环光层层压过；真域技 tq_zhongyan_jinlu（火尽白闪不入域）", 6.04f),
                new AbilityDomainSpec("sprite_135", "焚世", "劫余焦土", "World-Burning Scorched Earth", "tq_fenshi_jiaotu", "px-tech-fenshi_jiaotu", 9, true, "F", "Crack/Crater/Embers|Hidden|Ripples/Scorch", "把余温按进地面焦土裂开一圈火口；真域技 tq_fenshi_jiaotu", 6.04f),
                new AbilityDomainSpec("sprite_136", "火主", "万火朝宗域", "Fire Lord Sovereign Field", "dm_sprite_136", "px-tech-dm_sprite_136", 6, false, "H", "GoldRay/Throne/ChaseArcs|Bow|Inward|Embers/GoldDust", "万火之主：金芒盘沿+王座阵纹+万火俯首弯弧向心归朝，涵盖全体下位火系", 6.04f),
                // ── 水系样板 · 水之九律（sprite_137..145，色族 O~W 为水系冷色族；九条均为无真域技行的合成领域）──
                new AbilityDomainSpec("sprite_137", "引露", "凝露", "Dew Bead", "dm_sprite_137", "px-tech-dm_sprite_137", 6, false, "O", "Ring/Rings/Ripples|Inward/Water", "一指点处凝露成珠：细环盘沿+水纹环阵+凝露向心；露珠聚成盘，滴落即散", 4.76f),
                new AbilityDomainSpec("sprite_138", "汇流", "聚流", "Gathering Stream", "dm_sprite_138", "px-tech-dm_sprite_138", 6, false, "P", "Wave/Wave/Tide|Ripples/Water", "万流归聚：连波盘沿+水纹阵+浅潮外推；水往低处汇成一片", 4.92f),
                new AbilityDomainSpec("sprite_139", "渗蚀", "蚀流", "Seeping Flow", "dm_sprite_139", "px-tech-dm_sprite_139", 6, false, "Q", "Slash/Meander/Wind|Ripples/Crack", "水汽沿缝渗蚀：斜切盘沿+回纹渗路+湿风+蚀裂底", 5.08f),
                new AbilityDomainSpec("sprite_140", "潜针", "一线潜流", "Undertow Line", "dm_sprite_140", "px-tech-dm_sprite_140", 6, false, "R", "Slash/Vortex/Spiral|ChaseArcs/Water", "一线极窄水刃贴地潜行：斜切盘沿+涡纹+旋潜气象", 5.24f),
                new AbilityDomainSpec("sprite_141", "漫潮", "漫潮", "Spreading Tide", "dm_sprite_141", "px-tech-dm_sprite_141", 6, false, "S", "Triple/Wave/Tide|Ripples|Inward/Water", "三重潮线层层漫开：三重盘沿+浪纹+外推潮", 5.40f),
                new AbilityDomainSpec("sprite_142", "沉渊", "沉渊", "Sunken Abyss", "dm_sprite_142", "px-tech-dm_sprite_142", 6, false, "T", "Ring/Vortex/Inward|Vortex|Spiral/Water", "沉渊压在盘心：环沿收束+涡纹+向心深压", 5.56f),
                new AbilityDomainSpec("sprite_143", "倾天", "倾潮", "Skyfall Tide", "dm_sprite_143", "px-tech-dm_sprite_143", 6, false, "U", "Spike/Rain/SkyRain|Tide/Water", "天亦倾潮：星芒盘沿+雨纹+天降潮线", 5.72f),
                new AbilityDomainSpec("sprite_144", "回澜", "回澜", "Returning Wave", "dm_sprite_144", "px-tech-dm_sprite_144", 6, false, "V", "Petal/Wheel/Spiral|Tide|ChaseArcs/Water", "潮退复回：莲瓣盘沿+轮纹+回旋潮弧", 5.88f),
                new AbilityDomainSpec("sprite_145", "归墟", "归墟", "Return to the Deep", "dm_sprite_145", "px-tech-dm_sprite_145", 6, false, "W", "Petal/Lotus/Vortex|Inward|Ripples/Water", "万流归墟：莲瓣盘沿+莲阵+涡心归沉", 6.04f),
            };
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

        /// <summary>按超能条目 id 取领域规格（sprite_001…sprite_145）；取不到返回 null。</summary>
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

        /// <summary>该域技 id 对应的常驻领域场 fx id（真域技 → px-tech-&lt;术&gt;；合成领域 → px-tech-dm_sprite_XXX）。</summary>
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
