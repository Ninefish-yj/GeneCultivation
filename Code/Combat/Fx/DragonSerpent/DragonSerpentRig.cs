namespace Code.Combat.Fx
{
    /// <summary>
    /// 光龙渲染 rig：仅持有粒子句柄。创建粒子、布局、着色、释放均由
    /// <see cref="DragonSerpentFx"/> 渲染方法在本 rig 上操作。
    /// </summary>
    internal sealed class DragonSerpentRig
    {
        public readonly CombatFxParticle[] Body;
        public CombatFxParticle Head;
        public readonly CombatFxParticle[] Mane;

        // 与粒子句柄一一对应的代际快照：句柄被池化回收复用后，旧快照与新代际不符，
        // 渲染侧据此放弃对该旧引用的写操作，防止串到复用后的新特效。
        public readonly int[] BodyGen;
        public int HeadGen;
        public readonly int[] ManeGen;

        public DragonSerpentRig(int segments)
        {
            Body = new CombatFxParticle[segments - 1];
            Mane = new CombatFxParticle[3];
            BodyGen = new int[segments - 1];
            ManeGen = new int[3];
        }
    }
}
