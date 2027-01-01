using System.Collections.Generic;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        private sealed partial class LiveWorld
        {
            private readonly List<ActorData> _withdrawn = new List<ActorData>();

            // 返回是否由入侵行动接管本步，防止同一单位再执行普通漫游。
            private bool AdvanceInvader(ActorData unit)
            {
                if (!DimensionInvaderRules.IsTemporary(unit)) return false;
                if (DimensionInvaderRules.Step(unit, Space.Region, Grid, Orders, _blocked, Intercepted(unit)) ==
                    DimensionInvaderRules.StepResult.Withdrawn)
                    _withdrawn.Add(unit);
                return true;
            }

            private bool Intercepted(ActorData unit)
            {
                foreach (var visitor in Visitors)
                    if (!Space.Passages.Find(-visitor.id).IsRaid && DimensionInvaderRules.InReach(unit, visitor)) return true;
                foreach (var guard in Map.actors_data)
                    if (guard.profession == UnitProfession.Warrior && guard.civ_kingdom_id > 0 &&
                        DimensionInvaderRules.InReach(unit, guard)) return true;
                return false;
            }

            private void FinishInvaders()
            {
                if (_withdrawn.Count == 0) return;
                foreach (var unit in _withdrawn) Map.actors_data.Remove(unit);
                _withdrawn.Clear();
                Map.mapStats.population = Map.actors_data.Count;
            }
        }
    }
}
