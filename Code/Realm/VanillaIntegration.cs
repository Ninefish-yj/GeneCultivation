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
        // 且已无调用方（RealmAbilities 改走全程序化演出 + DSAoEDamageManager 伤害）。

        // === 年度信仰结算：登神者收集信徒贡献的信仰能量 ===
        public static void AnnualFaithSettlement()
        {
            try
            {
                if (World.world == null || World.world.units == null) return;

                // 遍历所有11阶登神级单位
                foreach (var actor in World.world.units.units_only_alive)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier != 11) continue; // 只有登神级收集信仰
                    if (actor.religion == null) continue; // 没创教不收集

                    // 统计宗教信徒数量
                    int followerCount = actor.religion.countUnits();
                    if (followerCount <= 0) continue;

                    // 每个信徒贡献1信仰能量
                    int faithEnergy = followerCount;
                    CultivationData.SetEnergy(actor, CultivationData.GetEnergy(actor) + faithEnergy);

                    DSDebug.Verbose($"[VanillaIntegration] {actor.getName()} 收集信仰能量: +{faithEnergy} ({followerCount}个信徒)");
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[VanillaIntegration] 年度信仰结算失败: {e.Message}");
            }
        }

        // === 检查登神者是否满足突破真神级的信仰条件 ===
        public static bool HasEnoughFaithForGodhood(Actor actor)
        {
            try
            {
                if (actor == null || actor.religion == null) return false;
                int followerCount = actor.religion.countUnits();
                // 至少有200个信徒才能突破真神级
                return followerCount >= 200;
            }
            catch
            {
                return false;
            }
        }
    }
}
