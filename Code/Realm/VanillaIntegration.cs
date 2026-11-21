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
        /// 按个人虔诚度判定档位（不含神自己）。
        /// 不读境界：修为高低不等于信得深浅，9 阶强者照样可能是伪信徒。
        /// </summary>
        public static BelieverTier ClassifyBeliever(Actor pUnit, Actor pGod)
        {
            if (pUnit == null || pGod == null) return BelieverTier.None;
            if (pUnit == pGod) return BelieverTier.None;

            float piety = CultivationData.GetPiety(pUnit);
            if (piety >= 95f) return BelieverTier.Saint;    // 圣徒
            if (piety >= 80f) return BelieverTier.Zealot;   // 狂信徒
            if (piety >= 60f) return BelieverTier.Devout;   // 虔信徒
            if (piety >= 40f) return BelieverTier.True;     // 真信徒
            if (piety >= 20f) return BelieverTier.Lay;      // 泛信徒
            return BelieverTier.False;                      // 伪信徒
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

        // === 殉道结算：圣徒死亡 → 一次性转化为信仰 ===
        // 与年度结算分离：殉道不是档位、不占人头、不年年产出，只在死亡那一刻兑现，
        // 兑现额 = 圣徒年产 × MartyrFaithMultiplier（默认 10 年份额 = 200）。
        public static void MartyrOnDeath(Actor pDead)
        {
            try
            {
                if (pDead == null) return;
                if (GeneCultivationConfig.MartyrFaithMultiplier <= 0f) return;

                var religion = pDead.religion;
                if (religion == null) return;

                long creatorId = religion.data.creator_id;
                if (creatorId <= 0) return;

                Actor god = ActorLookup.ById(creatorId);
                if (god == null || god == pDead || !god.isAlive()) return;

                int godTier = CultivationData.GetRealmTier(god);
                if (godTier != 11 && godTier != 12) return; // 只有登神/真神收殉道

                if (ClassifyBeliever(pDead, god) != BelieverTier.Saint) return;

                float gain = GeneCultivationConfig.FaithPerSaintBeliever * GeneCultivationConfig.MartyrFaithMultiplier;
                if (gain <= 0f) return;

                CultivationData.AddFaith(god, gain);
                CultivationData.AddMartyrs(god, 1);
                DSDebug.Verbose($"[VanillaIntegration] 殉道：{pDead.getName()} 为「{religion.name}」殉道，{god.getName()} +{gain:F1} 信仰");
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 殉道结算失败: {e.Message}");
            }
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
