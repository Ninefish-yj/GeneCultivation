using System;

namespace Code.Dimension
{
    // 失守损失已由年度事件结算。幸存者向锚点推进，遭拦截或得手后沿可通行地形撤离。
    internal static class DimensionInvaderRules
    {
        internal const string Marker = "ds_dimension_invader";
        private const string Leaving = "ds_dimension_withdrawing";

        // 原版独占地图也能产生同标记单位。接入原版归属或关系网的单位交回原版维护。
        internal static bool IsTemporary(ActorData a) =>
            a.id > 0 && a.custom_data_float != null && a.custom_data_float.TryGetValue(Marker, out float value) &&
            value > 0 && a.subspecies <= 0 && a.cityID <= 0 && a.civ_kingdom_id <= 0 && a.homeBuildingID <= 0 &&
            a.transportID <= 0 && a.family <= 0 && a.clan <= 0 && a.army <= 0 && a.culture <= 0 && a.religion <= 0 &&
            a.language <= 0 && a.plot <= 0 && a.lover <= 0 && a.best_friend_id <= 0 && a.births == 0 &&
            a.parent_id_1 <= 0 && a.parent_id_2 <= 0 && !a.favorite && a.inventory == null && !(a.saved_items?.Count > 0);

        internal static bool InReach(ActorData a, ActorData guard) => guard.health > 0 && guard.transportID <= 0 &&
            Math.Abs(a.x - guard.x) + Math.Abs(a.y - guard.y) <= 1;

        internal enum StepResult { Moving, Withdrawn }

        internal static StepResult Step(ActorData a, DimensionSpaceRegion r, DimensionLiveGrid grid,
            DimensionOrders orders, Predicate<int> blocked, bool intercepted)
        {
            if (!IsTemporary(a)) throw new InvalidOperationException("不能调度非临时入侵者 " + a.id);
            if (a.health > 0)
            {
                if (!a.hasFlag(Leaving))
                {
                    if (!intercepted && MoveToward(r.AnchorX, r.AnchorY)) return StepResult.Moving;
                    // 保存撤离方向，读档后从当前位置重算路线。
                    a.addFlag(Leaving);
                    orders.Forget(a.id);
                }
                if (MoveToward(r.GateX, r.GateY)) return StepResult.Moving;
            }
            // 到门口或两个目的地均已隔绝，结束本次事件，不计为死亡。
            orders.Forget(a.id);
            return StepResult.Withdrawn;

            bool MoveToward(int x, int y)
            {
                if (a.x == x && a.y == y) return false;
                if (orders.Remaining(a.id) == 0 && !orders.Route(a.id, grid, a.x, a.y, x, y, blocked)) return false;
                int next = orders.Step(a.id, a.x + a.y * grid.Width, grid, blocked).Value;
                a.x = next % grid.Width;
                a.y = next / grid.Width;
                return true;
            }
        }
    }
}
