// ============================================================
// 状态附着表现层（v0.21.46 全程序化版）
// 命中状态效果成功附加后，给目标单位挂"持续状态视觉"——
//   燃烧=火形态循环跟随、冻结=冰霜形态跟随、中毒=毒雾形态跟随。
// v0.21.46 移除 Resources.LoadAll<Sprite>("effects/fx_status_*") 原版状态贴图，
// 全部走 CombatFxArt 程序化图元（零素材零原版图）。
// 纯表现层；同单位同状态 0.8s 冷却防叠；不写业务数据。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatStatusFx
    {
        // 同单位同状态附着冷却（防连续命中叠出多层火焰/冰晶）
        internal static readonly Dictionary<Actor, Dictionary<string, float>> _attachCd =
            new Dictionary<Actor, Dictionary<string, float>>();
        private const float CD = 0.8f;

        /// <summary>状态成功附加后调用：给目标挂持续状态视觉（时长=状态剩余时长）</summary>
        public static void Attach(Actor target, string statusId, float duration)
        {
            if (target == null || !target.isAlive()) return;
            if (World.world == null || World.world.isPaused()) return;

            // v0.48.6：状态 → 专属精细图元 + 专属色 + 透明度（显式映射，不再按标签反查形态）
            Sprite glyph;
            Color tint;
            float alpha;
            switch (statusId)
            {
                case "burning":  glyph = CombatFxArt.DetailedFireVortex; tint = new Color(1f, 0.5f, 0.2f);  alpha = 0.55f; break;
                case "frozen":   glyph = CombatFxArt.DetailedIceLotus;   tint = new Color(0.6f, 0.85f, 1f); alpha = 0.7f;  break;
                case "poisoned": glyph = CombatFxArt.DetailedPoisonBloom; tint = new Color(0.4f, 0.8f, 0.3f); alpha = 0.3f;  break;
                default: return;   // stunned/slowness 等短状态不挂，防刷屏
            }

            // 冷却（同单位同状态 0.8s 内不重复挂；不同状态可同时挂）；顺带清理已死单位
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

            try { SpawnAttach(target, glyph, tint, alpha, duration); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatStatusFx] " + dsEx.Message); }
        }

        /// <summary>单位死亡时清掉其附着冷却记录；跟随粒子由内核 ReleaseActorFx 统一回收。</summary>
        internal static void ClearForActor(Actor target)
        {
            if (target == null) return;
            _attachCd.Remove(target);
        }

        private static void SpawnAttach(Actor target, Sprite art, Color tint, float alpha, float duration)
        {
            // 全程序化：状态专属精细图元（零素材）
            if (art == null) return;
            int seed = target != null ? (int)(target.getID() * 131 + 7) : 0;
            float px = 1f / Mathf.Max(1f, art.rect.width);
            float scale = AbilityFx.UnitScale(target);
            // 挂在单位身体中心（脚底+0.17×体型），跟随移动
            var p = CombatFxCore.Spawn(art,
                target.current_position + new Vector2(0f, 0.17f * scale),
                px, duration, FxLayer.Top, 25);
            if (p == null) return;
            p.FollowActor = target;
            p.FollowOffset = new Vector2(0f, 0.17f * scale);
            p.Loop = true;                        // 状态持续期间常驻（单帧图元由寿命控制淡出）
            p.Spin = 8f + (seed % 3) * 3f;        // 缓慢旋转，避免静态贴图感
            // 尺寸：0.85×scale → 普通单位 0.255 世界宽（对齐原版状态附着定标）
            float s = 0.85f * scale;
            p.Sized(s, s * 0.9f);
            // 状态专属色由 Attach 按 statusId 给出，避免用形态反推导致多状态共形时串色
            tint.a = alpha;
            p.Color(tint, new Color(tint.r, tint.g, tint.b, alpha * 0.5f));
        }
    }
}
