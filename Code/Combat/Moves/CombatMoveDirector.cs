using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx;
using Code.Data;
using Code.Realm.Prototype;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    public static partial class CombatMoveDirector
    {
        internal static readonly Dictionary<Actor, Dictionary<string, float>> _cooldowns =
            new Dictionary<Actor, Dictionary<string, float>>();

        private const float MaxFullZoom = 60f;

        private static bool CanFull(Vector2 at)
        {
            if (World.world == null || World.world.isPaused()) return false;
            Camera cam = Camera.main;
            if (cam == null) return false;
            float limit = CombatFxDirector.WideGateActive
                ? CombatFxDirector.MaxCoreZoom
                : MaxFullZoom;
            if (cam.orthographicSize > limit) return false;
            return CombatFxCore.OnScreen(at, 0.1f);
        }


        public static bool CanUse(Actor by, CombatMove move)
        {
            if (by == null || !by.isAlive() || move == null) return false;
            // #408 无身份（未绑定图鉴超能）单位不可用任何模组招式。
            if (!Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(by)) return false;
            if (CultivationData.GetRealmTier(by) < move.MinTier) return false;
            return !IsOnCooldown(by, move.Id);
        }

        public static float GetCooldown(Actor by, CombatMove move)
        {
            if (by == null || move == null) return 0f;
            if (!_cooldowns.TryGetValue(by, out var map)) return 0f;
            return map.TryGetValue(move.Id, out float v) ? Mathf.Max(0f, v) : 0f;
        }

        private static bool IsOnCooldown(Actor by, string moveId)
        {
            if (!_cooldowns.TryGetValue(by, out var map)) return false;
            return map.TryGetValue(moveId, out float v) && v > 0f;
        }

        internal static readonly Dictionary<Actor, CombatMove> _lastMove = new Dictionary<Actor, CombatMove>();
        private static float _lastMovePruneTime;

        public static CombatMove LastMoveOf(Actor by)
        {
            if (by == null) return null;
            CombatMove m;
            return _lastMove.TryGetValue(by, out m) ? m : null;
        }

        public static void PlayUltimateExternalFrame(CombatMove move, Vector2 pos, int tier)
        {
            if (move == null || !CombatMoveRegistry.HasExternalFrame(move.Id)) return;
            try
            {
                Color c = Color.white;
                switch (move.Id)
                {
                    case "mv_fate_verdict": FateVerdictFx.Play(pos, c, tier); break;
                    case "mv_concept_null": ConceptNullFx.Play(pos, c, tier); break;
                    case "mv_blade_downfall": CombatFx.BladeDownfall(pos, c, tier); break;
                    case "mv_blood_ocean": BloodOceanFx.Play(pos, c, tier); break;
                    case "mv_space_tear": SpaceTearFx.Play(pos, c, tier); break;
                    case "mv_holy_judgment": HolyJudgmentFx.Play(pos, c, tier); break;
                    case "mv_element_doom": ElementDoomFx.Play(pos, c, tier); break;
                    case "mv_beast_avatar": BeastAvatarFx.Play(pos, c, tier); break;
                    case "mv_spirit_sense": SpiritSenseFx.Play(pos, c, tier); break;
                    case "mv_mind_abyss": MindAbyssFx.Play(pos, c, tier); break;
                    case "mv_time_freeze": TimeFreezeFx.Play(pos, c, tier); break;
                    case "mv_life_bloom": LifeBloomFx.Play(pos, c, tier); break;
                    case "mv_death_ferry": DeathFerryFx.Play(pos, c, tier); break;
                    case "mv_machine_flood": MachineFloodFx.Play(pos, c, tier); break;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] cast external fx: " + e.Message); }
        }

        public static bool Execute(CombatMove move, Actor by, Actor target, AbilityCodexEntry pCodex = null)
        {
            try
            {
                if (!CanUse(by, move)) return false;
                if (by.current_position == null) return false;
                Vector2 pos = by.current_position;
                Vector2 targetPos = target != null && target.isAlive()
                    ? target.current_position
                    : pos + new Vector2(1f, 0f);
                Execute(move, by, pos, targetPos, target, pCodex);
                return true;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] Execute(actor): " + e.Message);
                return false;
            }
        }

        public static void Execute(CombatMove move, Actor by, Vector2 pos, Vector2 targetPos, Actor target = null, AbilityCodexEntry pCodex = null)
        {
            bool wide = move != null && move.Weight != MoveWeight.Light;
            if (wide) CombatFxDirector.BeginWideGate();
            try
            {
                if (move == null || by == null || !by.isAlive()) return;
                int tier = CultivationData.GetRealmTier(by);
                try
                {
                    if (by.isFlying() && by.position_height > 0.02f)
                        pos.y += Mathf.Min(by.position_height, FxAnchors.MaxFlightLift);
                    if (target != null && target.isAlive() && target.isFlying() && target.position_height > 0.02f)
                        targetPos.y += Mathf.Min(target.position_height, FxAnchors.MaxFlightLift);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (move.Id != null) _lastMove[by] = move;
                Charge(move, by, pos, tier);
                Strike(move, by, pos, targetPos, tier, target, pCodex);
                if (move.Weight == MoveWeight.Ultimate)
                {
                    CombatSpotlight.Focus(by, target, 1.8f);
                    // 终极技全屏氛围：压暗全场 + 轻微慢动作，突出"大招降临"的沉浸感
                    try
                    {
                        CombatFxCinema.Dim(0.52f, new Color(0.02f, 0.02f, 0.08f), 0.22f, vignette: true);
                        CombatFxCinema.Undim(0.55f);
                        CombatFxCinema.SlowMo(0.55f, 0.5f);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] ultimate cinema: " + e.Message); }
                }
                else if (move.Weight == MoveWeight.Heavy) CombatSpotlight.Pulse(by, 1.1f);
                if (move.Weight != MoveWeight.Light)
                {
                    float echo = move.Weight == MoveWeight.Ultimate ? 0.20f : 0.14f;
                    MoveScript.Append(by, tier, new MoveCue(echo, MoveTempo.Follow, () =>
                    {
                        try
                        {
                            if (!CombatFxDirector.CanFull(targetPos)) return;
                            CombatFxDirector.Shockwave(targetPos, 3f + tier * 0.55f);
                        }
                        catch (System.Exception e2) { Code.Core.DSDebug.Verbose("[MoveDirector] echo: " + e2.Message); }
                    }));
                }
                PutOnCooldown(by, move.Id, move.Cooldown);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] Execute: " + e.Message);
            }
            finally
            {
                if (wide) CombatFxDirector.EndWideGate();
            }
        }


        private static void Charge(CombatMove move, Actor by, Vector2 pos, int tier)
        {
            if (!CanFull(pos)) return;
            float pScale = move.Weight == MoveWeight.Ultimate ? 1.5f
                : move.Weight == MoveWeight.Heavy ? 1.25f : 1f;
            CombatFxDirector.ChargeOrb(by, pos, tier, pScale);
            try { Code.Combat.AI.CombatRead.NotifyCharge(by, pos, tier); }
            catch (System.Exception dsExI) { Code.Core.DSDebug.Verbose("[Interrupt] " + dsExI.Message); }
        }

        private static Color TierColor(int tier)
        {
            if (tier >= 13) return new Color(1f, 0.85f, 0.25f);
            if (tier >= 11) return new Color(0.75f, 0.9f, 1f);
            if (tier >= 9) return new Color(0.85f, 0.7f, 1f);
            if (tier >= 6) return new Color(0.55f, 0.8f, 1f);
            return new Color(1f, 1f, 1f);
        }


        private static void PutOnCooldown(Actor by, string moveId, float seconds)
        {
            if (by == null || moveId == null) return;
            if (!_cooldowns.TryGetValue(by, out var map))
            {
                map = new Dictionary<string, float>();
                _cooldowns[by] = map;
            }
            map[moveId] = seconds;
        }

        private static readonly List<Actor> _tickKeys = new List<Actor>(64);
        private static readonly List<string> _tickMoves = new List<string>(8);

        public static void Tick(float dt)
        {
            try { CombatLink.Tick(dt); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatLink] tick: " + dsEx.Message); }
            if (_cooldowns.Count == 0) return;
            _tickKeys.Clear();
            foreach (var k in _cooldowns.Keys) _tickKeys.Add(k);
            var keys = _tickKeys;
            var dead = new List<Actor>();
            for (int i = 0; i < keys.Count; i++)
            {
                Actor actor = keys[i];
                if (actor == null || !actor.isAlive())
                {
                    dead.Add(actor);
                    continue;
                }
                if (!_cooldowns.TryGetValue(actor, out var moves) || moves == null)
                {
                    dead.Add(actor);
                    continue;
                }
                bool empty = true;
                _tickMoves.Clear();
                foreach (var mk0 in moves.Keys) _tickMoves.Add(mk0);
                var moveKeys = _tickMoves;
                for (int j = 0; j < moveKeys.Count; j++)
                {
                    string mk = moveKeys[j];
                    if (!moves.TryGetValue(mk, out float nv0)) continue;
                    float nv = nv0 - dt;
                    moves[mk] = nv;
                    if (nv > 0f) empty = false;
                }
                if (empty) dead.Add(actor);
            }
            foreach (var d in dead) _cooldowns.Remove(d);

            PruneLastMove();
        }

        private static void PruneLastMove()
        {
            if (_lastMove.Count <= 0) return;
            float now = Time.unscaledTime;
            if (now - _lastMovePruneTime < 30f) return;
            _lastMovePruneTime = now;
            var dead = new List<Actor>();
            var snapshot = new List<Actor>(_lastMove.Keys);
            for (int i = 0; i < snapshot.Count; i++)
            {
                if (snapshot[i] == null || !snapshot[i].isAlive()) dead.Add(snapshot[i]);
            }
            for (int i = 0; i < dead.Count; i++) _lastMove.Remove(dead[i]);
        }

        public static void ClearAll()
        {
            _cooldowns.Clear();
            _lastMove.Clear();
        }
    }
}
