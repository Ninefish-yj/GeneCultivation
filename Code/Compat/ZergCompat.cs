// ============================================================
// 兼容层 · 虫族[重构]（Zerg，作者 456Kingo8）
// v0.28.53：修正识别方式
//   虫族单位的资产 id 是 "Larva"/"Drone"/"Zergling"…（不是 zerg_ 前缀），
//   原实现用它做前缀判断 → 永远识别不到 → 虫子无法修炼。
//   现改为：资产 id 白名单 + kingdom_id_wild == "Zerg" + 特质含「异虫」三重判定。
// ============================================================

using System.Collections.Generic;

namespace Code.Compat
{
    public static class ZergCompat
    {
        private static int _present = -1;

        // 虫族单位资产 id（来自对方 SZ.cs 的常量值，不含前缀）
        private static readonly HashSet<string> _ids = new HashSet<string>
        {
            "Larva", "Drone", "Queen", "Overlord", "Overseer", "Changeling",
            "Zergling", "Baneling", "Roach", "Ravager", "Hydralisk", "Infestor",
            "Infected_Humans", "Infested_Terran", "Infested_Unit", "Infested_Animal",
            "Ultralisk", "SwarmHost", "Locust", "Lurker", "Mutalisk", "ExMutalisk",
            "Corruptor", "BroodLord", "Broodling", "Viper", "Leviathan",
            "SuperLeviathan", "Scourge", "BileSwarm"
        };

        /// <summary>虫族模组是否已加载（判断其核心单位资产是否存在）</summary>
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
                catch (System.Exception) { ok = false; }
                _present = ok ? 1 : 0;
                return ok;
            }
        }

        /// <summary>是否虫族单位（资产 id 白名单 / 野生王国 Zerg / 自带「异虫」特质）</summary>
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
                    // v0.28.53：兼容命名空间化 id（如 "Zerg.Larva" / "zerg_Larva"）
                    foreach (string known in _ids)
                    {
                        if (id.EndsWith(known, System.StringComparison.Ordinal)) return true;
                    }
                }
                try
                {
                    if (pActor.asset.kingdom_id_wild == "Zerg") return true;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try
                {
                    if (pActor.asset.traits != null && pActor.asset.traits.Contains("异虫")) return true;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return false;
        }

        private static bool _firstAnnounced;
        private static object _worldRef;

        /// <summary>v0.28.56：只有"第一只进化/觉醒的虫族"做全局播报，之后静默（避免刷屏）</summary>
        public static bool TryConsumeFirstAnnounce()
        {
            try
            {
                object cur = World.world;
                if (!ReferenceEquals(_worldRef, cur)) { _worldRef = cur; _firstAnnounced = false; }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (_firstAnnounced) return false;
            _firstAnnounced = true;
            return true;
        }
        /// <summary>虫族是否可觉醒（配置开关 + 模组存在）</summary>
        public static bool AllowAwaken(Actor pActor)
        {
            if (!Present) return false;
            if (!IsZerg(pActor)) return false;
            bool allow = Code.Core.GeneCultivationConfig.EnableZergAwakening;
            try { if (allow) Code.Core.DSDebug.Verbose("[虫族适配] 放行觉醒：" + (pActor.asset != null ? pActor.asset.id : "?")); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return allow;
        }

        /// <summary>虫族没有原素基因时的默认元素（血系）</summary>
        public static string DefaultElement(Actor pActor)
        {
            return IsZerg(pActor) ? "blood" : null;
        }
    }


    /// <summary>
    /// v0.36.3: the zerg mod ships the trait id "Zerg_Mutation" but no locale keys,
    /// so vanilla tooltips log "missing text: Zerg_Mutation_id/_des" every hover.
    /// Register them once when the zerg mod is present (text only, no behaviour change).
    /// </summary>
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
                var mgr = typeof(LocalizedTextManager);   // 已有 using，避免命名空间猜错
                var exists = mgr.GetMethod("stringExists", new[] { typeof(string) });
                var add = mgr.GetMethod("add", new[] { typeof(string), typeof(string), typeof(bool), typeof(string), typeof(bool) });
                if (exists == null || add == null) return;
                AddKey(exists, add, "Zerg_Mutation_id", "虫族变异");
                AddKey(exists, add, "Zerg_Mutation_des", "虫族基因发生变异，获得新的形态与能力。");
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void AddKey(System.Reflection.MethodInfo exists, System.Reflection.MethodInfo add, string k, string v)
        {
            try
            {
                bool has = (bool)exists.Invoke(null, new object[] { k });
                if (has) return;
                add.Invoke(null, new object[] { k, v, false, "", false });
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }

}