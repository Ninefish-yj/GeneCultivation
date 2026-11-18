// ============================================================
// v0.38.1: First Person (3D) bag bridge - reflection only.
//
// Facts taken from the mod's public API (names only, no code copied):
//   FirstPerson.Bag.Contents(Actor) -> List<KeyValuePair<string,int>>
//   FirstPerson.Bag.RoomFor(Actor, string res) -> int
//   FirstPerson.Bag.Put(Actor, string res, int amount, bool spill, Action<string> toast)
//   FirstPerson.Bag.Used / Free / Size / Tier
//
// What this bridge can do:  read the bag, and place an existing resource
// id into it.  What it cannot do: register a brand-new resource or hook
// the "use item" path - that is the 3D mod's internal code.  So the skill
// bar uses this only to *show* bag state next to the skills; casting still
// goes through our own pipeline.
// ============================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Code.Compat
{
    internal static class FirstPersonBag
    {
        private static bool _probed;
        private static Type _bag;
        private static MethodInfo _contents;
        private static MethodInfo _roomFor;
        private static MethodInfo _used;
        private static MethodInfo _free;

        private static void Probe()
        {
            if (_probed) return;
            _probed = true;
            try
            {
                var asms = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < asms.Length && _bag == null; i++)
                {
                    try { _bag = asms[i].GetType("FirstPerson.Bag", false); }
                    catch (Exception) { }
                }
                if (_bag == null) return;
                const BindingFlags F = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
                _contents = _bag.GetMethod("Contents", F, null, new[] { typeof(Actor) }, null);
                _roomFor = _bag.GetMethod("RoomFor", F, null, new[] { typeof(Actor), typeof(string) }, null);
                _used = _bag.GetMethod("Used", F, null, new[] { typeof(Actor) }, null);
                _free = _bag.GetMethod("Free", F, null, new[] { typeof(Actor) }, null);
            }
            catch (Exception) { }
        }

        public static bool Present()
        {
            Probe();
            return _contents != null;
        }

        /// <summary>Bag contents as (resource id, amount) pairs; empty when the mod is absent.</summary>
        public static List<KeyValuePair<string, int>> Contents(Actor pActor)
        {
            var list = new List<KeyValuePair<string, int>>();
            if (pActor == null) return list;
            Probe();
            if (_contents == null) return list;
            try
            {
                var raw = _contents.Invoke(null, new object[] { pActor }) as IList;
                if (raw == null) return list;
                for (int i = 0; i < raw.Count; i++)
                {
                    object kv = raw[i];
                    if (kv == null) continue;
                    var t = kv.GetType();
                    var k = t.GetProperty("Key");
                    var v = t.GetProperty("Value");
                    if (k == null || v == null) continue;
                    string key = k.GetValue(kv, null) as string;
                    if (string.IsNullOrEmpty(key)) continue;
                    int amount = 0;
                    try { amount = Convert.ToInt32(v.GetValue(kv, null)); } catch (Exception) { }
                    list.Add(new KeyValuePair<string, int>(key, amount));
                }
            }
            catch (Exception) { }
            return list;
        }

        public static int UsedSlots(Actor pActor)
        {
            if (pActor == null) return 0;
            Probe();
            if (_used == null) return 0;
            try { return Convert.ToInt32(_used.Invoke(null, new object[] { pActor })); }
            catch (Exception) { return 0; }
        }

        public static int FreeSlots(Actor pActor)
        {
            if (pActor == null) return 0;
            Probe();
            if (_free == null) return 0;
            try { return Convert.ToInt32(_free.Invoke(null, new object[] { pActor })); }
            catch (Exception) { return 0; }
        }

        /// <summary>Room check for one unit of a resource id (0 when the mod is absent).</summary>
        public static int RoomFor(Actor pActor, string pRes)
        {
            if (pActor == null || string.IsNullOrEmpty(pRes)) return 0;
            Probe();
            if (_roomFor == null) return 0;
            try { return Convert.ToInt32(_roomFor.Invoke(null, new object[] { pActor, pRes })); }
            catch (Exception) { return 0; }
        }
    }
}
