using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    // 两张图的同类编号均从 1 开始。按表分配新区间，保留已故父母、历任领袖等历史引用。
    internal sealed partial class DimensionEntityTransfer
    {
        private readonly DimensionIdRange _unit;
        private long Unit(long id) => _unit.Map(id);
        private readonly DimensionIdRange _building;
        private long Building(long id) => _building.Map(id);
        private readonly DimensionIdRange _kingdom;
        private long Kingdom(long id) => _kingdom.Map(id);
        private readonly DimensionIdRange _city;
        private long City(long id) => _city.Map(id);
        private readonly DimensionIdRange _clan;
        private long Clan(long id) => _clan.Map(id);
        private readonly DimensionIdRange _alliance;
        private long Alliance(long id) => _alliance.Map(id);
        private readonly DimensionIdRange _war;
        private long War(long id) => _war.Map(id);
        private readonly DimensionIdRange _plot;
        private long Plot(long id) => _plot.Map(id);
        private readonly DimensionIdRange _diplomacy;
        private long Diplomacy(long id) => _diplomacy.Map(id);
        private readonly DimensionIdRange _culture;
        private long Culture(long id) => _culture.Map(id);
        private readonly DimensionIdRange _book;
        private long Book(long id) => _book.Map(id);
        private readonly DimensionIdRange _subspecies;
        private long Subspecies(long id) => _subspecies.Map(id);
        private readonly DimensionIdRange _language;
        private long Language(long id) => _language.Map(id);
        private readonly DimensionIdRange _religion;
        private long Religion(long id) => _religion.Map(id);
        private readonly DimensionIdRange _army;
        private long Army(long id) => _army.Map(id);
        private readonly DimensionIdRange _item;
        private long Item(long id) => _item.Map(id);
        private readonly DimensionIdRange _family;
        private long Family(long id) => _family.Map(id);

        private DimensionEntityTransfer(SavedMap home, SavedMap part)
        {
            MapStats h = home.mapStats, p = part.mapStats;
            _unit = Reserve(home.actors_data, part.actors_data, h.id_unit, p.id_unit);
            _building = Reserve(home.buildings, part.buildings, h.id_building, p.id_building);
            _kingdom = Reserve(home.kingdoms, part.kingdoms, h.id_kingdom, p.id_kingdom);
            _city = Reserve(home.cities, part.cities, h.id_city, p.id_city);
            _clan = Reserve(home.clans, part.clans, h.id_clan, p.id_clan);
            _alliance = Reserve(home.alliances, part.alliances, h.id_alliance, p.id_alliance);
            _war = Reserve(home.wars, part.wars, h.id_war, p.id_war);
            _plot = Reserve(home.plots, part.plots, h.id_plot, p.id_plot);
            _diplomacy = Reserve(home.relations, part.relations, h.id_diplomacy, p.id_diplomacy);
            _culture = Reserve(home.cultures, part.cultures, h.id_culture, p.id_culture);
            _book = Reserve(home.books, part.books, h.id_book, p.id_book);
            _subspecies = Reserve(home.subspecies, part.subspecies, h.id_subspecies, p.id_subspecies);
            _language = Reserve(home.languages, part.languages, h.id_language, p.id_language);
            _religion = Reserve(home.religions, part.religions, h.id_religion, p.id_religion);
            _army = Reserve(home.armies, part.armies, h.id_army, p.id_army);
            _item = Reserve(home.items, part.items, h.id_item, p.id_item);
            _family = Reserve(home.families, part.families, h.id_family, p.id_family);
        }

        private static DimensionIdRange Reserve<T>(List<T> home, List<T> part, long next, long incoming)
            where T : BaseSystemData
        {
            foreach (var row in home) next = Math.Max(next, checked(row.id + 1));
            var ids = new HashSet<long>();
            foreach (var row in part)
            {
                if (row.id <= 0 || !ids.Add(row.id))
                    throw new InvalidDataException($"维度 {typeof(T).Name} 编号无效或重复 {row.id}");
                incoming = Math.Max(incoming, checked(row.id + 1));
            }
            return new DimensionIdRange(next, incoming);
        }

        private void Append<T>(List<T> home, List<T> rows, DimensionIdRange ids) where T : BaseSystemData
        {
            foreach (var row in rows)
            {
                row.id = ids.Map(row.id);
                row.name_culture_id = Culture(row.name_culture_id);
            }
            home.AddRange(rows);
        }

        internal static void Apply(SavedMap home, SavedMap part, DimensionMapRect rect)
        {
            var transfer = new DimensionEntityTransfer(home, part);
            transfer.TransferResidents(part, rect);
            transfer.TransferCulture(home, part);
            transfer.Commit(home, part);
        }

        private void Commit(SavedMap home, SavedMap part)
        {
            Append(home.actors_data, part.actors_data, _unit);
            Append(home.buildings, part.buildings, _building);
            Append(home.kingdoms, part.kingdoms, _kingdom);
            Append(home.cities, part.cities, _city);
            Append(home.clans, part.clans, _clan);
            Append(home.alliances, part.alliances, _alliance);
            Append(home.wars, part.wars, _war);
            Append(home.plots, part.plots, _plot);
            Append(home.relations, part.relations, _diplomacy);
            Append(home.cultures, part.cultures, _culture);
            Append(home.books, part.books, _book);
            Append(home.subspecies, part.subspecies, _subspecies);
            Append(home.languages, part.languages, _language);
            Append(home.religions, part.religions, _religion);
            Append(home.armies, part.armies, _army);
            Append(home.items, part.items, _item);
            Append(home.families, part.families, _family);
            MapStats h = home.mapStats;
            h.id_unit = _unit.Next;
            h.id_building = _building.Next;
            h.id_kingdom = _kingdom.Next;
            h.id_city = _city.Next;
            h.id_clan = _clan.Next;
            h.id_alliance = _alliance.Next;
            h.id_war = _war.Next;
            h.id_plot = _plot.Next;
            h.id_diplomacy = _diplomacy.Next;
            h.id_culture = _culture.Next;
            h.id_book = _book.Next;
            h.id_subspecies = _subspecies.Next;
            h.id_language = _language.Next;
            h.id_religion = _religion.Next;
            h.id_army = _army.Next;
            h.id_item = _item.Next;
            h.id_family = _family.Next;
            h.population = home.actors_data.Count;
        }
    }
}
