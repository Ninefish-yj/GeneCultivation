// ============================================================
// 文件: CombatDamageNumbers.cs
// 职责: 战斗伤害飘字（纯表现层）
// 说明: 普通白色、暴击红色、境界压制金色、治疗绿色；
//       高倍速自动关闭，单角色 0.25 秒内合并，避免刷屏。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatDamageNumbers
    {
        private enum Kind
        {
            Normal,
            Crit,
            Suppress,   // 真伤/境界压制
            Heal
        }

        private sealed class Item
        {
            public Vector2 Pos;
            public float Age;
            public float Life;
            public float Amount;
            public Kind Kind;
            public int Tier;
            public float Sway;
            public long ActorId;
            public string Text;   // 缓存显示文本，避免 OnGUI 每帧字符串拼接
        }

        private const int MaxItems = 40;
        private const float DefaultLife = 0.95f;
        private const float MergeWindow = 0.25f;

        private static readonly List<Item> _items = new List<Item>(MaxItems);
        private static readonly Dictionary<long, Item> _byActor = new Dictionary<long, Item>();

        private static GUIStyle _normal;
        private static GUIStyle _crit;
        private static GUIStyle _suppress;
        private static GUIStyle _heal;

        /// <summary>注册一次伤害/治疗飘字（纯视觉，不参与结算）</summary>
        public static void Show(Actor target, float amount, bool crit, int tier, bool heal)
        {
            if (target == null || amount < 0.5f) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;

            long id;
            try { id = target.getID(); } catch { return; }

            Kind kind = heal ? Kind.Heal : (crit ? Kind.Crit : (tier >= 10 ? Kind.Suppress : Kind.Normal));

            Item existing;
            if (_byActor.TryGetValue(id, out existing) && existing != null && existing.Age < MergeWindow)
            {
                // 短时间连续命中合并为一个数字，打击感更干净
                existing.Amount += amount;
                existing.Age = 0f;
                existing.Life = DefaultLife;
                existing.Kind = Priority(kind) > Priority(existing.Kind) ? kind : existing.Kind;
                existing.Tier = Mathf.Max(existing.Tier, tier);
                existing.Pos = SafePos(target, existing.Pos);
                RefreshText(existing);
                return;
            }

            Vector2 pos = SafePos(target, target.current_position);
            if (!CombatFxCore.OnScreen(pos, 0.4f)) return;

            if (_items.Count >= MaxItems)
            {
                Item oldest = _items[0];
                _items.RemoveAt(0);
                if (oldest != null && _byActor.TryGetValue(oldest.ActorId, out Item mapped) && mapped == oldest)
                    _byActor.Remove(oldest.ActorId);
            }

            var item = new Item
            {
                Pos = pos,
                Age = 0f,
                Life = DefaultLife,
                Amount = amount,
                Kind = kind,
                Tier = tier,
                Sway = Random.Range(-0.18f, 0.18f),
                ActorId = id
            };
            RefreshText(item);
            _items.Add(item);
            _byActor[id] = item;
        }

        /// <summary>按类型与数值生成显示文本并缓存（命中/合并时调用，OnGUI 不再拼接字符串）</summary>
        private static void RefreshText(Item it)
        {
            int rounded = Mathf.RoundToInt(it.Amount);
            switch (it.Kind)
            {
                case Kind.Crit: it.Text = rounded + "!"; break;
                case Kind.Heal: it.Text = "+" + rounded; break;
                default: it.Text = rounded.ToString(); break;
            }
        }

        private static int Priority(Kind kind)
        {
            switch (kind)
            {
                case Kind.Crit: return 4;
                case Kind.Suppress: return 3;
                case Kind.Heal: return 2;
                default: return 1;
            }
        }

        private static Vector2 SafePos(Actor target, Vector2 fallback)
        {
            try
            {
                return target.current_position + target.move_jump_offset + new Vector2(0f, FxAnchors.BodyCenterOffset);
            }
            catch
            {
                return fallback;
            }
        }

        /// <summary>每帧推进（由 CombatFxFramePatch 调用）</summary>
        public static void Tick(float dt)
        {
            if (_items.Count == 0) return;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                Item it = _items[i];
                it.Age += dt;
                if (it.Age >= it.Life)
                {
                    _items.RemoveAt(i);
                    if (_byActor.TryGetValue(it.ActorId, out Item mapped) && mapped == it)
                        _byActor.Remove(it.ActorId);
                }
            }
        }

        /// <summary>IMGUI 绘制（由 UiOverlayDriver 调用）</summary>
        public static void OnGUI()
        {
            if (_items.Count == 0) return;
            Camera cam = Camera.main;
            if (cam == null) return;

            if (_normal == null)
            {
                _normal = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _crit = new GUIStyle(_normal);
                _suppress = new GUIStyle(_normal);
                _heal = new GUIStyle(_normal);
            }

            Color old = GUI.color;
            for (int i = 0; i < _items.Count; i++)
            {
                Item it = _items[i];
                float t = it.Age / it.Life;
                float alpha = t > 0.75f ? (1f - t) / 0.25f : 1f;
                // 上飘 + 轻微横向摆动
                float lift = 0.9f * t;
                Vector2 world = it.Pos + new Vector2(it.Sway * t, lift);
                Vector3 sp = cam.WorldToScreenPoint(new Vector3(world.x, world.y, 0f));
                if (sp.z < 0f) continue;

                GUIStyle style;
                Color color;
                string text = it.Text;
                switch (it.Kind)
                {
                    case Kind.Crit:
                        style = _crit;
                        style.fontSize = 18;
                        color = new Color(1f, 0.28f, 0.22f, alpha);
                        break;
                    case Kind.Suppress:
                        style = _suppress;
                        style.fontSize = 16;
                        color = new Color(1f, 0.84f, 0.32f, alpha);
                        break;
                    case Kind.Heal:
                        style = _heal;
                        style.fontSize = 14;
                        color = new Color(0.42f, 0.95f, 0.55f, alpha);
                        break;
                    default:
                        style = _normal;
                        style.fontSize = 13 + Mathf.Clamp(it.Tier / 5, 0, 2);
                        color = new Color(1f, 1f, 1f, alpha);
                        break;
                }

                float x = sp.x;
                float y = Screen.height - sp.y - 18f;
                var rect = new Rect(x - 70f, y, 140f, 26f);

                GUI.color = new Color(0f, 0f, 0f, alpha * 0.75f);
                GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), text, style);
                GUI.color = color;
                GUI.Label(rect, text, style);
            }
            GUI.color = old;
        }

        /// <summary>移除指定单位的飘字（单位死亡/离场时调用，避免数字滞留在尸体位置）</summary>
        public static void RemoveActor(long id)
        {
            if (id <= 0 || _items.Count == 0) return;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                Item it = _items[i];
                if (it.ActorId != id) continue;
                _items.RemoveAt(i);
                if (_byActor.TryGetValue(id, out Item mapped) && mapped == it)
                    _byActor.Remove(id);
            }
        }

        /// <summary>换世界/读档时清空</summary>
        public static void ClearAll()
        {
            _items.Clear();
            _byActor.Clear();
        }
    }
}
