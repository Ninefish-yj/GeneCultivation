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
        private static readonly string[][] Table =
        {
            new[] { "Larva", "Changeling" },              // 1  hp60/dmg0      幼虫 拟态虫
            new[] { "Drone", "Broodling" },               // 2  hp100/dmg5     工蜂 巢虫
            new[] { "Zergling", "Locust" },               // 3  hp120/dmg15    跳虫 蝗虫
            new[] { "Baneling", "Scourge", "Infested_Animal" }, // 4 hp85/自爆   爆虫 爆炸蚊
            new[] { "Roach", "Infestor", "BileSwarm" },   // 5  hp360/dmg18    蟑螂 感染者 暴虐虫
            new[] { "Mutalisk", "SwarmHost", "Viper" },   // 6  hp240/dmg25    异龙 虫群宿主 飞蛇
            new[] { "Ravager", "Overlord", "Overseer" },  // 7  hp360/dmg25    破坏者 王虫 眼虫
            new[] { "Queen", "Infested_Terran" },         // 8  hp480/dmg20    虫后
            new[] { "ExMutalisk", "Lurker", "Corruptor" },// 9  hp300+/dmg35   精英异龙 潜伏者 腐化者
            new[] { "Ultralisk" },                        // 10 hp1600/dmg85   雷兽
            new[] { "BroodLord" },                        // 11
            new[] { "Leviathan" },                        // 12
            new[] { "SuperLeviathan" }                    // 13
        };

        private static ActorAsset Resolve(int pTier)
        {
            int idx = UnityEngine.Mathf.Clamp(pTier, 1, 13) - 1;
            string[] cands = Table[idx];
            for (int i = 0; i < cands.Length; i++)
            {
                string id = cands[i];
                try
                {
                    ActorAsset a = AssetManager.actor_library.get(id);
                    if (a != null) return a;
                }
                catch (System.Exception) { }
                try
                {
                    ActorAsset b = AssetManager.actor_library.get("zerg_" + id);
                    if (b != null) return b;
                }
                catch (System.Exception) { }
            }
            return null;
        }

        /// <summary>v0.28.67：同阶多个候选时**按权重随机**——避免所有虫子在同阶都进化成同一个物种。</summary>
        private static ActorAsset ResolveWeighted(int pTier)
        {
            try
            {
                int idx = UnityEngine.Mathf.Clamp(pTier, 1, 13) - 1;
                string[] cands = Table[idx];
                var found = new System.Collections.Generic.List<ActorAsset>(cands.Length);
                for (int i = 0; i < cands.Length; i++)
                {
                    ActorAsset a = null;
                    try { a = AssetManager.actor_library.get(cands[i]); } catch (System.Exception) { }
                    if (a == null) { try { a = AssetManager.actor_library.get("zerg_" + cands[i]); } catch (System.Exception) { } }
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

                ActorAsset target = ResolveWeighted(pTier);   // v0.28.67：同阶多形态随机，避免全变成同一种
                if (target == null) return false;
                if (pActor.asset != null && pActor.asset.id == target.id) return false;

                string keepName = null;
                try { keepName = pActor.getName(); } catch (System.Exception) { }

                pActor.setAsset(target);            // 原版 API：换种族，不动数据
                try { pActor.setStatsDirty(); } catch (System.Exception) { }
                try { pActor.clearSprites(); } catch (System.Exception) { }   // 让贴图按新种族重建

                // v0.28.46：全量重建图形——清精灵 + 清颜色缓存 + 丢动画容器/帧数据；
                // 下一个渲染帧会因 dirty_sprite_main 自动重新加载动画容器与新种族贴图
                try { pActor.clearGraphicsFully(); } catch (System.Exception) { }
                // 体型也跟着新种族走（幼虫 0.35 → 雷兽 1.6），否则会出现"小虫子顶着雷兽贴图"
                try { pActor.setActorScale(target.base_stats["scale"]); } catch (System.Exception) { }
                try { pActor.updatePos(); } catch (System.Exception) { }

                try
                {
                    if (!string.IsNullOrEmpty(keepName)) pActor.data.name = keepName;   // 名字必须继承
                }
                catch (System.Exception) { }
                try
                {
                    Code.Data.CultivationData.SetRealmTier(pActor, pTier);
                }
                catch (System.Exception) { }
                try
                {
                    // v0.28.56：只有第一只进化播报，其余静默（避免全局刷屏）
                    if (ZergCompat.TryConsumeFirstAnnounce())
                        Code.Core.DSNotificationManager.NotifyInfo("「" + (keepName ?? "虫族") + "」在修行中蜕变成了新的虫族形态（" + pTier + " 阶）");
                    else
                        Code.Core.DSDebug.Verbose("[虫族适配] " + (keepName ?? "?") + " → " + target.id + "（" + pTier + " 阶，静默）");
                }
                catch (System.Exception) { }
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
                for (int t = Table.Length; t >= 1; t--)
                {
                    string[] cands = Table[t - 1];
                    for (int i = 0; i < cands.Length; i++)
                    {
                        if (id == cands[i] || id == "zerg_" + cands[i]) return t;
                    }
                }
            }
            catch (System.Exception) { }
            return 1;
        }
    }
}
