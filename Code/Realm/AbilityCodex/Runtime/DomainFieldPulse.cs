
using System;
using System.Collections.Generic;
using Code.Combat.Fx;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 领域驻留节拍处理器（#443 #445）：原 <see cref="DSDomainSystem.Pulse"/> 的通用领域法则
    /// （界内敌方伤害 / 元素减益 / 自身增益 / 地形法则）下沉到单个 Field 实例节拍执行。
    /// 作用域按 <see cref="AbilityField.Radius"/> 与当前锚点扫描；敌我与压制判定沿用既有口径。
    /// 条目专属的状态/伤害由各条目 <c>OnTick</c> 自管，不在此重复施加。
    /// </summary>
    internal static class DomainFieldPulse
    {
        /// <summary>Field 驻留节拍：刷新压制/元素 → 界内敌方压场 → 自身增益 → 地形法则节拍。</summary>
        internal static void OnTick(AbilityField field)
        {
            if (field == null || field.Ctx == null) return;
            Actor caster = field.Ctx.Caster;
            if (caster == null || !caster.isAlive() || World.world == null) return;

            int tier = CultivationData.GetRealmTier(caster);
            if (tier < 6) return;

            bool suppressed = DSDomainSystem.IsSuppressed(caster);
            field.SuppressCached = suppressed;
            float damageMul = suppressed ? 0.5f : 1f;

            string element = ElementTraceFx.PrimaryElement(caster);
            field.Element = element;

            float damageDone = 0f;
            float drain = 0f;

            List<Actor> enemies = DomainFieldQuery.EnumerateEnemies(field);
            for (int i = 0; i < enemies.Count; i++)
            {
                PulseEnemy(caster, enemies[i], tier, element, damageMul, ref damageDone, ref drain);
            }

            ApplySelfEffect(caster, element, damageDone, drain);
            ApplyLawOnPulse(caster, element, tier);
        }

        private static void PulseEnemy(Actor caster, Actor u, int tier, string element,
            float damageMul, ref float damageDone, ref float drain)
        {
            if (caster == null || u == null) return;

            float atk = 0f;
            try { var cs = ActorDataAccessor.GetStats(caster); if (cs != null) atk = cs["damage"]; } catch { }

            if (atk <= 0f) return;
            float damage = atk * 0.1f * damageMul;

            if (tier >= 9) damage *= 1.5f;
            if (tier >= 11 && UnityEngine.Random.value < 0.5f) SafeStatus(u, "weakened", 3f);
            if (tier >= 12)
            {
                SafeStatus(u, "slowness", 3f);
                if (UnityEngine.Random.value < 0.35f) SafeStatus(u, "stunned", 1.2f);
            }
            if (tier >= 13) damage *= 2f;

            bool hitOk = SilentHit(u, damage, caster);
            if (hitOk) damageDone += damage;

            ApplyEnemyEffect(caster, u, element, damage, ref drain);
        }

        private static void ApplyEnemyEffect(Actor caster, Actor target, string element, float damage, ref float drain)
        {
            if (target == null || !target.isAlive()) return;
            switch (element)
            {
                case "fire":
                    SafeStatus(target, "burning", 3f);
                    break;
                case "ice":
                    SafeStatus(target, "frozen", 2f);
                    break;
                case "thunder":
                    if (UnityEngine.Random.value < 0.3f) SafeStatus(target, "stunned", 1.5f);
                    break;
                case "water":
                    SafeStatus(target, "frozen", 1.5f);
                    break;
                case "wind":
                    SafeStatus(target, "slowness", 2f);
                    break;
                case "earth":
                    SafeStatus(target, "frozen", 1.5f);
                    break;
                case "wood":
                    break;
                case "metal":
                    SafeStatus(target, "weakened", 4f);
                    if (UnityEngine.Random.value < 0.25f) SilentHit(target, damage * 0.5f, caster);
                    break;
                case "light":
                    SafeStatus(target, "weakened", 3f);
                    break;
                case "dark":
                    SafeStatus(target, "poisoned", 4f);
                    break;
                case "space":
                    if (UnityEngine.Random.value < 0.25f) SafeStatus(target, "stunned", 0.8f);
                    break;
                case "spirit":
                    break;
                case "blood":
                    DrainHealth(caster, target, 0.012f, ref drain);
                    break;
                default:
                    break;
            }
        }

        private static void ApplySelfEffect(Actor caster, string element, float damageDone, float drain)
        {
            if (caster == null || !caster.isAlive()) return;
            switch (element)
            {
                case "water":
                    HealByPercent(caster, 0.01f);
                    HealByDamage(caster, 0.25f, damageDone);
                    break;
                case "wind":
                    SafeStatus(caster, "rage", 2f);
                    break;
                case "earth":
                    SafeStatus(caster, "shield", 2f);
                    break;
                case "wood":
                    HealByPercent(caster, 0.02f);
                    break;
                case "light":
                    HealByPercent(caster, 0.015f);
                    break;
                case "spirit":
                    AddEnergy(caster, 2f);
                    break;
                case "blood":
                    HealByDamage(caster, 0.30f, damageDone);
                    HealFlat(caster, drain);
                    break;
                case "dark":
                    HealByDamage(caster, 0.15f, damageDone);
                    break;
                default:
                    break;
            }
        }

        private static void ApplyLawOnPulse(Actor caster, string element, int tier)
        {
            if (caster == null || string.IsNullOrEmpty(element)) return;

            if (element == "fire")
            {
                int phase = (int)(Time.unscaledTime / Mathf.Max(1f, DSDomainSystem.PulseIntervalSeconds) + caster.getID()) % 6;
                if (phase != 0) return;
                try { CombatFx.ApplyTerrain(caster.current_position, tier, element, caster, 0.9f); }
                catch (Exception e) { DSDebug.Verbose("[DomainLaw] terrain: " + e.Message); }
                return;
            }

            DomainTerrainLaw.OnPulse(caster, element, tier);
        }

        private static bool SilentHit(Actor target, float damage, Actor caster)
        {
            try
            {
                target.getHit(damage, false, AttackType.Other, caster, false, false, true);
                return true;
            }
            catch { return false; }
        }

        private static void SafeStatus(Actor a, string id, float dur)
        {
            try { DSStatusManager.SafeAddStatusEffect(a, id, dur); } catch { }
        }

        private static void HealByPercent(Actor a, float pct)
        {
            try
            {
                var d = ActorDataAccessor.GetData(a);
                if (d == null) return;
                float max = a.getMaxHealth();
                if (max <= 0f) return;
                d.health = (int)Mathf.Min(max, a.getHealth() + max * pct);
            }
            catch { }
        }

        private static void HealByDamage(Actor a, float ratio, float damageDone)
        {
            float heal = damageDone * ratio;
            if (heal < 1f) return;
            try
            {
                var d = ActorDataAccessor.GetData(a);
                if (d == null) return;
                d.health = (int)Mathf.Min(a.getMaxHealth(), a.getHealth() + heal);
            }
            catch { }
        }

        private static void DrainHealth(Actor caster, Actor a, float pctMax, ref float drain)
        {
            if (a == null || !a.isAlive()) return;
            float max = a.getMaxHealth();
            if (max <= 0f) return;
            int amount = (int)Mathf.Max(1f, max * pctMax);
            int before = (int)a.getHealth();
            try { a.getHit(amount, false, AttackType.Other, caster, false, false, true); }
            catch { return; }
            int after = a.isAlive() ? (int)a.getHealth() : 0;
            int drained = Mathf.Max(0, before - after);
            if (drained > 0) drain += drained;
        }

        private static void HealFlat(Actor a, float amount)
        {
            if (amount < 1f) return;
            try
            {
                var d = ActorDataAccessor.GetData(a);
                if (d == null) return;
                d.health = (int)Mathf.Min(a.getMaxHealth(), a.getHealth() + amount);
            }
            catch { }
        }

        private static void AddEnergy(Actor a, float amount)
        {
            try { CultivationData.SetEnergy(a, CultivationData.GetEnergy(a) + amount); } catch { }
        }
    }
}
