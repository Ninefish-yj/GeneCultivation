using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using HarmonyLib;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        // 访客不退出主图单位管理器。亲属、城市、装备和年度结算始终引用唯一的 Actor。
        private static readonly ConcurrentDictionary<long, Actor> _away = new ConcurrentDictionary<long, Actor>();

        internal static bool IsAwayIn(UnitDimensionSpace space, long actorId) =>
            space != null && space.Passages.Find(actorId) != null;

        private static bool Away(Actor actor) =>
            actor.data != null && _away.TryGetValue(actor.getID(), out var current) && ReferenceEquals(actor, current);

        // 与维度时钟同步安装，避免先启动跨图移动、再等待其他模块的补丁扫描。
        private static void InstallPassages()
        {
            var harmony = new Harmony("GeneCultivation.DimensionPassages");
            harmony.Patch(AccessTools.Method(typeof(ActorManager), "fillVisibleObjects"),
                prefix: new HarmonyMethod(typeof(VisitorMarkers), nameof(VisitorMarkers.Prefix)),
                postfix: new HarmonyMethod(typeof(VisitorMarkers), nameof(VisitorMarkers.Postfix)));
            harmony.Patch(AccessTools.Method(typeof(Actor), nameof(Actor.isInsideSomething)),
                postfix: new HarmonyMethod(typeof(VisitorVisibility), nameof(VisitorVisibility.Postfix)));
            harmony.Patch(AccessTools.Method(typeof(Actor), nameof(Actor.u1_checkInside)),
                postfix: new HarmonyMethod(typeof(VisitorActivity), nameof(VisitorActivity.Postfix)));
            harmony.Patch(AccessTools.Method(typeof(BaseSimObject), "canAttackTarget"),
                postfix: new HarmonyMethod(typeof(DimensionRealmManager), nameof(ExcludeVisitors)));
        }

        private static void ExcludeVisitors(BaseSimObject __instance, BaseSimObject __0, ref bool __result)
        {
            if (__result && ((__instance is Actor actor && Away(actor)) || (__0 is Actor target && Away(target))))
                __result = false;
        }

        // 并行可见性计算结束后再排除旅客。收藏标记由原版独立收集。
        private static class VisitorMarkers
        {
            internal static void Prefix()
            {
                if (_away.IsEmpty) return;
                foreach (var pair in _away)
                    if (pair.Value.data != null && pair.Value.getID() == pair.Key) pair.Value.is_visible = false;
            }

            internal static void Postfix(ActorManager __instance)
            {
                if (_away.IsEmpty) return;
                var list = __instance.visible_units_with_favorite;
                int kept = 0;
                for (int i = 0; i < list.count; i++)
                    if (!Away(list.array[i])) list.array[kept++] = list.array[i];
                Array.Clear(list.array, kept, list.count - kept);
                list.count = kept;
            }
        }

        // 复用原版室内单位的可见性、目标筛选与行为暂停，避免同时在两处行动。
        private static class VisitorVisibility
        {
            internal static void Postfix(Actor __instance, ref bool __result)
            {
                if (!__result && Away(__instance)) __result = true;
            }
        }

        private static class VisitorActivity
        {
            internal static void Postfix(Actor __instance)
            {
                if (!Away(__instance)) return;
                __instance.skipUpdates();
                __instance.skipBehaviour();
            }
        }

        internal static bool CanEnter(UnitDimensionSpace space, Actor actor) =>
            !IsVisiting && !IsTravelPending && HasAccess(space, actor) &&
            !actor.isInsideSomething() && !Away(actor) && !actor.isInMagnet() &&
            !actor.isFighting() && !actor.under_forces && !actor.asset.is_boat &&
            !actor.asset.force_ocean_creature && !actor.is_unconscious &&
            !ControllableUnit.isControllingUnit(actor) &&
            _liveWorlds.TryGetValue(space, out var world) && world.GateOpen();

        public static bool EnterSpace(long ownerId, long actorId)
        {
            var space = GetSpace(ownerId);
            var actor = ActorLookup.ById(actorId);
            if (space != null && !IsVisiting && !IsTravelPending && !SmoothLoader.isLoading() &&
                _liveWorlds.TryGetValue(space, out var world))
            {
                var trip = space.Passages.Find(actorId);
                if (trip != null && !trip.IsRaid)
                {
                    world.Recall(trip, world.Tick);
                    return true;
                }
                if (CanEnter(space, actor))
                {
                    world.Depart(actor, world.Tick);
                    return true;
                }
            }
            DSDebug.Warning($"[维度空间] 单位当前无法通行，主人 {ownerId}，单位 {actorId}");
            return false;
        }

        private sealed partial class LiveWorld
        {
            internal readonly List<ActorData> Visitors = new List<ActorData>();
            private readonly Dictionary<long, Actor> _sources = new Dictionary<long, Actor>();
            internal long Tick => checked((long)(Map.mapStats.world_time * DimensionEcology.StepsPerSecond));

            internal IEnumerable<ActorData> SceneUnits()
            {
                foreach (var visitor in Visitors) yield return visitor;
                foreach (var unit in Map.actors_data) yield return unit;
            }

            internal bool GateOpen()
            {
                var r = Space.Region;
                return Grid.CanStand(r.GateX, r.GateY) && !Blocked(r.GateX + r.GateY * Grid.Width);
            }

            internal void Depart(Actor actor, long tick)
            {
                var r = Space.Region;
                Attach(actor, Space.Passages.Start(actor.getID(), r.GateX, r.GateY, tick));
            }

            private void Attach(Actor actor, DimensionPassage trip)
            {
                actor.stopMovement();
                actor.is_visible = false;
                if (!_away.TryAdd(trip.ActorId, actor)) throw new InvalidOperationException("单位已在其他维度中");
                _sources.Add(trip.ActorId, actor);
                var view = new ActorData { id = trip.SceneId };
                CopyAppearance(actor, view, trip);
                Visitors.Add(view);
            }

            private static void CopyAppearance(Actor actor, ActorData view, DimensionPassage trip)
            {
                var source = actor.data;
                view.x = trip.X;
                view.y = trip.Y;
                view.asset_id = actor.asset.id;
                view.name = source.name;
                view.sex = source.sex;
                view.profession = actor.getProfession();
                view.head = source.head;
                view.health = actor.getHealth();
                view.level = source.level;
                view.custom_data_string = source.custom_data_string;
                view.custom_data_int = source.custom_data_int;
            }

            private void RestoreVisitors()
            {
                if (IsVisiting) return;
                var trips = Space.Passages;
                for (int i = trips.Active.Count - 1; i >= 0; i--)
                {
                    var trip = trips.Active[i];
                    var actor = ActorLookup.ById(trip.ActorId);
                    if (!Authorized(trip, actor) || trip.ReturnTick <= Tick ||
                        !Grid.CanStand(trip.X, trip.Y) || Blocked(trip.X + trip.Y * Grid.Width))
                    {
                        trips.Finish(trip, Tick);
                        continue;
                    }
                    Attach(actor, trip);
                }
            }

            private void Detach(long id)
            {
                var actor = _sources[id];
                if (_away.TryGetValue(id, out var current) && ReferenceEquals(actor, current)) _away.TryRemove(id, out _);
                _sources.Remove(id);
            }

            internal void Recall(DimensionPassage trip, long tick)
            {
                Detach(trip.ActorId);
                Visitors.RemoveAll(v => v.id == trip.SceneId);
                Orders.Forget(trip.SceneId);
                Space.Passages.Finish(trip, tick);
            }

            private void ReleaseVisitors()
            {
                foreach (var view in Visitors) Detach(-view.id);
                Visitors.Clear();
            }

            private void UpdateVisitors(long tick)
            {
                var trips = Space.Passages;
                for (int i = Visitors.Count - 1; i >= 0; i--)
                {
                    var view = Visitors[i];
                    var trip = trips.Find(-view.id);
                    Actor source = _sources[trip.ActorId];
                    if (tick >= trip.ReturnTick || !Away(source) || !Authorized(trip, source) ||
                        ControllableUnit.isControllingUnit(source) || !Grid.CanStand(trip.X, trip.Y))
                    {
                        Recall(trip, tick);
                        continue;
                    }
                    int cell = trip.X + trip.Y * Grid.Width;
                    if (trip.IsRaid && !AdvanceRaid(trip, tick)) continue;
                    int next = Orders.Step(view.id, cell, Grid, _blocked) ?? Grid.NextCell(cell, view.id, tick, _seed);
                    if (!Blocked(next))
                    {
                        trip.X = next % Grid.Width;
                        trip.Y = next / Grid.Width;
                    }
                    CopyAppearance(source, view, trip);
                }
                if (!Space.Stable || Space.IsHeirlessRuin) return;
                long? id = trips.Candidate(tick, Space.OwnerId, Space.Residents);
                if (!id.HasValue) return;
                var actor = ActorLookup.ById(id.Value);
                if (CanEnter(Space, actor)) Depart(actor, tick);
            }
        }
    }
}
