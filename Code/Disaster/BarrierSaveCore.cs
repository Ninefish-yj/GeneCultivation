using System;
using System.Collections.Generic;

namespace Code.Disaster
{
    /// <summary>
    /// 灾变存档纯逻辑（无 UnityEngine / Actor 依赖，可无头单测）：读档快照归一化、裂隙清单归一化与到期回滚判定。
    /// JSON 解析（JsonUtility）与状态应用（写 <see cref="DisasterManager"/> 静态态）仍留在
    /// <see cref="BarrierSavePatcher"/> / DisasterManager，本类只做数值归一化、快照承载与纯规则判定。
    /// </summary>
    public static class BarrierSaveCore
    {
        /// <summary>当前 sidecar schema 版本：v1 仅有屏障数值；v2 起追加裂隙清单与地块原始记录。旧档缺字段按 v1 兼容。</summary>
        public const int CurrentSchema = 2;

        /// <summary>屏障读档快照（归一化后）：完整度 / 年度衰减率 / 破碎标记。</summary>
        public sealed class Snapshot
        {
            public float Integrity;
            public float DecayRate;
            public bool BrokenApplied;
        }

        /// <summary>裂隙被改写地块的存档记录：只存原版地块资产 id 字符串，不序列化 UnityEngine TileType 对象。</summary>
        public sealed class RiftTileRecord
        {
            public int X;
            public int Y;
            public string OriginalType;
            public string OriginalTop;
        }

        /// <summary>单道裂隙的存档快照（归一化后）：运行时句柄（AnchorVisual / VisualApplied）不落盘。</summary>
        public sealed class RiftRecord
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
            public List<RiftTileRecord> ModifiedTiles;
        }

        /// <summary>裂隙清单读档快照（归一化后）：裂隙列表 + 自增 Id 计数器。</summary>
        public sealed class RiftSaveSnapshot
        {
            public int RiftIdCounter;
            public List<RiftRecord> Rifts;
        }

        /// <summary>完整度归一化：NaN 归 100%，其余夹到 [0,100]。</summary>
        public static float ClampIntegrity(float pValue)
        {
            if (float.IsNaN(pValue)) return 100f;
            if (pValue < 0f) return 0f;
            if (pValue > 100f) return 100f;
            return pValue;
        }

        /// <summary>衰减率归一化：NaN / 负值归 0；不设上限（年度衰减档位由数值本身决定）。</summary>
        public static float ClampDecayRate(float pValue)
        {
            if (float.IsNaN(pValue) || pValue < 0f) return 0f;
            return pValue;
        }

        /// <summary>把存档 DTO 字段归一化为屏障读档快照。</summary>
        public static Snapshot Normalize(float pIntegrity, float pDecayRate, bool pBrokenApplied)
        {
            return new Snapshot
            {
                Integrity = ClampIntegrity(pIntegrity),
                DecayRate = ClampDecayRate(pDecayRate),
                BrokenApplied = pBrokenApplied,
            };
        }

        // ---- 裂隙清单归一化（纯规则；资产 id 为字符串，解析回原版 Asset 由 DisasterManager 完成） ----

        /// <summary>地块资产 id 归一化：空白归为空串，其余去首尾空白；空串表示无原始记录可还原。</summary>
        public static string NormalizeAssetId(string pId)
        {
            return string.IsNullOrWhiteSpace(pId) ? string.Empty : pId.Trim();
        }

        /// <summary>裂隙威力归一化：NaN / 负值归 1（与实机 <c>Mathf.Max(1f, pPower)</c> 同口径）。</summary>
        public static float ClampRiftPower(float pValue)
        {
            if (float.IsNaN(pValue) || pValue < 1f) return 1f;
            return pValue;
        }

        /// <summary>裂隙持续年数归一化：小于 1 归 1。</summary>
        public static int ClampRiftDuration(int pValue)
        {
            return pValue < 1 ? 1 : pValue;
        }

        /// <summary>裂隙演出尺寸归一化：NaN 归 1f，夹到 [0.8, 2.6]（与实机 SpawnRiftAt 同口径）。</summary>
        public static float ClampRiftVisualScale(float pValue)
        {
            if (float.IsNaN(pValue)) return 1f;
            if (pValue < 0.8f) return 0.8f;
            if (pValue > 2.6f) return 2.6f;
            return pValue;
        }

