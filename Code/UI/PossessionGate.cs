// ============================================================
// v0.36.4: possession gate for the RPG skill bar (reflection only).
//   Requirement: skills are usable only for the unit the player is
//   actually controlling. When the 3D (First Person) mod is absent
//   there is no possession concept, so we fall back to the unit
//   selected in the unit panel - the behaviour the user asked for.
//   No static reference to the 3D mod, no copied logic: one bool.
// ============================================================
using System;
using System.Reflection;

namespace Code.UI
{
    internal static class PossessionGate
    {
        private static bool _probed;
        private static MethodInfo _yours;
        private static bool _has3D;

        private static void Probe()
        {
            if (_probed) return;
            _probed = true;
            try
            {
                Type t = null;
                var asms = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < asms.Length && t == null; i++)
                {
                    try { t = asms[i].GetType("FirstPerson.PossessionCombat", false); }
                    catch (Exception) { }
                }
                if (t == null) return;
                _has3D = true;
                _yours = t.GetMethod("Yours",
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                    null, new[] { typeof(Actor) }, null);
            }
            catch (Exception) { }
        }

        /// <summary>True when the 3D mod exists, so "controlled unit" is a meaningful state.</summary>
        public static bool HasPossession()
        {
            Probe();
            return _has3D && _yours != null;
        }

        /// <summary>Player controls this actor right now (false when there is no 3D mod).</summary>
        public static bool Controls(Actor pActor)
        {
            if (pActor == null) return false;
            Probe();
            if (_yours == null) return false;
            try { return (bool)_yours.Invoke(null, new object[] { pActor }); }
            catch (Exception) { return false; }
        }

        /// <summary>Whether the skill bar may act on this actor.</summary>
        public static bool CanUse(Actor pActor)
        {
            if (pActor == null) return false;
            if (!HasPossession()) return true;   // 2D play: selected unit is fine
            return Controls(pActor);
        }
    }
}
