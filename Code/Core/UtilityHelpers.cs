
using System;
using UnityEngine;

namespace Code.Core
{
    public static class StatusHelper
    {
        public static bool HasStatus(BaseSimObject obj, string statusId)
        {
            try
            {
                if (obj == null || string.IsNullOrEmpty(statusId)) return false;
                return obj.hasStatus(statusId);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UtilityHelpers", __safeEx); return false; }
        }
    }
}
