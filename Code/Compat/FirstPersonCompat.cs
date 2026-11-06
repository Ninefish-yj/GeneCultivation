// ============================================================
// v0.36.0: First Person (3D) adapter - reflection only.
//   No static reference to the 3D mod assembly, no copied logic.
//   We only ask "is this actor the one the player is possessing?"
//   so the skill bar can mark 3D usability; if the mod is absent
//   every call degrades to "not possessed".
// ============================================================
using System;
using System.Reflection;
using UnityEngine;

namespace Code.UI
{
    internal static class FirstPersonCompat
    {
        private static bool _probed;
        private static MethodInfo _yours;

        private static void Probe()
        {
            if (_probed) return;
            _probed = true;
            try
            {
                // 3D mod ships its own assembly; look it up by type name across loaded assemblies.
                Type t = null;
                var asms = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < asms.Length && t == null; i++)
                {
                    try { t = asms[i].GetType("FirstPerson.PossessionCombat", false); }
                    catch (Exception) { }
                }
                if (t == null) return;
                // internal static bool Yours(Actor) - NonPublic on purpose, we only read a bool.
                _yours = t.GetMethod("Yours",
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                    null, new[] { typeof(Actor) }, null);
            }
            catch (Exception) { }
        }

        public static bool Present()
        {
            Probe();
            return _yours != null;
        }

        public static bool IsPossessed(Actor pActor)
        {
            if (pActor == null) return false;
            Probe();
            if (_yours == null) return false;
            try { return (bool)_yours.Invoke(null, new object[] { pActor }); }
            catch (Exception) { return false; }
        }

        /// <summary>One-line hint for the skill bar footer.</summary>
        public static string Describe(Actor pActor)
        {
            if (!Present()) return "RPG 技能面板：选中单位后逐阶施展本命技";
            if (pActor != null && IsPossessed(pActor)) return "当前为第一人称所控单位：技能可直接在该视角释放";
            return "已检测到第一人称模组：切到所控单位时可同步使用";
        }
    }
}
