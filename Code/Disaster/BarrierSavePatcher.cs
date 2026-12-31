
using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using UnityEngine;
using Code.Core;

namespace Code.Disaster
{
    /// <summary>裂隙地块存档 DTO：只存原版地块资产 id 字符串，不序列化 TileType / TopTileType 对象。</summary>
    [Serializable]
    public class RiftTileSaveDto
    {
        public int X;
        public int Y;
        public string OriginalType;
        public string OriginalTop;
    }

    /// <summary>裂隙存档 DTO：运行时视觉句柄（AnchorVisual / VisualApplied）不落盘。</summary>
    [Serializable]
    public class RiftSaveDto
    {
        public int Id;
        public float X;
        public float Y;
        public float Power;
        public int BirthYear;
        public int Duration;
        public bool IsActive;
        public float VisualScale;
        public int NextPulseTime;
        public List<RiftTileSaveDto> ModifiedTiles;
    }

    [Serializable]
    public class BarrierSaveData
    {
        public int schema = BarrierSaveCore.CurrentSchema;
        public float BarrierIntegrity = 100f;
        public float BarrierDecayRate = 0f;
        public bool BarrierBrokenApplied = false;
        public int RiftIdCounter;
        public List<RiftSaveDto> Rifts;
    }

    public static class BarrierSavePatcher
    {
        private static Harmony _harmony;
        private static bool _initialized = false;
        /// <summary>屏障读档快照：loadWorld 后挂起，待 <see cref="EventHooks.OnWorldLoaded"/> 在 DisasterManager.Init() 之后应用。</summary>
        private static BarrierSaveCore.Snapshot _pending;
        /// <summary>裂隙清单读档快照：与屏障快照同一挂起链路，Init 后一并应用。</summary>
        private static BarrierSaveCore.RiftSaveSnapshot _pendingRifts;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                _harmony = new Harmony("GeneCultivation.BarrierSave");

                var loadMethod = AccessTools.Method(typeof(SaveManager), nameof(SaveManager.loadWorld), new Type[] { typeof(string), typeof(bool) });
                if (loadMethod != null)
                {
                    var postfix = new HarmonyMethod(typeof(BarrierSavePatcher), nameof(LoadWorldPostfix));
                    _harmony.Patch(loadMethod, postfix: postfix);
                    DSDebug.Verbose("[BarrierSave] loadWorld补丁成功");
                }

                var saveMethod = AccessTools.Method(typeof(SaveManager), nameof(SaveManager.saveMapData));
                if (saveMethod != null)
                {
                    var postfix = new HarmonyMethod(typeof(BarrierSavePatcher), nameof(SaveMapDataPostfix));
                    _harmony.Patch(saveMethod, postfix: postfix);
                    DSDebug.Verbose("[BarrierSave] saveMapData补丁成功");
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("BarrierSavePatcher", e); }
        }

        internal static void LoadWorldPostfix(string pPath)
        {
            // 每次 loadWorld 先重置 pending：无 sidecar 文件（新档）保持空挂起，Init 后即为默认值。
            _pending = null;
            _pendingRifts = null;
            try
            {
                string saveFolder = GetSaveFolderPath(pPath);
                if (string.IsNullOrEmpty(saveFolder)) return;

                string saveFile = Path.Combine(saveFolder, "divine_ascension_barrier.json");
                if (!File.Exists(saveFile))
                {
                    DSDebug.Verbose("[BarrierSave] 新存档，屏障默认100%");
                    return;
                }

                string json = File.ReadAllText(saveFile);
                if (string.IsNullOrEmpty(json)) return;

                var data = JsonUtility.FromJson<BarrierSaveData>(json);
                if (data == null) return;

                int ver = SidecarSchema.Normalize(data.schema);
                if (SidecarSchema.IsFuture(data.schema, BarrierSaveCore.CurrentSchema))
                    DSDebug.Warning("[BarrierSave] 存档 schema v" + ver + " 高于当前 v" + BarrierSaveCore.CurrentSchema + "，按当前版本宽容读取");
                data.schema = ver;

                // 不在此立刻写 DisasterManager：管理器此时可能尚未 Init；归一化后挂起，Init 后由 ApplyLoadedAfterInit 应用。
                _pending = BarrierSaveCore.Normalize(data.BarrierIntegrity, data.BarrierDecayRate, data.BarrierBrokenApplied);
                // v1 老档无裂隙字段（Rifts 为 null / RiftIdCounter 为 0）：归一化为空清单，屏障数值照旧。
                _pendingRifts = ParseRiftSet(data.RiftIdCounter, data.Rifts);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("BarrierSavePatcher", e); }
        }

