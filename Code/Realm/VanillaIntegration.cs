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

        // === 年度信仰结算（v0.56.2：五档信徒）===
        // 信仰阶梯：伪信徒 < 真信徒 < 虔信徒 < 狂信徒 < 殉道者
        //   伪信徒 = 异族挂名（征服或利益带来）
        //   真信徒 = 同族 + 未觉醒（真信，但没有感知神性的能力）
        //   虔信徒 = 同族 + 觉醒（未达狂信阶位）
        //   狂信徒 = 同族 + 觉醒达到 ZealotRealmTier（神性共振最强）
        //   殉道者 = 狂信徒死亡时的一次性转化，不占存量，见 MartyrOnDeath
        // 前四档是存量、每年产出；殉道者只在死亡那一刻兑现。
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

                    CountBelievers(actor, out int falseCount, out int trueCount, out int devoutCount, out int zealotCount);
                    if (falseCount + trueCount + devoutCount + zealotCount <= 0) continue;

                    float gain = falseCount * GeneCultivationConfig.FaithPerFalseBeliever
                               + trueCount * GeneCultivationConfig.FaithPerTrueBeliever
                               + devoutCount * GeneCultivationConfig.FaithPerDevoutBeliever
                               + zealotCount * GeneCultivationConfig.FaithPerZealotBeliever;
                    if (gain <= 0f) continue;

                    CultivationData.AddFaith(actor, gain);
                    DSDebug.Verbose($"[VanillaIntegration] {actor.getName()} 收集信仰: +{gain:F1} (伪{falseCount}/真{trueCount}/虔{devoutCount}/狂{zealotCount})");
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 年度信仰结算失败: {e.Message}");
            }
        }

        /// <summary>信徒档位（存量四档；殉道者是一次性事件，不在枚举内）。</summary>
        public enum BelieverTier
        {
            None = 0,
            False = 1,   // 伪信徒
            True = 2,    // 真信徒
            Devout = 3,  // 虔信徒
            Zealot = 4,  // 狂信徒
        }

        /// <summary>按"同族 + 觉醒阶位"判定单个信徒档位（不含神自己）。</summary>
        public static BelieverTier ClassifyBeliever(Actor pUnit, Actor pGod)
        {
            if (pUnit == null || pGod == null) return BelieverTier.None;
            if (pUnit == pGod) return BelieverTier.None;
            if (pUnit.asset != pGod.asset) return BelieverTier.False;   // 异族：挂名
            int unitTier = CultivationData.GetRealmTier(pUnit);
            if (unitTier <= 0) return BelieverTier.True;                // 同族未觉醒：真信
            if (unitTier >= GeneCultivationConfig.ZealotRealmTier) return BelieverTier.Zealot;
            return BelieverTier.Devout;                                 // 同族觉醒：感知神性，虔信
        }

        /// <summary>把同一宗教的存活信徒按四档统计（不含神自己；殉道者由死亡事件另行计数）。</summary>
        public static void CountBelievers(Actor pGod, out int pFalse, out int pTrue, out int pDevout, out int pZealot)
        {
            pFalse = 0;
            pTrue = 0;
            pDevout = 0;
            pZealot = 0;
            if (pGod == null || pGod.religion == null) return;
            try
            {
                foreach (Actor unit in pGod.religion.getUnits())
                {
                    if (unit == null || unit == pGod || !unit.isAlive()) continue;
                    switch (ClassifyBeliever(unit, pGod))
                    {
                        case BelieverTier.False: pFalse++; break;
                        case BelieverTier.True: pTrue++; break;
                        case BelieverTier.Devout: pDevout++; break;
                        case BelieverTier.Zealot: pZealot++; break;
                    }
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 信徒统计失败: {e.Message}");
            }
        }

        // === 殉道结算：狂信徒死亡 → 一次性转化为信仰 ===
        // 与年度结算分离：殉道者不占人头、不年年产出，只在死亡那一刻兑现，
        // 兑现额 = 狂信徒年产 × MartyrFaithMultiplier（默认 20 年份额）。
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

                if (ClassifyBeliever(pDead, god) != BelieverTier.Zealot) return;

                float gain = GeneCultivationConfig.FaithPerZealotBeliever * GeneCultivationConfig.MartyrFaithMultiplier;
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
