// ============================================================
// 自定义单位注册（Prototype 层 · L2 骨架）
// 单一职责：以原版单位为基底克隆新单位资产并注册进 actor_library，
//       外部帧 Sprite[] 注入贴图字典，跳过 Resources 图集加载。
// 说明：本轮只搭注册与注入链路；图集切格规格（帧宽高/行列/PPU/pivot）
//       待原版图集量取后补帧，当前可先空壳注册、由 SummonEngine 按 id 引用。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Realm.Prototype
{
    public static class CustomUnitRegistry
    {
        private static readonly HashSet<string> _registered = new HashSet<string>();

        /// <summary>
        /// 以原版单位为基底克隆一个自定义单位并注册。已存在则直接返回库内实例。
        /// 贴图子资产独立克隆，避免与基底共享 dict_mains 污染原版单位。
        /// </summary>
        /// <param name="pNewId">新单位 asset id。</param>
        /// <param name="pFromId">作为基底的原版单位 asset id。</param>
        public static ActorAsset RegisterClone(string pNewId, string pFromId)
        {
            if (string.IsNullOrEmpty(pNewId)) return null;
            try
            {
                if (AssetManager.actor_library.has(pNewId))
                    return AssetManager.actor_library.get(pNewId);

                ActorAsset from = AssetManager.actor_library.get(pFromId);
                if (from == null || from.texture_asset == null) return null;

                ActorAsset clone = AssetManager.actor_library.clone(pNewId, pFromId);
                // 独立贴图子资产：基底与新单位的运行时帧字典互不影响
                clone.texture_asset = (ActorTextureSubAsset)from.texture_asset.Clone();
                _registered.Add(pNewId);
                return clone;
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[CustomUnit] 注册单位失败 " + pNewId + " <= " + pFromId + ": " + e.Message);
                return null;
            }
        }

        /// <summary>
        /// 把外部主帧 Sprite[] 挂到该单位主贴图路径的 dict_mains；
        /// 命中缓存键后 preloadSpritePath 会跳过 Resources 图集加载。
        /// </summary>
        public static void AttachMainFrames(ActorAsset pAsset, Sprite[] pFrames)
        {
            if (pAsset == null || pAsset.texture_asset == null) return;
            if (pFrames == null || pFrames.Length == 0) return;
            pAsset.texture_asset.dict_mains[pAsset.texture_asset.texture_path_main] = pFrames;
        }

        /// <summary>已由本模组注册的自定义单位 id。</summary>
        public static bool IsRegistered(string pId)
        {
            return !string.IsNullOrEmpty(pId) && _registered.Contains(pId);
        }

        /// <summary>世界切换清空注册表（单位随世界销毁，静态表项一并释放）。</summary>
        public static void ClearAll()
        {
            _registered.Clear();
        }
    }
}
