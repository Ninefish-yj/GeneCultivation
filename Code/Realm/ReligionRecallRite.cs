// ============================================================
// 文件: Code/Realm/ReligionRecallRite.cs
// 职责: 注册"神明降临"宗教仪式（原版 PlotAsset + ReligionTrait），
//       并把它挂到由修炼者创建的宗教上。
//
// 原版链路：
//   Religion.recalcBaseStats() 遍历宗教特质 → trait.hasPlotAsset() → possible_rites
//   BehTryNewPlot.fillRandomPlots() 取 religion.possible_rites（需 world_law_rites 开启）
//   PlotManager.tryStartPlot() → Plot 完成时调用 PlotAsset.action(actor)
//
// 因此只需要：
//   1) 往 AssetManager.plots_library 注册一个 PlotAsset（带 action / check_is_possible）
//   2) 往 AssetManager.religion_traits 注册一个 ReligionTrait，plot_id 指向它
//   3) 创教时把该特质加到宗教上
// 不需要改任何原版代码。
// ============================================================

using System;
using System.Collections.Generic;
using Code.Core;

namespace Code.Realm
{
    public static class ReligionRecallRite
    {
        public const string PlotId = "ds_divine_recall";
        public const string TraitId = "ds_divine_recall_rite";

        private static bool _registered;

        /// <summary>模组加载时调用；可重复调用（幂等）</summary>
        public static void Register()
        {
            if (_registered) return;
            try
            {
                if (AssetManager.plots_library == null || AssetManager.religion_traits == null) return;

                if (AssetManager.plots_library.get(PlotId) == null)
                {
                    PlotAsset plot = new PlotAsset();
                    plot.id = PlotId;
                    plot.group_id = ResolvePlotGroup();
                    plot.has_locales = false;            // 名称/描述走 plot_<id> 本地化键
                    plot.is_basic_plot = false;
                    plot.can_be_done_by_leader = true;   // 城主/宗教领袖可发起
                    plot.can_be_done_by_king = true;
                    plot.progress_needed = 15f;
                    plot.money_cost = 0;
                    plot.pot_rate = 3;
                    plot.limit_members = 0;
                    plot.min_level = 0;
                    plot.min_renown_actor = 0;
                    plot.min_renown_kingdom = 0;
                    plot.min_intelligence = 0;
                    plot.min_diplomacy = 0;
                    plot.min_warfare = 0;
                    plot.min_stewardship = 0;
                    plot.check_is_possible = new PlotCheckerDelegate(CanPerformRite);
                    plot.action = new PlotAction(PerformRite);
                    // v0.47.89：原版 PlotButton.load → getSprite() → SpriteTextureLoader.getSprite(path_icon)，
                    // path_icon=null 会在剧情页签/编辑器里抛 ArgumentNullException: key
                    plot.path_icon = PickPlotIcon();
                    if (string.IsNullOrEmpty(plot.path_icon))
                    {
                        DSDebug.Warning("[ReligionRecallRite] 找不到可用的剧情图标，跳过仪式注册");
                        _registered = true;
                        return;
                    }
                    plot.show_in_meta_editor = false;     // 不显示在剧情编辑器（只作为宗教仪式）
                    plot.show_for_unlockables_ui = false;
                    AssetManager.plots_library.add(plot);
                }

                if (AssetManager.religion_traits.get(TraitId) == null)
                {
                    string traitGroup = ResolveTraitGroup();
                    if (string.IsNullOrEmpty(traitGroup))
                    {
                        // 没有可用的宗教特质分组 → 宁可不注册，也不让原版 TraitsEditor 用空 group 崩溃
                        DSDebug.Warning("[ReligionRecallRite] 找不到宗教特质分组，跳过仪式特质注册");
                        _registered = true;
                        return;
                    }
                    ReligionTrait trait = new ReligionTrait();
                    trait.id = TraitId;
                    trait.plot_id = PlotId;              // BaseTrait.plot_asset => plots_library.get(plot_id)
                    trait.group_id = traitGroup;
                    // 原版 TraitButton.load → getSprite() → SpriteTextureLoader.getSprite(path_icon)；
                    // path_icon=null 时字典 TryGetValue(null) 抛 ArgumentNullException: key
                    trait.path_icon = "trait/ds_divine_recall_rite.png";
                    trait.show_for_unlockables_ui = false;
                    trait.has_locales = false;
                    trait.show_in_meta_editor = false;   // 不在特质编辑器显示，避免原版 loadAugmentationGroups 空 key 崩溃
                    trait.spawn_random_trait_allowed = false;
                    trait.can_be_given = true;
                    trait.can_be_removed = false;
                    trait.rarity = Rarity.R2_Epic;
                    AssetManager.religion_traits.add(trait);
                }

                _registered = true;
                // 成功注册不输出日志（避免"成功的也刷出来"）
            }
            catch (Exception e)
            {
                DSDebug.Warning("[ReligionRecallRite] 注册失败: " + e.Message);
            }
        }

        /// <summary>把仪式特质挂到宗教上（创教时调用）</summary>
        public static void AttachTo(Religion religion)
        {
            try
            {
                Register();
                if (religion == null || AssetManager.religion_traits == null) return;
                if (AssetManager.religion_traits.get(TraitId) == null) return;
                if (religion.hasTrait(TraitId)) return;
                religion.addTrait(TraitId);
                religion.recalcBaseStats();
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[ReligionRecallRite] 挂载仪式失败: " + e.Message);
            }
        }

