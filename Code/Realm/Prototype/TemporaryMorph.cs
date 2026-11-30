
using System;
using System.Runtime.CompilerServices;

namespace Code.Realm.Prototype
{
    public static class TemporaryMorph
    {
        private static ConditionalWeakTable<Actor, ActorAsset> _original =
            new ConditionalWeakTable<Actor, ActorAsset>();

        public static bool IsMorphed(Actor pActor)
        {
            return pActor != null && _original.TryGetValue(pActor, out _);
        }

        public static bool Morph(Actor pActor, string pAssetId)
        {
            if (pActor == null || !pActor.isAlive()) return false;
            ActorAsset target = Resolve(pAssetId);
            if (target == null) return false;
            if (pActor.asset != null && pActor.asset.id == target.id) return false;

            if (_original.TryGetValue(pActor, out var prev))
            {
                ApplyAsset(pActor, prev);
                _original.Remove(pActor);
            }

            _original.Add(pActor, pActor.asset);
            ApplyAsset(pActor, target);
            return true;
        }

        public static void Revert(Actor pActor)
        {
            if (pActor == null) return;
            if (_original.TryGetValue(pActor, out var original))
            {
                ApplyAsset(pActor, original);
                _original.Remove(pActor);
            }
        }

        private static ActorAsset Resolve(string pAssetId)
        {
            if (string.IsNullOrEmpty(pAssetId)) return null;
            try { return AssetManager.actor_library.get(pAssetId); }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[Morph] 解析单位失败 " + pAssetId + ": " + e.Message); return null; }
        }

        private static void ApplyAsset(Actor pActor, ActorAsset pAsset)
        {
            pActor.setAsset(pAsset);
            Try(() => pActor.setStatsDirty());
            Try(() => pActor.clearSprites());
            Try(() => pActor.clearGraphicsFully());
            Try(() =>
            {
                float baseScale = pAsset.base_stats["scale"];
                pActor.setActorScale(baseScale * 0.6f);
                if (pAsset.finish_scale_on_creation) pActor.setActorScale(baseScale);
            });
            Try(() => pActor.setFlying(pAsset.flying));
            Try(() => pActor.setShowShadow(pAsset.shadow));
            Try(() => pActor.updatePos());
        }

        private static void Try(Action pAction)
        {
            try { pAction(); }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[Morph] 同步图形: " + e.Message); }
        }

        public static void ClearAll()
        {
            _original = new ConditionalWeakTable<Actor, ActorAsset>();
        }
    }
}
