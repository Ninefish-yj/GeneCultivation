
using UnityEngine;
using Code.Data;

using Code.UI;

namespace Code.Core
{
    public static class AutoFavoriteManager
    {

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

                bool shouldFavorite = false;
                string reason = "";

                if (tier >= TIER_13_THRESHOLD)
                {
                    if (GeneCultivationConfig.AutoFavoriteTier13)
                    {
                        shouldFavorite = true;
                        reason = UILocalization.GetTierName(13);
                    }
                }
                else if (tier >= TIER_12_THRESHOLD)
                {
                    if (GeneCultivationConfig.AutoFavoriteTier12)
                    {
                        shouldFavorite = true;
                        reason = UILocalization.GetTierName(12);
                    }
                }
                else if (tier >= TIER_11_THRESHOLD)
                {
                    if (GeneCultivationConfig.AutoFavoriteTier11)
                    {
                        shouldFavorite = true;
                        reason = UILocalization.GetTierName(11);
                    }
                }
                else if (tier >= TIER_10_THRESHOLD)
                {
                    if (GeneCultivationConfig.AutoFavoriteTier10)
                    {
                        shouldFavorite = true;
                        reason = UILocalization.GetTierName(10);
                    }
                }
                else if (tier >= TIER_9_THRESHOLD)
                {
                    if (GeneCultivationConfig.AutoFavoriteTier9)
                    {
                        shouldFavorite = true;
                        reason = UILocalization.GetTierName(9);
                    }
                }
                else if (tier >= TIER_8_THRESHOLD)
                {
                    if (GeneCultivationConfig.AutoFavoriteTier8)
                    {
                        shouldFavorite = true;
                        reason = UILocalization.GetTierName(8);
                    }
                }

                if (shouldFavorite && !ActorDataAccessor.GetData(actor).favorite)
                {
                    ActorDataAccessor.GetData(actor).favorite = true;
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 已自动收藏（{reason}）");
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"自动收藏检查失败: {e.Message}");
            }
        }

    }
}






