namespace Code.Realm.AbilityCodex
{
    internal static partial class AbilityCodexTechniqueData
    {
        // Mind 系技巧子集：槽位直接持有 CodexSkill 记录（语义 + 特效选型）。
        internal static readonly CodexTechniqueSet[] Mind =
        {
            CodexTechniqueSet.Of("sprite_133",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("平息", "轻抚心神，令暴怒者缓缓冷静", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedHolyWheel", "DetailedHealingBloom", 0xB8E0D8, 0.60f, 2.50f, "slowness", 1),
                    new CodexSkill("静心", "心绪如镜，恐惧与怒火渐次熄灭", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedHolyWheel", "DetailedHealingBloom", 0xB8E0D8, 0.80f, 3.00f, "slowness", 3),
                    new CodexSkill("安魂", "大范围平息，瓦解乱军的战意", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedHolyWheel", "DetailedHealingBloom", 0xB8E0D8, 1.00f, 3.50f, "slowness", 5))
            ),
            CodexTechniqueSet.Of("sprite_134",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("插念", "脑中植入杂念，动作出现迟滞", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedCompositeShockRings", 0xB8A8D8, 0.60f, 2.00f, "stunned", 1),
                    new CodexSkill("乱神", "杂念丛生，令敌人难以集中", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedCompositeShockRings", 0xB8A8D8, 0.80f, 2.00f, "stunned", 3),
                    new CodexSkill("迟滞", "心念打结，挥剑的手慢了半寸", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedCompositeShockRings", 0xB8A8D8, 1.00f, 2.50f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_135",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("凝眸", "目光一凝，冲来者身形一滞", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedHolyWheel", "DetailedSoulChain", 0xC8B8E8, 0.70f, 2.00f, "frozen", 1),
                    new CodexSkill("按住", "以意志按住目标，令其僵立", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedHolyWheel", "DetailedSoulChain", 0xC8B8E8, 0.90f, 2.00f, "frozen", 3),
                    new CodexSkill("僵锁", "四肢如被无形手攥住，动弹不得", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedHolyWheel", "DetailedSoulChain", 0xC8B8E8, 1.10f, 2.00f, "frozen", 5))
            ),
            CodexTechniqueSet.Of("sprite_136",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("种疑", "种下\"你不行\"的念头，削弱自信", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedAbyssRift", "DetailedSoulChain", 0xA898C8, 0.60f, 2.00f, "weakened", 1),
                    new CodexSkill("动摇", "信念动摇，挥刀的手开始迟疑", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedAbyssRift", "DetailedSoulChain", 0xA898C8, 0.80f, 2.00f, "weakened", 3),
                    new CodexSkill("气馁", "斗志消磨，敌人越战越软", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedAbyssRift", "DetailedSoulChain", 0xA898C8, 1.00f, 2.50f, "weakened", 5))
            ),
            CodexTechniqueSet.Of("sprite_137",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("点火", "一句刻薄话，点燃敌人心头火", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedBloodMoon", "DetailedFireVortex", 0xE86A4A, 0.60f, 2.00f, "rage", 1),
                    new CodexSkill("激怒", "怒火中烧，敌人只知猛攻", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedBloodMoon", "DetailedFireVortex", 0xE86A4A, 0.80f, 2.00f, "rage", 3),
                    new CodexSkill("狂躁", "理智被火吞没，招式大乱", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedBloodMoon", "DetailedFireVortex", 0xE86A4A, 1.00f, 2.50f, "rage", 5))
            ),
            CodexTechniqueSet.Of("sprite_138",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("换脸", "让目标怀疑自己究竟是谁", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedGlassShatter", "DetailedVoidDistortion", 0xB8C8E8, 0.60f, 2.50f, "stunned", 1),
                    new CodexSkill("迷惘", "自我认知错乱，动作随之迟疑", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedGlassShatter", "DetailedVoidDistortion", 0xB8C8E8, 0.80f, 2.50f, "stunned", 3),
                    new CodexSkill("自疑", "敌人愣在当场，分不清敌我", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedGlassShatter", "DetailedVoidDistortion", 0xB8C8E8, 1.00f, 3.00f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_139",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("低语", "低声一句，敌人不由自主后退", AbilityEffectKind.Control, AbilityFxPattern.Projectile, "DetailedSoulChain", "DetailedVoidDistortion", 0xC8A8E8, 0.60f, 2.00f, "stunned", 1),
                    new CodexSkill("暗示", "植入\"停下\"的念头，敌人顿足", AbilityEffectKind.Control, AbilityFxPattern.Projectile, "DetailedSoulChain", "DetailedVoidDistortion", 0xC8A8E8, 0.80f, 2.00f, "stunned", 3),
                    new CodexSkill("指令", "一句\"后退\"，敌人乖乖照做", AbilityEffectKind.Control, AbilityFxPattern.Projectile, "DetailedSoulChain", "DetailedVoidDistortion", 0xC8A8E8, 1.00f, 2.50f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_140",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("共痛", "分走一部分痛，同时放大其痛感", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedBloodMoon", "DetailedSoulChain", 0xD87890, 0.70f, 2.50f, "weakened", 1),
                    new CodexSkill("加剧", "痛感翻倍，敌人疼得直不起腰", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedBloodMoon", "DetailedSoulChain", 0xD87890, 0.90f, 3.00f, "weakened", 3),
                    new CodexSkill("痛缠", "痛觉如跗骨之蛆，甩脱不掉", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedBloodMoon", "DetailedSoulChain", 0xD87890, 1.10f, 3.00f, "weakened", 5))
            ),
            CodexTechniqueSet.Of("sprite_141",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("抹痕", "抹去片刻记忆，敌人一时茫然", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedTimeHourglass", 0xA8A0C8, 0.60f, 2.00f, "stunned", 1),
                    new CodexSkill("忘事", "忘记自己为何拔剑，动作停滞", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedTimeHourglass", 0xA8A0C8, 0.80f, 2.00f, "stunned", 3),
                    new CodexSkill("空茫", "脑中空白，敌人茫然四顾", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedTimeHourglass", 0xA8A0C8, 1.00f, 2.50f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_142",
                new CodexTechniqueSlot(TechniqueId.Boon, TechniqueIds.DisplayName(TechniqueId.Boon),
                    new CodexSkill("止水", "心如止水，魅惑恐惧如水过鸭背", AbilityEffectKind.Shield, AbilityFxPattern.Buff, "DetailedHolyWheel", "DetailedIceLotus", 0xB8D8E8, 0.60f, 2.00f, "shield", 1),
                    new CodexSkill("心镜", "心明如镜，情绪干扰尽数反弹", AbilityEffectKind.Shield, AbilityFxPattern.Buff, "DetailedHolyWheel", "DetailedIceLotus", 0xB8D8E8, 0.80f, 2.00f, "shield", 3),
                    new CodexSkill("定念", "万念不侵，精神攻击尽皆失效", AbilityEffectKind.Shield, AbilityFxPattern.Buff, "DetailedHolyWheel", "DetailedIceLotus", 0xB8D8E8, 1.00f, 2.50f, "shield", 5))
            ),
            CodexTechniqueSet.Of("sprite_143",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("惊心", "让敌人瞥见心底最深的恐惧", AbilityEffectKind.Debuff, AbilityFxPattern.Burst, "DetailedAbyssRift", "DetailedSoulLantern", 0x9A88B8, 0.70f, 2.50f, "stunned", 1),
                    new CodexSkill("显惧", "恐惧幻象浮现，敌人尖叫后退", AbilityEffectKind.Debuff, AbilityFxPattern.Burst, "DetailedAbyssRift", "DetailedSoulLantern", 0x9A88B8, 0.90f, 2.50f, "stunned", 3),
                    new CodexSkill("骇神", "最怕的东西扑面而来，敌人崩溃", AbilityEffectKind.Debuff, AbilityFxPattern.Burst, "DetailedAbyssRift", "DetailedSoulLantern", 0x9A88B8, 1.10f, 3.00f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_144",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("捧杀", "让敌人高估自己，无视伤痛", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedBloodMoon", "DetailedStarChart", 0xE8C878, 0.60f, 2.00f, "rage", 1),
                    new CodexSkill("飘然", "飘飘然忘乎所以，敌人狂冲不止", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedBloodMoon", "DetailedStarChart", 0xE8C878, 0.80f, 2.00f, "rage", 3),
                    new CodexSkill("狂喜", "亢奋到极点，判断尽失", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedBloodMoon", "DetailedStarChart", 0xE8C878, 1.00f, 2.50f, "rage", 5))
            ),
            CodexTechniqueSet.Of("sprite_145",
                new CodexTechniqueSlot(TechniqueId.Boon, TechniqueIds.DisplayName(TechniqueId.Boon),
                    new CodexSkill("筑墙", "脑中筑起护壁，挡下精神入侵", AbilityEffectKind.Shield, AbilityFxPattern.Buff, "DetailedHolyWheel", "DetailedSealArray", 0xB8C8E8, 0.70f, 2.00f, "shield", 1),
                    new CodexSkill("护念", "护壁加厚，蛊惑幻象尽数弹开", AbilityEffectKind.Shield, AbilityFxPattern.Buff, "DetailedHolyWheel", "DetailedSealArray", 0xB8C8E8, 0.90f, 2.00f, "shield", 3),
                    new CodexSkill("固神", "心神如铁城，万邪不侵", AbilityEffectKind.Shield, AbilityFxPattern.Buff, "DetailedHolyWheel", "DetailedSealArray", 0xB8C8E8, 1.10f, 2.50f, "shield", 5))
            ),
            CodexTechniqueSet.Of("sprite_146",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("锁息", "意志令呼吸变慢，身形迟滞", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedSoulChain", "DetailedHolyWheel", 0xC8A8D8, 0.70f, 2.00f, "frozen", 1),
                    new CodexSkill("缚魂", "意志如链，锁住敌人的魂魄", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedSoulChain", "DetailedHolyWheel", 0xC8A8D8, 0.90f, 2.00f, "frozen", 3),
                    new CodexSkill("僵滞", "动作一寸寸慢下，如陷泥沼", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedSoulChain", "DetailedHolyWheel", 0xC8A8D8, 1.10f, 2.00f, "frozen", 5))
            ),
            CodexTechniqueSet.Of("sprite_147",
                new CodexTechniqueSlot(TechniqueId.Boon, TechniqueIds.DisplayName(TechniqueId.Boon),
                    new CodexSkill("挑衅", "扬声挑衅，把敌意引到自己身上", AbilityEffectKind.Buff, AbilityFxPattern.Field, "DetailedBloodMoon", "DetailedSoulChain", 0xD89060, 0.70f, 3.00f, "rage", 1),
                    new CodexSkill("引怒", "仇恨如潮，尽数涌向自己", AbilityEffectKind.Buff, AbilityFxPattern.Field, "DetailedBloodMoon", "DetailedSoulChain", 0xD89060, 0.90f, 3.00f, "rage", 3),
                    new CodexSkill("承仇", "一人扛下所有敌意，队友脱身", AbilityEffectKind.Buff, AbilityFxPattern.Field, "DetailedBloodMoon", "DetailedSoulChain", 0xD89060, 1.10f, 3.50f, "rage", 5))
            ),
            CodexTechniqueSet.Of("sprite_148",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("晃坠", "单调节奏，敌人眼皮渐沉", AbilityEffectKind.Control, AbilityFxPattern.Wave, "DetailedTimeHourglass", "DetailedSoulLantern", 0xA8A0C8, 0.70f, 2.50f, "stunned", 1),
                    new CodexSkill("浅眠", "敌人陷入浅眠，动作停滞", AbilityEffectKind.Control, AbilityFxPattern.Wave, "DetailedTimeHourglass", "DetailedSoulLantern", 0xA8A0C8, 0.90f, 2.50f, "stunned", 3),
                    new CodexSkill("沉眠", "敌人跪地睡去，任人摆布", AbilityEffectKind.Control, AbilityFxPattern.Wave, "DetailedTimeHourglass", "DetailedSoulLantern", 0xA8A0C8, 1.10f, 3.00f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_149",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("反戈", "心念一动，敌人的刀拐向自己", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedSoulChain", 0xB898D8, 0.70f, 2.00f, "stunned", 1),
                    new CodexSkill("逆刃", "想伤人的手，反手伤向自身", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedSoulChain", 0xB898D8, 0.90f, 2.00f, "stunned", 3),
                    new CodexSkill("回击", "恶意调头，直取主人", AbilityEffectKind.Control, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedSoulChain", 0xB898D8, 1.10f, 2.00f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_150",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("灌信", "低语几句，敌人笃信不疑", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedHolyWheel", "DetailedFireVortex", 0xE8D060, 0.70f, 2.00f, "rage", 1),
                    new CodexSkill("煽动", "煽动信念，敌人奋不顾身", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedHolyWheel", "DetailedFireVortex", 0xE8D060, 0.90f, 2.00f, "rage", 3),
                    new CodexSkill("殉道", "甘愿赴死，敌人义无反顾", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedHolyWheel", "DetailedFireVortex", 0xE8D060, 1.10f, 2.50f, "rage", 5))
            ),
            CodexTechniqueSet.Of("sprite_151",
                new CodexTechniqueSlot(TechniqueId.Oracle, TechniqueIds.DisplayName(TechniqueId.Oracle),
                    new CodexSkill("链接", "精神相连，共享彼此感知", AbilityEffectKind.Utility, AbilityFxPattern.Attach, "DetailedSoulChain", "DetailedStarChart", 0xB8A8E8, 0.70f, 3.00f, "slowness", 1),
                    new CodexSkill("共感", "视野与念头瞬间连通", AbilityEffectKind.Utility, AbilityFxPattern.Attach, "DetailedSoulChain", "DetailedStarChart", 0xB8A8E8, 0.90f, 3.00f, "slowness", 3),
                    new CodexSkill("同念", "二人同心，默契如一人", AbilityEffectKind.Utility, AbilityFxPattern.Attach, "DetailedSoulChain", "DetailedStarChart", 0xB8A8E8, 1.10f, 3.00f, "slowness", 5))
            ),
            CodexTechniqueSet.Of("sprite_152",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("深抹", "抹去一段重要记忆，造成缺口", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedTimeHourglass", 0xA898C8, 0.70f, 2.00f, "weakened", 1),
                    new CodexSkill("断忆", "记忆断裂，敌人忘了拿手战法", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedTimeHourglass", 0xA898C8, 0.90f, 2.00f, "weakened", 3),
                    new CodexSkill("空痕", "认知残缺，动作生疏错乱", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedVoidDistortion", "DetailedTimeHourglass", 0xA898C8, 1.10f, 2.50f, "weakened", 5))
            ),
            CodexTechniqueSet.Of("sprite_153",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("封念", "封住施法念头，敌人无从施展", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedSealArray", "DetailedSoulChain", 0xC8A8D8, 0.70f, 2.00f, "stunned", 1),
                    new CodexSkill("锁能", "能力的开关被锁死，发动不了", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedSealArray", "DetailedSoulChain", 0xC8A8D8, 0.90f, 2.00f, "stunned", 3),
                    new CodexSkill("禁术", "超能尽数被封，敌人沦为凡人", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedSealArray", "DetailedSoulChain", 0xC8A8D8, 1.10f, 2.50f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_154",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("众令", "一片人脑中响起同一个指令", AbilityEffectKind.Control, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedRuneMandal", 0xA898C8, 0.70f, 4.00f, "stunned", 1),
                    new CodexSkill("齐退", "众人齐齐后退，如听号令", AbilityEffectKind.Control, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedRuneMandal", 0xA898C8, 0.90f, 4.00f, "stunned", 3),
                    new CodexSkill("同止", "所有人同时止步，动作整齐", AbilityEffectKind.Control, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedRuneMandal", 0xA898C8, 1.10f, 4.50f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_155",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("入梦", "潜入梦境，敌人睡中惊觉", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedAbyssRift", "DetailedSoulLantern", 0x7A5AA8, 0.70f, 2.00f, "stunned", 1),
                    new CodexSkill("魇侵", "梦魇侵入，敌人在梦中挣扎", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedAbyssRift", "DetailedSoulLantern", 0x7A5AA8, 0.90f, 2.00f, "stunned", 3),
                    new CodexSkill("惊魇", "噩梦缠身，怎么都醒不过来", AbilityEffectKind.Debuff, AbilityFxPattern.Attach, "DetailedAbyssRift", "DetailedSoulLantern", 0x7A5AA8, 1.10f, 2.50f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_156",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("幻影", "凭空造出幻影，敌人疑神疑鬼", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedVoidDistortion", "DetailedGlassShatter", 0x9A7FD8, 0.70f, 3.50f, "stunned", 1),
                    new CodexSkill("虚敌", "虚敌扑来，敌人连连挥刀落空", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedVoidDistortion", "DetailedGlassShatter", 0x9A7FD8, 0.90f, 3.50f, "stunned", 3),
                    new CodexSkill("迷境", "真假难辨，敌人疲于应付", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedVoidDistortion", "DetailedGlassShatter", 0x9A7FD8, 1.10f, 3.50f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_157",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("附体", "神念附体，从敌人视角看世界", AbilityEffectKind.Control, AbilityFxPattern.Projectile, "DetailedSoulLantern", "DetailedVoidDistortion", 0x8FC8C0, 0.70f, 2.00f, "stunned", 1),
                    new CodexSkill("借身", "短暂占据其身，敌人身不由己", AbilityEffectKind.Control, AbilityFxPattern.Projectile, "DetailedSoulLantern", "DetailedVoidDistortion", 0x8FC8C0, 0.90f, 2.00f, "stunned", 3),
                    new CodexSkill("夺神", "夺其心神，敌人任我驱使", AbilityEffectKind.Control, AbilityFxPattern.Projectile, "DetailedSoulLantern", "DetailedVoidDistortion", 0x8FC8C0, 1.10f, 2.00f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_158",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("拨弦", "轻拨心弦，敌人心底一颤", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedSoulChain", "DetailedSoulLantern", 0xA898C8, 0.70f, 2.50f, "weakened", 1),
                    new CodexSkill("颤心", "心弦震颤，敌人吐露真言", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedSoulChain", "DetailedSoulLantern", 0xA898C8, 0.90f, 2.50f, "weakened", 3),
                    new CodexSkill("倾吐", "心事倾泻，敌人崩溃痛哭", AbilityEffectKind.Debuff, AbilityFxPattern.Wave, "DetailedSoulChain", "DetailedSoulLantern", 0xA898C8, 1.10f, 3.00f, "weakened", 5))
            ),
            CodexTechniqueSet.Of("sprite_159",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("乱念", "万千念头乱窜，敌人愣神", AbilityEffectKind.Debuff, AbilityFxPattern.Burst, "DetailedVoidDistortion", "DetailedCompositeShockRings", 0x9A7FD8, 0.70f, 2.50f, "stunned", 1),
                    new CodexSkill("风暴", "思绪风暴席卷，敌人抱头", AbilityEffectKind.Debuff, AbilityFxPattern.Burst, "DetailedVoidDistortion", "DetailedCompositeShockRings", 0x9A7FD8, 0.90f, 2.50f, "stunned", 3),
                    new CodexSkill("满脑", "脑中念头满溢，什么也想不清", AbilityEffectKind.Debuff, AbilityFxPattern.Burst, "DetailedVoidDistortion", "DetailedCompositeShockRings", 0x9A7FD8, 1.10f, 3.00f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_160",
                new CodexTechniqueSlot(TechniqueId.Boon, TechniqueIds.DisplayName(TechniqueId.Boon),
                    new CodexSkill("众愈", "借众人意志温养己身", AbilityEffectKind.Heal, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedGlassShatter", 0xA898C8, 0.90f, 4.00f, "shield", 3),
                    new CodexSkill("同愈", "集体潜意识抚平创伤", AbilityEffectKind.Heal, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedGlassShatter", 0xA898C8, 1.10f, 4.00f, "shield", 5),
                    new CodexSkill("合疗", "众人心神合一，伤势尽愈", AbilityEffectKind.Heal, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedGlassShatter", 0xA898C8, 1.30f, 4.50f, "shield", 7)),
                new CodexTechniqueSlot(TechniqueId.Oracle, TechniqueIds.DisplayName(TechniqueId.Oracle),
                    new CodexSkill("借智", "借来众生的本能经验", AbilityEffectKind.Buff, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedGlassShatter", 0xA898C8, 0.70f, 4.00f, "rage", 1),
                    new CodexSkill("汇念", "众人念头汇入，招式信手拈来", AbilityEffectKind.Buff, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedGlassShatter", 0xA898C8, 0.90f, 4.00f, "rage", 3),
                    new CodexSkill("众能", "汇聚众能，战力暴涨", AbilityEffectKind.Buff, AbilityFxPattern.Field, "DetailedSoulChain", "DetailedGlassShatter", 0xA898C8, 1.10f, 4.50f, "rage", 5))
            ),
            CodexTechniqueSet.Of("sprite_161",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("诘问", "一句质问，敌人嘴像被封", AbilityEffectKind.Control, AbilityFxPattern.Wave, "DetailedHolyWheel", "DetailedGlassShatter", 0xFFD86A, 0.70f, 2.50f, "stunned", 1),
                    new CodexSkill("吐真", "吐出的全是实话，藏不住半分", AbilityEffectKind.Control, AbilityFxPattern.Wave, "DetailedHolyWheel", "DetailedGlassShatter", 0xFFD86A, 0.90f, 2.50f, "stunned", 3),
                    new CodexSkill("言灵", "言语成真，敌人无力说谎", AbilityEffectKind.Control, AbilityFxPattern.Wave, "DetailedHolyWheel", "DetailedGlassShatter", 0xFFD86A, 1.10f, 3.00f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_162",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("困心", "把敌人困进自己的恐惧幻境", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedAbyssRift", "DetailedSealArray", 0x7A5AA8, 0.70f, 2.50f, "stunned", 1),
                    new CodexSkill("幻狱", "幻境成狱，敌人反复经历恐惧", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedAbyssRift", "DetailedSealArray", 0x7A5AA8, 0.90f, 2.50f, "stunned", 3),
                    new CodexSkill("囚魂", "魂魄被囚，怎么都逃不出去", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "DetailedAbyssRift", "DetailedSealArray", 0x7A5AA8, 1.10f, 3.00f, "stunned", 5))
            ),
            CodexTechniqueSet.Of("sprite_163",
                new CodexTechniqueSlot(TechniqueId.Summon, TechniqueIds.DisplayName(TechniqueId.Summon),
                    new CodexSkill("分裂", "分出另一个自己，协同作战", AbilityEffectKind.Summon, AbilityFxPattern.Summon, "AtomOrb", "DetailedBloodMoon", 0x9A7FD8, 0.70f, 3.00f, "rage", 1),
                    new CodexSkill("分身", "分身成形，二人默契配合", AbilityEffectKind.Summon, AbilityFxPattern.Summon, "AtomOrb", "DetailedBloodMoon", 0x9A7FD8, 0.90f, 3.00f, "rage", 3),
                    new CodexSkill("另我", "另一个自己战力全开，并肩杀敌", AbilityEffectKind.Summon, AbilityFxPattern.Summon, "AtomOrb", "DetailedBloodMoon", 0x9A7FD8, 1.10f, 3.00f, "rage", 5))
            ),
            CodexTechniqueSet.Of("sprite_164",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("抹事", "让众人忘记刚才发生的事", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "AtomRune", "DetailedTimeHourglass", 0x9A7FD8, 0.70f, 4.50f, "weakened", 1),
                    new CodexSkill("忘迹", "连伤口来源都忘，众人茫然", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "AtomRune", "DetailedTimeHourglass", 0x9A7FD8, 0.90f, 4.50f, "weakened", 3),
                    new CodexSkill("空忆", "记忆成空白，无人记得发生过什么", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "AtomRune", "DetailedTimeHourglass", 0x9A7FD8, 1.10f, 4.50f, "weakened", 5))
            ),
            CodexTechniqueSet.Of("sprite_165",
                new CodexTechniqueSlot(TechniqueId.Hex, TechniqueIds.DisplayName(TechniqueId.Hex),
                    new CodexSkill("汇心", "众生的意识汇成一股", AbilityEffectKind.Control, AbilityFxPattern.Field, "AtomOrb", "DetailedHolyWheel", 0xA898C8, 0.70f, 4.50f, "stunned", 1),
                    new CodexSkill("同感", "杀意与担忧全汇成一个念头", AbilityEffectKind.Control, AbilityFxPattern.Field, "AtomOrb", "DetailedHolyWheel", 0xA898C8, 0.90f, 4.50f, "stunned", 3),
                    new CodexSkill("一心", "万心合一，共同进退", AbilityEffectKind.Control, AbilityFxPattern.Field, "AtomOrb", "DetailedHolyWheel", 0xA898C8, 1.10f, 4.50f, "stunned", 5)),
                new CodexTechniqueSlot(TechniqueId.Oracle, TechniqueIds.DisplayName(TechniqueId.Oracle),
                    new CodexSkill("淹没", "万念如海，淹没敌人的自我", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "AtomOrb", "DetailedHolyWheel", 0xA898C8, 0.90f, 4.50f, "weakened", 3),
                    new CodexSkill("夺志", "意志被众生念头冲散", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "AtomOrb", "DetailedHolyWheel", 0xA898C8, 1.10f, 4.50f, "weakened", 5),
                    new CodexSkill("失我", "自我消融，敌人如行尸走肉", AbilityEffectKind.Debuff, AbilityFxPattern.Field, "AtomOrb", "DetailedHolyWheel", 0xA898C8, 1.30f, 5.00f, "weakened", 7))
            ),
        };
    }
}
