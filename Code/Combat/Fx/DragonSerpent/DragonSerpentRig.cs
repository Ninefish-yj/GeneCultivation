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

        public DragonSerpentRig(int segments)
        {
            Body = new CombatFxParticle[segments - 1];
            Mane = new CombatFxParticle[3];
        }
    }
}