        /// <summary>
        /// 由 <see cref="EventHooks.OnWorldLoaded"/> 在 <c>DisasterManager.Init()</c> 之后调用：
        /// 把挂起的读档快照写回管理器；无存档（pending 为空）则保持 Init 默认值。
        /// </summary>
        public static void ApplyLoadedAfterInit()
        {
            if (_pending != null)
            {
                BarrierSaveCore.Snapshot snapshot = _pending;
                _pending = null;
                DisasterManager.RestoreFromSave(snapshot.Integrity, snapshot.DecayRate, snapshot.BrokenApplied);
                DSDebug.Verbose($"[BarrierSave] 读档应用屏障完整度: {snapshot.Integrity:F1}% 年度衰减: {snapshot.DecayRate:F2}");
            }

            if (_pendingRifts != null)
            {
                BarrierSaveCore.RiftSaveSnapshot riftSet = _pendingRifts;
                _pendingRifts = null;
                DisasterManager.RestoreRifts(riftSet);
                DSDebug.Verbose($"[BarrierSave] 读档恢复裂隙 {riftSet.Rifts.Count} 道，计数器={riftSet.RiftIdCounter}");
            }
        }

        private static void SaveMapDataPostfix(string pFolder)
        {
            if (WorldSaveHooks.IsSavingVisit) return;
            try
            {
                string saveFolder = GetSaveFolderPath(pFolder);
                if (string.IsNullOrEmpty(saveFolder)) return;

                var data = new BarrierSaveData
                {
                    schema = BarrierSaveCore.CurrentSchema,
                    BarrierIntegrity = DisasterManager.GetBarrierIntegrity(),
                    BarrierDecayRate = DisasterManager.GetBarrierDecayRate(),
                    BarrierBrokenApplied = DisasterManager.IsBarrierBrokenApplied(),
                    RiftIdCounter = DisasterManager.GetRiftIdCounter(),
                    Rifts = BuildRiftDtos(),
                };

                string json = JsonUtility.ToJson(data, true);
                string saveFile = Path.Combine(saveFolder, "divine_ascension_barrier.json");
                AtomicFile.WriteAllText(saveFile, json);
                DSDebug.Verbose($"[BarrierSave] 保存屏障数据: {data.BarrierIntegrity:F1}%，裂隙 {data.Rifts.Count} 道");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("BarrierSavePatcher", e); }
        }

        /// <summary>实机裂隙清单 → 存档 DTO：地块只取原始类型 / 顶层的资产 id，不夹带 UnityEngine 对象。</summary>
        private static List<RiftSaveDto> BuildRiftDtos()
        {
            var dtos = new List<RiftSaveDto>();
            foreach (var rift in DisasterManager.GetActiveRifts())
            {
                if (rift == null) continue;

                var tiles = new List<RiftTileSaveDto>();
                if (rift.ModifiedTiles != null)
                {
                    foreach (var mt in rift.ModifiedTiles)
                    {
                        if (mt == null) continue;
                        tiles.Add(new RiftTileSaveDto
                        {
                            X = mt.X,
                            Y = mt.Y,
                            OriginalType = mt.OriginalType != null ? mt.OriginalType.id : null,
                            OriginalTop = mt.OriginalTop != null ? mt.OriginalTop.id : null,
                        });
                    }
                }

                dtos.Add(new RiftSaveDto
                {
                    Id = rift.Id,
                    X = rift.X,
                    Y = rift.Y,
                    Power = rift.Power,
                    BirthYear = rift.BirthYear,
                    Duration = rift.Duration,
                    IsActive = rift.IsActive,
                    VisualScale = rift.VisualScale,
                    NextPulseTime = rift.NextPulseTime,
                    ModifiedTiles = tiles,
                });
            }
            return dtos;
        }

        /// <summary>存档 DTO → 纯逻辑快照：逐条归一化后交 <see cref="BarrierSaveCore.NormalizeRiftSet"/> 收口。</summary>
        private static BarrierSaveCore.RiftSaveSnapshot ParseRiftSet(int pRiftIdCounter, List<RiftSaveDto> pRifts)
        {
            var records = new List<BarrierSaveCore.RiftRecord>();
            if (pRifts != null)
            {
                foreach (var dto in pRifts)
                {
                    if (dto == null) continue;

                    var tiles = new List<BarrierSaveCore.RiftTileRecord>();
                    if (dto.ModifiedTiles != null)
                    {
                        foreach (var tile in dto.ModifiedTiles)
                        {
                            if (tile == null) continue;
                            tiles.Add(BarrierSaveCore.NormalizeTile(tile.X, tile.Y, tile.OriginalType, tile.OriginalTop));
                        }
                    }

                    records.Add(BarrierSaveCore.NormalizeRift(dto.Id, dto.X, dto.Y, dto.Power, dto.BirthYear,
                        dto.Duration, dto.IsActive, dto.VisualScale, dto.NextPulseTime, tiles));
                }
            }
            return BarrierSaveCore.NormalizeRiftSet(pRiftIdCounter, records);
        }

        private static string GetSaveFolderPath(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return null;
                try
                {
                    var folderMethod = AccessTools.Method(typeof(SaveManager), nameof(SaveManager.folderPath));
                    if (folderMethod != null)
                    {
                        string folder = folderMethod.Invoke(null, new object[] { path }) as string;
                        if (!string.IsNullOrEmpty(folder)) return folder;
                    }
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("BarrierSavePatcher", __safeEx); }
                if (Directory.Exists(path)) return path;
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) return dir;
                return null;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("BarrierSavePatcher", __safeEx); return null; }
        }
    }
}
