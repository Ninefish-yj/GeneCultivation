// ============================================================

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using Code.Combat.Fx;

namespace Code.Realm
{
    /// <summary>境界事件类型</summary>
    public enum RealmEventType
    {
        Breakthrough,      // 突破事件
        RuleBacklash, // 规则反噬事件
        HeavenVision,      // 天地异象
        DivineRevelation,  // 神启事件
        WorldAnomaly       // 世界异常
    }

    /// <summary>境界事件定义</summary>
    public class RealmEvent
    {
        public int RequiredTier;        // 触发境界
        public RealmEventType Type;     // 事件类型
        public string Id;                // 事件ID
        public string Name;              // 事件名称
        public string Description;       // 事件描述
        public float Damage;             // 事件伤害（天劫用）
        public float EnergyBonus;        // 事件能量奖励
        public bool IsGlobal;            // 是否全局事件
    }

    public static class RealmEvents
    {
        private static readonly Dictionary<int, List<RealmEvent>> _eventsByTier = new Dictionary<int, List<RealmEvent>>();
        private static readonly List<RealmEvent> _activeEvents = new List<RealmEvent>();
        private static bool _initialized = false;

        /// <summary>初始化所有境界事件</summary>
        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            // 8阶 干涉者 - 规则反噬
            RegisterEvent(new RealmEvent
            {
                RequiredTier = 8,
                Type = RealmEventType.RuleBacklash,
                Id = "ds_event_law_tribulation",
                Name = UILocalization.Get("event_rule_backlash"),
                Description = UILocalization.Get("event_rule_backlash_desc"),
                Damage = 500f,
                EnergyBonus = 10000f,
                IsGlobal = false
            });

            // 10阶 使徒级 - 空间撕裂异象
            RegisterEvent(new RealmEvent
            {
                RequiredTier = 10,
                Type = RealmEventType.WorldAnomaly,
                Id = "ds_event_space_tear",
                Name = UILocalization.Get("event_space_tear"),
                Description = UILocalization.Get("event_space_tear_desc"),
                Damage = 200f,
                EnergyBonus = 30000f,
                IsGlobal = false
            });

            // 11阶 登神级 - 登神降临（全局事件）。
            // v0.18.68：原名误用 event_superbody_descend（"超神级降临"，超神级是13阶名），
            // 11阶登神级事件改用自己的"登神降临"文案，与阶位语义对齐。
            RegisterEvent(new RealmEvent
            {
                RequiredTier = 11,
                Type = RealmEventType.DivineRevelation,
                Id = "ds_event_sanctuary_global",
                Name = UILocalization.Get("event_apotheosis_descend"),
                Description = UILocalization.Get("event_apotheosis_descend_desc"),
                Damage = 0f,
                EnergyBonus = 50000f,
                IsGlobal = true
            });

            // 12阶 真神级 - 维度风暴（全局事件）
            RegisterEvent(new RealmEvent
            {
                RequiredTier = 12,
                Type = RealmEventType.RuleBacklash,
                Id = "ds_event_gene_tribulation",
                Name = UILocalization.Get("event_gene_tribulation"),
                Description = UILocalization.Get("event_gene_tribulation_desc"),
                Damage = 2000f,
                EnergyBonus = 100000f,
                IsGlobal = true
            });

            // 13阶 超神级 - 真神降世（全局事件）
            RegisterEvent(new RealmEvent
            {
                RequiredTier = 13,
                Type = RealmEventType.DivineRevelation,
                Id = "ds_event_zhenshen",
                Name = UILocalization.Get("event_truegod_descend"),
                Description = UILocalization.Get("event_truegod_descend_desc"),
                Damage = 0f,
                EnergyBonus = 500000f,
                IsGlobal = true
            });

            DSDebug.Verbose("境界专属事件初始化完成，共" + _eventsByTier.Count + "个境界有事件");
        }

        private static void RegisterEvent(RealmEvent realmEvent)
        {
            if (!_eventsByTier.ContainsKey(realmEvent.RequiredTier))
                _eventsByTier[realmEvent.RequiredTier] = new List<RealmEvent>();

            _eventsByTier[realmEvent.RequiredTier].Add(realmEvent);
        }

