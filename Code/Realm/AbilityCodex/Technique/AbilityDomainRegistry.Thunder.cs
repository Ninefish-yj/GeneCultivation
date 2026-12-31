namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系样板 9 条领域规格（sprite_282..290，色族 X 冷紫族；注册表合成领域 dm_sprite_282..290 / px-tech-dm_sprite_282..290）。
    /// 主题语义对齐火/水同族口径：盘沿/阵纹/气象|底纹/徽记；本批为样板，后续风/土/光等系按同模板在各自分部文件续挂。
    /// </summary>
    public static partial class AbilityDomainRegistry
    {
        internal static AbilityDomainSpec[] ThunderSpecs()
        {
            return new AbilityDomainSpec[]
            {
            new AbilityDomainSpec("sprite_282", "电弧指", "麻光小域", "Arc Nerve Field", "dm_sprite_282", "px-tech-dm_sprite_282", 6, "X", "Spike/Star/TopFlash|ChaseArcs/Iron", "一点麻光凝在方寸：星芒盘沿+星点阵纹+压顶白闪，盘沿两道追逐弧，铁底收住电光", 4.76f),
            new AbilityDomainSpec("sprite_283", "落雷", "坠雷域", "Thunder Drop Field", "dm_sprite_283", "px-tech-dm_sprite_283", 6, "X", "Slash/Rain/SkyRain|ChaseArcs/Crack", "斜切盘沿+雨阵纹+天垂雷线，追逐弧贴盘游走；裂地底上偶有细电窜起", 4.92f),
            new AbilityDomainSpec("sprite_284", "连锁闪", "串电域", "Chain Spark Field", "dm_sprite_284", "px-tech-dm_sprite_284", 6, "X", "Triple/Web/TriArcs|ChaseArcs/Iron", "三环盘沿+网纹阵纹+三环逐弧，电意在网间来回串跳；铁底细密麻光", 5.08f),
            new AbilityDomainSpec("sprite_285", "麻索", "缚索域", "Nerve Bind Field", "dm_sprite_285", "px-tech-dm_sprite_285", 6, "X", "Ring/Scales/ChaseArcs|Inward/Iron", "细环盘沿+鳞纹阵纹+盘沿追逐索弧向心收束；入索者腿脚渐沉", 5.24f),
            new AbilityDomainSpec("sprite_286", "雷云覆顶", "雷云域", "Storm Cloud Field", "dm_sprite_286", "px-tech-dm_sprite_286", 6, "X", "Wave/Ash/SkyRain|Vortex/Crack", "连波盘沿+灰团阵纹+天垂雷线，盘心涡旋低回；裂地底压着一团沉云", 5.40f),
            new AbilityDomainSpec("sprite_287", "雷躯", "雷脉域", "Lightning Vein Field", "dm_sprite_287", "px-tech-dm_sprite_287", 6, "X", "Bell/Rings/Heart|ChaseArcs/Iron", "钟纹盘沿+环纹阵纹+心脉环跃，追逐弧绕身；雷脉在皮下自成护圈", 5.56f),
            new AbilityDomainSpec("sprite_288", "踏雷行", "雷痕域", "Thunderstep Field", "dm_sprite_288", "px-tech-dm_sprite_288", 6, "X", "Wheel/Voids/WheelSpin|ChaseArcs/Crack", "轮齿轮沿+空穴阵纹+轮辐旋走，盘沿追逐残电；落点雷痕随轮转铺展", 5.72f),
            new AbilityDomainSpec("sprite_289", "雷柱镇", "雷柱域", "Pillar Suppression Field", "dm_sprite_289", "px-tech-dm_sprite_289", 6, "X", "Pillar8/Strata/Column|Ripples/Iron", "八柱盘沿+层澜阵纹+中央雷柱，环波一圈圈外压；铁底震麻一片", 5.88f),
                new AbilityDomainSpec("sprite_290", "雷主", "万雷朝宗域", "Thunder Lord Sovereign Field", "dm_sprite_290", "px-tech-dm_sprite_290", 6, "X", "GoldRay/Throne/ChaseArcs|Bow|Inward/TopFlash", "万雷之主：金芒盘沿+王座阵纹+万雷俯首弯弧向心归朝，压顶白闪；统辖全体雷系", 6.04f),
            };
        }
    }
}
