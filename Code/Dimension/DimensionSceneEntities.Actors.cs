using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace Code.Dimension
{
    internal sealed partial class DimensionSceneEntities
    {
        private void RenderActor(ActorData data, double time, bool selected, bool resumed)
        {
            if (!_views.TryGetValue(data, out View view) || view.Actor.id != data.asset_id ||
                view.Sex != data.sex || view.Profession != data.profession || view.HeadIndex != data.head)
            {
                View next = NewActor(data);
                view?.Remove();
                _views[data] = view = next;
            }
            if (view.Selected != selected)
            {
                view.Selected = selected;
                var tint = selected ? new Color(0.44f, 1f, 0.95f) : Color.white;
                view.Body.color = tint;
                if (view.Head != null) view.Head.color = tint;
            }
            view.Seen = _frame;
            _visible++;
            var asset = view.Actor;
            int direction = view.Motion.Direction;
            if (view.Motion.Sample(data.x, data.y, time, resumed))
            {
                var offset = global::Actor.sprite_offset;
                view.Body.transform.localPosition = new Vector3(view.Motion.X + offset.x, view.Motion.Y + offset.y, 0f);
            }
            if (asset.can_flip && view.Motion.Direction != 0 && direction != view.Motion.Direction)
            {
                float scale = asset.base_stats["scale"];
                view.Body.transform.localScale = new Vector3(view.Motion.Direction < 0 ? -scale : scale, scale, 1);
            }
            Sprite sprite;
            if (view.Special != null)
                sprite = Frame(view.Special, time, view.SpecialRate, data);
            else if (view.Motion.Walking && view.Animation.has_walking && asset.animation_walk_speed > 0)
                sprite = Frame(view.Animation.walking.frames, time, asset.animation_walk_speed, data);
            else
                sprite = Frame(view.Animation.idle.frames, time, asset.animation_idle_speed, data);
            if (sprite == null) throw new InvalidDataException("维度单位缺少原版图像 " + asset.id);
            if (ReferenceEquals(view.Current, sprite)) return;
            view.Body.sprite = view.Current = sprite;
            if (view.Head == null) return;
            var frame = view.Animation.dict_frame_data[sprite.name];
            view.Head.enabled = frame.show_head;
            if (frame.show_head) view.Head.transform.localPosition = frame.pos_head;
        }

        private View NewActor(ActorData data)
        {
            var actor = AssetManager.actor_library.get(data.asset_id);
            if (actor == null || actor.id != data.asset_id)
                throw new InvalidDataException("维度单位未注册 " + data.asset_id);
            var view = new View
            {
                Actor = actor, Sex = data.sex, Profession = data.profession, HeadIndex = data.head
            };
            Sprite head = null;
            if (actor.has_override_sprite)
                LoadSpecial(view, data);
            else
            {
                var textures = actor.texture_asset;
                if (textures == null)
                    throw new InvalidDataException("维度单位缺少原版外观 " + actor.id);
                string path = BodyPath(textures, data);
                view.Animation = ActorAnimationLoader.getAnimationContainer(path, actor);
                if (!view.Animation.has_idle)
                    throw new InvalidDataException($"维度单位 {actor.id} 缺少待机动画 {path}");
                head = HeadSprite(view.Animation, textures, data);
            }
            float scale = actor.base_stats["scale"];
            view.Body = MakeRenderer(_root, actor.id + " " + data.id, new Vector3(scale, scale, 1));
            view.Body.sharedMaterial = LibraryMaterials.instance.mat_world_object;
            if (head != null)
            {
                // 头部顺序仅在本单位内生效，整个人物按脚下位置与其他实体交错遮挡。
                var group = view.Body.gameObject.AddComponent<SortingGroup>();
                group.sortingLayerID = _objectsLayer;
                view.Head = MakeRenderer(view.Body.transform, "Head", Vector3.one);
                view.Head.sortingOrder = 1;
                view.Head.sharedMaterial = view.Body.sharedMaterial;
                view.Head.sprite = head;
            }
            return view;
        }

        private static string BodyPath(ActorTextureSubAsset texture, ActorData data)
        {
            if (!texture.has_advanced_textures) return texture.texture_path_main;
            switch (data.profession)
            {
                case UnitProfession.Nothing: return texture.texture_path_main;
                case UnitProfession.Warrior: return texture.texture_path_warrior;
                case UnitProfession.King: return texture.texture_path_king;
                case UnitProfession.Leader: return texture.texture_path_leader;
                default: return data.sex == ActorSex.Female ? texture.texture_path_base_female : texture.texture_path_base_male;
            }
        }

        private static Sprite HeadSprite(AnimationContainerUnit anim, ActorTextureSubAsset texture, ActorData data)
        {
            if (anim.heads == null || anim.heads.Length == 0) return null;
            bool female = data.sex == ActorSex.Female;
            if (texture.has_advanced_textures && data.profession == UnitProfession.King)
                return ActorAnimationLoader.getHeadSpecial(texture.texture_head_king);
            Sprite[] heads = texture.has_advanced_textures ? (female ? anim.heads_female : anim.heads_male) : anim.heads;
            if (heads == null || heads.Length == 0)
                throw new InvalidDataException("维度单位缺少头部帧 " + data.asset_id);
            int index = data.head == -1 ? AnimationHelper.getSpriteIndex(data.id, heads.Length) : data.head;
            if (index < 0 || index >= heads.Length)
                throw new InvalidDataException($"维度单位 {data.id} 头部索引越界 {index}");
            if (!texture.has_advanced_textures) return heads[index];
            string path = female ? texture.texture_heads_female : texture.texture_heads_male;
            return ActorAnimationLoader.getHead(path, index);
        }

        // 这些单位使用独立预制体或建筑帧，原版委托依赖活动 Actor，不能传入主世界同号单位。
        private static void LoadSpecial(View view, ActorData data)
        {
            var asset = view.Actor;
            if (asset.is_boat)
            {
                view.Special = ActorAnimationLoader.loadAnimationBoat(asset.boat_texture_id).normal.frames;
                view.SpecialRate = asset.animation_swim_speed;
            }
            else if (asset.id == "dragon" || asset.id == "zombie_dragon")
            {
                var dragon = asset.id == "dragon" ? PrefabLibrary.instance.dragonAsset : PrefabLibrary.instance.zombieDragonAsset;
                var fly = dragon.getAsset(DragonState.Fly);
                view.Special = fly.frames;
                view.SpecialRate = 1f / fly.speed;
            }
            else if (asset.id == "living_plants" || asset.id == "living_house")
            {
                data.get("special_sprite_id", out string id, null);
                data.get("special_sprite_index", out int index, 0);
                if (string.IsNullOrEmpty(id)) throw new InvalidDataException("活化单位没有来源建筑 " + data.id);
                var source = AssetManager.buildings.get(id);
                if (source == null || source.id != id) throw new InvalidDataException("来源建筑未注册 " + id);
                source.checkSpritesAreLoaded();
                view.Special = source.building_sprites.animation_data[index].main;
                view.SpecialRate = source.animation_speed;
            }
            else if (asset.has_avatar_prefab)
            {
                var prefab = Resources.Load<GameObject>("actors/" + asset.avatar_prefab);
                var animation = prefab == null ? null : prefab.GetComponent<SpriteAnimation>();
                if (animation == null) throw new InvalidDataException("维度单位缺少动画预制体 " + asset.id);
                view.Special = animation.frames;
                view.SpecialRate = 1f / animation.timeBetweenFrames;
            }
            else throw new InvalidDataException("维度场景无法独立解析单位的自定义绘制委托 " + asset.id);
            if (view.Special == null || view.Special.Length == 0 || float.IsInfinity(view.SpecialRate))
                throw new InvalidDataException("维度单位特殊动画无效 " + asset.id);
        }
    }
}
