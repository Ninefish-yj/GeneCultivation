using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>只跟踪这张地图自己的存档实体。坐标和时钟由独立世界驱动，不注册进主图的单位管理器。</summary>
    internal sealed partial class DimensionSceneEntities
    {
        private readonly Transform _root;
        private readonly SavedMap _map;
        private readonly int _objectsLayer = SortingLayer.NameToID("Objects");
        private readonly Dictionary<BaseObjectData, View> _views = new Dictionary<BaseObjectData, View>();
        private readonly List<BaseObjectData> _removed = new List<BaseObjectData>();
        private ulong _frame;
        private int _visible;

        private sealed class View
        {
            internal ulong Seen;
            internal bool Selected;
            internal SpriteRenderer Body, Head;
            internal Sprite Current;
            internal ActorAsset Actor;
            internal BuildingAsset Building;
            internal string BuildingMaterial;
            internal AnimationContainerUnit Animation;
            internal Sprite[] Special;
            internal float SpecialRate;
            internal ActorSex Sex;
            internal UnitProfession Profession;
            internal int HeadIndex, X = int.MinValue, Y;
            internal DimensionActorMotion Motion;

            internal void Place(int x, int y)
            {
                if (X == x && Y == y) return;
                X = x;
                Y = y;
                var offset = global::Actor.sprite_offset;
                float z = Building == null ? 0f : -0.2f + Building.bonus_z;
                Body.transform.localPosition = new Vector3(x + offset.x, y + offset.y, z);
            }

            internal void Remove()
            {
                Body.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(Body.gameObject);
            }
        }

        internal DimensionSceneEntities(Transform root, SavedMap map)
        {
            _root = root ? root : throw new ArgumentNullException(nameof(root));
            _map = map ?? throw new ArgumentNullException(nameof(map));
        }

        internal void Render(double worldTime, long? selected, System.Collections.Generic.List<ActorData> visitors, bool resumed)
        {
            _frame++;
            _visible = 0;
            foreach (BuildingData data in _map.buildings)
                if (data.state != BuildingState.Removed) RenderBuilding(data, worldTime);
            foreach (ActorData data in _map.actors_data)
                if (data.health > 0 && data.transportID <= 0) RenderActor(data, worldTime, data.id == selected, resumed);
            foreach (var visitor in visitors)
                if (visitor.health > 0) RenderActor(visitor, worldTime, visitor.id == selected, resumed);
            if (_visible == _views.Count) return;
            _removed.Clear();
            foreach (var pair in _views)
                if (pair.Value.Seen != _frame) _removed.Add(pair.Key);
            foreach (var data in _removed)
            {
                _views[data].Remove();
                _views.Remove(data);
            }
            _removed.Clear();
        }

        // 原版 p_mapSprite 以轴心按 Y-Z 排序。实体直接挂在世界根节点，不能再乘地形 Grid 的缩放。
        private SpriteRenderer MakeRenderer(Transform parent, string name, Vector3 scale)
        {
            var go = new GameObject(name) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sortingLayerID = _objectsLayer;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return renderer;
        }

        private static Sprite Frame(Sprite[] frames, double time, float rate, BaseObjectData data)
        {
            if (frames == null || frames.Length == 0)
                throw new InvalidDataException("维度实体缺少原版动画帧 " + data.id);
            if (frames.Length == 1 || rate == 0) return frames[0];
            // 先对世界时间和编号取余，避免老存档的大数转成 float 后丢失相邻帧。
            int offset = (int)(data.id % frames.Length);
            return AnimationHelper.getSpriteFromList((float)(time * rate % frames.Length), offset, frames);
        }

        private void RenderBuilding(BuildingData data, double time)
        {
            if (!_views.TryGetValue(data, out View view) || view.Building.id != data.asset_id)
            {
                var asset = AssetManager.buildings.get(data.asset_id);
                if (asset == null || asset.id != data.asset_id)
                    throw new InvalidDataException("维度建筑未注册 " + data.asset_id);
                asset.checkSpritesAreLoaded();
                view?.Remove();
                _views[data] = view = new View
                {
                    Building = asset,
                    Body = MakeRenderer(_root, asset.id + " " + data.id, asset.scale_base)
                };
            }
            view.Seen = _frame;
            _visible++;
            view.Place(data.mainX, data.mainY);
            var b = view.Building;
            bool ruin = data.state == BuildingState.Ruins;
            string material = !ruin && BuildingRendererSettings.wobbly_material_enabled
                ? b.material : BuildingRendererSettings.cur_default_material;
            if (view.BuildingMaterial != material)
            {
                view.Body.sharedMaterial = LibraryMaterials.instance.dict[material];
                view.BuildingMaterial = material;
            }
            Sprite sprite;
            if (b.has_sprite_construction && data.hasFlag("under_construction"))
                sprite = b.building_sprites.construction;
            else
            {
                var animations = b.building_sprites.animation_data;
                int variant = data.frameID == -1 ? 0 : data.frameID;
                if (variant < 0 || variant >= animations.Count)
                    throw new InvalidDataException($"维度建筑 {b.id} 不存在外观 {variant}");
                var anim = animations[variant];
                bool abandoned = b.can_be_abandoned && b.city_building && data.cityID <= 0;
                Sprite[] frames = anim.main;
                if (b.has_special_animation_state)
                {
                    bool hasResources = b.has_resources_grown_to_collect
                        ? data.hasFlag("has_resources") : b.has_resources_to_collect;
                    frames = hasResources ? anim.main : anim.special;
                }
                else if (ruin && b.has_ruins_graphics) frames = anim.ruins;
                else if ((b.spawn_drops && data.hasFlag("stop_spawn_drops")) ||
                         (abandoned && b.has_sprites_main_disabled)) frames = anim.main_disabled;
                sprite = Frame(frames, time, ruin || abandoned ? 0 : b.animation_speed, data);
            }
            if (sprite == null) throw new InvalidDataException("维度建筑缺少原版图像 " + b.id);
            if (view.Current != sprite) view.Body.sprite = view.Current = sprite;
        }
    }
}
