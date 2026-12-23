
using UnityEngine;

namespace Code.UI
{
    public struct AbilityEnergyBarData
    {
        public bool Awakened;
        public float Cur;
        public float Max;
        public string TierName;
        public string IconId;
        public bool Visible;

        public static AbilityEnergyBarData Of(Actor pActor)
        {
            var data = new AbilityEnergyBarData { TierName = string.Empty };
            if (pActor == null || !pActor.isAlive()) return data;

            int tier = 0;
            try { tier = Code.Data.CultivationData.GetRealmTier(pActor); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityEnergyBarData", ex); }

            data.Awakened = tier > 0;
            try { data.Cur = Code.Data.CultivationData.GetEnergy(pActor); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityEnergyBarData", ex); }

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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityEnergyBarData", __safeEx); data.TierName = string.Empty; }

            try { data.IconId = Code.Realm.AbilityCodex.AbilityCodexIdentity.GetId(pActor); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityEnergyBarData", __safeEx); data.IconId = null; }

            data.Visible = data.Awakened && data.Max > 1f;
            return data;
        }
    }
}
