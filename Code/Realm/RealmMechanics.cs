// ============================================================

using System;
using System.Collections.Generic;
using Code.UI;
using Code.Core;
using Code.Data;
using UnityEngine;
using ai;

namespace Code.Realm
{
    /// <summary>
    /// 境界独特机制管理器
    /// 提供11阶基因化身召唤和13阶神眷等交互型机制
    /// </summary>
    public static partial class RealmMechanics
    {
        // ============================================================
        //  基因化身系统（11阶 登神级）
        // ============================================================

        /// <summary>基因化身数据记录</summary>
        private class ElementAvatarRecord
        {
            public long AvatarId;       // 化身单位ID
            public long OwnerId;        // 召唤者ID
            public float SpawnTime;     // 召唤时的世界时间（秒）
            public string ElementName;  // 化身基因名称
        }

        /// <summary>活跃的基因化身列表（用于回收追踪）</summary>
        private static readonly List<ElementAvatarRecord> _activeAvatars = new List<ElementAvatarRecord>();

        /// <summary>基因化身持续时间（游戏秒，30秒=0.5年）</summary>
        private const float AVATAR_DURATION = 30f;

        /// <summary>每个登神级同时最多存在的化身数量</summary>
        private const int MAX_AVATARS_PER_OWNER = 1;

        /// <summary>
        /// 11阶登神级：召唤基因化身独立作战
        /// 在召唤者位置生成一个强力单位，添加strong/immortal等特质，持续30秒后自动回收。
        /// 注意：使用反射调用原版单位生成API，失败时静默处理。
        /// </summary>
        public static bool SummonElementAvatar(Actor owner)
        {
            if (owner == null || !owner.isAlive()) return false;
            int tier = CultivationData.GetRealmTier(owner);
            if (tier < 11)
            {
                DSDebug.Warning($"[GeneCultivation] 基因化身召唤失败：{owner.getName()} 境界不足（需要11阶）");
                return false;
            }

            try
            {
                // 检查该召唤者是否已有活跃化身（限制同时存在数量）
                int ownerAvatarCount = 0;
                foreach (var rec in _activeAvatars)
                {
                    if (rec.OwnerId == owner.getID()) ownerAvatarCount++;
                }
                if (ownerAvatarCount >= MAX_AVATARS_PER_OWNER)
                {
                    DSDebug.Verbose($"[GeneCultivation] {owner.getName()} 已存在基因化身，无法重复召唤");
                    return false;
                }

                // 检查能量消耗
                float energyCost = 500f;
                float currentEnergy = CultivationData.GetEnergy(owner);
                if (currentEnergy < energyCost)
                {
                    DSDebug.Verbose($"[GeneCultivation] {owner.getName()} 能量不足，无法召唤基因化身（需要{energyCost}）");
                    return false;
                }
                CultivationData.SetEnergy(owner, currentEnergy - energyCost);

                // 获取召唤者的主要基因（用于化身命名）
                string elementName = GetOwnerPrimaryElement(owner);

                // 在召唤者附近生成化身单位
                Actor avatar = SpawnAvatarUnit(owner, elementName);
                if (avatar == null)
                {
                    DSDebug.Verbose($"[GeneCultivation] 基因化身生成失败：{owner.getName()}");
                    return false;
                }

                // 给化身添加强力特质
                ApplyAvatarTraits(avatar, tier);

                // 记录化身数据用于回收
                var record = new ElementAvatarRecord
                {
                    AvatarId = avatar.getID(),
                    OwnerId = owner.getID(),
                    SpawnTime = World.world != null ? (float)World.world.getCurWorldTime() : 0f,
                    ElementName = elementName
                };
                _activeAvatars.Add(record);

                // 通知
                DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("realm_element_manifest"), Code.Realm.TitleSuffixManager.GetBaseName(owner), elementName));
                DSDebug.Verbose($"[GeneCultivation] {owner.getName()} 召唤基因化身【{elementName}】成功，化身ID={avatar.getID()}");
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 基因化身召唤异常: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// 生成化身单位（使用反射调用原版API）
        /// 优先使用createNewUnit，失败则尝试spawnActor等备选方法
        /// </summary>
        private static Actor SpawnAvatarUnit(Actor owner, string elementName)
        {
            if (World.world == null || World.world.units == null) return null;

            try
            {
                float x = owner.current_position.x + UnityEngine.Random.Range(-2f, 2f);
                float y = owner.current_position.y + UnityEngine.Random.Range(-2f, 2f);
                WorldTile tile = World.world.GetTileSimple((int)x, (int)y);
                if (tile == null) return null;

                // 正确API：units.createNewUnit(unitAssetId, tile)
                string raceId = owner.asset != null ? owner.asset.id : "human";
                Actor result = World.world.units.createNewUnit(raceId, tile);
                if (result != null) return result;

                DSDebug.Warning("[GeneCultivation] 基因化身生成：createNewUnit返回null");
                return null;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 基因化身生成异常: {e.Message}");
                return null;
            }
        }

