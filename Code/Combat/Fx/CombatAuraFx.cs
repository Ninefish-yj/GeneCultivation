// ============================================================
// 超能外表特效（v0.27.15 重做）
// 群友（LV69 管理员）反馈"能不能给小人搞一个战斗之神的外表特效啊？
// 就是那种浮光色，区分一下"——光调头顶光环没意义，要的是"外表特效"：
// 给视野内的超能觉醒单位挂一套"战斗之神式"常驻外表：
//  ① 全身浮光膜：覆盖全身的超能形态光膜（帧动画脉动 + 缓转 = 流光感），
//     颜色 = 超能专属派生色 → 一眼区分派系；
//  ② 脚下光环：Ground 层反旋细环，站立场辨识；
//  ③ 头顶星芒：上飘小星点，浮光上涌感。
// 仍 FollowActor 绑定单位、死亡自动回收；每单位 3 粒子 × 128 上限 = 384 << MaxLive 1500，
// PerfGovernor 门禁（Minimal 档不挂）控流。纯表现层零素材。
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    public static class CombatAuraFx
    {
        private static readonly Dictionary<Actor, bool> _attached = new Dictionary<Actor, bool>();
        private const int MaxAuras = 128;

        /// <summary>给超能单位挂外表特效（幂等：已挂跳过；无超能跳过；非活体跳过）。
        /// v0.27.29：def 可为 null（修炼流高阶单位）——无超能原型时只挂背后法阵（境界色），
        /// 超能原型单位挂全套（浮光膜/脚下环/头顶星芒/流派色法阵）。</summary>
        public static void EnsureAura(Actor actor, PrototypeDef def)
        {
            if (actor == null || !actor.isAlive()) return;
            // v0.26.111：常驻外表特效是最贵的表现层，帧率低（Minimal 档）时直接不挂
            if (!Code.Core.PerfGovernor.ShowUnitAura) return;
            if (_attached.ContainsKey(actor)) return;
            if (_attached.Count >= MaxAuras) return;
            if (World.world == null || World.world.isPaused()) return;

            try
            {
                if (def == null)
                {
                    // ---- 修炼流高阶（无超能原型）：只挂背后境界色法阵 ----
                    SpawnBackArray(actor, actor.current_position, 1f);
                    _attached[actor] = true;
                    return;
                }

                // 形态 = 主标签形态（与命中爆/贴地域同视觉语言），色 = 超能专属派生色
                int glyph = AbilityFx.TagGlyphIndex(def.MainTag);
                int seed = AbilityFx.StableSeed(def.Id);
                var frames = CombatFxArt.MakePrototypeFrames(seed, glyph, -1, 0);
                if (frames == null || frames.Length == 0) return;

                float frameW = frames[0].rect.width;
                if (frameW <= 0f) frameW = 128f;
                float px = 1f / frameW;
                float scale = AbilityFx.UnitScale(actor);
                Color tint = AbilityFx.DeriveTint(def);
                var pos = actor.current_position;

                // 1) 全身浮光膜（战斗之神式外表：覆盖全身的流动光膜，超能专属色）
                var film = CombatFxCore.Spawn(frames, pos, px, 9999f, FxLayer.Top, 15);
                if (film != null)
                {
                    film.Loop = true;                       // 帧动画持续脉动
                    film.FollowActor = actor;               // 贴身体跟随，死亡自动回收
                    film.FollowOffset = Vector2.zero;
                    film.Sized(scale * 1.2f, scale * 1.2f); // 覆盖全身
                    film.Color(new Color(tint.r, tint.g, tint.b, 0.20f),
                               new Color(tint.r, tint.g, tint.b, 0.05f));  // 低透明浮光，不挡视野
                    film.Spin = 15f;                        // 缓转 = 光在全身流动
                }

                // 2) 脚下光环（Ground 层反旋细环，站立场辨识）
                var ring = CombatFxCore.Spawn(frames, pos, px, 9999f, FxLayer.Ground, 12);
                if (ring != null)
                {
                    ring.Loop = true;
                    ring.FollowActor = actor;
                    ring.FollowOffset = new Vector2(0f, 0.08f * scale);
                    ring.Sized(scale * 0.75f, scale * 0.75f);
                    ring.Color(new Color(tint.r, tint.g, tint.b, 0.30f),
                               new Color(tint.r, tint.g, tint.b, 0.08f));
                    ring.Spin = -20f;                       // 与膜反旋，双层动感
                }

                // 3) 头顶星芒（上飘小光点，浮光上涌）
                var star = CombatFxCore.Spawn(CombatFxArt.Glint, pos + new Vector2(0f, 0.9f * scale), px, 9999f, FxLayer.Top, 22);
                if (star != null)
                {
                    star.Loop = true;
                    star.FollowActor = actor;
                    star.FollowOffset = new Vector2(0f, 0.9f * scale);
                    star.Sized(scale * 0.16f, scale * 0.16f);
                    star.Color(new Color(1f, 1f, 1f, 0.45f),
                               new Color(tint.r, tint.g, tint.b, 0.10f));
                    star.VZ = 0.25f;                        // 缓慢上涌
                    star.Drag = 0.4f;
                }

                // 4) 背后常驻法阵（v0.27.28/29：11 阶+ 专属；超能流=流派派生色，修炼流=境界色）
                SpawnBackArray(actor, pos, scale, tint);

                _attached[actor] = true;
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[CombatAuraFx] " + dsEx.Message);
            }
        }

        /// <summary>背后常驻法阵（11 阶+ 专属）：登神法阵（十二芒星+符文环+火焰纹）Behind 层缓转 + 外环反旋，
        /// 比单位大 2.2 倍。颜色 = colorOverride（超能派生色）或境界色（11 金/12 苍蓝/13 超神紫金）。</summary>
        private static void SpawnBackArray(Actor actor, Vector2 pos, float scale, Color? colorOverride = null)
        {
            try
            {
                int tier = Code.Data.CultivationData.GetRealmTier(actor);
                float strength = Code.Core.GeneCultivationConfig.MagicCircleStrength;   // v0.28.2
                if (tier < 11 || strength <= 0.01f) return;
                Color c = colorOverride.HasValue ? colorOverride.Value :
                    tier >= 13 ? new Color(0.85f, 0.65f, 1f)
                    : tier >= 12 ? new Color(0.70f, 0.90f, 1f)
                    : new Color(1f, 0.85f, 0.30f);
                var war = Code.Combat.Fx.CombatFxGlyphs.Get("art_glyph_wararray");
                if (war == null) return;
                float warScale = scale * (strength >= 1.5f ? 2.2f : 1.4f);   // v0.28.2：弱档 1.4×，标准 2.2×
                var arr = CombatFxCore.Spawn(war, pos, 1f / 128f, 9999f, FxLayer.Behind, 6);
                if (arr != null)
                {
                    arr.Loop = true;
                    arr.FollowActor = actor;
                    arr.FollowOffset = new Vector2(0f, 0.1f * scale);
                    arr.Sized(warScale, warScale);
                    arr.Color(c, new Color(c.r, c.g, c.b, strength >= 1.5f ? 0.15f : 0.09f));   // v0.28.2：弱档更淡
                    arr.Spin = 12f;                        // 缓转
                }
                var outer = CombatFxCore.Spawn(CombatFxArt.Rings[2], pos, 0.12f, 9999f, FxLayer.Ground, 10);
                if (outer != null)
                {
                    outer.Loop = true;
                    outer.FollowActor = actor;
                    outer.FollowOffset = new Vector2(0f, 0.1f * scale);
                    outer.Sized(warScale * (strength >= 1.5f ? 1.25f : 1.05f), warScale * (strength >= 1.5f ? 1.25f : 1.05f));
                    outer.Color(c, new Color(c.r, c.g, c.b, 0f));
                    outer.Spin = -22f;                     // 反旋
                }
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[CombatAuraFx] SpawnBackArray: " + dsEx.Message);
            }
        }

        /// <summary>清掉已死亡/已离开视野单位的记录（防字典膨胀；粒子本身由跟随机制自动回收）</summary>
        public static void Prune()
        {
            if (_attached.Count <= 0) return;
            var dead = new List<Actor>();
            foreach (var k in _attached.Keys)
                if (k == null || !k.isAlive()) dead.Add(k);
            for (int i = 0; i < dead.Count; i++) _attached.Remove(dead[i]);
        }
    }
}
