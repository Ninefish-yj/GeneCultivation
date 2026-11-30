using System;
using Code.Core;
using Code.Data;

namespace Code.Realm
{
    public static class VanillaIntegration
    {
        private static bool _initialized = false;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            DSDebug.Verbose("[VanillaIntegration] 原版系统联动桥接初始化完成");
        }

        public static void TryCreateReligion(Actor actor)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier < 11) return;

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
                    if (actor.religion != null)
                    {
                        try { actor.religion = null; } catch (Exception) { }
                    }
                    DSDebug.Verbose($"[创教] {actor.getName()} 退出原宗教（创建者不是自己），准备自立教");
                }
                if (MapBox.instance == null || MapBox.instance.religions == null) { DSDebug.Verbose("[创教] 原版宗教系统不可用，跳过"); return; }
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


        public static void AnnualFaithSettlement()
        {
            try
            {
                if (World.world == null || World.world.units == null) return;

                foreach (var actor in World.world.units.units_only_alive)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier != 11 && tier != 12) continue;
                    if (actor.religion == null) continue;

                    BelieverCounts c = CountBelievers(actor);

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

        public enum BelieverTier
        {
            None = 0,
            False = 1,
            Lay = 2,
            True = 3,
            Devout = 4,
            Zealot = 5,
            Saint = 6,
        }

        public struct BelieverCounts
        {
            public int False;
            public int Lay;
            public int Sincere;
            public int Devout;
            public int Zealot;
            public int Saint;
            public int Total => False + Lay + Sincere + Devout + Zealot + Saint;
        }

        public static BelieverTier TierOfPiety(float piety)
        {
            if (piety >= 95f) return BelieverTier.Saint;
            if (piety >= 80f) return BelieverTier.Zealot;
            if (piety >= 60f) return BelieverTier.Devout;
            if (piety >= 40f) return BelieverTier.True;
            if (piety >= 20f) return BelieverTier.Lay;
            return BelieverTier.False;
        }

        public static BelieverTier ClassifyBeliever(Actor pUnit, Actor pGod)
        {
            if (pUnit == null || pGod == null) return BelieverTier.None;
            if (pUnit == pGod) return BelieverTier.None;
            return TierOfPiety(CultivationData.GetPiety(pUnit));
        }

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
                        bool onceDivine = CultivationData.GetFaith(god) > 0f || CultivationData.GetMartyrs(god) > 0;
                        if (!onceDivine) return;
                    }
                }

                if (TierOfPiety(CultivationData.GetPiety(pDead)) != BelieverTier.Saint) return;

                bool godFailed = !godAlive || !godHasDivinity || TryGetKiller(pDead) == god;
                if (godFailed)
                {
                    if (!GeneCultivationConfig.EnableApostasy) return;

                    float full = GeneCultivationConfig.FaithPerSaintBeliever * GeneCultivationConfig.MartyrFaithMultiplier;
                    float penalty = full * GeneCultivationConfig.ApostasyFaithPenaltyRatio;

                    if (godAlive)
                    {
                        if (penalty > 0f) CultivationData.AddFaith(god, -penalty);
                        CultivationData.AddApostates(god, 1);
                        int flawYears = (int)GeneCultivationConfig.DivineFlawYears;
                        if (flawYears > 0 && godHasDivinity) CultivationData.SetDivineFlaw(god, flawYears);
                    }
                    else
                    {
                        CultivationData.AddApostates(pDead, 1);
                    }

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
                    return;
                }

                if (!godHasDivinity) return;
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
            }
            return null;
        }

        public static bool HasEnoughFaithForGodhood(Actor actor)
        {
            try
            {
                if (actor == null) return false;
                float need = GeneCultivationConfig.GodhoodFaithThreshold;
                if (need <= 0f) return true;
                return CultivationData.GetFaith(actor) >= need;
            }
            catch
            {
                return false;
            }
        }
    }
}
