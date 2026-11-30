
using System;
using System.Collections.Generic;
using Code.UI;
using Code.Core;
using Code.Data;
using UnityEngine;
using ai;

namespace Code.Realm
{
    public static partial class RealmMechanics
    {

        private class ElementAvatarRecord
        {
            public long AvatarId;
            public long OwnerId;
            public float SpawnTime;
            public string ElementName;
        }

        private static readonly List<ElementAvatarRecord> _activeAvatars = new List<ElementAvatarRecord>();

        private const float AVATAR_DURATION = 30f;

        private const int MAX_AVATARS_PER_OWNER = 1;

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

                float energyCost = 500f;
                float currentEnergy = CultivationData.GetEnergy(owner);
                if (currentEnergy < energyCost)
                {
                    DSDebug.Verbose($"[GeneCultivation] {owner.getName()} 能量不足，无法召唤基因化身（需要{energyCost}）");
                    return false;
                }
                CultivationData.SetEnergy(owner, currentEnergy - energyCost);

                string elementName = GetOwnerPrimaryElement(owner);

                Actor avatar = SpawnAvatarUnit(owner, elementName);
                if (avatar == null)
                {
                    DSDebug.Verbose($"[GeneCultivation] 基因化身生成失败：{owner.getName()}");
                    return false;
                }

                ApplyAvatarTraits(avatar, tier);

                var record = new ElementAvatarRecord
                {
                    AvatarId = avatar.getID(),
                    OwnerId = owner.getID(),
                    SpawnTime = World.world != null ? (float)World.world.getCurWorldTime() : 0f,
                    ElementName = elementName
                };
                _activeAvatars.Add(record);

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

        private static Actor SpawnAvatarUnit(Actor owner, string elementName)
        {
            if (World.world == null || World.world.units == null) return null;

            try
            {
                float x = owner.current_position.x + UnityEngine.Random.Range(-2f, 2f);
                float y = owner.current_position.y + UnityEngine.Random.Range(-2f, 2f);
                WorldTile tile = World.world.GetTileSimple((int)x, (int)y);
                if (tile == null) return null;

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

        private static void ApplyAvatarTraits(Actor avatar, int ownerTier)
        {
            try
            {
                if (!avatar.hasTrait("strong")) avatar.addTrait("strong", false);
                if (!avatar.hasTrait("fast")) avatar.addTrait("fast", false);
                if (!avatar.hasTrait("immortal")) avatar.addTrait("immortal", false);
                if (!avatar.hasTrait("blessed")) avatar.addTrait("blessed", false);

                if (ownerTier >= 12)
                {
                    if (!avatar.hasTrait("genius")) try { avatar.addTrait("genius", false); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplyAvatarTraits 异常: " + dsEx.Message); }
                }

                CultivationData.SetCooldown(avatar, "element_avatar", 1);
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 化身特质添加失败: {e.Message}");
            }
        }

        private static string GetOwnerPrimaryElement(Actor owner)
        {
            try
            {
                var elements = CultivationData.GetUnlockedElements(owner);
                if (elements != null && elements.Count > 0)
                {
                    string lastElem = elements[elements.Count - 1];
                    var elemDef = ElementDef.GetById(lastElem);
                    if (elemDef != null) return elemDef.NameZh;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] GetOwnerPrimaryElement 异常: " + dsEx.Message); }
            return UILocalization.Get("graph_attr_energy");
        }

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
                    if (currentTime - record.SpawnTime >= AVATAR_DURATION)
                    {
                        Actor avatar = SystemManagerExtensions.FindActorById(record.AvatarId);
                        if (avatar != null && avatar.isAlive())
                        {
                            try
                            {
                                RemoveAvatarUnit(avatar);
                            }
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] CleanupExpiredAvatars 异常: " + dsEx.Message); }
                        }
                        toRemove.Add(record);
                    }
                }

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

        private static void RemoveAvatarUnit(Actor avatar)
        {
            try
            {
                var units = World.world.units;
                var removeMethod = units.GetType().GetMethod("removeUnit",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (removeMethod != null)
                {
                    removeMethod.Invoke(units, new object[] { avatar });
                    return;
                }

                avatar.getHit(99999f, false, AttackType.Other, null, false, false, true);
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 化身单位移除失败: {e.Message}");
            }
        }

    }
}
