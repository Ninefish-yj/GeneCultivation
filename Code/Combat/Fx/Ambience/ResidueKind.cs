// ============================================================
// 文件: Code/Combat/Fx/Ambience/ResidueKind.cs
// 归属: CombatFx（大招残留余韵）
// 职责: 大招结束后留在场上的残留类型枚举。
// ============================================================
namespace Code.Combat.Fx
{
    /// <summary>残留余韵类型。</summary>
    public enum ResidueKind
    {
        /// <summary>焦土：地面焦黑蔓延（地形染色，待 Tile 染色 API 核实）。</summary>
        ScorchedEarth,

        /// <summary>霜域：霜面蔓延 + 悬浮冰晶（地形染色 + 粒子，待核实）。</summary>
        FrostField,

        /// <summary>法阵残影：地面法环缓慢淡出。</summary>
        SigilEcho,

        /// <summary>余烬飘落：空中碎屑缓慢下落，长寿命低透明。</summary>
        EmbersFalling,
    }
}
