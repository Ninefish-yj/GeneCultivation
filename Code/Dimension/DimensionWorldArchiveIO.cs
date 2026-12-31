using System.IO;
using Code.Core;

namespace Code.Dimension
{
    /// <summary>只收集单张原版地图的文件。维度总表和其他世界的归档不能进入该快照。</summary>
    internal static class DimensionWorldArchiveIO
    {
        private const string Organizations = "divine_ascension_sect_archives.json";
        private const string Barrier = "divine_ascension_barrier.json";
        private const string Pioneers = "divine_ascension_pioneers.json";
        private const string Stats = "map_stats.s3db";
        private const string Preview = "preview.png";
        private const string SmallPreview = "preview_small.png";

        public static DimensionWorldArchive Capture(string folder, bool withPreview, bool withStats)
        {
            return new DimensionWorldArchive
            {
                Map = File.ReadAllBytes(Path.Combine(folder, "map.wbox")),
                Stats = withStats ? File.ReadAllBytes(Path.Combine(folder, Stats)) : null,
                Organizations = File.ReadAllText(Path.Combine(folder, Organizations)),
                Barrier = File.ReadAllText(Path.Combine(folder, Barrier)),
                Pioneers = File.ReadAllText(Path.Combine(folder, Pioneers)),
                Preview = withPreview ? File.ReadAllBytes(Path.Combine(folder, Preview)) : null,
                SmallPreview = withPreview ? File.ReadAllBytes(Path.Combine(folder, SmallPreview)) : null
            };
        }

        public static void RestoreCompanions(DimensionWorldArchive archive, string folder)
        {
            string stats = Path.Combine(folder, Stats);
            if (archive.Stats != null) File.WriteAllBytes(stats, archive.Stats);
            else if (File.Exists(stats)) File.Delete(stats);
            if (archive.Organizations != null) AtomicFile.WriteAllText(Path.Combine(folder, Organizations), archive.Organizations);
            if (archive.Barrier != null) AtomicFile.WriteAllText(Path.Combine(folder, Barrier), archive.Barrier);
            if (archive.Pioneers != null) AtomicFile.WriteAllText(Path.Combine(folder, Pioneers), archive.Pioneers);
            if (archive.Preview != null) File.WriteAllBytes(Path.Combine(folder, Preview), archive.Preview);
            if (archive.SmallPreview != null) File.WriteAllBytes(Path.Combine(folder, SmallPreview), archive.SmallPreview);
        }
    }
}
