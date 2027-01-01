#if UNIT_TESTS
using System.Collections.Generic;

namespace Code.Dimension
{
    internal class MetaObjectData : ObjectData
    {
        public long total_deaths, deaths_weapon, total_kills;
        public int renown;
        public double died_time;
    }
    internal sealed partial class WarData
    {
        public int dead_attackers, dead_defenders;
    }
    internal sealed partial class CityData
    {
        public long leaderID = -1;
        public CityEquipment equipment;
    }
    internal enum EquipmentType { Weapon, Helmet, Armor, Boots, Ring, Amulet }
    internal sealed class CityEquipment
    {
        public List<long> item_storage_weapons = new(), item_storage_helmets = new(),
            item_storage_armor = new(), item_storage_boots = new(), item_storage_rings = new(),
            item_storage_amulets = new();
    }
    internal static partial class AssetManager
    {
        internal static readonly Equipment items = new();
        internal sealed class Equipment
        {
            public EquipmentType equipment_type;
            public Equipment get(string id) => new() { equipment_type = id == "ring" ? EquipmentType.Ring : EquipmentType.Weapon };
        }
    }
    internal sealed partial class MapStats { public long population; }
    internal sealed class ItemData : ObjectData { public string asset_id = "weapon"; }
    internal sealed class ArmyData : MetaObjectData { public long id_captain = -1, id_city, id_kingdom; }
    internal sealed class ClanData : MetaObjectData { public long chief_id = -1; }
    internal sealed class PlotData : MetaObjectData { public long id_initiator_actor = -1, id_target_actor = -1; }
    internal sealed class CultureData : MetaObjectData { }
    internal sealed class LanguageData : MetaObjectData { }
    internal sealed class ReligionData : MetaObjectData { }
    internal sealed partial class SavedMap
    {
        public readonly List<ArmyData> armies = new();
        public readonly List<ClanData> clans = new();
        public readonly List<PlotData> plots = new();
        public readonly List<CultureData> cultures = new();
        public readonly List<LanguageData> languages = new();
        public readonly List<ReligionData> religions = new();
        public readonly List<ItemData> items = new();
    }
}
#endif
