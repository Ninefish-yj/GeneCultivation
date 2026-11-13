// ============================================================
// 适配层 · 虫族「修炼进化」（v0.28.45）
// 规则：每个阶位对应一批虫族单位类型；虫族修炼突破时，
//       用原版 setAsset 原地换种族——名字、年龄、我方修炼数据全部保留。
// 说明：这是"适配"，不是合并。只调用引擎 public API + 对方已注册的单位资产，
//       不修改虫族模组的任何代码/资源/数据。
// ============================================================

using System.Collections.Generic;

namespace Code.Compat
{
    public static class ZergEvolution
    {
        // 阶位 → 候选单位 id（按顺序取第一个存在的；含无前缀与 zerg_ 前缀两种写法）
        // v0.28.74：三条进化支线（虫群 / 巨兽 / 空裔）+ 辅助线，同一阶有多条去向
        // 虫母（Queen）不在链上——她天生自带族群，只自己修炼
        private static readonly string[][] SwarmLine =
        {
            new[] { "Larva", "Changeling" },              // 1
            new[] { "Zergling", "Broodling" },            // 2
            new[] { "Baneling", "Scourge" },              // 3
            new[] { "Locust", "Infested_Animal" },        // 4
            new[] { "BileSwarm" },                        // 5
            new[] { "Infested_Terran" },                  // 6
            new[] { "BroodLord" },                        // 7
            new[] { "BroodLord" },                        // 8（封顶，后续靠修炼）
            new[] { "BroodLord" },                        // 9
            new[] { "BroodLord" }                         // 10
        };
        private static readonly string[][] BruteLine =
        {
            new[] { "Larva" },                            // 1
            new[] { "Drone" },                            // 2
            new[] { "Roach" },                            // 3
            new[] { "Ravager" },                          // 4
            new[] { "Roach" },                            // 5
            new[] { "Ultralisk" },                        // 6
            new[] { "Ultralisk" },                        // 7
            new[] { "Ultralisk" },                        // 8
            new[] { "Ultralisk" },                        // 9
            new[] { "Ultralisk" }                         // 10
        };
        private static readonly string[][] AirLine =
        {
            new[] { "Larva" },                            // 1
            new[] { "Drone" },                            // 2
            new[] { "Mutalisk" },                         // 3
            new[] { "Corruptor" },                        // 4
            new[] { "ExMutalisk" },                       // 5
            new[] { "Viper" },                            // 6
            new[] { "Overseer" },                         // 7
            new[] { "Overlord" },                         // 8
            new[] { "Leviathan" },                        // 9
            new[] { "Leviathan" }                         // 10
        };
        private static readonly string[][] SupportLine =
        {
            new[] { "Larva" },                            // 1
            new[] { "Drone" },                            // 2
            new[] { "Locust" },                           // 3
            new[] { "Infestor" },                         // 4
            new[] { "SwarmHost" },                        // 5
            new[] { "Infestor" },                         // 6
            new[] { "SwarmHost" },                        // 7
            new[] { "Viper" },                            // 8
            new[] { "Viper" },                            // 9
            new[] { "Viper" }                             // 10
        };

        /// <summary>当前物种属于哪条支线（0 虫群 / 1 巨兽 / 2 空裔 / 3 辅助）</summary>
        private static int LineageOf(Actor pActor)
        {
            try
            {
                string id = pActor != null && pActor.asset != null ? pActor.asset.id : "";
                if (string.IsNullOrEmpty(id)) return 0;
                string k = id.ToLowerInvariant();   // v0.39.5: 重构版 id 全小写，旧关键词匹配不到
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
            if (pTier > 10) return null;   // v0.28.74：11 阶以上必须自己修炼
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
            // v0.36.3：重构版虫族改了 id（zerg_armored_unit / zerg_ultar_unit / ExMutalisk ...）
            // 固定表匹配不到时，用"库内 zerg 系资产按血量分 10 档"的通用兜底
            try
            {
                var generic = ZergAssetPool.Pick(pTier, actor != null ? actor.asset : null);
                if (generic != null) return generic;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return null;
        }

        /// <summary>v0.28.67：同阶多个候选时**按权重随机**——避免所有虫子在同阶都进化成同一个物种。</summary>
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
        /// <summary>按阶位把虫族换成对应种族（原地换，名字保留）</summary>
        public static bool TryEvolve(Actor pActor, int pTier)
        {
            try
            {
                if (!ZergCompat.Present || !ZergCompat.IsZerg(pActor)) return false;
                if (!Code.Core.GeneCultivationConfig.EnableZergAwakening) return false;
                if (pActor == null || !pActor.isAlive()) return false;

                ActorAsset target = ResolveWeighted(pTier, pActor);   // v0.28.74：按支线演化，同阶多去向
                if (target == null) return false;
                if (pActor.asset != null && pActor.asset.id == target.id) return false;
                // v0.28.71：虫母自带族群、天生不换种族——她只自己修炼
                if (pActor.asset != null && pActor.asset.id == "Queen") return false;

                string keepName = null;
                try { keepName = pActor.getName(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                pActor.setAsset(target);            // 原版 API：换种族，不动数据
                try { pActor.setStatsDirty(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { pActor.clearSprites(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }   // 让贴图按新种族重建

                // v0.28.46：全量重建图形——清精灵 + 清颜色缓存 + 丢动画容器/帧数据；
                // 下一个渲染帧会因 dirty_sprite_main 自动重新加载动画容器与新种族贴图
                try { pActor.clearGraphicsFully(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // 体型也跟着新种族走（幼虫 0.35 → 雷兽 1.6），否则会出现"小虫子顶着雷兽贴图"
                // v0.28.79：按 create() 的口径设体型，否则贴图与实体错位
                try
                {
                    float baseScale = target.base_stats["scale"];
                    pActor.setActorScale(baseScale * 0.6f);
                    if (target.finish_scale_on_creation) pActor.setActorScale(baseScale);
                    // v0.28.83：兜底——换种族后若体型仍是缩小的过渡值（如 0.1），直接定为该种族标准体型
                    try
                    {
                        if (pActor.actor_scale < baseScale * 0.5f) pActor.setActorScale(baseScale);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // 飞行/地面形态必须同步（异龙、王虫等），否则贴图高度与实体位置不一致
                try { pActor.setFlying(target.flying); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { pActor.updatePos(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                try
                {
                    if (!string.IsNullOrEmpty(keepName)) pActor.data.name = keepName;   // 名字必须继承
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

                    // v0.28.56：只有第一只进化播报，其余静默（避免全局刷屏）
                    if (ZergCompat.TryConsumeFirstAnnounce())
                    {
                        Code.Core.DSNotificationManager.NotifyInfo(evoMsg, "#b388ff");   // v0.40.8：虫族=紫色
                        // v0.41.1：历史记录也只有第一只才记（和通知一致，避免历史里一堆虫族进化条目）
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

        /// <summary>觉醒时按当前种族给一个初始阶位（避免所有虫子都从 1 阶开始）</summary>
        public static int InitialTierFor(Actor pActor)
        {
            try
            {
                if (!ZergCompat.IsZerg(pActor) || pActor.asset == null) return 1;
                string id = pActor.asset.id;
                // v0.28.74：按四条支线反查当前物种所在阶位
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
