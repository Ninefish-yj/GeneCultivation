using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>维度空间图标的四个运行状态（与阶段 3×4 组合成 12 张通用图标）。</summary>
    public enum DimensionSpaceVisualState
    {
        Stable = 0,
        Unstable = 1,
        Threat = 2,
        HeirlessRuin = 3
    }

    /// <summary>
    /// 维度空间通用图标库（纯数据，无 UnityEngine 依赖）：
    /// 维度空间不再按超能 entryId 一一配图，而是按「阶段（雏形/投影/固化）× 状态（稳定/不稳/裂隙或入侵/无主遗迹）」共享 12 张通用图。
    /// 唯一路径 ui/dimension_icons/&lt;iconName&gt;；没有回退链、不回退超能图标目录、不回退旧蓝晶体、不对空返回占位。
    /// 图标缺失/名称未登记由 DimensionIconCache 显式报错抛异常。
    /// </summary>
    public static class DimensionIconDb
    {
        public const string RelDir = "ui/dimension_icons/";

        private static readonly string[] StageCodes = { "embryo", "projection", "solidified" };
        private static readonly string[] StateCodes = { "stable", "unstable", "threat", "ruin" };
        private static readonly string[] Names = BuildNames();
        private static readonly HashSet<string> NameSet = new HashSet<string>(Names, StringComparer.Ordinal);

        private static string[] BuildNames()
        {
            var names = new string[StageCodes.Length * StateCodes.Length];
            int n = 0;
            for (int i = 0; i < StageCodes.Length; i++)
                for (int j = 0; j < StateCodes.Length; j++)
                    names[n++] = "dim_" + StageCodes[i] + "_" + StateCodes[j];
            return names;
        }

        public static IReadOnlyList<string> AllIds { get { return Names; } }
        public static IReadOnlyList<string> AllNames { get { return Names; } }
        public static int Count { get { return Names.Length; } }

        public static bool Has(string pIconName)
        {
            return !string.IsNullOrEmpty(pIconName) && NameSet.Contains(pIconName);
        }

        /// <summary>某张通用图标的相对路径（不含扩展名）；未登记名称返回空串。</summary>
        public static string GetPathByName(string pIconName)
        {
            return Has(pIconName) ? RelDir + pIconName : string.Empty;
        }

        /// <summary>阶段 + 状态 → 唯一通用图标名；阶段非法直接抛错（不降级到雏形/稳定）。</summary>
        public static string ResolveIconName(DimensionSpaceStage pStage, DimensionSpaceVisualState pState)
        {
            string stage;
            switch (pStage)
            {
                case DimensionSpaceStage.Embryo: stage = "embryo"; break;
                case DimensionSpaceStage.Projection: stage = "projection"; break;
                case DimensionSpaceStage.Solidified: stage = "solidified"; break;
                default: throw new ArgumentOutOfRangeException(nameof(pStage), "维度空间阶段非法: " + pStage);
            }
            string state;
            switch (pState)
            {
                case DimensionSpaceVisualState.Stable: state = "stable"; break;
                case DimensionSpaceVisualState.Unstable: state = "unstable"; break;
                case DimensionSpaceVisualState.Threat: state = "threat"; break;
                case DimensionSpaceVisualState.HeirlessRuin: state = "ruin"; break;
                default: throw new ArgumentOutOfRangeException(nameof(pState), "维度空间状态非法: " + pState);
            }
            string name = "dim_" + stage + "_" + state;
            if (!Has(name)) throw new InvalidOperationException("维度空间通用图标未登记: " + name);
            return name;
        }

        /// <summary>按空间当前字段解析唯一图标名（无主遗迹 &gt; 裂隙/入侵 &gt; 不稳 &gt; 稳定）。</summary>
        public static string ResolveIconName(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) throw new ArgumentNullException(nameof(pSpace));
            return ResolveIconName(pSpace.StageEnum, ResolveVisualState(pSpace));
        }

        public static DimensionSpaceVisualState ResolveVisualState(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) throw new ArgumentNullException(nameof(pSpace));
            if (pSpace.IsHeirlessRuin) return DimensionSpaceVisualState.HeirlessRuin;
            int pending = pSpace.PendingEventType;
            if (pending == (int)DimensionPendingEvent.SpaceRift || pending == (int)DimensionPendingEvent.VoidInvasion ||
                pSpace.Passages.Active.Exists(trip => trip.IsRaid))
                return DimensionSpaceVisualState.Threat;
            if (!pSpace.Stable || pSpace.UnstableYears > 0) return DimensionSpaceVisualState.Unstable;
            return DimensionSpaceVisualState.Stable;
        }

        public static string GetPath(UnitDimensionSpace pSpace)
        {
            return GetPathByName(ResolveIconName(pSpace));
        }

        public static string GetPath(DimensionSpaceStage pStage, DimensionSpaceVisualState pState)
        {
            return GetPathByName(ResolveIconName(pStage, pState));
        }
    }
}
