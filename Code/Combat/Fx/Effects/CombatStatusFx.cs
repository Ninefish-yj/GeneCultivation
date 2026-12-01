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

            try { SpawnAttach(target, sprite, tint, alpha, duration); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatStatusFx] " + dsEx.Message); }
        }

        /// <summary>
        /// 图标解析（与附着 spawn 分层）：先取注册表 StatusAsset.path_icon 经
        /// getSprite() 加载；无注册图标时回退既有 CombatFxArt 烘焙 glyph；
        /// 两者皆无则返回 false，不画图标。
        /// </summary>
        private static bool TryResolveArt(string statusId, out Sprite sprite, out Color tint, out float alpha)
        {
            sprite = null;
            tint = Color.white;
            alpha = 0.85f;

            try
            {
                var asset = AssetManager.status != null ? AssetManager.status.get(statusId) : null;
                if (asset != null) sprite = asset.getSprite();
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatStatusFx] 状态图标解析异常: " + e.Message);
                sprite = null;
            }

            if (sprite != null) return true;

            // #407 束缚状态：注册表不再挂原版结根图标，直接贴自研魂链图元（中性束缚表现）。
            if (statusId == Code.Core.DSStatusManager.STATUS_ROOTED)
            {
                sprite = CombatFxArt.DetailedSoulChain;
                tint = new Color(0.72f, 0.68f, 0.82f);
                alpha = 0.8f;
                return sprite != null;
            }

            // 兜底：既有烘焙 glyph（原三例；本轮被 vanilla 门禁短路，保留作无注册图标时的回退）
            switch (statusId)
            {
                case "burning":  sprite = CombatFxArt.DetailedFireVortex;    tint = new Color(1f, 0.5f, 0.2f);  alpha = 0.55f; break;
                case "frozen":   sprite = CombatFxArt.DetailedIceLotus;     tint = new Color(0.6f, 0.85f, 1f); alpha = 0.7f;  break;
                case "poisoned": sprite = CombatFxArt.DetailedPoisonBloom;  tint = new Color(0.4f, 0.8f, 0.3f); alpha = 0.3f;  break;
                default: return false;
            }
            return sprite != null;
        }

        internal static void ClearForActor(Actor target)
        {
            if (target == null) return;
            _attachCd.Remove(target);
        }

        private static void SpawnAttach(Actor target, Sprite art, Color tint, float alpha, float duration)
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
            p.Spin = 8f + (seed % 3) * 3f;
            float s = 0.85f * scale;
            p.Sized(s, s * 0.9f);
            tint.a = alpha;
            p.Color(tint, new Color(tint.r, tint.g, tint.b, alpha * 0.5f));
        }
    }
}
