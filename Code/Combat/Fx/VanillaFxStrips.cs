// ============================================================
// 文件: VanillaFxStrips.cs
// 职责: 懒加载原版像素条带（爆炸/火花/斩击/闪电/烟/血），失败返回 null。
// 说明: 原版贴图由游戏自带资源提供，模组不复制素材；路径按常见目录做了多级回退。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal enum VanillaFxKind
    {
        None,
        FireBurst,
        Spark,
        SlashSword,
        SlashClaw,
        Lightning,
        Smoke,
        ShieldHit,
        Blood
    }

    internal static class VanillaFxStrips
    {
        private static readonly Dictionary<VanillaFxKind, Sprite[]> Cache =
            new Dictionary<VanillaFxKind, Sprite[]>();
        private static readonly HashSet<VanillaFxKind> Tried = new HashSet<VanillaFxKind>();

        private static readonly string[] FireBurstPaths =
        {
            "effects/fx_firebomb_explosion",
            "effects/explosions/fx_firebomb_explosion",
            "effects/fx_fireball_explosion",
            "effects/fx_explosion",
            "effects/explosion",
            "fx_firebomb_explosion"
        };

        private static readonly string[] SparkPaths =
        {
            "effects/fx_spark_2",
            "effects/fx_spark_0",
            "effects/fx_sparkle",
            "effects/fx_spark",
            "fx_spark_2"
        };

        private static readonly string[] SwordPaths =
        {
            "effects/slashes/slash_sword",
            "effects/slash_sword",
            "slash_sword"
        };

        private static readonly string[] ClawPaths =
        {
            "effects/slashes/slash_claws",
            "effects/slash_claws",
            "slash_claws"
        };

        private static readonly string[] LightningPaths =
        {
            "effects/lightning/lightning_medium",
            "effects/lightning_medium",
            "lightning_medium"
        };

        private static readonly string[] SmokePaths =
        {
            "effects/fx_worm_smoke",
            "effects/fx_smoke",
            "effects/smoke",
            "fx_worm_smoke"
        };

        private static readonly string[] ShieldPaths =
        {
            "effects/fx_shield_hit_t",
            "effects/shield/fx_shield_hit_t",
            "fx_shield_hit_t"
        };

        private static readonly string[] BloodPaths =
        {
            "effects/drops/drop_blood",
            "effects/drop_blood",
            "drop_blood"
        };

        /// <summary>取原版条带帧；首次失败后不再重试，避免每帧刷日志。</summary>
        internal static Sprite[] Get(VanillaFxKind pKind)
        {
            if (pKind == VanillaFxKind.None) return null;
            if (Cache.TryGetValue(pKind, out Sprite[] cached)) return cached;
            if (Tried.Contains(pKind)) return null;
            Tried.Add(pKind);
            string[] paths = Paths(pKind);
            for (int i = 0; i < paths.Length; i++)
            {
                try
                {
                    Sprite[] frames = SpriteTextureLoader.getSpriteList(paths[i]);
                    if (frames != null && frames.Length > 0)
                    {
                        Cache[pKind] = frames;
                        Code.Core.DSDebug.Verbose(
                            "[VanillaFx] " + pKind + " loaded frames=" + frames.Length + " path=" + paths[i]);
                        return frames;
                    }
                }
                catch (Exception e)
                {
                    Code.Core.DSDebug.Verbose("[VanillaFx] " + paths[i] + " -> " + e.Message);
                }
            }
            Cache[pKind] = null;
            Code.Core.DSDebug.Verbose("[VanillaFx] " + pKind + " missing, tried " + paths.Length + " paths");
            return null;
        }

        private static string[] Paths(VanillaFxKind pKind)
        {
            switch (pKind)
            {
                case VanillaFxKind.FireBurst: return FireBurstPaths;
                case VanillaFxKind.Spark: return SparkPaths;
                case VanillaFxKind.SlashSword: return SwordPaths;
                case VanillaFxKind.SlashClaw: return ClawPaths;
                case VanillaFxKind.Lightning: return LightningPaths;
                case VanillaFxKind.Smoke: return SmokePaths;
                case VanillaFxKind.ShieldHit: return ShieldPaths;
                case VanillaFxKind.Blood: return BloodPaths;
                default: return FireBurstPaths;
            }
        }
    }
}
