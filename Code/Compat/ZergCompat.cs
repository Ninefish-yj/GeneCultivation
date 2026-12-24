
using System.Collections.Generic;

namespace Code.Compat
{
    public static class ZergCompat
    {
        private static int _present = -1;

        private static readonly HashSet<string> _ids = new HashSet<string>
        {
            "Larva", "Drone", "Queen", "Overlord", "Overseer", "Changeling",
            "Zergling", "Baneling", "Roach", "Ravager", "Hydralisk", "Infestor",
            "Infected_Humans", "Infested_Terran", "Infested_Unit", "Infested_Animal",
            "Ultralisk", "SwarmHost", "Locust", "Lurker", "Mutalisk", "ExMutalisk",
            "Corruptor", "BroodLord", "Broodling", "Viper", "Leviathan",
            "SuperLeviathan", "Scourge", "BileSwarm"
        };

        public static bool Present
        {
            get
            {
                if (_present >= 0) return _present == 1;
                bool ok = false;
                try
                {
                    ok = AssetManager.actor_library.get("Zergling") != null
                      || AssetManager.actor_library.get("Larva") != null
                      || AssetManager.actor_library.get("zerg_armored_unit") != null;
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("ZergCompat", __safeEx); ok = false; }
                _present = ok ? 1 : 0;
                return ok;
            }
        }

        public static bool IsZerg(Actor pActor)
        {
            try
            {
                if (pActor == null || pActor.asset == null) return false;
                string id = pActor.asset.id;
                if (!string.IsNullOrEmpty(id))
                {
                    if (_ids.Contains(id)) return true;
                    if (id.StartsWith("zerg_", System.StringComparison.Ordinal)) return true;
                    foreach (string known in _ids)
                    {
                        if (id.EndsWith(known, System.StringComparison.Ordinal)) return true;
                    }
                }
                try
                {
                    if (pActor.asset.kingdom_id_wild == "Zerg") return true;
                }
                catch (System.Exception e) { Code.Core.Safe.Report("ZergCompat", e); }
                try
                {
                    if (pActor.asset.traits != null && pActor.asset.traits.Contains("异虫")) return true;
                }
                catch (System.Exception e) { Code.Core.Safe.Report("ZergCompat", e); }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("ZergCompat", e); }
            return false;
        }

        private static bool _firstAnnounced;
        private static object _worldRef;

        public static bool TryConsumeFirstAnnounce()
        {
            try
            {
                object cur = World.world;
                if (!ReferenceEquals(_worldRef, cur)) { _worldRef = cur; _firstAnnounced = false; }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("ZergCompat", e); }
            if (_firstAnnounced) return false;
            _firstAnnounced = true;
            return true;
        }
        public static bool AllowAwaken(Actor pActor)
        {
            if (!Present) return false;
            if (!IsZerg(pActor)) return false;
            bool allow = Code.Core.GeneCultivationConfig.EnableZergAwakening;
            Code.Core.Safe.Run("ZergCompat", () => { if (allow) Code.Core.DSDebug.Verbose("[虫族适配] 放行觉醒：" + (pActor.asset != null ? pActor.asset.id : "?")); });
            return allow;
        }

        public static string DefaultElement(Actor pActor)
        {
            return IsZerg(pActor) ? "blood" : null;
        }
    }


    internal static class ZergMutationLocaleFix
    {
        private static bool _done;

        public static void Apply()
        {
            if (_done) return;
            _done = true;
            try
            {
                if (!ZergCompat.Present) return;
                var mgr = typeof(LocalizedTextManager);
                var exists = mgr.GetMethod("stringExists", new[] { typeof(string) });
                var add = mgr.GetMethod("add", new[] { typeof(string), typeof(string), typeof(bool), typeof(string), typeof(bool) });
                if (exists == null || add == null) return;
                AddKey(exists, add, "Zerg_Mutation_id", Code.UI.UILocalization.Tr("虫族变异", "Zerg Mutation"));
                AddKey(exists, add, "Zerg_Mutation_des", Code.UI.UILocalization.Tr("虫族基因发生变异，获得新的形态与能力。", "Zerg genes have mutated, granting a new form and new abilities."));
            }
            catch (System.Exception e) { Code.Core.Safe.Report("ZergCompat", e); }
        }

        private static void AddKey(System.Reflection.MethodInfo exists, System.Reflection.MethodInfo add, string k, string v)
        {
            try
            {
                bool has = (bool)exists.Invoke(null, new object[] { k });
                if (has) return;
                add.Invoke(null, new object[] { k, v, false, "", false });
            }
            catch (System.Exception e) { Code.Core.Safe.Report("ZergCompat", e); }
        }
    }

}