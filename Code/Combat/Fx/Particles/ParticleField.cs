// ============================================================
// 文件: Code/Combat/Fx/Particles/ParticleField.cs
// 归属: CombatFx（通用持续粒子场）
// 职责: 单个持续粒子场实例——锚点可绑定单位，也可固定在区域/大招残留点；
//       按间隔持续吐粒子，随场整体淡入淡出，锚点失效或寿命耗尽后结束。
// 说明: 粒子本体由 CombatFxCore 池化管理、到期自动回收；本实例只维护生成节奏、
//       锚点与透明度，不持有粒子引用（避免泄漏与手动回收）。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public sealed class ParticleField
    {
        public int Id;
        /// <summary>绑定单位（非空则每帧跟随；为空时用 AnchorPoint 固定区域锚点）。</summary>
        public Actor AnchorActor;
        public Vector2 AnchorPoint;
        public ParticleFieldProfile Profile;
        public Color Tint;

        public float Age;
        public float Alpha;
        public bool Active = true;

        private float _nextSpawn;
        private float _orbitAngle;

        public bool IsAttached => AnchorActor != null;

        public Vector2 AnchorPos()
        {
            if (AnchorActor != null && AnchorActor.isAlive())
                return AnchorActor.current_position;
            return AnchorPoint;
        }

        /// <summary>每帧推进；返回 false 表示该移出注册表。</summary>
        public bool Update(float dt)
        {
            if (!Active) return false;
            if (AnchorActor != null && !AnchorActor.isAlive()) return false;

            if (Profile.FieldLife >= 0f)
            {
                Age += dt;
                if (Age >= Profile.FieldLife) return false;
            }

            // 整体淡入；临近寿命结束按 FadeOut 淡出。
            float target = 1f;
            if (Profile.FieldLife >= 0f)
            {
                float remain = Profile.FieldLife - Age;
                if (remain < Profile.FadeOut)
                    target = Mathf.Clamp01(remain / Mathf.Max(0.01f, Profile.FadeOut));
            }
            Alpha = Mathf.MoveTowards(Alpha, target, dt / Mathf.Max(0.01f, Profile.FadeIn));

            _nextSpawn -= dt;
            if (_nextSpawn > 0f || Alpha <= 0.1f) return true;

            Vector2 at = AnchorPos();
            // 屏幕外降频探测，不生成粒子。
            if (!CombatFxCore.OnScreen(at, Profile.AnchorRadius + 2f))
            {
                _nextSpawn = Profile.Interval * 0.5f;
                return true;
            }

            _nextSpawn = Profile.Interval;
            SpawnOne(at);
            return true;
        }

        // ---------------------------------------------------------- 出粒子 --

        private void SpawnOne(Vector2 anchor)
        {
            Sprite sprite = PickSprite();
            if (sprite == null) return;

            Vector2 at = anchor + RandomInDisc(Profile.AnchorRadius);
            Color fade = new Color(Tint.r, Tint.g, Tint.b, 0f);
            Color solid = new Color(Tint.r, Tint.g, Tint.b, Tint.a * Alpha);

            var p = CombatFxCore.Spawn(sprite, at, 1f / 100f, Profile.Life, Profile.Layer, Profile.Order);
            if (p == null) return;

            p.Sized(Profile.Size0, Profile.Size1);
            p.Color(solid, fade);

            switch (Profile.Kind)
            {
                case ParticleFieldKind.RiseMote:
                    p.Moving(new Vector2(Random.Range(-0.2f, 0.2f), Profile.Speed), 0f, 0.6f);
                    break;
                case ParticleFieldKind.FallingAsh:
                    p.Moving(new Vector2(Random.Range(-0.3f, 0.3f), -Profile.Speed * 0.6f), 0f, 0.4f);
                    break;
                case ParticleFieldKind.RisingSpark:
                    p.Moving(new Vector2(Random.Range(-0.5f, 0.5f), Profile.Speed), 0f, 0.8f);
                    break;
                case ParticleFieldKind.OrbitRune:
                    _orbitAngle += 2.4f;
                    Vector2 tangent = new Vector2(-Mathf.Sin(_orbitAngle), Mathf.Cos(_orbitAngle));
                    p.Moving(tangent * Profile.Speed, 0f, 0.2f);
                    p.Spin = 1.2f;
                    break;
                case ParticleFieldKind.DriftWisp:
                    Vector2 dir = Random.insideUnitCircle.normalized;
                    p.Moving(dir * Profile.Speed, 0f, 0.3f);
                    break;
                case ParticleFieldKind.FlowMist:
                    p.Moving(new Vector2(Profile.Speed, Random.Range(-0.1f, 0.1f)), 0f, 0.15f);
                    break;
            }
        }

        private static Vector2 RandomInDisc(float radius)
        {
            if (radius <= 0f) return Vector2.zero;
            Vector2 v = Random.insideUnitCircle;
            return v * radius;
        }

        /// <summary>光点/碎屑图元：优先取环序列里的小点，兜底实心白核（具体美术替换在 Art 工厂层）。</summary>
        private static Sprite PickSprite()
        {
            if (CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 2) return CombatFxArt.Rings[2];
            return CombatFxArt.White;
        }
    }
}
