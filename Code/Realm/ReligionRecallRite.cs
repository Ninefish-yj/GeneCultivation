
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
                    plot.has_locales = false;
                    plot.is_basic_plot = false;
                    plot.can_be_done_by_leader = true;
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
                    plot.path_icon = "otherAssets/ds_divine_recall_rite.png";
                    plot.show_in_meta_editor = false;
                    plot.show_for_unlockables_ui = false;
                    AssetManager.plots_library.add(plot);
                }

                if (AssetManager.religion_traits.get(TraitId) == null)
                {
                    string traitGroup = ResolveTraitGroup();
                    if (string.IsNullOrEmpty(traitGroup))
                    {
                        DSDebug.Warning("[ReligionRecallRite] 找不到宗教特质分组，跳过仪式特质注册");
                        _registered = true;
                        return;
                    }
                    ReligionTrait trait = new ReligionTrait();
                    trait.id = TraitId;
                    trait.plot_id = PlotId;
                    trait.group_id = traitGroup;
                    trait.path_icon = "trait/ds_divine_recall_rite.png";
                    trait.show_for_unlockables_ui = false;
                    trait.has_locales = false;
                    trait.show_in_meta_editor = false;
                    trait.spawn_random_trait_allowed = false;
                    trait.can_be_given = true;
                    trait.can_be_removed = false;
                    trait.rarity = Rarity.R2_Epic;
                    AssetManager.religion_traits.add(trait);
                }

                _registered = true;
            }
            catch (Exception e)
            { Code.Core.Safe.Report("ReligionRecallRite", e); }
        }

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
            { Code.Core.Safe.Report("ReligionRecallRite", e); }
        }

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
            { Code.Core.Safe.Report("ReligionRecallRite", e); }
        }
        private static bool CanPerformRite(Actor actor)
        {
            try
            {
                if (actor == null || actor.religion == null) return false;
                if (actor.kingdom == null) return false;
                if (!actor.religion.hasTrait(TraitId)) return false;
                return FindPoolGod(actor.religion) != null;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("ReligionRecallRite", __safeEx); return false; }
        }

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
                    Code.UI.UILocalization.Tr("神明降临仪式", "Divine Descent Rite"),
                    Code.UI.UILocalization.Tr("「" + actor.getName() + "」在「" + actor.religion.name + "」举行神明降临仪式，" +
                        "上代神明「" + (!string.IsNullOrEmpty(returned.DivineName) ? returned.DivineName : returned.Name) + "」自回归池应召降临！",
                        "\"" + actor.getName() + "\" held a divine descent rite in \"" + actor.religion.name + "\": " +
                        "ancient deity \"" + (!string.IsNullOrEmpty(returned.DivineName) ? returned.DivineName : returned.Name) + "\" answered from the Return Pool!"));
                return true;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("ReligionRecallRite", e);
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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("ReligionRecallRite", __safeEx); }
            return null;
        }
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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("ReligionRecallRite", __safeEx); }
            return null;
        }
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
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("ReligionRecallRite", __safeEx); return string.Empty; }
        }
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
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("ReligionRecallRite", __safeEx); return string.Empty; }
        }
    }
}
