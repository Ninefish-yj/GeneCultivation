#if UNIT_TESTS
using System.Collections.Generic;
using System.Reflection;
using Code.Core.Persistence;
using Xunit;

namespace GeneCultivation.Tests.Persistence
{
    public class SaveSchemaTests
    {
        private static readonly FieldInfo MigrationsField =
            typeof(SaveSchema).GetField("_migrations", BindingFlags.NonPublic | BindingFlags.Static);

        public SaveSchemaTests()
        {
            ((List<IDataMigration>)MigrationsField.GetValue(null)).Clear();
        }

        private sealed class RecordingMigration : IDataMigration
        {
            public int From { get; }
            public string Id { get; }
            private readonly List<string> _log;

            public RecordingMigration(int from, string id, List<string> log)
            {
                From = from;
                Id = id;
                _log = log;
            }

            public void Apply(ActorData data)
            {
                _log.Add(Id);
                data.custom_data_int[Id] = 1;
            }
        }

        [Fact]
        public void Register_Null_IsIgnored()
        {
            SaveSchema.Register(null);

            var list = (List<IDataMigration>)MigrationsField.GetValue(null);
            Assert.Empty(list);
        }

        [Fact]
        public void Register_DuplicateFrom_KeepsFirst()
        {
            var log = new List<string>();
            SaveSchema.Register(new RecordingMigration(0, "first", log));
            SaveSchema.Register(new RecordingMigration(0, "second", log));

            SaveSchema.Migrate(new ActorData());

            Assert.Equal(new[] { "first" }, log);
        }

        [Fact]
        public void Register_SortsByFrom()
        {
            var log = new List<string>();
            SaveSchema.Register(new RecordingMigration(1, "m1", log));
            SaveSchema.Register(new RecordingMigration(0, "m0", log));

            var list = (List<IDataMigration>)MigrationsField.GetValue(null);

            Assert.Equal(0, list[0].From);
            Assert.Equal(1, list[1].From);
        }

        [Fact]
        public void Migrate_AppliesFromZero_AndSetsCurrentVersion()
        {
            var log = new List<string>();
            SaveSchema.Register(new RecordingMigration(0, "m0", log));
            var data = new ActorData();

            SaveSchema.Migrate(data);

            Assert.Equal(new[] { "m0" }, log);
            Assert.Equal(SaveSchema.Current, data.custom_data_int[SaveKeys.SchemaVersion]);
            Assert.Contains("0 → 1", SaveSchema.LastResult);
        }

        [Fact]
        public void Migrate_IsIdempotent()
        {
            var log = new List<string>();
            SaveSchema.Register(new RecordingMigration(0, "m0", log));
            var data = new ActorData();

            SaveSchema.Migrate(data);
            SaveSchema.Migrate(data);

            Assert.Single(log);
        }

        [Fact]
        public void Migrate_SkipsCurrentAndFutureVersions()
        {
            var log = new List<string>();
            SaveSchema.Register(new RecordingMigration(0, "m0", log));

            var current = new ActorData();
            current.custom_data_int[SaveKeys.SchemaVersion] = SaveSchema.Current;
            SaveSchema.Migrate(current);

            var future = new ActorData();
            future.custom_data_int[SaveKeys.SchemaVersion] = SaveSchema.Current + 10;
            SaveSchema.Migrate(future);

            Assert.Empty(log);
            Assert.Equal(SaveSchema.Current + 10, future.custom_data_int[SaveKeys.SchemaVersion]);
        }

        [Fact]
        public void Migrate_NullDataOrDictionary_DoesNotThrow()
        {
            SaveSchema.Migrate(null);
            SaveSchema.Migrate(new ActorData { custom_data_int = null });
        }
    }
}
#endif
