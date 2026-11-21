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

        // === 年度信仰结算（v0.56.1 信仰能量系统）===
        // 信徒按可观测特征分三档，各自每年产出信仰值：
        //   真信徒 = 同教 + 同族 + 已觉醒（能感知神性）
        //   泛信徒 = 同教 + 同族 + 未觉醒（随大流）
        //   伪信徒 = 同教 + 异族（征服或利益带来的挂名）
        // 信仰独立存于 ds_faith，不再混进超能能量。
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

                    CountBelievers(actor, out int trueCount, out int devoutCount, out int falseCount);
                    if (trueCount + devoutCount + falseCount <= 0) continue;

                    float gain = trueCount * GeneCultivationConfig.FaithPerTrueBeliever
                               + devoutCount * GeneCultivationConfig.FaithPerDevoutBeliever
                               + falseCount * GeneCultivationConfig.FaithPerFalseBeliever;
                    if (gain <= 0f) continue;

                    CultivationData.AddFaith(actor, gain);
                    DSDebug.Verbose($"[VanillaIntegration] {actor.getName()} 收集信仰: +{gain:F1} (真{trueCount}/泛{devoutCount}/伪{falseCount})");
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 年度信仰结算失败: {e.Message}");
            }
        }

        /// <summary>按"同族 + 已觉醒"把同一宗教的信徒分成三档（不含神自己）。</summary>
        public static void CountBelievers(Actor pGod, out int pTrue, out int pDevout, out int pFalse)
        {
            pTrue = 0;
            pDevout = 0;
            pFalse = 0;
            if (pGod == null || pGod.religion == null) return;
            try
            {
                foreach (Actor unit in pGod.religion.getUnits())
                {
                    if (unit == null || unit == pGod || !unit.isAlive()) continue;
                    if (unit.asset != pGod.asset) { pFalse++; continue; }   // 异族：挂名
                    if (CultivationData.GetRealmTier(unit) > 0) pTrue++;     // 同族且觉醒：真信徒
                    else pDevout++;                                          // 同族未觉醒：随大流
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 信徒统计失败: {e.Message}");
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
