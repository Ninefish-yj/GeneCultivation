
using UnityEngine;
using Code.Data;
using Code.Combat;
using Code.Realm;

namespace Code.Core
{
    public static class DSStatusManager
    {
        public const string STATUS_DEEP_AWAKENING = "ds_deep_awakening";
        public const string STATUS_OUT_OF_CONTROL = "ds_status_out_of_control";
        public const string STATUS_VOID_CORRUPTION = "ds_void_corruption";
        public const string STATUS_FOUNDATION_DAMAGED = "ds_foundation_damaged";
        public const string STATUS_ERA_DOMINATOR = "ds_era_dominator";
        public const string STATUS_ENERGY_LIFEFORM = "ds_energy_lifeform";
        public const string STATUS_WEAKENED = "weakened";
        public const string STATUS_SLOW = "slow";
        public const string STATUS_ROOTED = "ds_rooted";

        public const float DURATION_DEEP_AWAKENING = 180f;
        public const float DURATION_OUT_OF_CONTROL = 180f;
        public const float DURATION_VOID_CORRUPTION = 300f;
        public const float DURATION_FOUNDATION_DAMAGED = 600f;


        public static void SafeAddStatusEffect(Actor actor, string statusId, float duration, bool colorEffect = true)
        {
            if (actor == null) return;
            try
            {
                DSStatusRegistry.EnsureRegistered();
                actor.addStatusEffect(statusId, duration, colorEffect);
                bool applied = false;
                try { applied = actor.hasStatus(statusId); } catch { }
                if (!applied)
                {
                    DSDebug.Verbose($"状态可能未生效(id无效或延迟生效): {statusId}@{Code.Realm.TitleSuffixManager.GetBaseName(actor)}");
                    return;
                }
                // 状态生效后接线附着精灵；图标解析、兜底 glyph、冷却表全部收口在 CombatStatusFx 内部
                try { Code.Combat.Fx.CombatStatusFx.Attach(actor, statusId, duration); }
                catch (System.Exception fxEx) { DSDebug.Verbose($"状态附着精灵触发失败: {fxEx.Message}"); }
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose($"SafeAddStatusEffect失败: {e.Message}");
            }
        }

        public static void AddDeepAwakening(Actor actor)
        {
            if (actor == null) return;
            try
            {
                SafeAddStatusEffect(actor, STATUS_DEEP_AWAKENING, DURATION_DEEP_AWAKENING, true);
                CultivationData.SetEnlightenmentDuration(actor, DURATION_DEEP_AWAKENING / 60f);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 获得深度觉醒状态（3年）");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"添加深度觉醒状态失败: {e.Message}");
            }
        }

        public static void AddOutOfControl(Actor actor)
        {
            if (actor == null) return;
            try
            {
                SafeAddStatusEffect(actor, STATUS_OUT_OF_CONTROL, DURATION_OUT_OF_CONTROL, true);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 获得能力失控状态（3年）");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"添加能力失控状态失败: {e.Message}");
            }
        }

        public static void AddVoidCorruption(Actor actor)
        {
            if (actor == null) return;
            try
            {
                SafeAddStatusEffect(actor, STATUS_VOID_CORRUPTION, DURATION_VOID_CORRUPTION, true);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 获得虚空侵蚀状态（5年）");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"添加虚空侵蚀状态失败: {e.Message}");
            }
        }

        public static void AddFoundationDamaged(Actor actor)
        {
            if (actor == null) return;
            try
            {
                SafeAddStatusEffect(actor, STATUS_FOUNDATION_DAMAGED, DURATION_FOUNDATION_DAMAGED, true);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 获得能力根基受损状态（10年）");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"添加能力根基受损状态失败: {e.Message}");
            }
        }

        public static bool HasStatus(Actor actor, string statusId)
        {
            if (actor == null) return false;
            try
            {
                return actor.hasStatus(statusId);
            }
            catch
            {
                return false;
            }
        }

        public static void RemoveStatus(Actor actor, string statusId)
        {
            if (actor == null) return;
            try
            {
                actor.finishStatusEffect(statusId);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 移除状态 {statusId}");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"移除状态失败: {e.Message}");
            }
        }

        public static void AddEraDominatorBuff(Actor actor)
        {
            if (actor == null) return;
            try
            {
                SafeAddStatusEffect(actor, STATUS_ERA_DOMINATOR, 999999f, true);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成为纪元主宰，获得主宰加成（攻击+20%，防御+20%，速度+10%）");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"添加主宰加成失败: {e.Message}");
            }
        }

        public static void RemoveEraDominatorBuff(Actor actor)
        {
            if (actor == null) return;
            try
            {
                actor.finishStatusEffect(STATUS_ERA_DOMINATOR);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 失去纪元主宰加成");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"移除主宰加成失败: {e.Message}");
            }
        }

        public static void OnAnnualTick(Actor actor)
        {
            if (actor == null) return;

            try
            {
                if (HasStatus(actor, STATUS_DEEP_AWAKENING))
                {
                }
                else
                {
                    if (CultivationData.GetEnlightenmentDuration(actor) > 0)
                    {
                        CultivationData.SetEnlightenmentDuration(actor, 0f);
                    }
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"年度状态更新失败: {e.Message}");
            }
        }
    }
}

