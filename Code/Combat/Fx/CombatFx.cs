// ============================================================
// 特效统一入口·核心（v0.28.67）
// 目的：终结"特效调用散落在 10+ 文件、改一处漏三处"的结构问题。
// 新代码只允许调用本门面；旧代码逐步改为转发。
// 具体演出按"一个文件一个特效族"放在 Effects/ 下（partial 分部）：
//   FormEffect / TerrainEffect / BeamEffect / SealEffect / SigilEffect / ParticleEffect
// 调用方仍只写 CombatFx.xxx，不直接依赖各分部。
// ============================================================

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        /// <summary>能力职能（v0.28.68）：决定"这套特效该不该出现"</summary>
        public enum Role { Attack, Heal, Buff, Shield, Summon, Domain, Mobility }

        /// <summary>场域/纹路解锁阶位：6 阶"场域者"起才有场地类表现</summary>
        public const int DomainUnlockTier = 6;
    }
}
