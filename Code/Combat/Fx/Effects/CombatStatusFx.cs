using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatStatusFx
    {
        internal static readonly Dictionary<Actor, Dictionary<string, float>> _attachCd =
            new Dictionary<Actor, Dictionary<string, float>>();
        private const float CD = 0.8f;

        public static void Attach(Actor target, string statusId, float duration)
        {
            if (target == null || !target.isAlive()) return;
            if (World.world == null || World.world.isPaused()) return;
            if (string.IsNullOrEmpty(statusId)) return;
            // 本轮口径：只给自研 ds_* 状态挂附着精灵；原版状态（含 burning/frozen/poisoned 等）保持现状
            if (!statusId.StartsWith("ds_", StringComparison.Ordinal)) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;

            Sprite sprite;
            Color tint;
            float alpha;
            if (!TryResolveArt(statusId, out sprite, out tint, out alpha)) return;

            float now = Time.unscaledTime;
            if (_attachCd.Count > 256)
            {
                foreach (var k in new List<Actor>(_attachCd.Keys))
                    if (k == null || !k.isAlive()) _attachCd.Remove(k);
            }
            if (_attachCd.TryGetValue(target, out var map))
            {
                if (map.TryGetValue(statusId, out float last) && now - last < CD) return;
                map[statusId] = now;
            }
            else
            {
                _attachCd[target] = new Dictionary<string, float> { { statusId, now } };
            }

            bool tiny = statusId == Code.Core.DSStatusManager.STATUS_DEEP_AWAKENING;
            try { SpawnAttach(target, sprite, tint, alpha, duration, tiny); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatStatusFx] " + dsEx.Message); }
        }

        /// <summary>
        /// 附着图元解析：只挂程序化烘焙图元（深度觉醒六边形、束缚魂链）；
        /// 不再使用注册表 StatusAsset 贴图作跟随精灵，其余状态返回 false 不画。
        /// </summary>
        private static bool TryResolveArt(string statusId, out Sprite sprite, out Color tint, out float alpha)
        {
            sprite = null;
            tint = Color.white;
            alpha = 0.85f;

            // 深度觉醒：程序化三圈白色六边形小印记（极小、慢自旋）。
            if (statusId == Code.Core.DSStatusManager.STATUS_DEEP_AWAKENING)
            {
                sprite = CombatFxArt.DeepAwakenHexRings;
                tint = Color.white;
                alpha = 0.55f;
                return sprite != null;
            }

            // 束缚状态（通用 ds_rooted 及系别派生 ds_rooted_<系别>）。
            // 专用系别图元未补前统一回落自研魂链淡紫；后续按 TryParseSeries 解析系别选型。
            if (Code.Realm.AbilityCodex.RootedStatusResolver.IsRooted(statusId))
            {
                sprite = CombatFxArt.DetailedSoulChain;
                tint = new Color(0.72f, 0.68f, 0.82f);
                alpha = 0.8f;
                return sprite != null;
            }

            return false;
        }

        internal static void ClearForActor(Actor target)
        {
            if (target == null) return;
            _attachCd.Remove(target);
        }

        private static void SpawnAttach(Actor target, Sprite art, Color tint, float alpha, float duration, bool tiny = false)
        {
            if (art == null) return;
            int seed = target != null ? (int)(target.getID() * 131 + 7) : 0;
            float px = 1f / Mathf.Max(1f, art.rect.width);
            float scale = AbilityFx.UnitScale(target);
            var p = CombatFxCore.Spawn(art,
                target.current_position + new Vector2(0f, 0.17f * scale),
                px, duration, FxLayer.Top, 25);
            if (p == null) return;
            p.FollowActor = target;
            p.FollowOffset = new Vector2(0f, 0.17f * scale);
            p.Loop = true;
            p.Spin = tiny ? 5f : 8f + (seed % 3) * 3f;
            float s = (tiny ? 0.42f : 0.85f) * scale;
            p.Sized(s, s * 0.9f);
            tint.a = alpha;
            p.Color(tint, new Color(tint.r, tint.g, tint.b, alpha * 0.5f));
        }
    }
}
