
using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Core
{
    public static class AgeQueue
    {
        private static readonly AnnualWorkQueue _ageQueue = new AnnualWorkQueue();

        internal static int Count { get { return _ageQueue.Count; } }

        internal static void Clear()
        {
            _ageQueue.Clear();
        }

        public static void QueueAgeTick(Actor actor)
        {
            if (actor == null) return;
            _ageQueue.Enqueue(actor.getID());
        }


        public static void DrainAgeQueue(float pMsBudget, int pMaxItems = 512)
        {
            if (_ageQueue.Count == 0) return;
            var timer = WorkTimer.Start();
            int done = 0;
            while (_ageQueue.Count > 0 && done < pMaxItems)
            {
                if (done > 0 && timer.ElapsedMs >= pMsBudget) break;
                Actor actor = ActorLookup.ById(_ageQueue.Dequeue(out _));
                done++;
                try { OnActorAgeUpdated(actor); }
                catch (Exception e) { Code.Core.Safe.Report("AgeQueue", e); }
            }
        }


        public static bool OnActorAgeUpdated(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            if (World.world == null) return false;

            int ageNow = Mathf.FloorToInt((float)actor.getAge());
            if (ageNow < 1) return false;

            int ageLast = CultivationData.GetLastSettledYear(actor);
            if (ageLast == 0) ageLast = ageNow;

            if (ageNow <= ageLast) return false;

            AnnualTickManager.ExecuteGlobalAnnualSettlement();

            CultivationData.SetLastSettledYear(actor, ageNow);
            return true;
        }

    }
}
