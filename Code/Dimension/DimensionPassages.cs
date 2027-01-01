using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    [Serializable]
    public sealed class DimensionPassage
    {
        public long ActorId;
        public int X, Y;
        public long ReturnTick;
        // 远征者是攻方主人。记录出发时的守方编号，继承后旧战事终止。
        public long RaidTargetId;
        internal bool IsRaid => RaidTargetId > 0;

        // 维度原生单位使用正编号。负值只用于场景选择、寻路，不写入原版单位列表。
        internal long SceneId => -ActorId;
    }

    [Serializable]
    public sealed class DimensionPassages
    {
        public List<DimensionPassage> Active = new List<DimensionPassage>();
        public long NextDeparture;
        public int Cursor;

        internal DimensionPassage Find(long actorId)
        {
            foreach (var trip in Active)
                if (trip.ActorId == actorId) return trip;
            return null;
        }

        // 每次轮到一名成员，驻留一个世界月。手动召回后同一时刻不再出发。
        internal long? Candidate(long tick, long ownerId, List<long> residents)
        {
            if (tick < NextDeparture || Active.Count != 0) return null;
            NextDeparture = tick + DimensionEcology.StepsPerMonth;
            int index = Cursor % (residents.Count + 1);
            Cursor = (index + 1) % (residents.Count + 1);
            return index == 0 ? ownerId : residents[index - 1];
        }

        internal DimensionPassage Start(long actorId, int x, int y, long tick)
        {
            if (actorId <= 0 || Find(actorId) != null)
                throw new InvalidOperationException("维度访客编号无效或已在维度内 " + actorId);
            var trip = new DimensionPassage
            {
                ActorId = actorId, X = x, Y = y, ReturnTick = tick + DimensionEcology.StepsPerMonth
            };
            Active.Add(trip);
            return trip;
        }

        internal void Finish(DimensionPassage trip, long tick)
        {
            if (!Active.Remove(trip)) throw new InvalidOperationException("找不到返程的维度访客");
            NextDeparture = tick + DimensionEcology.StepsPerMonth;
        }
    }
}
