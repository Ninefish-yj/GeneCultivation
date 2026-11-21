using System;
using Code.Core;
using Code.Data;

namespace Code.Realm
{
    /// <summary>
    /// 原版系统联动桥接：宗教/灾难/经济
    /// 全部用原版公开API，不用反射
    /// </summary>
    public static class VanillaIntegration
    {
        private static bool _initialized = false;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            DSDebug.Verbose("[VanillaIntegration] 原版系统联动桥接初始化完成");
        }

        // === 宗教联动：10阶以上超能者自动创建宗教 ===
        public static void TryCreateReligion(Actor actor)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier < 11) return; // v0.47.85：11阶登神级才创教（10阶不再误触发）

                // v0.47.71：原版 Religion.newReligion 会直接访问 actor.subspecies / actor.kingdom，
                // 任一为 null 就抛 NRE → 被下面 catch 吞掉 → 看起来"没创教"。先显式判断并记录原因。
                // v0.47.80：已有宗教时区分创建者
                //   创建者不是他 → 退出原宗教，自立新教
                //   创建者就是他 → 11阶顺位成为该宗教的神明（沿用，不重复创教）
                if (actor.religion != null)
                {
                    long creatorId = actor.religion.data.creator_id;
                    if (creatorId == actor.getID())
                    {
                        Code.Realm.ReligionRecallRite.AttachTo(actor.religion);
                        DSDebug.Verbose($"[创教] {actor.getName()} 自己就是「{actor.religion.name}」的创建者，顺位成为神明");
                        return;
                    }

                    try { actor.setReligion(null); }
                    catch (Exception)
                    {
                        try { actor.forgetReligion(); } catch (Exception) { }
                    }
                    // 兜底：原版 setReligion(null) 内部 unitAdded(null) 可能抛异常，导致仍绑定旧宗教
                    if (actor.religion != null)
                    {
                        try { actor.religion = null; } catch (Exception) { }
                    }
                    DSDebug.Verbose($"[创教] {actor.getName()} 退出原宗教（创建者不是自己），准备自立教");
                }
                if (MapBox.instance == null || MapBox.instance.religions == null) { DSDebug.Verbose("[创教] 原版宗教系统不可用，跳过"); return; }
                // v0.47.72：无王国也能创教（ReligionKingdomlessPatch 接管无王国分支）
                if (actor.subspecies == null) { DSDebug.Verbose($"[创教] {actor.getName()} 无亚种，跳过"); return; }

                Code.Realm.ReligionRecallRite.Register();
                var religion = MapBox.instance.religions.newReligion(actor, true);
                if (religion != null) Code.Realm.ReligionRecallRite.AttachTo(religion);
                if (religion != null && actor.religion != null)
                {
                    DSDebug.Verbose($"[创教] {actor.getName()} 创建宗教成功：{religion.name}");
                }
                else
                {
                    DSDebug.Verbose($"[创教] {actor.getName()} 创教后仍未绑定宗教（religion={religion != null}）");
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 创教失败: {e.Message}");
            }
        }

        // v0.21.46 移除 SpawnTornado/SpawnMeteorite/SpawnEarthquake：原版灾难机制含原版特效贴图，
        // 且已无调用方（超能演出改走图鉴程序化特效 + DSAoEDamageManager 伤害）。

        // === 年度信仰结算（v0.56.4：六档信徒，按虔诚度判定）===
        // 信仰阶梯：伪信徒 < 泛信徒 < 真信徒 < 虔信徒 < 狂信徒 < 圣徒 →（死亡）殉道
        // 档位只由「个人虔诚度 ds_piety（0~100）」决定，与境界、战力无关：
        //   境界是修为，虔诚是信得有多深，两者不该挂钩——9 阶强者可以是伪信徒，
        //   凡人老妇也可以是圣徒。
        // 虔诚度每年按可观测处境沉淀：在教时间、同族、定居、能否感知神性。
        // 殉道 = 圣徒死亡时的一次性转化，不占存量，见 MartyrOnDeath。
        // 信仰独立存于 ds_faith，不混进超能能量。
        public static void AnnualFaithSettlement()
        {
            try
            {
                if (World.world == null || World.world.units == null) return;

                // 登神级与真神级都收香火（13 阶超神已不需要）
                foreach (var actor in World.world.units.units_only_alive)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier != 11 && tier != 12) continue;
                    if (actor.religion == null) continue; // 没创教不收集

                    BelieverCounts c = CountBelievers(actor);

                    // 神性瑕疵在本次结算用过之后再递减：默认 10 年正好影响 10 次年度结算
                    int flaw = CultivationData.GetDivineFlaw(actor);
                    if (flaw > 0) CultivationData.SetDivineFlaw(actor, flaw - 1);
                    if (c.Total <= 0) continue;

                    float gain = c.False * GeneCultivationConfig.FaithPerFalseBeliever
                               + c.Lay * GeneCultivationConfig.FaithPerLayBeliever
                               + c.Sincere * GeneCultivationConfig.FaithPerTrueBeliever
                               + c.Devout * GeneCultivationConfig.FaithPerDevoutBeliever
                               + c.Zealot * GeneCultivationConfig.FaithPerZealotBeliever
                               + c.Saint * GeneCultivationConfig.FaithPerSaintBeliever;
                    if (gain <= 0f) continue;

                    CultivationData.AddFaith(actor, gain);
                    DSDebug.Verbose($"[VanillaIntegration] {actor.getName()} 收集信仰: +{gain:F1} (伪{c.False}/泛{c.Lay}/真{c.Sincere}/虔{c.Devout}/狂{c.Zealot}/圣{c.Saint})");
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 年度信仰结算失败: {e.Message}");
            }
        }

        /// <summary>信徒档位（六档存量；殉道是一次性事件，不在枚举内）。</summary>
        public enum BelieverTier
        {
            None = 0,
            False = 1,   // 伪信徒
            Lay = 2,     // 泛信徒
            True = 3,    // 真信徒
            Devout = 4,  // 虔信徒
            Zealot = 5,  // 狂信徒
            Saint = 6,   // 圣徒
        }

        /// <summary>一次统计出来的六档人数（避免一长串 out 参数）。</summary>
        public struct BelieverCounts
        {
            public int False;    // 伪
            public int Lay;      // 泛
            public int Sincere;  // 真
            public int Devout;   // 虔
            public int Zealot;   // 狂
            public int Saint;    // 圣
            public int Total => False + Lay + Sincere + Devout + Zealot + Saint;
        }

        /// <summary>
        /// 只按虔诚度分档（不涉及神，故神已死时同样可判定）。
        /// </summary>
        public static BelieverTier TierOfPiety(float piety)
        {
            if (piety >= 95f) return BelieverTier.Saint;    // 圣徒
            if (piety >= 80f) return BelieverTier.Zealot;   // 狂信徒
            if (piety >= 60f) return BelieverTier.Devout;   // 虔信徒
            if (piety >= 40f) return BelieverTier.True;     // 真信徒
            if (piety >= 20f) return BelieverTier.Lay;      // 泛信徒
            return BelieverTier.False;                      // 伪信徒
        }

        /// <summary>
        /// 按个人虔诚度判定档位（不含神自己）。
        /// 不读境界：修为高低不等于信得深浅，9 阶强者照样可能是伪信徒。
        /// </summary>
        public static BelieverTier ClassifyBeliever(Actor pUnit, Actor pGod)
        {
            if (pUnit == null || pGod == null) return BelieverTier.None;
            if (pUnit == pGod) return BelieverTier.None;
            return TierOfPiety(CultivationData.GetPiety(pUnit));
        }

        /// <summary>
        /// 每年推进一次个人虔诚度（0~100）。
        /// 增长来自可观测的信仰行为与处境，而不是修为：
        ///   +1 基础（仍在教内、还活着）
        ///   +1 同族（血脉亲和）
        ///   +1 定居（有城市可去礼拜，游荡者难沉淀）
        ///   +2 已觉醒（能感知神性，信仰有实证）
        ///   -2 异族且未觉醒（纯挂名，逐年流失）
        /// 首次登记给 40（真信徒起点），避免老存档全员伪信徒。
        /// </summary>
        public static void UpdatePiety(Actor pUnit, Actor pGod)
        {
            if (pUnit == null || pGod == null || pUnit == pGod) return;
            try
            {
                float cur = CultivationData.GetPiety(pUnit);
                if (cur <= 0f) cur = 40f;

                bool sameSpecies = pUnit.asset == pGod.asset;
                bool awakened = CultivationData.GetRealmTier(pUnit) > 0;
                bool settled = pUnit.city != null;

                float delta = 1f;
                if (sameSpecies) delta += 1f;
                if (settled) delta += 1f;
                if (awakened) delta += 2f;
                if (!sameSpecies && !awakened) delta -= 2f;
                // 神性瑕疵期间（堕圣之后），全教虔诚度年增长 -1：神格蒙尘，人心浮动
                if (CultivationData.GetDivineFlaw(pGod) > 0) delta -= 1f;

                delta *= GeneCultivationConfig.PietyGrowthMultiplier;
                float next = cur + delta;
                if (next < 0f) next = 0f;
                if (next > 100f) next = 100f;
                CultivationData.SetPiety(pUnit, next);
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 虔诚度更新失败: {e.Message}");
            }
        }

        /// <summary>
        /// 把同一宗教的存活信徒按六档统计（不含神自己；殉道由死亡事件另行计数）。
        /// pUpdatePiety 为 true 时先推进一年虔诚度再分类，一次遍历完成。
        /// </summary>
        public static BelieverCounts CountBelievers(Actor pGod, bool pUpdatePiety = true)
        {
            var counts = new BelieverCounts();
            if (pGod == null || pGod.religion == null) return counts;
            try
            {
                foreach (Actor unit in pGod.religion.getUnits())
                {
                    if (unit == null || unit == pGod || !unit.isAlive()) continue;
                    if (pUpdatePiety) UpdatePiety(unit, pGod);
                    switch (ClassifyBeliever(unit, pGod))
                    {
                        case BelieverTier.False: counts.False++; break;
                        case BelieverTier.Lay: counts.Lay++; break;
                        case BelieverTier.True: counts.Sincere++; break;
                        case BelieverTier.Devout: counts.Devout++; break;
                        case BelieverTier.Zealot: counts.Zealot++; break;
                        case BelieverTier.Saint: counts.Saint++; break;
                    }
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 信徒统计失败: {e.Message}");
            }
            return counts;
        }

        // === 圣徒死亡结算：殉道 or 堕圣（v0.56.5）===
        // 殉道 = 神还在，信徒的死是献祭，一次性兑现信仰。
        // 堕圣 = 神已失格（神死 / 神亲手杀了自己信徒），最虔诚者的死变成背叛：
        //        信仰倒扣、叛道 +1、同教区虔诚度集体下滑、神格蒙尘若干年。
        //        路西法的前提是"期望落空"——所以触发只认神的行为，不猜信徒内心。
        public static void DeathSettlement(Actor pDead)
        {
            try
            {
                if (pDead == null) return;
                var religion = pDead.religion;
                if (religion == null) return;

                long creatorId = religion.data.creator_id;
                if (creatorId <= 0) return;

                Actor god = ActorLookup.ById(creatorId);
                if (god == pDead) return;

                bool godAlive = god != null && god.isAlive();
                bool godHasDivinity = false;
                if (godAlive)
                {
                    int godTier = CultivationData.GetRealmTier(god);
                    godHasDivinity = godTier == 11 || godTier == 12;
                    if (!godHasDivinity)
                    {
                        // 神格跌落：如今不是登神/真神，但有信仰或殉道积累 → 曾经是神，如今失格
                        bool onceDivine = CultivationData.GetFaith(god) > 0f || CultivationData.GetMartyrs(god) > 0;
                        if (!onceDivine) return; // 从没登过神，不参与结算
                    }
                }

                // 只有圣徒够格：最虔诚的人，才最有资格失望
                if (TierOfPiety(CultivationData.GetPiety(pDead)) != BelieverTier.Saint) return;

                bool godFailed = !godAlive || !godHasDivinity || TryGetKiller(pDead) == god;
                if (godFailed)
                {
                    if (!GeneCultivationConfig.EnableApostasy) return;

                    // 倒扣信仰：以殉道全额为基准，默认倒扣半个殉道份额
                    float full = GeneCultivationConfig.FaithPerSaintBeliever * GeneCultivationConfig.MartyrFaithMultiplier;
                    float penalty = full * GeneCultivationConfig.ApostasyFaithPenaltyRatio;

                    if (godAlive)
                    {
                        if (penalty > 0f) CultivationData.AddFaith(god, -penalty);
                        CultivationData.AddApostates(god, 1);
                        // 瑕疵只在仍具神格时挂：年度结算只跑 11/12 阶，低阶神挂着会永不消退
                        int flawYears = (int)GeneCultivationConfig.DivineFlawYears;
                        if (flawYears > 0 && godHasDivinity) CultivationData.SetDivineFlaw(god, flawYears);
                    }
                    else
                    {
                        // 神已陨落：没有收益方，叛道只记在死者身上留痕
                        CultivationData.AddApostates(pDead, 1);
                    }

                    // 教区连带：一个圣徒背教，一整个教区跟着松动
                    float spread = GeneCultivationConfig.ApostasyPietySpread;
                    if (spread > 0f)
                    {
                        foreach (Actor unit in religion.getUnits())
                        {
                            if (unit == null || unit == pDead || !unit.isAlive()) continue;
                            float piety = CultivationData.GetPiety(unit);
                            if (piety <= 0f) continue;
                            CultivationData.SetPiety(unit, piety - spread);
                        }
                    }

                    string godName = god != null ? god.getName() : "已陨之神";
                    DSDebug.Verbose($"[VanillaIntegration] 堕圣：{pDead.getName()} 背弃「{godName}」，信仰 -{penalty:F1}，神格蒙尘 {GeneCultivationConfig.DivineFlawYears:F0} 年");
                    return; // 失格者的死不产生殉道收益
                }

                if (!godHasDivinity) return; // 神格已失，没有殉道收益
                if (GeneCultivationConfig.MartyrFaithMultiplier <= 0f) return;

                float gain = GeneCultivationConfig.FaithPerSaintBeliever * GeneCultivationConfig.MartyrFaithMultiplier;
                if (gain <= 0f) return;

                CultivationData.AddFaith(god, gain);
                CultivationData.AddMartyrs(god, 1);
                DSDebug.Verbose($"[VanillaIntegration] 殉道：{pDead.getName()} 为「{religion.name}」殉道，{god.getName()} +{gain:F1} 信仰");
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 圣徒死亡结算失败: {e.Message}");
            }
        }

        /// <summary>
        /// 读取击杀者（可选增强）。原版未公开稳定接口，反射失败即返回 null，
        /// 此时只保留"神已陨落"这一条堕圣触发，不影响主流程。
        /// </summary>
        private static Actor TryGetKiller(Actor pDead)
        {
            try
            {
                var t = pDead.GetType();
                var m = t.GetMethod("getKiller",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance,
                    null, Type.EmptyTypes, null);
                if (m != null && m.ReturnType == typeof(Actor)) return m.Invoke(pDead, null) as Actor;
            }
            catch (Exception)
            {
                // 反射不可用：降级为仅"神死"触发
            }
            return null;
        }

        // === 检查登神者是否满足突破真神级的信仰条件 ===
        public static bool HasEnoughFaithForGodhood(Actor actor)
        {
            try
            {
                if (actor == null) return false;
                float need = GeneCultivationConfig.GodhoodFaithThreshold;
                if (need <= 0f) return true; // 0 = 不设门槛
                return CultivationData.GetFaith(actor) >= need;
            }
            catch
            {
                return false;
            }
        }
    }
}
