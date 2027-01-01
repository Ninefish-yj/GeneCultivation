using System;
using System.IO;
using Code.Core;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>每次操作独占一个临时目录。只从固定文件名读取数据，绝不从附档接收文件路径。</summary>
    internal sealed class DimensionWorldFiles : IDisposable
    {
        public readonly string Folder;
        private string MapPath => Path.Combine(Folder, "map.wbox");

        public DimensionWorldFiles()
        {
            Folder = Path.Combine(Application.temporaryCachePath, "GeneCultivation-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Folder);
        }

        /// <summary>走原版保存和本模组的附档回调。内部快照不能递归保存维度列表。</summary>
        public DimensionWorldArchive Capture(bool withPreview)
        {
            WorldSaveHooks.CaptureWorld(Folder, withPreview);
            return DimensionWorldArchiveIO.Capture(Folder, withPreview, !Config.disable_db);
        }

        /// <summary>原版 create 持有活动对象。只有经过原版压缩/反序列化分离的快照才可修改。</summary>
        public SavedMap ReadMap()
        {
            SavedMap map = SaveManager.getMapFromPath(Folder);
            if (map == null || map.width <= 0 || map.height <= 0)
                throw new InvalidDataException("独立世界地图缺失或尺寸无效");
            // check 会更新全局世界法则缓存，只在真正加载目标地图时调用。
            return map;
        }

        public SavedMap Restore(DimensionWorldArchive archive)
        {
            if (archive?.Map == null || archive.Map.Length == 0)
                throw new InvalidDataException("独立世界缺少原版地图数据");
            // 在替换活动地图前校验目标附档，避免加载回调才发现版本错误。
            if (archive.Organizations != null) Code.Sect.SectArchiveCodec.Decode(archive.Organizations);
            File.WriteAllBytes(MapPath, archive.Map);
            DimensionWorldArchiveIO.RestoreCompanions(archive, Folder);
            return ReadMap();
        }

        public byte[] Encode(SavedMap map)
        {
            map.toZip(MapPath);
            return File.ReadAllBytes(MapPath);
        }

        /// <summary>维度内手动与自动保存时，将更新后的维度总表嵌入主图，一次提交。</summary>
        internal static void CommitHome(string folder, bool compress, SavedMap home, DimensionWorldArchive archive)
        {
            string target = Path.Combine(folder, compress ? "map.wbox" : "map.wbax");
            string temp = target + ".tmp";
            DimensionRealmManager.WriteDimensions(home.mapStats);
            if (compress) home.toZip(temp);
            else home.toJson(temp);
            if (!Toolbox.MoveSafely(temp, target)) throw new IOException("主世界地图未能提交 " + target);
            // 原版 getMeta 的两项数据直接读活动地图。此时活动地图仍是维度。
            MapMetaData meta = home.getMeta();
            meta.deaths = home.mapStats.deaths;
            meta.cursed = home.worldLaws.list.Find(law => law.name == WorldLawLibrary.world_law_cursed_world.id).boolVal;
            SaveManager.saveMetaData(meta, folder);
            DimensionWorldArchiveIO.RestoreCompanions(archive, folder);
        }

        public void Dispose()
        {
            // Folder 仅由本类创建，生命周期不跨游戏进程。不可对用户存档执行递归清理。
            Directory.Delete(Folder, true);
        }
    }
}