        /// <summary>给化身单位添加强力特质（基于召唤者境界）</summary>
        private static void ApplyAvatarTraits(Actor avatar, int ownerTier)
        {
            try
            {
                // 基础强力特质
                if (!avatar.hasTrait("strong")) avatar.addTrait("strong", false);
                if (!avatar.hasTrait("fast")) avatar.addTrait("fast", false);
                if (!avatar.hasTrait("immortal")) avatar.addTrait("immortal", false);
                if (!avatar.hasTrait("blessed")) avatar.addTrait("blessed", false);

                // 高境界化身额外特质
                if (ownerTier >= 12)
                {
                    if (!avatar.hasTrait("genius")) try { avatar.addTrait("genius", false); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplyAvatarTraits 异常: " + dsEx.Message); }
                }

                // 标记化身为临时单位（用于识别和回收）
                CultivationData.SetCooldown(avatar, "element_avatar", 1);
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 化身特质添加失败: {e.Message}");
            }
        }

        /// <summary>获取召唤者的主要基因名称（用于化身命名）</summary>
        private static string GetOwnerPrimaryElement(Actor owner)
        {
            try
            {
                var elements = CultivationData.GetUnlockedElements(owner);
                if (elements != null && elements.Count > 0)
                {
                    // 取最后解锁的基因作为主要基因
                    string lastElem = elements[elements.Count - 1];
                    var elemDef = ElementDef.GetById(lastElem);
                    if (elemDef != null) return elemDef.NameZh;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] GetOwnerPrimaryElement 异常: " + dsEx.Message); }
            return UILocalization.Get("graph_attr_energy");
        }

        /// <summary>
        /// 年度回收过期的基因化身（由RealmAbilities.OnAnnualTick或AnnualTickManager调用）
        /// 检查每个活跃化身是否超过持续时间，超过则移除单位并清理记录
        /// </summary>
        public static void CleanupExpiredAvatars()
        {
            if (_activeAvatars.Count == 0) return;
            if (World.world == null) return;

            try
            {
                float currentTime = (float)World.world.getCurWorldTime();
                var toRemove = new List<ElementAvatarRecord>();

                foreach (var record in _activeAvatars)
                {
                    // 超过持续时间则回收
                    if (currentTime - record.SpawnTime >= AVATAR_DURATION)
                    {
                        // 查找并移除化身单位
                        Actor avatar = SystemManagerExtensions.FindActorById(record.AvatarId);
                        if (avatar != null && avatar.isAlive())
                        {
                            try
                            {
                                // 移除化身（使用反射调用removeUnit或直接kill）
                                RemoveAvatarUnit(avatar);
                            }
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] CleanupExpiredAvatars 异常: " + dsEx.Message); }
                        }
                        toRemove.Add(record);
                    }
                }

                // 清理记录
                foreach (var rec in toRemove)
                {
                    _activeAvatars.Remove(rec);
                }

                if (toRemove.Count > 0)
                {
                    DSDebug.Verbose($"[GeneCultivation] 基因化身回收：{toRemove.Count}个化身已到期回收");
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 基因化身回收异常: {e.Message}");
            }
        }

        /// <summary>移除化身单位（使用反射调用原版API，失败则kill）</summary>
        private static void RemoveAvatarUnit(Actor avatar)
        {
            try
            {
                // 方法1：尝试 units.removeUnit
                var units = World.world.units;
                var removeMethod = units.GetType().GetMethod("removeUnit",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (removeMethod != null)
                {
                    removeMethod.Invoke(units, new object[] { avatar });
                    return;
                }

                // 方法2：直接kill单位
                avatar.getHit(99999f, false, AttackType.Other, null, false, false, true);
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 化身单位移除失败: {e.Message}");
            }
        }

    }
}