        /// <summary>坐标归一化：NaN / 负值归 0（存档有效裂隙坐标本就在地图范围内，此处只防脏数据越界）。</summary>
        private static float NormalizeCoord(float pValue)
        {
            if (float.IsNaN(pValue) || pValue < 0f) return 0f;
            return pValue;
        }

        /// <summary>把单条地块记录归一化：坐标非负，资产 id 去空白。</summary>
        public static RiftTileRecord NormalizeTile(int pX, int pY, string pOriginalType, string pOriginalTop)
        {
            return new RiftTileRecord
            {
                X = Math.Max(0, pX),
                Y = Math.Max(0, pY),
                OriginalType = NormalizeAssetId(pOriginalType),
                OriginalTop = NormalizeAssetId(pOriginalTop),
            };
        }

        /// <summary>把单道裂隙存档字段归一化；地块清单为 null 时按空清单处理。</summary>
        public static RiftRecord NormalizeRift(int pId, float pX, float pY, float pPower, int pBirthYear,
            int pDuration, bool pIsActive, float pVisualScale, int pNextPulseTime, List<RiftTileRecord> pTiles)
        {
            var tiles = new List<RiftTileRecord>();
            if (pTiles != null)
            {
                foreach (var t in pTiles)
                {
                    if (t == null) continue;
                    tiles.Add(NormalizeTile(t.X, t.Y, t.OriginalType, t.OriginalTop));
                }
            }
            return new RiftRecord
            {
                Id = Math.Max(0, pId),
                X = NormalizeCoord(pX),
                Y = NormalizeCoord(pY),
                Power = ClampRiftPower(pPower),
                BirthYear = Math.Max(0, pBirthYear),
                Duration = ClampRiftDuration(pDuration),
                IsActive = pIsActive,
                VisualScale = ClampRiftVisualScale(pVisualScale),
                NextPulseTime = Math.Max(0, pNextPulseTime),
                ModifiedTiles = tiles,
            };
        }

        /// <summary>由裂隙清单恢复自增 Id 计数器：取清单内最大 Id；空清单归 0。</summary>
        public static int RecoverIdCounter(List<RiftRecord> pRifts)
        {
            int max = 0;
            if (pRifts == null) return 0;
            foreach (var r in pRifts)
            {
                if (r != null && r.Id > max) max = r.Id;
            }
            return max;
        }

        /// <summary>
        /// 归一化裂隙清单快照：清单为 null 按空列表；逐条归一化；计数器存档值 <= 0 时由最大 Id 恢复。
        /// </summary>
        public static RiftSaveSnapshot NormalizeRiftSet(int pRiftIdCounter, List<RiftRecord> pRifts)
        {
            var normalized = new List<RiftRecord>();
            if (pRifts != null)
            {
                foreach (var r in pRifts)
                {
                    if (r == null) continue;
                    normalized.Add(NormalizeRift(r.Id, r.X, r.Y, r.Power, r.BirthYear, r.Duration,
                        r.IsActive, r.VisualScale, r.NextPulseTime, r.ModifiedTiles));
                }
            }

            int counter = Math.Max(0, pRiftIdCounter);
            if (counter <= 0) counter = RecoverIdCounter(normalized);

            return new RiftSaveSnapshot
            {
                RiftIdCounter = counter,
                Rifts = normalized,
            };
        }

        /// <summary>
        /// 到期回滚判定：与 DisasterManager.RestoreRiftVisualEffect 同口径——
        /// 已有建筑跳过；当前地块类型 / 顶层已与原类型一致跳过；存档原类型为空（解析不出原始记录）跳过。
        /// </summary>
        public static bool ShouldRestoreTile(RiftTileRecord pTile, string pCurrentType, string pCurrentTop, bool pHasBuilding)
        {
            if (pTile == null) return false;
            if (pHasBuilding) return false;
            if (string.IsNullOrEmpty(pTile.OriginalType)) return false;

            bool typeSame = string.Equals(pTile.OriginalType, NormalizeAssetId(pCurrentType), StringComparison.Ordinal);
            bool topSame = string.Equals(pTile.OriginalTop, NormalizeAssetId(pCurrentTop), StringComparison.Ordinal);
            if (typeSame && topSame) return false;
            return true;
        }
    }
}