        /// <summary>突破时触发事件</summary>
        public static void OnBreakthrough(Actor actor, int newTier)
        {
            if (actor == null || !actor.isAlive()) return;

            // v0.18.83 神系回归池：登神级(11)/真神(12)/超神(13)突破瞬间自动快照入池（跨存档，席位轮换）
            if (newTier >= 11 && newTier <= 13)
            {
                try { Code.Realm.TrueGodManager.AutoEnshrineGod(actor); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 自动入池异常: " + dsEx.Message); }
            }

            if (!_eventsByTier.ContainsKey(newTier)) return;

            foreach (var evt in _eventsByTier[newTier])
            {
                TriggerEvent(actor, evt);
            }
        }

        /// <summary>安全造成伤害（用反射调用getHit，避免访问权限问题）</summary>
        private static void SafeDealDamage(Actor actor, float damage)
        {
            if (actor == null || !actor.isAlive() || damage <= 0f) return;
            try
            {
                // 尝试用反射调用getHit方法
                MethodInfo getHitMethod = typeof(Actor).GetMethod("getHit",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    null,
                    new Type[] { typeof(float), typeof(bool), typeof(int), typeof(BaseSimObject), typeof(bool), typeof(bool), typeof(bool) },
                    null);
                
                if (getHitMethod != null)
                {
                    getHitMethod.Invoke(actor, new object[] { damage, false, 0, null, false, false, false });
                    return;
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[境界事件] 反射调用getHit失败: " + e.Message);
            }
            
            // 回退：直接扣除生命值（0.51.x 公开 API：getHealth/setHealth）
            try
            {
                int currentHp = actor.getHealth();
                actor.setHealth(currentHp - (int)damage);
                return;
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[境界事件] 直接修改生命值失败: " + e.Message);
            }
        }

        /// <summary>触发事件</summary>
        private static void TriggerEvent(Actor actor, RealmEvent evt)
        {
            // 使用事件管理器记录事件（供图鉴面板显示，减少控制台刷屏，个人史诗风格）
            // 世界异象事件（如空间撕裂）：标题=事件名，描述=触发者+事件描述
            // 普通突破/其他事件：标题=事件名，描述=突破格式
            string eventTitle = evt.Name;
            string eventDesc;
            
            if (evt.Type == RealmEventType.WorldAnomaly)
            {
                // 世界异象：描述包含触发者名字
                eventDesc = string.Format("{0}引发了{1}。{2}", Code.Realm.TitleSuffixManager.GetBaseName(actor), evt.Name, evt.Description);
            }
            else
            {
                // 普通事件：用突破格式（{2} 用突破名而非阶名，避免"超神级突破至超神级"同级观感）。
                // v0.18.68：{0} 传纯本名（剥掉基因称号与境界后缀），配合文案"{0}突破至{1}阶，{2}…"
                // 避免显示成"Stettetaus-登神级登神圣化"这类重复拗口。
                eventDesc = string.Format(UILocalization.Get("event_breakthrough"),
                    TitleSuffixManager.ExtractBaseName(actor.getName()), evt.RequiredTier,
                    UILocalization.Get($"Divine_{evt.RequiredTier}_breakthrough"));
            }

            DSEventManager.RecordEvent(
                evt.Type == RealmEventType.RuleBacklash ? DSEventType.RuleBacklash :
                evt.Type == RealmEventType.WorldAnomaly ? DSEventType.Disaster :
                evt.IsGlobal ? DSEventType.Divine : DSEventType.Breakthrough,
                eventTitle,
                eventDesc,
                Code.Realm.TitleSuffixManager.GetBaseName(actor),
                ActorDataAccessor.GetData(actor).id, evt.RequiredTier, actor);

            // 规则反噬伤害
            if (evt.Damage > 0f)
            {
                SafeDealDamage(actor, evt.Damage);

                // 如果单位死亡，记录警告
                if (!actor.isAlive())
                {
                    DSEventManager.RecordEvent(
                        DSEventType.Warning,
                        UILocalization.Get("event_gene_collapse"),
                        string.Format(UILocalization.Get("event_backfire"), Code.Realm.TitleSuffixManager.GetBaseName(actor), evt.Name),
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, 0, actor);
                    return;
                }
            }

            // 能量奖励
            if (evt.EnergyBonus > 0f)
            {
                float currentEnergy = CultivationData.GetEnergy(actor);
                CultivationData.SetEnergy(actor, currentEnergy + evt.EnergyBonus);
            }

            // 全局事件效果
            if (evt.IsGlobal)
            {
                ApplyGlobalEventEffect(actor, evt);
            }

            // v0.27.30 天地异象（自然现象）：登神降临/维度风暴/真神降世引发陨石坠海填陆——
            // 天降火焰陨石砸向海面 → 撞击爆点 → 岩浆翻涌 → 冷却成陆地（11 阶=1 颗 / 12 阶=3 颗 / 13 阶=陨石雨）
            if (evt.IsGlobal && evt.RequiredTier >= 11)
            {
                try { SpawnLandfallPhenomenon(actor, evt.RequiredTier); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[天地异象] " + dsEx.Message); }
            }

            // 特殊事件效果
            ApplySpecialEventEffect(actor, evt);

            // 添加到活跃事件列表
            _activeEvents.Add(evt);
        }

        // ==================== v0.27.30 天地异象：陨石坠海填陆（自然现象演出） ====================

        /// <summary>晋升突破引发天降陨石（纯表现 + 地形改造，不伤害单位；落点优先海面）。</summary>
        private static void SpawnLandfallPhenomenon(Actor actor, int tier)
        {
            if (World.world == null || actor == null) return;
            int count = tier >= 13 ? 6 : tier >= 12 ? 3 : 1;   // 13 超神=陨石雨 / 12 真神=3 连陨 / 11 登神=单陨
            Vector2 basePos = actor.current_position;
            for (int i = 0; i < count; i++)
            {
                Vector2 target = FindSeaFallTarget(basePos, tier);
                CombatFxDirector.Schedule(i * 0.4f, () => LandfallMeteor(target));
            }
        }

        /// <summary>在晋升者周围找海面落点（半径 8~26 格，10 次随机尝试），找不到退回晋升者位置。</summary>
        private static Vector2 FindSeaFallTarget(Vector2 basePos, int tier)
        {
            try
            {
                int maxR = tier >= 13 ? 26 : tier >= 12 ? 20 : 14;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    float ang = UnityEngine.Random.value * Mathf.PI * 2f;
                    float r = 8f + UnityEngine.Random.value * (maxR - 8f);
                    Vector2 p = basePos + new Vector2(Mathf.Cos(ang) * r, Mathf.Sin(ang) * r);
                    WorldTile t = World.world.GetTileSimple((int)p.x, (int)p.y);
                    if (t != null && t.Type != null && t.Type.liquid) return p;   // 优先砸海面
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return basePos;
        }

        /// <summary>单颗陨石：高空火焰球坠落（拖尾）→ 撞击爆点（冲击波+慢动作+震屏）→ 岩浆翻涌 → 填海造陆。</summary>
        private static void LandfallMeteor(Vector2 target)
        {
            try
            {
                CombatFxArt.EnsureInit();
                if (CombatFxArt.Burst == null || CombatFxArt.Shocks == null || CombatFxArt.Rings == null) return;
                if (World.world == null || World.world.GetTileSimple((int)target.x, (int)target.y) == null) return;

                Vector2 start = new Vector2(target.x, target.y + 7f);   // 高空起点
                float dur = 0.45f;
                Vector2 vel = (target - start) / dur;
                Color fire0 = new Color(1f, 0.55f, 0.15f);   // 橙黄
                Color fire1 = new Color(1f, 0.25f, 0.05f);   // 炽红
                Color fire2 = new Color(0.9f, 0.1f, 0.02f);  // 暗红

                // 陨石本体：高亮燃烧球（Burst 图元 + 火焰渐变，高速下坠带重力加速）
                var meteor = CombatFxCore.Spawn(new[] { CombatFxArt.Burst }, start, 1f / 21f, dur + 0.25f, FxLayer.Top, 40);
                if (meteor != null)
                {
                    meteor.Sized(1.1f, 0.55f);                                  // 坠落中略缩
                    meteor.Moving(vel, 0f, 0f, 9.8f);                           // 重力加速下坠
                    meteor.Color(fire0, fire1, fire2);
                    meteor.Spin = 220f;                                          // 高速自旋
                }

                // 火焰拖尾：多颗小型火焰粒子沿轨迹（SoulFlame 火苗）
                for (int k = 0; k < 5; k++)
                {
                    var trail = CombatFxCore.Spawn(new[] { CombatFxArt.SoulFlame }, start + new Vector2(
                        (UnityEngine.Random.value - 0.5f) * 0.4f,
                        (UnityEngine.Random.value - 0.5f) * 0.4f), 1f / 32f, dur + 0.15f, FxLayer.Top, 30);
                    if (trail != null)
                    {
                        trail.Sized(0.5f - k * 0.07f, 0.12f);
                        trail.Moving(vel + new Vector2((UnityEngine.Random.value - 0.5f) * 1.5f, 0f), 0f, 0.3f, 6f);
                        trail.Color(fire0, fire1, fire2, new Color(0.5f, 0f, 0f, 0f));
                    }
                }

                // 撞击：0.45s 后落点爆点 + 填海造陆
                CombatFxDirector.Schedule(dur, () =>
                {
                    try { LandfallImpact(target); }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[陨石撞击] " + dsEx.Message); }
                });
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[陨石坠落] " + dsEx.Message);
            }
        }

        /// <summary>陨石撞击瞬间：冲击波 + 火光爆点 + 岩浆翻涌 + 填海造陆（大场面）。</summary>
        private static void LandfallImpact(Vector2 target)
        {
            try
            {
                if (World.world == null || World.world.GetTileSimple((int)target.x, (int)target.y) == null) return;
                Color fire1 = new Color(1f, 0.25f, 0.05f);
                Color fire2 = new Color(0.9f, 0.1f, 0.02f);

                // 大场面：冲击波 + 慢动作 + 震屏
                Code.Realm.RealmAbilities.BigSceneFxAt(target, 10f);

                // 撞击爆点：冲击环 + 火光大爆 + 碎石
                var ring = CombatFxCore.Spawn(CombatFxArt.Shocks, target, 1f / 64f, 0.55f, FxLayer.Top, 50);
                if (ring != null)
                {
                    ring.Sized(0.8f, 5.5f);
                    ring.Color(fire1, fire2, new Color(0.3f, 0f, 0f, 0f));
                    ring.Spin = 15f;
                }
                var boom = CombatFxCore.Spawn(new[] { CombatFxArt.MegaBurst }, target, 1f / 128f, 0.4f, FxLayer.Top, 45);
                if (boom != null)
                {
                    boom.Sized(0.6f, 3.2f);
                    boom.Color(new Color(1f, 0.9f, 0.6f), fire1, fire2);
                }
                var debris = CombatFxCore.Spawn(CombatFxArt.Debris, target, 1f / 16f, 0.6f, FxLayer.Top, 42);
                if (debris != null)
                {
                    debris.Sized(0.4f, 0.05f);
                    debris.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 8f, 3.5f), 0f, 1.5f, 9.8f);
                    debris.Color(fire1, fire2);
                }

                // 岩浆翻涌（落点 1.4s 火苗铺地）
                var lava = CombatFxCore.Spawn(new[] { CombatFxArt.GlyphFlame }, target, 1f / 16f, 1.4f, FxLayer.Ground, 12);
                if (lava != null)
                {
                    lava.Sized(1.8f, 2.4f);
                    lava.Color(fire1, new Color(0.6f, 0.05f, 0f, 0f));
                    lava.Spin = 8f;
                }

                // 填海造陆：落点 6 格内液体/坑抬成陆地（火山冷却成新地）
                Code.Realm.RealmAbilities.ReshapeLandAt(target, 6);
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[陨石撞击] " + dsEx.Message);
            }
        }

        /// <summary>全局事件效果</summary>
        private static void ApplyGlobalEventEffect(Actor actor, RealmEvent evt)
        {
            if (World.world == null || World.world.units == null) return;

            int affectedCount = 0;
            switch (evt.Id)
            {
                case "ds_event_sanctuary_global":
                    // 超神级降临：所有超能者获得短暂增益
                    foreach (var unit in World.world.units.units_only_alive)
                    {
                        if (unit == null || !unit.isAlive()) continue;
                        int tier = CultivationData.GetRealmTier(unit);
                        if (tier > 0)
                        {
                            unit.addTrait("blessed", false);
                            float energy = CultivationData.GetEnergy(unit);
                            CultivationData.SetEnergy(unit, energy + 1000f);
                            affectedCount++;
                        }
                    }
                    DSDebug.Verbose($"[GeneCultivation]  超神级降临全局效果：{affectedCount}个超能者获得能量洗礼");
                    break;

                case "ds_event_gene_tribulation":
                    // 维度风暴：全局超能者受到风暴余波
                    foreach (var unit in World.world.units.units_only_alive)
                    {
                        if (unit == null || !unit.isAlive()) continue;
                        int tier = CultivationData.GetRealmTier(unit);
                        if (tier > 0 && unit != actor)
                        {
                            SafeDealDamage(unit, 100f);
                            affectedCount++;
                        }
                    }
                    DSDebug.Verbose($"[GeneCultivation]  维度风暴全局效果：{affectedCount}个超能者受到风暴余波");
                    break;

                case "ds_event_zhenshen":
                    // 真神降世：全局超能者获得大量能量奖励
                    foreach (var unit in World.world.units.units_only_alive)
                    {
                        if (unit == null || !unit.isAlive()) continue;
                        int tier = CultivationData.GetRealmTier(unit);
                        if (tier > 0)
                        {
                            float energy = CultivationData.GetEnergy(unit);
                            CultivationData.SetEnergy(unit, energy + 5000f);
                            unit.addTrait("blessed", false);
                            affectedCount++;
                        }
                    }
                    DSDebug.Verbose($"[GeneCultivation]  真神降世全局效果：{affectedCount}个超能者获得能量恩赐！");
                    break;
            }
        }

        /// <summary>特殊事件效果</summary>
        private static void ApplySpecialEventEffect(Actor actor, RealmEvent evt)
        {
            switch (evt.Id)
            {
                case "ds_event_space_tear":
                    // 空间撕裂：在单位位置生成虚空裂隙（v0.27.31 裂隙真的撕裂地形）
                    Disaster.DisasterManager.SpawnDebugRift(actor.current_position.x, actor.current_position.y);

                    // v0.27.31 撕裂演出：裂纹蔓延 + 小震屏（空间真的被撕开）
                    try
                    {
                        CombatFxArt.EnsureInit();
                        if (CombatFxArt.Crack != null && World.world != null)
                        {
                            var crack = CombatFxCore.Spawn(new[] { CombatFxArt.Crack },
                                actor.current_position, 1f / 41f, 1.2f, FxLayer.Top, 40);
                            if (crack != null)
                            {
                                crack.Sized(1.2f, 4.5f);
                                crack.Color(new Color(0.5f, 0.15f, 0.8f, 0.9f), new Color(0.2f, 0f, 0.4f, 0f));
                                crack.Spin = 22f;
                            }
                        }
                        Code.Realm.RealmAbilities.BigSceneFxAt(actor.current_position, 7f);
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[空间撕裂演出] " + dsEx.Message); }
                    break;

                case "ds_event_law_tribulation":
                    // 规则反噬：单位获得规则抗性（原版 immune 特质）
                    actor.addTrait("immune", false);
                    break;

                case "ds_event_zhenshen":
                    // 真神降世：单位获得不朽
                    actor.addTrait("immortal", false);
                    break;
            }
        }

        /// <summary>年度事件更新</summary>
        public static void OnAnnualTick()
        {
            // 清理过期的活跃事件（保留最近10个）
            if (_activeEvents.Count > 10)
            {
                _activeEvents.RemoveRange(0, _activeEvents.Count - 10);
            }
        }
    }
}







