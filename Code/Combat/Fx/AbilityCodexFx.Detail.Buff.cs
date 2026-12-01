using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailBuff(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            // Buff 增益上身：偏柔和神圣，别炸裂。细节聚焦"光环铺开 + 柔和浮光"。
            // 延迟基准用 pFx.LeadTime：增益上身瞬时，各层与主表现同步铺开，
            // 以 LeadTime 微调存留，保证上身前后不脱节。
            float lead = pFx.LeadTime;

            // 1) 上身瞬间：柔和光晕铺开
            GlowHalo(pPos, pTint, pScale * 0.9f, 0.5f * pTime);

            // 2) 浮光：尘埃缓慢上浮，如圣光微粒
            DustPuff(pPos, pTint, pScale, Rich(3, 2), 0.9f * pTime + lead * 0.3f);

            // 3) 极少量火花：慢速柔光点，仅点睛
            SparkBurst(pPos, pTint, pScale, Rich(2, 1), 1.5f, 0.5f * pTime + lead * 0.3f);
        }
    }
}
