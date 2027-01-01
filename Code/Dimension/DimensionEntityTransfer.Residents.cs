using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    internal sealed partial class DimensionEntityTransfer
    {
        private void TransferResidents(SavedMap part, DimensionMapRect rect)
        {
            int zone = Config.CITY_ZONE_SIZE;
            if (rect.X % zone != 0 || rect.Y % zone != 0)
                throw new InvalidDataException("维度接缝未对齐城市分区");
            foreach (var a in part.actors_data)
            {
                a.x = checked(a.x + rect.X);
                a.y = checked(a.y + rect.Y);
                if (!rect.Contains(a.x, a.y)) throw new InvalidDataException("维度单位坐标越界 " + a.id);
                a.transportID = Unit(a.transportID);
                a.homeBuildingID = Building(a.homeBuildingID);
                a.cityID = City(a.cityID);
                a.civ_kingdom_id = Kingdom(a.civ_kingdom_id);
                a.culture = Culture(a.culture);
                a.clan = Clan(a.clan);
                a.subspecies = Subspecies(a.subspecies);
                a.language = Language(a.language);
                a.plot = Plot(a.plot);
                a.religion = Religion(a.religion);
                a.family = Family(a.family);
                a.army = Army(a.army);
                a.lover = Unit(a.lover);
                a.best_friend_id = Unit(a.best_friend_id);
                a.parent_id_1 = Unit(a.parent_id_1);
                a.parent_id_2 = Unit(a.parent_id_2);
                a.ancestor_family = Family(a.ancestor_family);
                Items(a.saved_items);
            }
            foreach (var b in part.buildings)
            {
                b.mainX = checked(b.mainX + rect.X);
                b.mainY = checked(b.mainY + rect.Y);
                if (!rect.Contains(b.mainX, b.mainY)) throw new InvalidDataException("维度建筑坐标越界 " + b.id);
                b.cityID = City(b.cityID);
                var books = b.books?.list_books;
                if (books != null)
                    for (int i = 0; i < books.Count; i++) books[i] = Book(books[i]);
            }
            foreach (var c in part.cities)
            {
                foreach (var z in c.zones)
                {
                    z.x += rect.X / zone;
                    z.y += rect.Y / zone;
                    if (!rect.Contains(checked(z.x * zone), checked(z.y * zone)))
                        throw new InvalidDataException("维度城市分区越界 " + c.id);
                }
                c.kingdomID = Kingdom(c.kingdomID);
                c.leaderID = Unit(c.leaderID);
                c.founder_id = Unit(c.founder_id);
                c.last_leader_id = Unit(c.last_leader_id);
                c.last_kingdom_id = Kingdom(c.last_kingdom_id);
                c.id_culture = Culture(c.id_culture);
                c.id_language = Language(c.id_language);
                c.id_religion = Religion(c.id_religion);
                Leaders(c.past_rulers);
                var equipment = c.equipment;
                if (equipment == null) continue;
                Items(equipment.item_storage_weapons);
                Items(equipment.item_storage_helmets);
                Items(equipment.item_storage_armor);
                Items(equipment.item_storage_boots);
                Items(equipment.item_storage_rings);
                Items(equipment.item_storage_amulets);
            }
            foreach (var k in part.kingdoms)
            {
                k.allianceID = Alliance(k.allianceID);
                k.royal_clan_id = Clan(k.royal_clan_id);
                k.id_culture = Culture(k.id_culture);
                k.id_language = Language(k.id_language);
                k.id_religion = Religion(k.id_religion);
                k.kingID = Unit(k.kingID);
                k.capitalID = City(k.capitalID);
                k.last_capital_id = City(k.last_capital_id);
                Leaders(k.past_rulers);
            }
            foreach (var f in part.families)
            {
                f.alpha_id = Unit(f.alpha_id);
                f.main_founder_id_1 = Unit(f.main_founder_id_1);
                f.main_founder_id_2 = Unit(f.main_founder_id_2);
                f.subspecies_id = Subspecies(f.subspecies_id);
                f.founder_city_id = City(f.founder_city_id);
                f.founder_kingdom_id = Kingdom(f.founder_kingdom_id);
                f.original_family_1 = Family(f.original_family_1);
                f.original_family_2 = Family(f.original_family_2);
            }
        }

        private void Items(List<long> items)
        {
            if (items == null) return;
            for (int i = 0; i < items.Count; i++) items[i] = Item(items[i]);
        }
    }
}
