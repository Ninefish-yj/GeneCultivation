// ============================================================
// 临时变身（Prototype 层）
// 单一职责：把单位 asset 短暂换成指定原版单位，到期还原原 asset。
// 与永久进化（ZergEvolution）区分：这里留存变身前原 asset，结束后还原；
// 弱引用留存，单位回收后表项自动释放，不写任何模组修炼数据。
// ============================================================

using System;
using System.Runtime.CompilerServices;

namespace Code.Realm.Prototype
{
    public static class TemporaryMorph
    {
        // 单位 → 变身前原 asset；弱引用，单位销毁后表项自动释放
        private static ConditionalWeakTable<Actor, ActorAsset> _original =
            new ConditionalWeakTable<Actor, ActorAsset>();

        /// <summary>是否正处于本模组触发的变身中。</summary>
        public static bool IsMorphed(Actor pActor)
        {
            return pActor != null && _original.TryGetValue(pActor, out _);
        }

        /// <summary>
        /// 变身到指定原版单位 asset。已在变身中则先还原再换，避免原 asset 被覆盖丢失。
        /// 单位无效 / asset 不存在 / 已是目标形态时返回 false，不改单位。
        /// </summary>
        public static bool Morph(Actor pActor, string pAssetId)
        {
            if (pActor == null || !pActor.isAlive()) return false;
            ActorAsset target = Resolve(pAssetId);
            if (target == null) return false;
            if (pActor.asset != null && pActor.asset.id == target.id) return false;

            if (_original.TryGetValue(pActor, out var prev))
            {
                ApplyAsset(pActor, prev);   // 先还原上一形态对应的原种族
                _original.Remove(pActor);
            }

            _original.Add(pActor, pActor.asset);
            ApplyAsset(pActor, target);
            return true;
        }

        /// <summary>还原到变身前原 asset；无留存记录则空操作。</summary>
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

        // 复刻 ZergEvolution 换种族后的图形 / 体型 / 飞行 / 阴影同步口径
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

        /// <summary>世界切换 / 卸载清空留存表；单位随世界销毁，无需逐个还原。</summary>
        public static void ClearAll()
        {
            _original = new ConditionalWeakTable<Actor, ActorAsset>();
        }
    }
}