        /// <summary>老存档补齐：给已存在、且创建者是修炼者的宗教补挂仪式（每年一次）</summary>
        public static void BackfillAll()
        {
            try
            {
                Register();
                if (World.world == null || World.world.religions == null) return;
                foreach (Religion rel in World.world.religions)
                {
                    if (rel == null || rel.hasTrait(TraitId)) continue;
                    bool ours = false;
                    Actor creator = Code.Data.ActorLookup.ById(rel.data.creator_id);
                    if (creator != null)
                    {
                        ours = Code.Data.CultivationData.GetRealmTier(creator) >= 11;
                    }
                    if (!ours) ours = FindPoolGod(rel) != null;
                    if (ours) AttachTo(rel);
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[ReligionRecallRite] 补齐失败: " + e.Message);
            }
        }
        /// <summary>仪式条件：宗教有本仪式 + 该宗教的创建者正在回归池中</summary>
        private static bool CanPerformRite(Actor actor)
        {
            try
            {
                if (actor == null || actor.religion == null) return false;
                if (actor.kingdom == null) return false;          // 原版 checkIsPossible 后面会读 kingdom.getRenown
                if (!actor.religion.hasTrait(TraitId)) return false;
                return FindPoolGod(actor.religion) != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>仪式完成：从回归池召回该宗教的神明</summary>
        private static bool PerformRite(Actor actor)
        {
            try
            {
                if (actor == null || actor.religion == null) return false;
                var god = FindPoolGod(actor.religion);
                if (god == null) return false;

                string key = !string.IsNullOrEmpty(god.DivineName) ? god.DivineName : god.Name;
                var returned = TrueGodManager.TrySummonGodByName(key);
                if (returned == null) return false;

                DSNotificationManager.NotifyMajor(
                    "神明降临仪式",
                    "「" + actor.getName() + "」在「" + actor.religion.name + "」举行神明降临仪式，" +
                    "上代神明「" + (!string.IsNullOrEmpty(returned.DivineName) ? returned.DivineName : returned.Name) + "」自回归池应召降临！");
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[ReligionRecallRite] 仪式执行失败: " + e.Message);
                return false;
            }
        }

        private static TrueGodManager.TrueGodData FindPoolGod(Religion religion)
        {
            string creatorName = religion.data.creator_name;
            if (string.IsNullOrEmpty(creatorName)) return null;
            var pool = TrueGodManager.GetReincarnations();
            if (pool == null) return null;
            for (int i = 0; i < pool.Count; i++)
            {
                var god = pool[i];
                if (god != null && string.Equals(god.Name, creatorName, StringComparison.Ordinal)) return god;
            }
            return null;
        }

        /// <summary>从已有剧情资产复制一个合法图标路径（避免 path_icon=null 崩原版 PlotButton）</summary>
        private static string PickPlotIcon()
        {
            try
            {
                var lib = AssetManager.plots_library;
                if (lib == null) return null;
                foreach (var a in lib.getList())
                {
                    var p = a as PlotAsset;
                    if (p == null || p.id == PlotId) continue;
                    if (!string.IsNullOrEmpty(p.path_icon)) return p.path_icon;
                }
            }
            catch (Exception) { }
            return null;
        }
        /// <summary>从已有宗教特质里取一个合法图标路径（避免 path_icon=null 崩原版编辑器）</summary>
        private static string PickTemplateIcon()
        {
            try
            {
                var lib = AssetManager.religion_traits;
                if (lib == null) return null;
                foreach (var a in lib.getList())
                {
                    var tr = a as BaseUnlockableAsset;
                    if (tr == null || tr.id == TraitId) continue;
                    if (!string.IsNullOrEmpty(tr.path_icon)) return tr.path_icon;
                }
            }
            catch (Exception) { }
            return null;
        }
        /// <summary>取一个已存在的宗教特质分组，避免原版 TraitsEditor 用空 group_id 查字典崩溃</summary>
        private static string ResolveTraitGroup()
        {
            try
            {
                var lib = AssetManager.religion_trait_groups;
                if (lib == null) return string.Empty;
                string first = null;
                foreach (var asset in lib.getList())
                {
                    if (asset == null || string.IsNullOrEmpty(asset.id)) continue;
                    string id = asset.id.ToLowerInvariant();
                    if (id.Contains("divine") || id.Contains("god") || id.Contains("relig") || id.Contains("holy")) return asset.id;
                    if (first == null) first = asset.id;
                }
                return first ?? string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        /// <summary>挑选一个已存在的剧情分类，避免 getPlotGroup() 返回 null</summary>
        private static string ResolvePlotGroup()
        {
            try
            {
                var lib = AssetManager.plot_category_library;
                if (lib == null) return string.Empty;
                string first = null;
                foreach (var asset in lib.getList())
                {
                    if (asset == null || string.IsNullOrEmpty(asset.id)) continue;
                    if (asset.id.ToLowerInvariant().Contains("relig")) return asset.id;
                    if (first == null) first = asset.id;
                }
                return first ?? string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}
