using UnityEngine;
using Code.Data;

using Code.UI;

namespace Code.Core
{
    public static class AutoFavoriteManager
    {
        // 旧常量保留供外部引用；v1.5.14 起判定统一走 GeneCultivationConfig.AutoFavoriteMinTier（0=关，8..13=最低境界阈值）
        public const int TIER_8_THRESHOLD = 8;
        public const int TIER_9_THRESHOLD = 9;
        public const int TIER_10_THRESHOLD = 10;
        public const int TIER_11_THRESHOLD = 11;
        public const int TIER_12_THRESHOLD = 12;
        public const int TIER_13_THRESHOLD = 13;

        public static void CheckAndAutoFavorite(Actor actor)
        {
            if (actor == null) return;

            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0) return;

                int minTier = GeneCultivationConfig.AutoFavoriteMinTier;
                if (minTier <= 0 || tier < minTier) return;

                if (!ActorDataAccessor.GetData(actor).favorite)
                {
                    ActorDataAccessor.GetData(actor).favorite = true;
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 已自动收藏（{UILocalization.GetTierName(tier)}，阈值 {minTier}）");
                }
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("AutoFavorite", e); }
        }
    }
}
