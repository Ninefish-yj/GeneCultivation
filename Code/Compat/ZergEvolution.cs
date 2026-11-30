
using System.Collections.Generic;

namespace Code.Compat
{
    public static class ZergEvolution
    {
        private static readonly string[][] SwarmLine =
        {
            new[] { "Larva", "Changeling" },
            new[] { "Zergling", "Broodling" },
            new[] { "Baneling", "Scourge" },
            new[] { "Locust", "Infested_Animal" },
            new[] { "BileSwarm" },
            new[] { "Infested_Terran" },
            new[] { "BroodLord" },
            new[] { "BroodLord" },
            new[] { "BroodLord" },
            new[] { "BroodLord" }
        };
        private static readonly string[][] BruteLine =
        {
            new[] { "Larva" },
            new[] { "Drone" },
            new[] { "Roach" },
            new[] { "Ravager" },
            new[] { "Roach" },
            new[] { "Ultralisk" },
            new[] { "Ultralisk" },
            new[] { "Ultralisk" },
            new[] { "Ultralisk" },
            new[] { "Ultralisk" }
        };
        private static readonly string[][] AirLine =
        {
            new[] { "Larva" },
            new[] { "Drone" },
            new[] { "Mutalisk" },
            new[] { "Corruptor" },
            new[] { "ExMutalisk" },
            new[] { "Viper" },
            new[] { "Overseer" },
            new[] { "Overlord" },
            new[] { "Leviathan" },
            new[] { "Leviathan" }
        };
        private static readonly string[][] SupportLine =
        {
            new[] { "Larva" },
            new[] { "Drone" },
            new[] { "Locust" },
            new[] { "Infestor" },
            new[] { "SwarmHost" },
            new[] { "Infestor" },
            new[] { "SwarmHost" },
            new[] { "Viper" },
            new[] { "Viper" },
            new[] { "Viper" }
        };

        private static int LineageOf(Actor pActor)
        {
            try
            {
                string id = pActor != null && pActor.asset != null ? pActor.asset.id : "";
                if (string.IsNullOrEmpty(id)) return 0;
                string k = id.ToLowerInvariant();
                if (k.Contains("ultra") || k.Contains("ultar") || k.Contains("armor") || k.Contains("roach") || k.Contains("ravager") || k.Contains("brute") || k.Contains("behemoth")) return 1;
                if (k.Contains("muta") || k.Contains("corrupt") || k.Contains("viper") || k.Contains("overlord") || k.Contains("overseer") || k.Contains("leviathan") || k.Contains("locust") || k.Contains("spine") || k.Contains("wing") || k.Contains("flying")) return 2;
                if (k.Contains("drone") || k.Contains("infestor") || k.Contains("swarmhost") || k.Contains("queen") || k.Contains("support") || k.Contains("healer") || k.Contains("creep")) return 3;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return 0;
        }

        private static string[][] LineOf(int pLineage)
        {
            switch (pLineage)
            {
                case 1: return BruteLine;
                case 2: return AirLine;
                case 3: return SupportLine;
                default: return SwarmLine;
            }
        }

        private static ActorAsset Resolve(int pTier, Actor actor)
        {
            if (pTier > 10) return null;
            int idx = UnityEngine.Mathf.Clamp(pTier, 1, 10) - 1;
            string[] cands = LineOf(LineageOf(actor))[idx];
            for (int i = 0; i < cands.Length; i++)
            {
                string id = cands[i];
                try
                {
                    ActorAsset a = AssetManager.actor_library.get(id);
                    if (a != null) return a;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try
                {
                    ActorAsset b = AssetManager.actor_library.get("zerg_" + id);
                    if (b != null) return b;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            try
            {
                var generic = ZergAssetPool.Pick(pTier, actor != null ? actor.asset : null);
                if (generic != null) return generic;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return null;
        }

        private static ActorAsset ResolveWeighted(int pTier, Actor pActor)
        {
            try
            {
                int idx = UnityEngine.Mathf.Clamp(pTier, 1, 13) - 1;
                string[] cands = LineOf(LineageOf(pActor))[idx];
                var found = new System.Collections.Generic.List<ActorAsset>(cands.Length);
                for (int i = 0; i < cands.Length; i++)
                {
                    ActorAsset a = null;
                    try { a = AssetManager.actor_library.get(cands[i]); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    if (a == null) { try { a = AssetManager.actor_library.get("zerg_" + cands[i]); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); } }
                    if (a != null) found.Add(a);
                }
                if (found.Count == 0) return null;
                if (found.Count == 1) return found[0];
                return found[UnityEngine.Random.Range(0, found.Count)];
            }
            catch (System.Exception) { return null; }
        }
        public static bool TryEvolve(Actor pActor, int pTier)
        {
            try
            {
                if (!ZergCompat.Present || !ZergCompat.IsZerg(pActor)) return false;
                if (!Code.Core.GeneCultivationConfig.EnableZergAwakening) return false;
                if (pActor == null || !pActor.isAlive()) return false;

                ActorAsset target = ResolveWeighted(pTier, pActor);
                if (target == null) return false;
                if (pActor.asset != null && pActor.asset.id == target.id) return false;
                if (pActor.asset != null && pActor.asset.id == "Queen") return false;

                string keepName = null;
                try { keepName = pActor.getName(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                pActor.setAsset(target);
                try { pActor.setStatsDirty(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { pActor.clearSprites(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                try { pActor.clearGraphicsFully(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try
                {
                    float baseScale = target.base_stats["scale"];
                    pActor.setActorScale(baseScale * 0.6f);
                    if (target.finish_scale_on_creation) pActor.setActorScale(baseScale);
                    try
                    {
                        if (pActor.actor_scale < baseScale * 0.5f) pActor.setActorScale(baseScale);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { pActor.setFlying(target.flying); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { pActor.updatePos(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                try
                {
                    if (!string.IsNullOrEmpty(keepName)) pActor.data.name = keepName;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try
                {
                    Code.Data.CultivationData.SetRealmTier(pActor, pTier);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try
                {
                    string evoName = keepName ?? "虫族";
                    string evoMsg = "「" + evoName + "」在修行中蜕变成了新的虫族形态（" + pTier + " 阶）";

                    if (ZergCompat.TryConsumeFirstAnnounce())
                    {
                        Code.Core.DSNotificationManager.NotifyInfo(evoMsg, "#b388ff");
                        Code.Core.DSEventManager.RecordEvent(
                            Code.Core.DSEventType.Evolution,
                            evoMsg,
                            "虫族进化：" + target.id,
                            pActor.getName(), pActor.getID(), pTier, pActor, true);
                    }
                    else
                        Code.Core.DSDebug.Verbose("[虫族适配] " + (keepName ?? "?") + " → " + target.id + "（" + pTier + " 阶，静默）");
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                return true;
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[虫族适配] 进化失败: " + e.Message);
                return false;
            }
        }

        public static int InitialTierFor(Actor pActor)
        {
            try
            {
                if (!ZergCompat.IsZerg(pActor) || pActor.asset == null) return 1;
                string id = pActor.asset.id;
                for (int ln = 0; ln < 4; ln++)
                {
                    string[][] line = LineOf(ln);
                    for (int t = UnityEngine.Mathf.Min(10, line.Length); t >= 1; t--)
                    {
                        string[] cands0 = line[t - 1];
                        for (int i0 = 0; i0 < cands0.Length; i0++)
                            if (id == cands0[i0] || id == "zerg_" + cands0[i0]) return t;
                    }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return 1;
        }
    }
}
