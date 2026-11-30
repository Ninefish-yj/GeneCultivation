
using System.Collections.Generic;
using UnityEngine;

namespace Code.Realm.Prototype
{
    public static class CustomUnitRegistry
    {
        private static readonly HashSet<string> _registered = new HashSet<string>();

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

        public static void AttachMainFrames(ActorAsset pAsset, Sprite[] pFrames)
        {
            if (pAsset == null || pAsset.texture_asset == null) return;
            if (pFrames == null || pFrames.Length == 0) return;
            pAsset.texture_asset.dict_mains[pAsset.texture_asset.texture_path_main] = pFrames;
        }

        public static bool IsRegistered(string pId)
        {
            return !string.IsNullOrEmpty(pId) && _registered.Contains(pId);
        }

        public static void ClearAll()
        {
            _registered.Clear();
        }
    }
}
