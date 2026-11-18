// ============================================================
// 文件: RealmAbilities.Execute.cs
// 职责: RealmAbilities 的 技能效果与演出（v0.48.0 机械拆分）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using Code.Combat;
using Code.Combat.Fx;

namespace Code.Realm
{
    public static partial class RealmAbilities
    {
        private static void ExecuteAbilityEffect(Actor actor, RealmAbility ability, Actor target)
        {
            if (World.world == null || World.world.units == null) return;

            float tierMultiplier = 1f + CultivationData.GetRealmTier(actor) * 0.5f;
            int tier = CultivationData.GetRealmTier(actor);

            // 战斗表现层（v0.18.47）：技能释放演出——中心光斑/命中星/火花/音效，高境界追加轻击停
            try
            {
                // v0.28.68：按能力职能分派特效（治疗/护盾/召唤/领域/位移不再放爆炸）
                Code.Combat.Fx.CombatFx.Role fxRole = Code.Combat.Fx.CombatFx.Role.Attack;
                try
                {
                    string fid = ability.Id ?? "";
                    if (fid.Contains("heal") || fid.Contains("regen") || fid.Contains("restore")) fxRole = Code.Combat.Fx.CombatFx.Role.Heal;
                    else if (fid.Contains("buff") || fid.Contains("boost") || fid.Contains("haste") || fid.Contains("enchant")) fxRole = Code.Combat.Fx.CombatFx.Role.Buff;
                    else if (fid.Contains("shield") || fid.Contains("guard") || fid.Contains("barrier") || fid.Contains("armor")) fxRole = Code.Combat.Fx.CombatFx.Role.Shield;
                    else if (fid.Contains("summon") || fid.Contains("call") || fid.Contains("spawn")) fxRole = Code.Combat.Fx.CombatFx.Role.Summon;
                    else if (fid.Contains("domain") || fid.Contains("field") || fid.Contains("aura")) fxRole = Code.Combat.Fx.CombatFx.Role.Domain;
                    else if (fid.Contains("dash") || fid.Contains("blink") || fid.Contains("teleport") || fid.Contains("step")) fxRole = Code.Combat.Fx.CombatFx.Role.Mobility;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (fxRole == Code.Combat.Fx.CombatFx.Role.Attack)
                if (fxRole == Code.Combat.Fx.CombatFx.Role.Attack)
                {
                    Code.Combat.Fx.CombatFxDirector.SpellBurst(actor, actor.current_position + new Vector2(0f, 0.35f), tier);
                    // v0.28.71：光束类能力沿朝向打穿一条线上的所有单位
                    try
                    {
                        string bid = ability.Id ?? "";
                        if (bid.Contains("beam") || bid.Contains("ray") || bid.Contains("pierce") || bid.Contains("laser"))
                        {
                            Vector2 facing = actor.has_attack_target && actor.attack_target != null
                                ? (actor.attack_target.current_position - actor.current_position)
                                : Vector2.up;
                            Code.Combat.Fx.CombatFx.BeamPenetrate(actor, actor.current_position + new Vector2(0f, 0.35f), facing,
                                4f + tier * 1.1f, 0.55f, GetAbilityDamageRadius(bid) * 26f, tier);
                        }
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                else
                    // v0.28.70：演出锚点抬到身体中心（脚底 +0.35），修"攻击位置偏移"
                    Code.Combat.Fx.CombatFx.PlayForRole(fxRole, actor.current_position + new Vector2(0f, 0.35f),
                        Code.Combat.Fx.ElementTraceFx.ColorFor(actor, Color.white), tier, Code.Combat.Fx.ElementTraceFx.PrimaryElement(actor));
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 技能释放演出失败: " + dsEx.Message); }

            switch (ability.Type)
            {
                case AbilityType.Damage:
                    // 普通攻击技能
                    float damage = ability.EnergyCost * 1.5f * tierMultiplier;
                    // 基因表达层级技能伤害加成
                    float geneDamageBonus = Code.Realm.GeneExpressionSystem.GetSkillDamageBonus(actor);
                    if (geneDamageBonus > 0f) damage *= (1f + geneDamageBonus);
                    // GE公式（基因能量）技能伤害加成
                    float geDamageBonus = Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
                    if (geDamageBonus > 0f) damage *= (1f + geDamageBonus / 30f);
                    // 基因连锁系统技能伤害加成
                    float linkageSkillDamage = Code.GeneLinkageSystem.GetTotalSkillDamageBonus(actor);
                    if (linkageSkillDamage > 0f) damage *= (1f + linkageSkillDamage);
                    
                    if (ability.Id == "ds_ability_energy_storm")
                    {
                        // 能量风暴：找到最近的敌人作为目标，程序化风暴旋涡 + 范围伤害
                        Actor stormTarget = null;
                        float stormNearestDist = float.MaxValue;
                        foreach (var enemy in World.world.units.units_only_alive)
                        {
                            if (enemy == null || !enemy.isAlive()) continue;
                            if (enemy == actor) continue;
                            float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                            if (dist < stormNearestDist && dist < 20f)
                            {
                                stormNearestDist = dist;
                                stormTarget = enemy;
                            }
                        }
                        
                        Vector2 stormPos = stormTarget != null ? stormTarget.current_position : actor.current_position;
                        
                        // v0.21.46 全程序化：目标点风暴旋涡（月环形态+高速自转），替代原版 fx_storm/tornado 灾难
                        try
                        {
                            int seed = (int)(stormPos.x * 13 + stormPos.y * 29);
                            var stormFrames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, GlyphShape.Moon, GlyphShape.Bolt, 6);
                            if (stormFrames != null && stormFrames.Length > 0)
                            {
                                float fw = stormFrames[0].rect.width; if (fw <= 0f) fw = 64f;
                                var sp = Code.Combat.Fx.CombatFxCore.Spawn(stormFrames,
                                    stormPos + new Vector2(0f, 0.17f), 1f / fw, 3.0f,
                                    Code.Combat.Fx.FxLayer.Behind, 6);
                                if (sp != null)
                                {
                                    sp.Sized(2.0f, 2.0f);
                                    sp.Spin = 200f;
                                    sp.Loop = true;
                                    sp.Color(new Color(0.55f, 0.6f, 1f, 0.6f), new Color(0.55f, 0.6f, 1f, 0f));
                                    sp.Fps = 10f;
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            Code.Core.DSDebug.Verbose($"[GeneCultivation] 能量风暴程序化演出失败: {e.Message}");
                        }
                        
                        // 使用统一AOE伤害管理器
                        int stormDamaged = Code.Combat.DSAoEDamageManager.ApplyAreaDamage(
                            attacker: actor,
                            centerPosition: stormPos,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage * 1.2f,
                            damageType: 1,
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 风暴，命中{stormDamaged}个敌人，基础伤害{damage:F0}");
                    }
                    else if (ability.Id == "ds_ability_energy_bolt")
                    {
                        // 超能冲击：播放帧动画特效 + 范围伤害
                        try { Code.Realm.DSSkillEffectManager.PlayEffect(actor, ability.Id, null); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExecuteAbilityEffect 异常: " + dsEx.Message); }
                        
                        // ★ 使用统一AOE伤害管理器（修复：只伤害敌人 + 性能优化）
                        // v0.21.15 能量弹=单点弹丸：伤害范围 5f→1.5f，与特效 0.35 小弹丸语义匹配
                        int damaged = Code.Combat.DSAoEDamageManager.ApplyAreaDamageAtCaster(
                            attacker: actor,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage,
                            damageType: 1,
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 能量冲击，命中{damaged}个敌人，基础伤害{damage:F0}");
                    }
                    else if (ability.Id == "ds_ability_divine_punishment")
                    {
                        // 神罚：DSSkillEffectManager 已播程序化天雷圣光特效，此处仅大范围AOE伤害
                        // v0.21.46 移除原版陨石灾难(Meteorite.spawnMeteoriteDisaster) + 原版闪电 fx_lightning_*
                        BigSceneFx(actor, 16f);   // v0.27.29 神罚大场面：冲击波+慢动作+震屏

                        // 大范围AOE伤害
                        int punished = Code.Combat.DSAoEDamageManager.ApplyAreaDamage(
                            attacker: actor,
                            centerPosition: actor.current_position,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage * 2.0f,
                            damageType: 1,
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 神罚，命中{punished}个敌人");
                    }
                    else if (ability.Id == "ds_ability_dimensional_strike")
                {
                    // v0.28.89：维度打击落点 = 陨石造陆（先砸坑，再把坑抬成陆地）
                    try { Code.Combat.Fx.CombatFx.MeteorFill(actor.current_position, CultivationData.GetRealmTier(actor), actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                        // v0.21.46 移除原版地震灾难(spawnSmallEarthquake)
                        BigSceneFx(actor, 22f);   // v0.27.29 维度打击大场面：冲击波+慢动作+震屏

                        // 中范围AOE伤害
                        int stricken = Code.Combat.DSAoEDamageManager.ApplyAreaDamage(
                            attacker: actor,
                            centerPosition: actor.current_position,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage * 1.5f,
                            damageType: 1,
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 维度打击，命中{stricken}个敌人");
                    }
                    else
                    {
                        // 其他Damage类型技能：范围伤害（使用统一AOE管理器）
                        int damaged = Code.Combat.DSAoEDamageManager.ApplyAreaDamageAtCaster(
                            attacker: actor,
                            radius: GetAbilityDamageRadius(ability.Id),
                            baseDamage: damage,
                            damageType: 0,  // 物理伤害
                            distanceDecay: true,
                            hitAllies: false);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {ability.Name} 造成伤害，命中{damaged}个敌人，基础伤害{damage:F0}");
                    }
                    break;

                case AbilityType.Heal:
                    // 治疗
                    float healAmount = ability.EnergyCost * 0.5f * tierMultiplier;
                    // 基因表达层级技能治疗加成
                    float geneHealBonus = Code.Realm.GeneExpressionSystem.GetSkillHealBonus(actor);
                    if (geneHealBonus > 0f) healAmount *= (1f + geneHealBonus);
                    // GE公式（基因能量）技能治疗加成
                    float geHealBonus = Code.Core.GeneEnergyCalculator.GetHealthBonus(actor);
                    if (geHealBonus > 0f) healAmount *= (1f + geHealBonus / 50f);
                    // 神创基因治疗加成：独立百分比乘（不受/50稀释）
                    float divineHeal = Code.Core.GeneEnergyCalculator.GetDivineHealBonus(actor);
                    if (divineHeal > 0f) healAmount *= (1f + divineHeal);
                    
                    // ★ 使用统一AOE治疗管理器（修复：只治疗友军 + 性能优化 + 直接恢复生命值）
                    int healed = Code.Combat.DSAoEDamageManager.ApplyAreaHeal(
                        healer: actor,
                        centerPosition: actor.current_position,
                        radius: 10f,
                        healAmount: healAmount,
                        includeSelf: true);
                    DSDebug.Verbose($"[GeneCultivation] {ability.Name} 治疗{healed}个友军，治疗量{healAmount:F0}");
                    break;

                case AbilityType.Buff:
                    // 增益（添加strong/fast等特质模拟）
                    actor.addTrait("strong", false);
                    actor.addTrait("fast", false);
                    DSDebug.Verbose($"[GeneCultivation] {ability.Name} 增益效果已激活");
                    break;

                case AbilityType.Debuff:
                    // 减益（使用空间分区查询 + 敌友判断）
                    int debuffed = 0;
                    try
                    {
                        WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                        if (centerTile != null)
                        {
                            var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, 17f, false);
                            if (nearbyUnits != null)
                            {
                                foreach (var enemy in nearbyUnits)
                                {
                                    if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                                    // ★ 敌友判断：只减益敌人
                                    // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                                    float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                                    if (dist < 12f)
                                    {
                                        enemy.addTrait("weak", false);
                                        enemy.addTrait("slow", false);
                                        debuffed++;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception e) { DSDebug.Verbose($"[GeneCultivation] Debuff异常: {e.Message}"); }
                    DSDebug.Verbose($"[GeneCultivation] {ability.Name} 减益{debuffed}个敌人");
                    break;

                case AbilityType.Utility:
                // v0.26.127：造陆主动技能
                if (ability.Id == "ds_ability_reshape_land")
                {
                    ReshapeLand(actor);
                    break;
                }
                    // 功能型（汲取能量，使用空间分区查询 + 敌友判断）
                    float drained = 0f;
                    try
                    {
                        WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                        if (centerTile != null)
                        {
                            var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, 15f, false);
                            if (nearbyUnits != null)
                            {
                                foreach (var enemy in nearbyUnits)
                                {
                                    if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                                    // ★ 敌友判断：只从敌人汲取能量
                                    // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                                    float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                                    if (dist < 10f)
                                    {
                                        float enemyEnergy = CultivationData.GetEnergy(enemy);
                                        float drain = Mathf.Min(enemyEnergy, 100f * tierMultiplier);
                                        CultivationData.SetEnergy(enemy, enemyEnergy - drain);
                                        drained += drain;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception e) { DSDebug.Verbose($"[GeneCultivation] Utility异常: {e.Message}"); }
                    float currentEnergy = CultivationData.GetEnergy(actor);
                    CultivationData.SetEnergy(actor, currentEnergy + drained);
                    DSDebug.Verbose($"[GeneCultivation] {ability.Name} 汲取能量{drained:F0}");
                    break;

                case AbilityType.Ultimate:
                    // ★ 按境界设置不同技能范围（方案A）
                    // 10阶使徒级:20格, 11阶登神级:30格, 12阶真神级:50格, 13阶超神级:全屏
                    float ultRange = tier >= 13 ? 9999f : (tier >= 12 ? 50f : (tier >= 11 ? 30f : 20f));

                    // 终极技能（范围伤害+特殊效果）
                    float ultDamage = ability.EnergyCost * 2.5f * tierMultiplier;
                    // ★ 基因表达层级技能伤害加成
                    float ultGeneBonus = Code.Realm.GeneExpressionSystem.GetSkillDamageBonus(actor);
                    if (ultGeneBonus > 0f) ultDamage *= (1f + ultGeneBonus);
                    // ★ GE公式（基因能量）技能伤害加成
                    float ultGeBonus = Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
                    if (ultGeBonus > 0f) ultDamage *= (1f + ultGeBonus / 30f);
                    // ★ 基因连锁系统技能伤害加成
                    float ultLinkageBonus = Code.GeneLinkageSystem.GetTotalSkillDamageBonus(actor);
                    if (ultLinkageBonus > 0f) ultDamage *= (1f + ultLinkageBonus);

                    int ultDamaged = 0;
                    
                    // ★ 非全屏技能使用空间分区查询（性能优化），全屏技能（真神）遍历所有单位
                    if (ultRange < 9999f)
                    {
                        // 空间分区查询（性能优化）
                        try
                        {
                            WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                            if (centerTile != null)
                            {
                                int chunkRange = (int)(ultRange / 8f) + 2;
                                var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, chunkRange, ultRange + 5f, false);
                                if (nearbyUnits != null)
                                {
                                    foreach (var enemy in nearbyUnits)
                                    {
                                        if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                                        // ★ 敌友判断：只伤害敌人
                                        // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                                        float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                                        if (dist < ultRange)
                                        {
                                            // ★ 距离衰减：中心100%，边缘50%
                                            float finalDmg = ultDamage * (1f - dist / ultRange * 0.5f);
                                            enemy.getHit(finalDmg, false, AttackType.Other, actor, false, false, true);
                                            ultDamaged++;
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception e) { DSDebug.Verbose($"终极技能空间查询异常: {e.Message}"); }
                    }
                    else
                    {
                        // 真神全屏技能：遍历所有单位（释放频率低，可接受）
                        foreach (var enemy in World.world.units.units_only_alive)
                        {
                            if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                            // ★ 敌友判断：只伤害敌人
                            // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                            // 真神全屏无衰减
                            enemy.getHit(ultDamage, false, AttackType.Other, actor, false, false, true);
                            ultDamaged++;
                        }
                    }

                    // 终极技能附带特殊效果
                    if (ability.Id == "ds_ability_sanctuary")
                    {
                        // 真神：友军获得无敌（用blessed模拟），使用空间分区查询
                        try
                        {
                            WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                            if (centerTile != null)
                            {
                                var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, 25f, false);
                                if (nearbyUnits != null)
                                {
                                    foreach (var ally in nearbyUnits)
                                    {
                                        if (ally == null || !ally.isAlive()) continue;
                                        // 只增益友军
                                        if (actor.kingdom != null && ally.kingdom != null && actor.kingdom != ally.kingdom) continue;
                                        float dist = Vector2.Distance(actor.current_position, ally.current_position);
                                        if (dist < 20f)
                                        {
                                            // v0.45.41：降低圣域效果，避免10阶打13阶打不动
                                            // 原版blessed太强（伤害+50%/生命+50%），导致友军无敌
                                            // 改成只加少量生命恢复，不加blessed
                                            ally.addTrait("regenerating", false);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception e) { DSDebug.Verbose($"[GeneCultivation] 圣域友军增益异常: {e.Message}"); }
                        //  11阶登神级：凝聚基因化身独立作战
                        try { RealmMechanics.SummonElementAvatar(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExecuteAbilityEffect 异常: " + dsEx.Message); }
                    }
                    else if (ability.Id == "ds_ability_space_tear")
                    {
                        // 空间撕裂：制造虚空裂隙
                        Disaster.DisasterManager.SpawnDebugRift(actor.current_position.x, actor.current_position.y);
                    }
                    else if (ability.Id == "ds_ability_divine_punishment")
                    {
                        //  13阶神罚：屏幕震动 + 全局通知
                        TriggerDivinePunishmentEffects(actor);
                    }
                    
                    // ★ 地形破坏（v0.18.46：6阶起触发；半径/概率函数式上升——统一指数公式，替代分段硬编码）
                    if (tier >= 6)
                    {
                        try
                        {
                            // 根据技能类型选择破坏类型（境界越高，破坏类型越强）
                            Code.Combat.TerrainDestructionType terrainType = tier switch
                            {
                                >= 13 => Code.Combat.TerrainDestructionType.DivinePunishment,      // 超神：神罚型
                                >= 12 => Code.Combat.TerrainDestructionType.DimensionalStrike,     // 真神级：维度打击型
                                >= 11 => Code.Combat.TerrainDestructionType.EnergyStorm,            // 登神级：能量风暴型
                                _ => Code.Combat.TerrainDestructionType.Generic                      // 使徒/场域级：通用型
                            };
                            
                            // 破坏概率：函数式上升（v0.18.88 上调：6阶59% → 10阶75% → 13阶87%；中心地块由DSTerrainDestruction保证必破）
                            float terrainChance = 0.35f + tier * 0.04f;
                            
                            // v0.26.62：地形破坏半径与**技能伤害半径绑定**——
                            //     terrainRadius = max(伤害半径 × 3, 8)

                            // 仍保留地图短边 55% 的硬上限（防全图破坏与性能问题）。
                            float maxRadius = Mathf.Min(MapBox.width, MapBox.height) * 0.55f;
                            float terrainRadius = Mathf.Min(Code.Combat.CombatBalance.Of(tier).TerrainRadius, maxRadius);   // v0.28.82：按定义表
            // v0.28.64：低/中阶也有小范围破坏（下限 2 格），不再"低阶完全没有"
            terrainRadius = Mathf.Clamp(terrainRadius, 2f, maxRadius);
            terrainChance = Mathf.Max(terrainChance, 0.25f);
                            
            // v0.28.60：破坏形状跟随该能力特效形态（不再一律圆形）
            Code.Combat.DestructionShape shape = Code.Combat.DestructionShape.Circle;
            float shapeAngle = 0f;
            try
            {
                string aid = ability.Id ?? "";
                if (aid.Contains("beam") || aid.Contains("line") || aid.Contains("pierce") || aid.Contains("ray"))
                {
                    shape = Code.Combat.DestructionShape.Line;
                    Vector2 facing = actor.has_attack_target && actor.attack_target != null
                        ? (actor.attack_target.current_position - actor.current_position)
                        : Vector2.up;
                    shapeAngle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;
                }
                else if (aid.Contains("slash") || aid.Contains("arc") || aid.Contains("sweep") || aid.Contains("blade"))
                    shape = Code.Combat.DestructionShape.Arc;
                else if (aid.Contains("storm") || aid.Contains("rain") || aid.Contains("shard") || aid.Contains("nova") || aid.Contains("meteor"))
                    shape = Code.Combat.DestructionShape.Spokes;
                else if (aid.Contains("domain") || aid.Contains("field") || aid.Contains("ring") || aid.Contains("aura"))
                    shape = Code.Combat.DestructionShape.Ring;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            // v0.28.64：破坏遮罩 = 该招式的原素爆点纹理 → 地面破坏图案与特效形状一致
            UnityEngine.Sprite maskSprite = null;
            try { maskSprite = Code.Combat.Fx.ElementFxArt.Burst(Code.Combat.Fx.ElementTraceFx.PrimaryElement(actor) ?? ""); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            int destroyed = maskSprite != null
                ? Code.Combat.DSTerrainDestruction.DestroyTerrainMasked(maskSprite, actor.current_position, terrainRadius, terrainChance, terrainType, actor)
                : Code.Combat.DSTerrainDestruction.DestroyTerrain(actor.current_position, terrainRadius, terrainChance, terrainType, actor, shape, shapeAngle);

                            // 战斗表现层（v0.18.47）：地形破坏冲击波——地面环/粗冲击环/碎石/重音效，大范围追加击停
                            if (destroyed > 0)
                            {
                                try
                                {
                                    Code.Combat.Fx.CombatFxDirector.Shockwave(actor.current_position, terrainRadius);
                                }
                                catch (System.Exception dsFxEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 地形破坏演出失败: " + dsFxEx.Message); }
                            }
                            
                            if (destroyed > 0)
                            {
                                DSDebug.Verbose($"[GeneCultivation] {ability.Name} 地形破坏！{destroyed}个地块被摧毁");
                            }
                        }
                        catch (Exception e) { DSDebug.Verbose($"地形破坏异常: {e.Message}"); }

                        // ★ 原版天灾演出（v0.19.7：EffectsLibrary 原生 fx_ 特效——陨石雨/龙卷风/雷暴，
                        // 对齐"高境界大招=天灾级"的大众认知，复用原版灾难演出资源）
                        try { TriggerCataclysmFx(actor, tier); }
                        catch (System.Exception dsFxEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 天灾演出失败: " + dsFxEx.Message); }
                    }
                    
                    DSDebug.Verbose($"[GeneCultivation]  终极技能 {ability.Name} 释放！命中{ultDamaged}个敌人，伤害{ultDamage:F0}");
                    break;
            }
        }

        /// <summary>
        /// 6阶场域者：释放技能时自动展开个人场域
        /// 半径8格，自身全属性+20%（strong+fast），敌人全属性-10%（weak+slow）
        /// 持续10秒（用特质模拟，年度Tick中高境界会自动维持）
        /// </summary>
        private static void TriggerDomainExpansion(Actor actor)
        {
            try
            {
                if (World.world == null || World.world.units == null) return;

                // 自身增益
                if (!actor.hasTrait("strong")) actor.addTrait("strong", false);
                if (!actor.hasTrait("fast")) actor.addTrait("fast", false);

                // 场域视觉（v0.18.68 补）：A级场域此前觉醒展开时无任何视觉，只有通知——
                // 与"开辟专属超能场域"的超能逻辑不符。补播 5 秒跟随场域环 + 原版能量场域。
                try { Code.Realm.DSSkillEffectManager.PlayEffect(actor, "ds_ability_domain_expand", null); }
                catch (System.Exception dsEx) { DSDebug.Verbose($"场域特效异常: {dsEx.Message}"); }

                // 场域内敌人减益（半径8格，使用空间分区查询 + 敌友判断）
                int suppressed = 0;
                try
                {
                    WorldTile centerTile = World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y);
                    if (centerTile != null)
                    {
                        var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 8, 13f, false);
                        if (nearbyUnits != null)
                        {
                            int actorTier = CultivationData.GetRealmTier(actor);
                            foreach (var enemy in nearbyUnits)
                            {
                                if (enemy == null || !enemy.isAlive() || enemy == actor) continue;
                                // ★ 敌友判断：只压制敌人
                                // v0.28.62：统一敌友判定（含野生/虫族同族不互伤）
                if (!Code.Combat.CombatTargeting.CanDamage(actor, enemy)) continue;
                                float dist = Vector2.Distance(actor.current_position, enemy.current_position);
                                if (dist < 8f)
                                {
                                    int enemyTier = CultivationData.GetRealmTier(enemy);
                                    // 只压制低于场域者境界的敌人
                                    if (enemyTier < actorTier)
                                    {
                                        if (!enemy.hasTrait("weak")) enemy.addTrait("weak", false);
                                        if (!enemy.hasTrait("slow")) enemy.addTrait("slow", false);
                                        suppressed++;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception e) { DSDebug.Verbose($"场域展开减益异常: {e.Message}"); }

                // 场域展开通知（宏大叙事风格）—— 至少压制1个敌人才弹全局通知，0个不刷屏
                if (suppressed >= 1)
                {
                    // v0.18.96 不再全局播报（技能释放非世界事件，避免刷屏；保留日志可查）
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 场域展开！压制{suppressed}个敌人");
                }
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 场域展开！半径8格，压制{suppressed}个敌人");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"场域展开失败: {e.Message}");
            }
        }

        /// <summary>
        /// v0.21.46 天灾演出全程序化：陨石=火形态下落爆散、龙卷风=月环旋涡自转、
        /// 雷暴=雷形态快闪。零原版 fx_* 贴图，全部 CombatFxArt + CombatFxCore。
        /// 登神 11+：陨石雨；真神 12+：追加龙卷风；超神 13+：追加雷暴群。
        /// </summary>
        private static void TriggerCataclysmFx(Actor actor, int tier)
        {
            if (World.world == null || actor == null || !actor.isAlive()) return;
            var center = actor.current_position;
            var r = new System.Random((int)(actor.getID() % int.MaxValue) + tier * 131);
            try
            {
                // 陨石雨（登神起）：火形态下落爆散
                int meteors = 4 + (tier - 10) * 2;
                for (int i = 0; i < meteors; i++)
                {
                    Vector2 pos = center + new Vector2(r.Next(-9, 10), r.Next(-9, 10));
                    int seed = (int)(pos.x * 17 + pos.y * 31 + i * 7);
                    var frames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, GlyphShape.Flame, null, 5);
                    if (frames == null || frames.Length == 0) continue;
                    float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;
                    var p = Code.Combat.Fx.CombatFxCore.Spawn(frames, pos, 1f / fw, 1.5f,
                        Code.Combat.Fx.FxLayer.Behind, 6);
                    if (p != null)
                    {
                        p.Sized(0.75f, 0.75f);
                        p.Color(new Color(1f, 0.55f, 0.2f, 0.85f), new Color(1f, 0.3f, 0.1f, 0f));
                        p.Fps = 12f;
                    }
                }
                // 龙卷风（真神起）：月环旋涡高速自转
                if (tier >= 12)
                {
                    Vector2 pos = center + new Vector2(r.Next(-3, 4), r.Next(-3, 4));
                    int seed = (int)(pos.x * 13 + pos.y * 29);
                    var frames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, GlyphShape.Moon, null, 6);
                    if (frames != null && frames.Length > 0)
                    {
                        float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;
                        var p = Code.Combat.Fx.CombatFxCore.Spawn(frames, pos, 1f / fw, 3.0f,
                            Code.Combat.Fx.FxLayer.Behind, 6);
                        if (p != null)
                        {
                            p.Sized(0.7f, 1.4f);
                            p.Spin = 180f;
                            p.Color(new Color(0.6f, 0.85f, 1f, 0.7f), new Color(0.6f, 0.85f, 1f, 0f));
                            p.Fps = 10f;
                            p.Loop = true;
                        }
                    }
                }
                // 雷暴群（超神）：雷形态快闪
                if (tier >= 13)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        Vector2 pos = center + new Vector2(r.Next(-12, 13), r.Next(-12, 13));
                        int seed = (int)(pos.x * 19 + pos.y * 23 + i * 11);
                        var frames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, GlyphShape.Bolt, null, 7);
                        if (frames == null || frames.Length == 0) continue;
                        float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;
                        var p = Code.Combat.Fx.CombatFxCore.Spawn(frames, pos, 1f / fw, 0.8f,
                            Code.Combat.Fx.FxLayer.Over, 10);
                        if (p != null)
                        {
                            p.Sized(0.6f, 1.2f);
                            p.Color(new Color(1f, 0.95f, 0.4f, 0.95f), new Color(1f, 0.9f, 0.2f, 0f));
                            p.Fps = 20f;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[GeneCultivation] 天灾演出异常: {e.Message}");
            }
        }

        /// <summary>
        /// 13阶神罚特效：屏幕震动 + 全局通知 + 历史记录
        /// </summary>
        private static void TriggerDivinePunishmentEffects(Actor actor)
        {
            try
            {
                // 屏幕震动（通过相机震动组件）
                if (Camera.main != null)
                {
                    var shaker = Camera.main.gameObject.GetComponent<DivinePunishmentShaker>();
                    if (shaker == null)
                    {
                        shaker = Camera.main.gameObject.AddComponent<DivinePunishmentShaker>();
                    }
                    shaker.Shake(1.0f, 0.5f);
                }

                // 全局通知（宏大叙事风格）
                DSNotificationManager.NotifyMajor(UILocalization.Get("ability_truegod_storm_name"), string.Format(UILocalization.Get("ability_truegod_storm_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor)));

                // 历史记录（个人史诗风格）
                DSEventManager.RecordEvent(
                    DSEventType.Divine,
                    UILocalization.Get("ability_divine_punishment_name"),
                    string.Format(UILocalization.Get("ability_divine_punishment_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor)),
                    Code.Realm.TitleSuffixManager.GetBaseName(actor),
                    ActorDataAccessor.GetData(actor).id, 0, actor);
            }
            catch (Exception e)
            {
                DSDebug.Warning($"神罚特效失败: {e.Message}");
            }
        }

        /// <summary>神罚屏幕震动组件（释放后自动移除，防止Camera.main组件累积）</summary>
        private class DivinePunishmentShaker : MonoBehaviour
        {
            private float _shakeDuration = 0f;
            private float _shakeIntensity = 0f;
            private Vector3 _originalPosition;

            public void Shake(float duration, float intensity)
            {
                _shakeDuration = duration;
                _shakeIntensity = intensity;
                _originalPosition = transform.position;
            }

            private void Update()
            {
                if (_shakeDuration > 0)
                {
                    transform.position = _originalPosition + UnityEngine.Random.insideUnitSphere * _shakeIntensity;
                    _shakeDuration -= Time.deltaTime;
                    if (_shakeDuration <= 0)
                    {
                        transform.position = _originalPosition;
                        Destroy(this);
                    }
                }
            }
        }
    }
}
