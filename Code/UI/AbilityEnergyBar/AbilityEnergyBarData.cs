
using UnityEngine;

namespace Code.UI
{
    public struct AbilityEnergyBarData
    {
        public bool Awakened;
        public float Cur;
        public float Max;
        public string TierName;
        public bool Visible;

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
