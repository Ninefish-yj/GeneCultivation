using System;

namespace Code.Combat.Duel
{
    /// <summary>决斗结算结果（以发起方视角）：None 未分胜负 / ChallengerWins 发起方胜 / DefenderWins 防守方胜 / Draw 平局。</summary>
    public enum DuelOutcome
    {
        None = 0,
        ChallengerWins = 1,
        DefenderWins = 2,
        Draw = 3
    }

    /// <summary>决斗发起被拒原因：None 可发起 / NoChallenger 发起方不存活 / NoDefender 防守方不存活 / SameUnit 双方为同一单位 / NotEligible 任一方不满足修行者资格 / TooFar 双方距离过远。</summary>
    public enum DuelDenyReason
    {
        None = 0,
        NoChallenger = 1,
        NoDefender = 2,
        SameUnit = 3,
        NotEligible = 4,
        TooFar = 5
    }

    /// <summary>
    /// 1v1 决斗台规则（纯逻辑，不依赖 UnityEngine / Actor / WorldBox，可进无头单测）：
    /// 选中两名修行者，在野外就地开一个擂台圈单挑；非致命「点到为止」（血量地板打不穿），
    /// 超时按血量比例判胜，双方不得离开擂台圈。数值集中在此便于调平衡；
    /// 流程编排（拉圈、位移、计时、伤害拦截）由运行态服务调用本规则。
    /// </summary>
    public static class DuelArenaRules
    {
        /// <summary>擂台圈半径（格）。</summary>
        public const float RingRadiusTiles = 5.0f;

        /// <summary>双方站位各距中点（格），间隔 3.6 格。</summary>
        public const float ArenaSpanTiles = 1.8f;

        /// <summary>决斗最长持续时间（秒）：超时强制按血量比例结算。</summary>
        public const float DuelTimeoutSeconds = 90f;

        /// <summary>血量地板比例：任一方血量不低于最大血量的该比例，点到为止。</summary>
        public const float HpFloorRatio = 0.12f;

        /// <summary>发起决斗时双方最远距离（格）：超出不予发起。</summary>
        public const float MaxStartDistanceTiles = 30f;

        /// <summary>超时判定：血量比例差达到该值才算胜，否则平局。</summary>
        public const float WinHpGapRatio = 0.05f;

        /// <summary>
        /// 发起决斗资格校验，判定顺序：NoChallenger → NoDefender → SameUnit → NotEligible → TooFar → None。
        /// </summary>
        public static DuelDenyReason CanStart(bool pChallengerAlive, bool pDefenderAlive, bool pSameUnit,
            bool pChallengerEligible, bool pDefenderEligible, float pDistanceTiles)
        {
            if (!pChallengerAlive) return DuelDenyReason.NoChallenger;
            if (!pDefenderAlive) return DuelDenyReason.NoDefender;
            if (pSameUnit) return DuelDenyReason.SameUnit;
            if (!pChallengerEligible || !pDefenderEligible) return DuelDenyReason.NotEligible;
            if (pDistanceTiles > MaxStartDistanceTiles) return DuelDenyReason.TooFar;
            return DuelDenyReason.None;
        }

        /// <summary>
        /// 本次允许结算的伤害（0 ~ pIncomingDamage）。
        /// 地板血量 = pMaxHp * pFloorRatio；扣到地板即止，不返回负数；
        /// pIncomingDamage 非有限数（NaN/Inf）或为负时返回 0。
        /// </summary>
        public static float DamageAllowedToFloor(float pCurrentHp, float pIncomingDamage, float pMaxHp, float pFloorRatio)
        {
            if (float.IsNaN(pIncomingDamage) || float.IsInfinity(pIncomingDamage) || pIncomingDamage <= 0f) return 0f;
            float floor = pMaxHp * pFloorRatio;
            if (pCurrentHp - pIncomingDamage >= floor) return pIncomingDamage;
            return Math.Max(0f, pCurrentHp - floor);
        }

        /// <summary>
        /// 将站位约束在擂台圈内：环内（含边界）原样输出返回 false；
        /// 环外沿圆心→点方向拉到半径边界输出并返回 true；
        /// pRadius &lt;= 0 时输出圆心返回 true；点与圆心重合时原样返回 false。
        /// </summary>
        public static bool ClampToRing(float pCenterX, float pCenterY, float pX, float pY, float pRadius,
            out float pOutX, out float pOutY)
        {
            if (pRadius <= 0f)
            {
                pOutX = pCenterX;
                pOutY = pCenterY;
                return true;
            }

            float dx = pX - pCenterX;
            float dy = pY - pCenterY;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dist <= pRadius || dist <= 0f)
            {
                pOutX = pX;
                pOutY = pY;
                return false;
            }

            float scale = pRadius / dist;
            pOutX = pCenterX + dx * scale;
            pOutY = pCenterY + dy * scale;
            return true;
        }

        /// <summary>
        /// 以中点为中心、沿方向 (pDirX, pDirY) 两侧各偏移 pSpanTiles：A = 中心 - dir*span，B = 中心 + dir*span。
        /// 方向为零向量时回退 (1,0)；方向向量先归一化再偏移。
        /// </summary>
        public static void ArenaPoints(float pCenterX, float pCenterY, float pDirX, float pDirY, float pSpanTiles,
            out float pAx, out float pAy, out float pBx, out float pBy)
        {
            float len = (float)Math.Sqrt(pDirX * pDirX + pDirY * pDirY);
            if (len <= 0f)
            {
                pDirX = 1f;
                pDirY = 0f;
            }
            else
            {
                pDirX /= len;
                pDirY /= len;
            }

            pAx = pCenterX - pDirX * pSpanTiles;
            pAy = pCenterY - pDirY * pSpanTiles;
            pBx = pCenterX + pDirX * pSpanTiles;
            pBy = pCenterY + pDirY * pSpanTiles;
        }

        /// <summary>
        /// 决斗结算（先判地板、再判超时）：
        /// 1) 任一方血量比例 ≤ 地板且另一方在地板之上 → 触地板一方判负；
        /// 2) 双方都在地板以内（同帧双倒）→ Draw；
        /// 3) 超时（elapsed ≥ timeout）：|chHp - dfHp| ≥ WinHpGapRatio → 比例高者胜，否则 Draw；
        /// 4) 未超时且无人触地板 → None。
        /// </summary>
        public static DuelOutcome Decide(float pChallengerHpRatio, float pDefenderHpRatio,
            float pElapsedSeconds, float pTimeoutSeconds)
        {
            bool challengerDown = pChallengerHpRatio <= HpFloorRatio;
            bool defenderDown = pDefenderHpRatio <= HpFloorRatio;

            if (challengerDown && !defenderDown) return DuelOutcome.DefenderWins;
            if (defenderDown && !challengerDown) return DuelOutcome.ChallengerWins;
            if (challengerDown && defenderDown) return DuelOutcome.Draw;

            if (pElapsedSeconds >= pTimeoutSeconds)
            {
                float gap = Math.Abs(pChallengerHpRatio - pDefenderHpRatio);
                if (gap >= WinHpGapRatio)
                {
                    return pChallengerHpRatio > pDefenderHpRatio
                        ? DuelOutcome.ChallengerWins
                        : DuelOutcome.DefenderWins;
                }
                return DuelOutcome.Draw;
            }

            return DuelOutcome.None;
        }
    }
}
