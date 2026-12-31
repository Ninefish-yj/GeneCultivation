
using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Core
{
    public static class AgeQueue
    {
        private const int MaxAgeQueue = 8192;
        private static readonly HashSet<Actor> _ageQueueSet = new HashSet<Actor>();
        private static readonly List<Actor> _ageQueue = new List<Actor>(256);

        internal static int Count { get { return _ageQueue.Count; } }

        internal static void Clear()
        {
            _ageQueue.Clear();
            _ageQueueSet.Clear();
        }

        public static void QueueAgeTick(Actor actor)
        {
            if (actor == null) return;
            if (!_ageQueueSet.Add(actor)) return;
            if (_ageQueue.Count >= MaxAgeQueue)
            {
                Clear();
                return;
            }
            _ageQueue.Add(actor);
        }


        public static void DrainAgeQueue(float pMsBudget, int pMaxItems = 512)
        {
            if (_ageQueue.Count == 0) return;
            float start = Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(0.1f, pMsBudget) * 0.001f;
            int done = 0;
            while (_ageQueue.Count > 0 && done < pMaxItems)
            {
                if (done > 0 && Time.realtimeSinceStartup - start >= budgetSec) break;
                int last = _ageQueue.Count - 1;
                Actor actor = _ageQueue[last];
                _ageQueue.RemoveAt(last);
                _ageQueueSet.Remove(actor);
                done++;
                try { OnActorAgeUpdated(actor); }
                catch (Exception e) { Code.Core.Safe.Report("AgeQueue", e); }
            }
        }


        public static bool OnActorAgeUpdated(Actor actor)        {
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
