// ============================================================
// 单位窗·超能能量条（v0.56.0）
//
// 这是本模组自己的条，取值口径全部来自本模组：
//   · 概念：超能能量（本地化键 unit_qi，即单位窗"超能能量"那一行）；
//   · 来源：CultivationData.GetEnergy（基因序列产出的能量池）；
//   · 上限：RealmJudge.GetQiThreshold(下一境界)，13 阶取本阶门槛。
//
// 它和《超神机械师》的"气力"没有任何数值关系——只借用了对方
// "在单位窗条区里多显示一条"的呈现手法，命名、数值、上限、可见性
// 全部按本模组的境界/能量体系重新定义。
// ============================================================

using UnityEngine;

namespace Code.UI
{
    /// <summary>超能能量条的数据快照：所有宿主、所有条共用这一份取值口径。</summary>
    public struct AbilityEnergyBarData
    {
        /// <summary>已觉醒（1 阶及以上）。</summary>
        public bool Awakened;
        /// <summary>当前超能能量。</summary>
        public float Cur;
        /// <summary>下一境界门槛；已满 13 阶时为本阶门槛（条恒满）。</summary>
        public float Max;
        /// <summary>当前境界名（用于文本/提示）。</summary>
        public string TierName;
        /// <summary>该不该显示：活着、已觉醒、且确有上限。</summary>
        public bool Visible;

        /// <summary>唯一取值入口。任何宿主都不许自己去读能量/门槛。</summary>
        public static AbilityEnergyBarData Of(Actor pActor)
        {
            var data = new AbilityEnergyBarData { TierName = string.Empty };
            if (pActor == null || !pActor.isAlive()) return data;

            int tier = 0;
            try { tier = Code.Data.CultivationData.GetRealmTier(pActor); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 取境界失败: " + ex.Message); }

            data.Awakened = tier > 0;
            try { data.Cur = Code.Data.CultivationData.GetEnergy(pActor); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 取能量失败: " + ex.Message); }

            if (tier >= 13)
            {
                // 13 阶没有下一阶：以本阶门槛为条上限（与 unit_qi 行口径一致），不除零、不爆表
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
