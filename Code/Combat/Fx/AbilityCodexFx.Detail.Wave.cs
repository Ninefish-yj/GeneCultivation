using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailWave(Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            // 中心白核：波从这一点炸开，先给一个亮心。
            CoreFlash(pPos, pTint, pScale * 0.7f, 0.22f * pTime);

            // 气浪（重点）：尘埃向外扩散，表现冲击波把地面尘土往外推。
            DustPuff(pPos, pTint, pScale, Rich(5, 3), 0.8f * pTime);

            // 火星：径向飞溅的火星，给扩散边缘加一点灼热感。
            SparkBurst(pPos, pTint, pScale, Rich(4, 2), 3.5f, 0.5f * pTime);
        }
    }
}
