using System;
using UnityEngine;
using Code.Core;

namespace Code.Realm.Prototype.UnitFrames
{
    /// <summary>
    /// 原创单位帧装配入口：在 <see cref="CustomUnitRegistry.RegisterClone"/> 克隆出 asset 之后调用，
    /// 把加载好的帧接到该克隆单位上（路径①：反射写原版全局帧列表）。
    ///
    /// 接线步骤（反编译 719 核实）：
    /// 1. 把克隆 asset 的 <c>texture_path_base/main</c> 指向虚拟路径 <c>units/&lt;id&gt;/</c>、<c>units/&lt;id&gt;/main</c>；
    /// 2. 按清单分组写 <c>animation_idle/walk/swim</c> 帧名数组（Sprite.name 是权威取帧键）；
    /// 3. 把全量帧数组反射注入 <c>_cached_sprite_list[mainPath]</c>，容器构造时即命中。
    ///
    /// 反射不可用 / 帧加载失败时不改动原版状态，返回 false，由调用方保留原版代步外形。
    /// 本类只负责接线；具体 PNG 解码 / 容错 / 缓存见 <see cref="UnitFrameLoader"/>。
    /// </summary>
    public static class UnitFrameRegistry
    {
        /// <summary>把单位帧接到克隆 asset；成功返回 true。任何一步失败均回退，不崩。</summary>
        public static bool AttachToClone(ActorAsset pAsset, string pUnitId)
        {
            if (pAsset == null || !UnitFramePathGuard.IsSafeUnitId(pUnitId)) return false;

            if (!UnitFrameLoader.TryLoad(pUnitId, out LoadedUnitFrames loaded)) return false;
            if (!UnitFrameSpriteCache.IsAvailable)
            {
                DSDebug.Warning("[GeneCultivation] 单位帧反射注入不可用，回退原版外形：" + pUnitId);
                return false;
            }

            try
            {
                if (pAsset.texture_asset == null) return false;

                pAsset.texture_asset.texture_path_base = UnitFrameLoader.VirtualBasePath(pUnitId);
                pAsset.texture_asset.texture_path_main = loaded.MainPath;
                // 子级 / 头部件路径清空，避免容器去虚拟路径找头部件字典（首版只做主体帧）。
                pAsset.texture_asset.texture_path_baby = null;
                pAsset.texture_asset.texture_heads = string.Empty;
                pAsset.texture_asset.texture_heads_male = string.Empty;
                pAsset.texture_asset.texture_heads_female = string.Empty;

                pAsset.animation_idle = loaded.Names(UnitFrameAnim.Idle);
                pAsset.animation_walk = loaded.Names(UnitFrameAnim.Walk);
                pAsset.animation_swim = loaded.Names(UnitFrameAnim.Swim);

                if (!UnitFrameSpriteCache.TryInject(loaded.MainPath, loaded.Frames))
                {
                    DSDebug.Warning("[GeneCultivation] 单位帧注入失败，回退原版外形：" + pUnitId);
                    return false;
                }
                return true;
            }
            catch (Exception e)
            {
                Safe.Report("UnitFrameRegistry", e);
                return false;
            }
        }

        /// <summary>清内存缓存与反射注入条目（换世界 / 模组卸载随系统重置调用）。</summary>
        public static void ClearAll()
        {
            UnitFrameLoader.ClearAll();
        }
    }
}
