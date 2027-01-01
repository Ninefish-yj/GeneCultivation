using System;
using System.Collections.Generic;
using System.Reflection;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>一个像素特效：每帧先 Update 推进，再按背层/前层画两遍。</summary>
    public interface IPxEffect
    {
        void Update(float dt);
        void DrawBack(PxPainter p);
        void Draw(PxPainter p);
    }

    /// <summary>
    /// 可绑定「施法者→目标」的定向飞行特效（一斩成龙/投射类）运行时契约：
    /// 画布原点 = 施法者脚下（x 正向为挥击方向，运行时按需镜像），每帧由宿主写回
    /// 目标方向上的真实水平距离 distPx（画布像素，1 格 = 32px）、目标高低差 dyPx 与是否锁定到活体目标。
    /// 效果必须在 distPx 处/命中帧炸开：有目标时追到目标脚下炸，无目标时飞满 maxRangePx 末端炸，不允许空中自消散。
    /// </summary>
    public interface IPxAimEffect
    {
        void SetAim(float pDistPx, float pDyPx, bool pHasTarget);
    }

    /// <summary>
    /// 可常驻的像素特效（六阶领域态的纯领域场等）：实机层寿命不按名义时长截断，
    /// 由 <see cref="PxStage.CloseFollowing"/> 发收尾信号 → 演完收域（<see cref="CloseDone"/>）再摘层；
    /// 离线渲染/一次性播（Held=false）仍按 meta.Duration 自动收尾，板图能出「展开+循环+收域」整段。
    /// </summary>
    public interface IPxPersistentEffect
    {
        /// <summary>触发收尾（只第一次生效）；之后特效播自己的收域段。</summary>
        void RequestClose();
        /// <summary>收尾段已演完（可摘层）。</summary>
        bool CloseDone { get; }
        /// <summary>常驻保持：为真时不在名义时长处自动收尾，只等 RequestClose（实机常驻层由 PxStage 置位）。</summary>
        bool Held { get; set; }
    }

    /// <summary>纯领域场特效契约：贴地大领域圈，实机层按 TechniqueFieldSystem 的领域半径换算尺度（同心贴合判定圈）。</summary>
    public interface IPxDomainFieldEffect
    {
        /// <summary>领域圈（边界环）在画布上的水平半径（px）：层缩放 = 领域半径（格）×32 / 本值。</summary>
        float DiskRadiusPx { get; }
    }

    /// <summary>可写入小篆文本的像素特效（九律被动余韵落印的「law-seal」层）：宿主起层时按律把律名写进去。</summary>
    public interface IPxSealTextEffect
    {
        /// <summary>写入落印文本（2 字：火律=域称前 2 字，水律=律名）；pWater 选水律冷青色板（否则火律暖金）。</summary>
        void SetSeal(string pText, bool pWater);
    }

    /// <summary>起层时随层下发的落印文本（PxStage.Play 的可选参数；无文本 = 不写，效果按自己的默认走）。</summary>
    public struct PxSealText
    {
        public string Text;
        public bool Water;

        public bool HasValue
        {
            get { return !string.IsNullOrEmpty(Text); }
        }
    }

    /// <summary>特效的画布契约：尺寸、原点、时长、帧率与底色，与上游 meta 一一对应。</summary>
    public sealed class PxEffectMeta
    {
        public string Id;
        public string Name;
        public int W, H, Ox, Oy;
        public float Duration;
        public int Fps;
        public string Bg;

        public PxEffectMeta(string id, string name, int w, int h, int ox, int oy, float duration, int fps, string bg)
        {
            Id = id; Name = name; W = w; H = h; Ox = ox; Oy = oy; Duration = duration; Fps = fps; Bg = bg;
        }
    }

    /// <summary>已移植特效的目录：渲染器与模组都从这里按 id 取。</summary>
    public static class PxEffects
    {
        private static readonly Dictionary<string, PxEffectMeta> Metas = new Dictionary<string, PxEffectMeta>();
        private static readonly Dictionary<string, Func<IPxEffect>> Factories = new Dictionary<string, Func<IPxEffect>>();

        static PxEffects()
        {
            Add(new PxEffectMeta("fire-ring", "火焰环", PxFireRing.FrameW, PxFireRing.FrameH,
                PxFireRing.FrameOx, PxFireRing.FrameOy, PxFireRing.Duration, PxFireRing.Fps, "ground"),
                () => new PxFireRing());

            Add(PxHitSpark.Meta, () => new PxHitSpark());
            Add(PxImpactFrame.Meta, () => new PxImpactFrame());
            Add(PxBluntHit.Meta, () => new PxBluntHit());
            Add(PxGroundSlam.Meta, () => new PxGroundSlam());
            Add(PxHeavyLanding.Meta, () => new PxHeavyLanding());
            Add(PxFireball.Meta, () => new PxFireball());
            Add(PxFireTornado.Meta, () => new PxFireTornado());
            Add(PxFireBreath.Meta, () => new PxFireBreath());
            Add(PxTorch.Meta, () => new PxTorch());
            Add(PxBrazier.Meta, () => new PxBrazier());
            Add(PxCampfire.Meta, () => new PxCampfire());
            Add(PxCandle.Meta, () => new PxCandle());
            Add(PxSpiritFlame.Meta, () => new PxSpiritFlame());
            Add(PxFlamethrower.Meta, () => new PxFlamethrower());
            Add(PxFlamePillar.Meta, () => new PxFlamePillar());
            Add(PxMeteor.Meta, () => new PxMeteor());
            Add(PxBulletImpact.Meta, () => new PxBulletImpact());
            Add(PxCritHit.Meta, () => new PxCritHit());
            Add(PxParry.Meta, () => new PxParry());
            Add(PxRicochet.Meta, () => new PxRicochet());
            Add(PxShieldBlock.Meta, () => new PxShieldBlock());
            Add(PxSmallExplosion.Meta, () => new PxSmallExplosion());
            Add(PxBigExplosion.Meta, () => new PxBigExplosion());
            Add(PxDirtExplosion.Meta, () => new PxDirtExplosion());
            Add(PxCartoonPow.Meta, () => new PxCartoonPow());
            Add(PxImplosion.Meta, () => new PxImplosion());
            Add(PxPlasmaExplosion.Meta, () => new PxPlasmaExplosion());
            Add(PxSmokeBomb.Meta, () => new PxSmokeBomb());
            Add(PxGrenade.Meta, () => new PxGrenade());
            Add(PxBarrelExplosion.Meta, () => new PxBarrelExplosion());
            Add(PxFireworkRocket.Meta, () => new PxFireworkRocket());
            Add(PxFireworkBurst.Meta, () => new PxFireworkBurst());
            Add(PxNuke.Meta, () => new PxNuke());

            // 火系配色变体：通用核心/护盾保留原色注册，火九律被动表改引下列变体 id
            Add(PxEnergyCore.FireMeta, () => new PxEnergyCore(PxEnergyCore.FirePalette, 35));
            Add(PxDivineShield.FireMeta, () => new PxDivineShield(PxDivineShield.FirePalette, 29f, 8));

            PxTechVolt.Register(Add);
            RegisterDiscovered();
        }

        /// <summary>
        /// 反射自注册：凡是实现了 <see cref="IPxEffect"/> 且带 <c>public static PxEffectMeta Meta</c> 的类型，
        /// 自动进目录，手写 Add 过的 id 优先。新增特效只写类文件即可，不必再改注册表，两条并行开发线也不会撞车。
        /// </summary>
        private static void RegisterDiscovered()
        {
            Type[] types;
            try
            {
                types = typeof(PxEffects).Assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types;
            }
            if (types == null) return;
            foreach (var t in types)
            {
                if (t == null || t.IsAbstract || t.IsInterface || t.IsGenericTypeDefinition) continue;
                if (!typeof(IPxEffect).IsAssignableFrom(t)) continue;
                var metaField = t.GetField("Meta", BindingFlags.Public | BindingFlags.Static);
                var meta = metaField == null ? null : metaField.GetValue(null) as PxEffectMeta;
                if (meta == null || string.IsNullOrEmpty(meta.Id) || Metas.ContainsKey(meta.Id)) continue;
                var type = t;
                Add(meta, MakeFactory(type));
            }
        }

        /// <summary>
        /// 造无参工厂：优先真无参构造；只带可选参数的构造（如 <c>(uint[] palette = null, int seed = 5)</c>）
        /// 反射看不到"无参"，用参数默认值补齐，否则 Activator 会抛 MissingMethodException 让进程静默死亡。
        /// </summary>
        private static Func<IPxEffect> MakeFactory(Type type)
        {
            var plain = type.GetConstructor(Type.EmptyTypes);
            if (plain != null) return () => (IPxEffect)plain.Invoke(null);

            ConstructorInfo best = null;
            foreach (var c in type.GetConstructors())
                if (best == null || c.GetParameters().Length > best.GetParameters().Length) best = c;
            if (best == null) return () => (IPxEffect)Activator.CreateInstance(type, true);

            var ps = best.GetParameters();
            var args = new object[ps.Length];
            for (int i = 0; i < ps.Length; i++)
                args[i] = ps[i].HasDefaultValue
                    ? ps[i].DefaultValue
                    : (ps[i].ParameterType.IsValueType ? Activator.CreateInstance(ps[i].ParameterType) : null);
            return () => (IPxEffect)best.Invoke(args);
        }

        private static void Add(PxEffectMeta meta, Func<IPxEffect> factory)
        {
            Metas[meta.Id] = meta;
            Factories[meta.Id] = factory;
        }

        public static IEnumerable<PxEffectMeta> All { get { return Metas.Values; } }

        public static PxEffectMeta MetaOf(string id)
        {
            PxEffectMeta m;
            return Metas.TryGetValue(id, out m) ? m : null;
        }

        public static IPxEffect Create(string id)
        {
            Func<IPxEffect> f;
            if (!Factories.TryGetValue(id, out f)) throw new ArgumentException("unknown effect: " + id, "id");
            return f();
        }

        /// <summary>该特效是否可常驻（实现 <see cref="IPxPersistentEffect"/>）：六阶纯领域场走常驻层，其余一次性播。</summary>
        public static bool IsPersistent(string id)
        {
            Func<IPxEffect> f;
            if (!Factories.TryGetValue(id, out f)) return false;
            IPxEffect probe = f();
            return probe is IPxPersistentEffect;
        }
    }
}
