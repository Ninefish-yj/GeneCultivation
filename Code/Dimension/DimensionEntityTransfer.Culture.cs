using System.Collections.Generic;

namespace Code.Dimension
{
    internal sealed partial class DimensionEntityTransfer
    {
        // 主键和 name_culture_id 由合并器统一迁移。原版这些表只保存实体引用，无地块坐标。
        private void TransferCulture(SavedMap home, SavedMap part)
        {
            foreach (ClanData clan in part.clans)
            {
                clan.chief_id = Unit(clan.chief_id);
                clan.culture_id = Culture(clan.culture_id);
                clan.founder_actor_id = Unit(clan.founder_actor_id);
                clan.founder_kingdom_id = Kingdom(clan.founder_kingdom_id);
                clan.founder_city_id = City(clan.founder_city_id);
                clan.creator_subspecies_id = Subspecies(clan.creator_subspecies_id);
                Leaders(clan.past_chiefs);
            }
            foreach (AllianceData alliance in part.alliances)
            {
                alliance.founder_actor_id = Unit(alliance.founder_actor_id);
                alliance.founder_kingdom_id = Kingdom(alliance.founder_kingdom_id);
                KingdomReferences(alliance.kingdoms);
            }
            foreach (WarData war in part.wars)
            {
                war.main_attacker = Kingdom(war.main_attacker);
                war.main_defender = Kingdom(war.main_defender);
                war.started_by_actor_id = Unit(war.started_by_actor_id);
                war.started_by_kingdom_id = Kingdom(war.started_by_kingdom_id);
                KingdomReferences(war.list_attackers);
                KingdomReferences(war.list_defenders);
                KingdomReferences(war.past_attackers);
                KingdomReferences(war.past_defenders);
                KingdomReferences(war.died_attackers);
                KingdomReferences(war.died_defenders);
            }
            foreach (PlotData plot in part.plots)
            {
                plot.founder_id = Unit(plot.founder_id);
                plot.id_initiator_actor = Unit(plot.id_initiator_actor);
                plot.id_initiator_city = City(plot.id_initiator_city);
                plot.id_initiator_kingdom = Kingdom(plot.id_initiator_kingdom);
                plot.id_target_actor = Unit(plot.id_target_actor);
                plot.id_target_city = City(plot.id_target_city);
                plot.id_target_kingdom = Kingdom(plot.id_target_kingdom);
                plot.id_target_alliance = Alliance(plot.id_target_alliance);
                plot.id_target_war = War(plot.id_target_war);
            }
            foreach (DiplomacyRelationData relation in part.relations)
            {
                // DiplomacyManager 按王国编号降序拼接索引，重编号后大小关系可能改变。
                long first = Kingdom(relation.kingdom1_id);
                long second = Kingdom(relation.kingdom2_id);
                relation.kingdom1_id = System.Math.Max(first, second);
                relation.kingdom2_id = System.Math.Min(first, second);
                relation.rel_id = relation.kingdom1_id + "_" + relation.kingdom2_id;
            }
            foreach (CultureData culture in part.cultures)
            {
                culture.creator_id = Unit(culture.creator_id);
                culture.creator_city_id = City(culture.creator_city_id);
                culture.creator_subspecies_id = Subspecies(culture.creator_subspecies_id);
                culture.creator_kingdom_id = Kingdom(culture.creator_kingdom_id);
                culture.creator_clan_id = Clan(culture.creator_clan_id);
                culture.parent_culture_id = Culture(culture.parent_culture_id);
            }
            foreach (BookData book in part.books)
            {
                book.author_id = Unit(book.author_id);
                book.author_clan_id = Clan(book.author_clan_id);
                book.author_kingdom_id = Kingdom(book.author_kingdom_id);
                book.author_city_id = City(book.author_city_id);
                book.language_id = Language(book.language_id);
                book.culture_id = Culture(book.culture_id);
                book.religion_id = Religion(book.religion_id);
                book.building_id = Building(book.building_id);
            }
            foreach (SubspeciesData species in part.subspecies)
            {
                species.parent_subspecies = Subspecies(species.parent_subspecies);
                species.evolved_into_subspecies = Subspecies(species.evolved_into_subspecies);
                species.skeleton_form_id = Subspecies(species.skeleton_form_id);
            }
            foreach (LanguageData language in part.languages)
            {
                language.creator_id = Unit(language.creator_id);
                language.creator_subspecies_id = Subspecies(language.creator_subspecies_id);
                language.creator_kingdom_id = Kingdom(language.creator_kingdom_id);
                language.creator_clan_id = Clan(language.creator_clan_id);
                language.creator_city_id = City(language.creator_city_id);
            }
            foreach (ReligionData religion in part.religions)
            {
                religion.creator_id = Unit(religion.creator_id);
                religion.creator_subspecies_id = Subspecies(religion.creator_subspecies_id);
                religion.creator_kingdom_id = Kingdom(religion.creator_kingdom_id);
                religion.creator_clan_id = Clan(religion.creator_clan_id);
                religion.creator_city_id = City(religion.creator_city_id);
            }
            foreach (ArmyData army in part.armies)
            {
                army.id_city = City(army.id_city);
                army.id_captain = Unit(army.id_captain);
                army.id_kingdom = Kingdom(army.id_kingdom);
                Leaders(army.past_captains);
            }
            foreach (ItemData item in part.items)
            {
                item.creator_id = Unit(item.creator_id);
                item.creator_kingdom_id = Kingdom(item.creator_kingdom_id);
            }
        }

        private void KingdomReferences(List<long> kingdoms)
        {
            if (kingdoms == null) return;
            for (int i = 0; i < kingdoms.Count; i++)
                kingdoms[i] = Kingdom(kingdoms[i]);
        }

        private void Leaders(List<LeaderEntry> leaders)
        {
            if (leaders == null) return;
            foreach (LeaderEntry leader in leaders)
                leader.id = Unit(leader.id);
        }
    }
}
