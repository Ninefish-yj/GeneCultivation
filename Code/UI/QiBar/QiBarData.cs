// ============================================================
// 单位窗·气力条（v0.56.0）
// 移植自《超神机械师》SuperMechUnitBars，并解决其"两条气力条各自为政"的问题：
//   原版有两个宿主：SelectedUnitTab（旧选中单位面板）与 UnitBarsElement（单位条容器），
//   两处各自建条、各自取值、各自清理，切换单位/窗口时会残留旧条或值不一致。
//   这里把「取值 / 建条 / 刷新 / 可见性 / 清理」全部收敛到 QiBarHub 一处，
//   宿主只负责报告"容器在哪、模板是谁"，不再碰任何数值与样式。
//
// 气力口径：本模组的超能能量（CultivationData.GetEnergy / RealmJudge.GetQiThreshold），
//   与单位窗 unit_qi 行同源，不再另造一套数值。
// ============================================================

using UnityEngine;

namespace Code.UI
{
    /// <summary>气力条统一数据快照：所有宿主、所有 bar 共用这一份取值口径。</summary>
    public struct QiBarData
    {
        /// <summary>已觉醒（1 阶及以上）。</summary>
        public bool Awakened;
        /// <summary>当前气力（超能能量）。</summary>
        public float Cur;
        /// <summary>下一阶所需气力；已满阶时为当前值（条恒满）。</summary>
        public float Max;
        /// <summary>当前境界名（用于文本/提示）。</summary>
        public string TierName;
        /// <summary>该不该显示气力条：活着、已觉醒、且确有上限。</summary>
        public bool Visible;

        /// <summary>唯一取值入口。任何宿主都不许自己去读能量/门槛。</summary>
        public static QiBarData Of(Actor pActor)
        {
            var data = new QiBarData { TierName = string.Empty };
            if (pActor == null || !pActor.isAlive()) return data;

            int tier = 0;
            try { tier = Code.Data.CultivationData.GetRealmTier(pActor); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[QiBar] 取境界失败: " + ex.Message); }

            data.Awakened = tier > 0;
            try { data.Cur = Code.Data.CultivationData.GetEnergy(pActor); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[QiBar] 取能量失败: " + ex.Message); }

            if (tier >= 13)
            {
                // 超神级没有下一阶：以本阶门槛为条上限（与 unit_qi 行口径一致），不再除零/爆表
                data.Max = Mathf.Max(Code.Realm.RealmJudge.GetQiThreshold(13), data.Cur);
            }
            else if (tier > 0)
            {
                data.Max = Code.Realm.RealmJudge.GetQiThreshold(tier + 1);
            }

            if (data.Max <= 0f) data.Max = 1f;
            data.Cur = Mathf.Clamp(data.Cur, 0f, data.Max);

            try { data.TierName = UILocalization.GetTierName(tier); }
            catch (System.Exception) { data.TierName = string.Empty; }

            data.Visible = data.Awakened && data.Max > 1f;
            return data;
        }
    }
}
