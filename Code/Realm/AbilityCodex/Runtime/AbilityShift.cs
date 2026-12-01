
using Code.Combat.Fx;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class AbilityShift
    {
        internal const float MinDist = 1.0f;

        internal const float MaxDist = 7.0f;

        private const float CooldownSec = 0.6f;

        private static readonly System.Collections.Generic.Dictionary<Actor, float> _lastAt =
            new System.Collections.Generic.Dictionary<Actor, float>();

        internal static int LiveCount => _lastAt.Count;

        internal static float RemainingCooldown(Actor pActor)
        {
            if (pActor == null) return 0f;
            if (!_lastAt.TryGetValue(pActor, out float last)) return 0f;
            float remain = CooldownSec - (Time.unscaledTime - last);
            return remain > 0f ? remain : 0f;
        }


        internal static bool ShouldShift(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return false;
            switch (pEntry.Id)
            {
                case "sprite_046":
                case "sprite_051":
                case "sprite_168":
                case "sprite_002":
                case "sprite_009":
                case "sprite_174":
                case "sprite_193":
                    return false;
                default:
                    return true;
            }
        }

        internal static bool IgnoresWalls(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return false;
            return pEntry.Series == AbilitySeries.Space || pEntry.Series == AbilitySeries.Time;
        }


        internal static bool CanLand(WorldTile pTile, bool pIgnoreWalls)
        {
            if (pTile == null) return false;
            TileTypeBase type = pTile.Type;
            if (type == null) return false;
            if (type.liquid) return false;
            if (type.lava) return false;
            if (type.block && !pIgnoreWalls) return false;
            if (pTile.building != null && !pIgnoreWalls) return false;
            return true;
        }

        internal static bool TryPickLanding(Actor pActor, Vector2 pToward, float pWanted,
            bool pIgnoreWalls, out Vector2 pLanding)
        {
            pLanding = default(Vector2);
            if (pActor == null || World.world == null) return false;
            Vector2 from = pActor.current_position;

            Vector2 dir = pToward - from;
            if (dir.sqrMagnitude < 0.04f)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            }
            dir.Normalize();

            float want = Mathf.Clamp(pWanted, MinDist, MaxDist);
            for (float d = want; d >= MinDist - 0.01f; d -= 0.35f)
            {
                Vector2 p = from + dir * d;
                WorldTile t = World.world.GetTileSimple(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));
                if (!CanLand(t, pIgnoreWalls)) continue;
                pLanding = p;
                return true;
            }
            return false;
        }


        internal static bool TryShiftTo(Actor pActor, Vector2 pTo, bool pIgnoreWalls)
        {
            if (pActor == null || !pActor.isAlive() || World.world == null) return false;

            WorldTile tile = World.world.GetTileSimple(Mathf.RoundToInt(pTo.x), Mathf.RoundToInt(pTo.y));
            if (!CanLand(tile, pIgnoreWalls)) return false;

            Vector2 from = pActor.current_position;
            if ((pTo - from).sqrMagnitude < MinDist * MinDist * 0.5f) return false;

            float now = Time.unscaledTime;
            float last;
            if (_lastAt.TryGetValue(pActor, out last) && now - last < CooldownSec) return false;

            try
            {
                pActor.stopMovement();
                pActor.move_jump_offset = Vector2.zero;
                pActor.current_position = pTo;
                pActor.current_tile = tile;
                pActor.dirty_current_tile = true;
                try { pActor.velocity = Vector3.zero; } catch { }
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[Shift] move fail " + e.Message);
                return false;
            }

            _lastAt[pActor] = now;
            if (_lastAt.Count > 512) _lastAt.Clear();
            return true;
        }

        internal static bool ShiftForAbility(Actor pCaster, Actor pTarget, Vector2 pCenter,
            AbilityCodexEntry pEntry)
        {
            if (pCaster == null || !pCaster.isAlive() || pEntry == null) return false;
            if (!ShouldShift(pEntry)) return false;

            bool walls = IgnoresWalls(pEntry);
            Vector2 from = pCaster.current_position;

            bool hasTarget = pTarget != null && pTarget.isAlive();
            Vector2 toward = hasTarget ? pTarget.current_position : pCenter;

            float dist;
            if (hasTarget)
            {
                float size = 1.0f;
                try { if (pTarget.stats != null) size = Mathf.Max(0.5f, pTarget.stats["size"]); }
                catch { }
                dist = Vector2.Distance(from, toward) - size - 0.4f;
            }
            else
            {
                dist = Mathf.Max(pEntry.Radius * 1.35f, MinDist + 0.5f);
            }

            Vector2 landing;
            if (!TryPickLanding(pCaster, toward, dist, walls, out landing)) return false;
            if (!TryShiftTo(pCaster, landing, walls)) return false;

            PlayShiftFx(from, landing, TintOf(pEntry), pEntry.Series == AbilitySeries.Space);
            SpawnShiftTrail(pCaster, from, landing, pEntry);
            return true;
        }

        internal static bool Swap(Actor pA, Actor pB, Color pTint)
        {
            if (pA == null || pB == null || !pA.isAlive() || !pB.isAlive()) return false;
            Vector2 a = pA.current_position;
            Vector2 b = pB.current_position;
            if (!TryShiftTo(pA, b, true)) return false;
            if (!TryShiftTo(pB, a, true))
            {
                TryShiftTo(pA, a, true);
                return false;
            }
            ShiftRippleFx.PlaySwap(a, b, pTint);
            return true;
        }

        /// <summary>
        /// 把半径内的敌人沿径向推开。此前「击退 / 震开 / 排开」这类语义只能靠
        /// slowness 假装，敌人站在原地不动，玩家读不出「被推开」。
        /// 推距按距离衰减：贴脸的最远，圈边的最小，避免边缘目标被推出视野。
        /// </summary>
        internal static int Knockback(Actor pCaster, Vector2 pCenter, float pRadius, float pStrength,
            int pMax = 24)
        {
            MapBox w = World.world;
            if (w == null || w.units == null || pRadius <= 0.2f || pStrength <= 0f) return 0;

            _scrambleBuf.Clear();
            float r2 = pRadius * pRadius;
            System.Collections.Generic.List<Actor> alive = w.units.units_only_alive;
            for (int i = 0; i < alive.Count && _scrambleBuf.Count < pMax; i++)
            {
                Actor a = alive[i];
                if (a == null || !a.isAlive() || a == pCaster) continue;
                if ((a.current_position - pCenter).sqrMagnitude > r2) continue;
                if (a.isFlying()) continue;
                _scrambleBuf.Add(a);
            }

            int moved = 0;
            for (int i = 0; i < _scrambleBuf.Count; i++)
            {
                Actor a = _scrambleBuf[i];
                Vector2 d = a.current_position - pCenter;
                if (d.sqrMagnitude < 0.0001f) d = new Vector2(UnityEngine.Random.value - 0.5f, UnityEngine.Random.value - 0.5f);
                if (d.sqrMagnitude < 0.0001f) d = new Vector2(1f, 0f);
                d.Normalize();
                float dist = (a.current_position - pCenter).magnitude;
                float falloff = 1f - Mathf.Clamp01(dist / pRadius);
                float push = Mathf.Clamp(pStrength * (0.40f + 0.60f * falloff), 0.8f, 4.5f);
                Vector2 to = a.current_position + d * push;
                if (!TryShiftTo(a, to, true)) continue;
                if (moved < 6) ShiftRippleFx.PlayLight(to, new Color(0.95f, 0.86f, 0.62f, 1f));
                moved++;
            }
            _scrambleBuf.Clear();
            return moved;
        }

        internal static void Clear()
        {
            _lastAt.Clear();
            _scrambleBuf.Clear();
            _posBuf.Clear();
        }


        private static readonly System.Collections.Generic.List<Actor> _scrambleBuf =
            new System.Collections.Generic.List<Actor>(32);
        private static readonly System.Collections.Generic.List<Vector2> _posBuf =
            new System.Collections.Generic.List<Vector2>(32);

        internal static int ScrambleInRadius(Actor pCaster, Vector2 pCenter, float pRadius, int pMax = 24)
        {
            MapBox w = World.world;
            if (w == null || w.units == null) return 0;

            _scrambleBuf.Clear();
            _posBuf.Clear();
            float r2 = pRadius * pRadius;

            System.Collections.Generic.List<Actor> alive = w.units.units_only_alive;
            for (int i = 0; i < alive.Count && _scrambleBuf.Count < pMax; i++)
            {
                Actor a = alive[i];
                if (a == null || !a.isAlive()) continue;
                if ((a.current_position - pCenter).sqrMagnitude > r2) continue;
                if (a.isFlying()) continue;
                _scrambleBuf.Add(a);
                _posBuf.Add(a.current_position);
            }
            if (_scrambleBuf.Count < 2) return 0;

            for (int i = _posBuf.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                Vector2 t = _posBuf[i];
                _posBuf[i] = _posBuf[j];
                _posBuf[j] = t;
            }

            int moved = 0;
            for (int i = 0; i < _scrambleBuf.Count; i++)
            {
                Vector2 to = _posBuf[i];
                WorldTile tile = w.GetTileSimple(Mathf.RoundToInt(to.x), Mathf.RoundToInt(to.y));
                if (!CanLand(tile, true)) continue;
                if (!TryShiftTo(_scrambleBuf[i], to, true))
                {
                    continue;
                }
                if (moved < 6) ShiftRippleFx.PlayLight(to, new Color(0.66f, 0.55f, 0.85f, 1f));
                moved++;
            }
            return moved;
        }


        internal static void PlayShiftFx(Vector2 pFrom, Vector2 pTo, Color pTint, bool pSpace)
        {
            try { ShiftRippleFx.Play(pFrom, pTo, pTint, pSpace); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Shift] fx " + e.Message); }
        }

        /// <summary>
        /// 位移落点残像 + 路径涂抹（#393）：仅 Move 类或 Mobility 技巧条目在真实位移成功后挂；
        /// 其余唯一机制主动调用的闪现/换位只保留既有涟漪，不叠残像。
        /// 节流走 PerfGovernor.FxAllowed；图元走 CombatFxCore.Spawn 对象池（门面内部受 Live / 亮度预算
        /// 约束，高倍速按概率回收）；落点残像寿命/透明度随条目 Tier 分级，高倍速缩短。
        /// </summary>
        private static void SpawnShiftTrail(Actor pCaster, Vector2 pFrom, Vector2 pLanding, AbilityCodexEntry pEntry)
        {
            try
            {
                if (pCaster == null || pEntry == null) return;
                if (!Code.Core.PerfGovernor.FxAllowed) return;
                if (!IsTrailedShift(pEntry)) return;

                bool highSpeed = Code.Core.AnnualTickManager.IsHighSpeed;
                // 高倍速降密度：仅按概率保留落点残像与涂抹。
                if (highSpeed && UnityEngine.Random.value > 0.35f) return;

                Color tint = TintOf(pEntry);
                int tier = Mathf.Clamp(pEntry.Tier, 1, 9);

                // 路径涂抹：from→landing 三段残影；门面内部按位移距离/点位判空。
                CombatFxDirector.Smear(pCaster, pFrom, pLanding, tint);

                // 落点残像：位移落地处留一抹短寿命单位残影。
                float life = ShiftTrailLife(tier, highSpeed);
                float alpha = ShiftTrailAlpha(tier);
                CombatFxDirector.Afterimage(pCaster, pLanding, alpha, life, tint);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[Shift] trail " + e.Message);
            }
        }

        private static bool IsTrailedShift(AbilityCodexEntry pEntry)
        {
            if (pEntry.EffectKind == AbilityEffectKind.Move) return true;
            return AbilityCodexTechniques.SlotAt(pEntry.Id, TechniqueId.Mobility) != null;
        }

        private static float ShiftTrailLife(int pTier, bool pHighSpeed)
        {
            float life;
            if (pTier >= 8) life = 0.40f;
            else if (pTier >= 6) life = 0.34f;
            else if (pTier >= 3) life = 0.28f;
            else life = 0.22f;
            return pHighSpeed ? life * 0.6f : life;
        }

        private static float ShiftTrailAlpha(int pTier)
        {
            if (pTier >= 8) return 0.44f;
            if (pTier >= 6) return 0.38f;
            if (pTier >= 3) return 0.32f;
            return 0.24f;
        }

        internal static Color TintOf(AbilityCodexEntry pEntry)
        {
            uint rgb = pEntry != null ? pEntry.Rgb : 0xA88CD8u;
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }
    }
}
