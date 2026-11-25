// ============================================================
// 文件: AbilityShift.cs
// 职责: 真位移——把单位的逻辑坐标从 A 直接搬到 B。
//
// 背景：项目里"突进/闪现/瞬步"此前全部只写 move_jump_offset（渲染偏移），
//       单位的 current_position 一步没动。于是：
//         · 闪现躲不掉范围伤害（人还在原地吃伤害）
//         · 突进打不到人（贴图冲过去了，逻辑位置没进身）
//         · 大挪移挪不动任何人（只是给一圈人挂了减速）
//       这个文件补的就是"真正改坐标"那条通道。
//
// 依据（反编译 Actor）：
//   · current_position 是 BaseSimObject 的 public Vector2，可直接写；
//   · current_tile 是 public WorldTile；
//   · dirty_current_tile 是 internal，但 HighTierFlight 已在写（项目可访问），
//     写脏后下一拍 checkFindCurrentTile → findCurrentTile 会重算格子、
//     处理"落点在岩浆/海里/建筑上"的自动挪位；
//   · stopMovement() 清路径——不清的话下一拍 AI 会沿旧路径把单位拉回去。
// ============================================================

using Code.Combat.Fx;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class AbilityShift
    {
        /// <summary>位移距离的硬性下限（格）：太短看不出，还会被判成"没动"。</summary>
        internal const float MinDist = 1.0f;

        /// <summary>位移距离的硬性上限（格）：再远就成了横穿半张图。</summary>
        internal const float MaxDist = 7.0f;

        /// <summary>同一单位两次位移的最小间隔——一帧内被多个来源反复搬会看起来像抖。</summary>
        private const float CooldownSec = 0.6f;

        private static readonly System.Collections.Generic.Dictionary<Actor, float> _lastAt =
            new System.Collections.Generic.Dictionary<Actor, float>();

        // ---------------- 决策 ----------------

        /// <summary>
        /// 这条超能是否应该真的搬人。
        /// 有些 Move 只是"手伸长/隔空取物/改水流"，把自己搬走反而出戏，单列白名单排除。
        /// </summary>
        internal static bool ShouldShift(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return false;
            switch (pEntry.Id)
            {
                case "sprite_046":   // 壁虎攀墙：原地吸附，位移无意义
                case "sprite_051":   // 猿臂：伸长的是手臂
                case "sprite_168":   // 隔空取物：搬的是物
                case "sprite_002":   // 潮汐牵引：改的是水
                case "sprite_009":   // 风之回廊：造的是风道
                case "sprite_174":   // 位置交换：由 S174System 调 Swap 成对搬，统一入口不该再搬一次
                case "sprite_193":   // 大挪移：由 S193System 调 ScrambleInRadius 整片重排
                    return false;
                default:
                    return true;
            }
        }

        /// <summary>空间/时间系无视障碍（跳过空间）；其余沿地面冲过去，不能穿墙。</summary>
        internal static bool IgnoresWalls(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return false;
            return pEntry.Series == AbilitySeries.Space || pEntry.Series == AbilitySeries.Time;
        }

        // ---------------- 落点 ----------------

        /// <summary>落点是否站得住。液体/岩浆一律不落（会淹死或烧死），建筑内只有穿墙位移能落。</summary>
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

        /// <summary>
        /// 从当前位置朝 pToward 方向找一个能站的落点，优先取 pWanted 距离，
        /// 不成就一格一格往回缩（避免落在水里就整段位移作废）。
        /// </summary>
        internal static bool TryPickLanding(Actor pActor, Vector2 pToward, float pWanted,
            bool pIgnoreWalls, out Vector2 pLanding)
        {
            pLanding = default(Vector2);
            if (pActor == null || World.world == null) return false;
            Vector2 from = pActor.current_position;

            Vector2 dir = pToward - from;
            if (dir.sqrMagnitude < 0.04f)
            {
                // 目标就在脚下：随便挑个方向，别原地不动
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            }
            dir.Normalize();

            float want = Mathf.Clamp(pWanted, MinDist, MaxDist);
            for (float d = want; d >= MinDist - 0.01f; d -= 0.35f)
            {
                Vector2 p = from + dir * d;
                // 越界时 GetTileSimple 返回 null，CanLand 会挡掉，不必再单独判边界
                WorldTile t = World.world.GetTileSimple(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));
                if (!CanLand(t, pIgnoreWalls)) continue;
                pLanding = p;
                return true;
            }
            return false;
        }

        // ---------------- 搬人 ----------------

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
                pActor.stopMovement();                    // 清路径：否则下一拍 AI 沿旧路径把人拉回去
                pActor.move_jump_offset = Vector2.zero;   // 残留的突进偏移会让落点看起来偏一格
                pActor.current_position = pTo;
                pActor.current_tile = tile;
                pActor.dirty_current_tile = true;         // 下一拍重算格子
                try { pActor.velocity = Vector3.zero; } catch { }
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[Shift] move fail " + e.Message);
                return false;
            }

            _lastAt[pActor] = now;
            if (_lastAt.Count > 512) _lastAt.Clear();     // 字典防无界；换世另有 Clear
            return true;
        }

        /// <summary>
        /// 超能位移主入口：朝目标贴过去（无目标则朝施法中心推进）。
        /// 返回是否真的搬动了——调用方可据此决定要不要补"原地"演出。
        /// </summary>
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
                // 贴到目标身边停：留出双方体宽，避免落点重叠把人挤开
                float size = 1.0f;
                try { if (pTarget.stats != null) size = Mathf.Max(0.5f, pTarget.stats["size"]); }
                catch { }
                dist = Vector2.Distance(from, toward) - size - 0.4f;
            }
            else
            {
                // 无目标：按图鉴半径推进（半径 2.5~4.5 → 3~6 格），至少跨出一个身位
                dist = Mathf.Max(pEntry.Radius * 1.35f, MinDist + 0.5f);
            }

            Vector2 landing;
            if (!TryPickLanding(pCaster, toward, dist, walls, out landing)) return false;
            if (!TryShiftTo(pCaster, landing, walls)) return false;

            PlayShiftFx(from, landing, TintOf(pEntry));
            return true;
        }

        /// <summary>两个单位互换位置（174 位阶交换那类）。</summary>
        internal static bool Swap(Actor pA, Actor pB)
        {
            if (pA == null || pB == null || !pA.isAlive() || !pB.isAlive()) return false;
            Vector2 a = pA.current_position;
            Vector2 b = pB.current_position;
            if (!TryShiftTo(pA, b, true)) return false;
            if (!TryShiftTo(pB, a, true))
            {
                // B 没换成：把 A 放回去，别只搬一半
                TryShiftTo(pA, a, true);
                return false;
            }
            return true;
        }

        /// <summary>换世/清场时调用，别把上一张图的坐标冷却带到新图。</summary>
        internal static void Clear()
        {
            _lastAt.Clear();
            _scrambleBuf.Clear();
            _posBuf.Clear();
        }

        // ---------------- 整片重排（大挪移） ----------------

        private static readonly System.Collections.Generic.List<Actor> _scrambleBuf =
            new System.Collections.Generic.List<Actor>(32);
        private static readonly System.Collections.Generic.List<Vector2> _posBuf =
            new System.Collections.Generic.List<Vector2>(32);

        /// <summary>
        /// 把半径内地面单位的站位随机重排（各自落到别人原来的位置），大挪移用。
        /// 飞行单位跳过（重排后可能悬空）；不安全落点跳过（保持原位，不硬塞进水里）。
        /// </summary>
        internal static int ScrambleInRadius(Actor pCaster, Vector2 pCenter, float pRadius, int pMax = 24)
        {
            World w = World.world;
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
                if (TryShiftTo(_scrambleBuf[i], to, true)) moved++;
            }
            return moved;
        }

        // ---------------- 演出 ----------------

        private static Color TintOf(AbilityCodexEntry pEntry)
        {
            uint rgb = pEntry != null ? pEntry.Rgb : 0xA88CD8u;
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }

        /// <summary>起点收缩一环、落点散开三环——对标参考视频里"消失 → 落地涟漪"的读法。</summary>
        internal static void PlayShiftFx(Vector2 pFrom, Vector2 pTo, Color pTint)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pFrom, 8f) && !CombatFxCore.OnScreen(pTo, 8f)) return;
                Rings(pFrom, pTint, 0.8f, true);
                Rings(pTo, pTint, 1.0f, false);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Shift] fx " + e.Message); }
        }

        private static void Rings(Vector2 pPos, Color pTint, float pScale, bool pCollapse)
        {
            Sprite ring = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0 ? CombatFxArt.Rings[0] : null;
            if (ring == null) return;

            for (int i = 0; i < 3; i++)
            {
                float life = 0.42f + i * 0.16f;
                float to = (pCollapse ? 1.0f : 2.6f - i * 0.45f) * pScale;
                CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, 1f / 100f, life, FxLayer.Ground, 6);
                if (p == null) continue;
                p.Sized(pCollapse ? 0.75f * pScale : 0.35f * pScale, to);
                float a = 0.55f - i * 0.12f;
                p.Color(new Color(pTint.r, pTint.g, pTint.b, a),
                        new Color(pTint.r, pTint.g, pTint.b, 0f));
            }
        }
    }
}
