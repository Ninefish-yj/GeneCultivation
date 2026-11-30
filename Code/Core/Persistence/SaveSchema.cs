
using System.Collections.Generic;
using Code.Core.Persistence;

namespace Code.Core.Persistence
{
    public interface IDataMigration
    {
        int From { get; }
        string Id { get; }
        void Apply(ActorData data);
    }

    public static class SaveSchema
    {
        public const int Current = 1;

        private static readonly List<IDataMigration> _migrations = new List<IDataMigration>();

        public static string LastResult { get; private set; } = "未运行";

        public static void Register(IDataMigration pMigration)
        {
            if (pMigration == null) return;
            for (int i = 0; i < _migrations.Count; i++)
            {
                if (_migrations[i].From == pMigration.From) return;
            }
            _migrations.Add(pMigration);
            _migrations.Sort((a, b) => a.From.CompareTo(b.From));
        }

        public static void Migrate(ActorData pData)
        {
            if (pData == null || pData.custom_data_int == null) return;

            int from = pData.custom_data_int.TryGetValue(SaveKeys.SchemaVersion, out int v) ? v : 0;
            if (from >= Current) return;

            for (int i = 0; i < _migrations.Count; i++)
            {
                IDataMigration m = _migrations[i];
                if (m.From < from || m.From >= Current) continue;
                m.Apply(pData);
            }

            pData.custom_data_int[SaveKeys.SchemaVersion] = Current;
            LastResult = $"{from} → {Current}";
            DSDebug.Verbose($"[存档] schema 迁移完成 {LastResult}");
        }
    }
}
