
using System.Collections.Generic;

namespace Code.Realm
{
    public static class PioneerRegistry
    {        private static readonly Dictionary<int, string> _pioneers = new Dictionary<int, string>();
        private static string _pioneerWorldName = null;
        private static bool _loadedFromSave = false;

        public static void Clear()
        {
            _pioneers.Clear();
            if (World.world != null) _pioneerWorldName = World.world.name;
        }

        public static void MarkLoadedFromSave()
        {
            _loadedFromSave = true;
        }

        public static void Set(int tier, string name)
        {
            _pioneers[tier] = name;
        }

        public static Dictionary<int, string> GetAll()
        {
            return new Dictionary<int, string>(_pioneers);
        }

        public static void Reset()
        {
            if (_loadedFromSave)
            {
                _loadedFromSave = false;
                if (World.world != null) _pioneerWorldName = World.world.name;
                return;
            }
            _pioneers.Clear();
            if (World.world != null) _pioneerWorldName = World.world.name;
        }

        public static bool TryRecord(Actor actor, int tier)
        {
            string currentWorldName = World.world != null ? World.world.name : null;

            if (_loadedFromSave)
            {
                _pioneerWorldName = currentWorldName;
                _loadedFromSave = false;
            }
            else if (currentWorldName != null && _pioneerWorldName != null && currentWorldName != _pioneerWorldName)
            {
                _pioneers.Clear();
                _pioneerWorldName = currentWorldName;
            }
            else if (currentWorldName != null && _pioneerWorldName == null)
            {
                _pioneerWorldName = currentWorldName;
            }

            if (_pioneers.ContainsKey(tier)) return false;
            _pioneers[tier] = actor.getName();
            return true;
        }
    }
}
