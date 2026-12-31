using System;
using System.Collections.Generic;
using UnityEngine;

// 移植特效的运行时宿主：把 PxFrame 贴成世界精灵，逐帧上传。
// 像素层本身仍归 MIT 上游（© 2026 Patch、© 2026 Hugo Duprez），本文件只做 Unity 侧投递，不含上游算法。
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 一层在跑的像素特效：自己一张 PxFrame / PxSprite / GameObject，按 120Hz 细分推进，
    /// 每帧 Composite 到字节缓冲 → 色相旋转 → 乘透明度 → SetPixels32/Apply。
    /// 时间以「施法帧 t=0」为锚：延时未到不推进、不显示。
    /// </summary>
    internal sealed class PxLayerView
    {
        private readonly PxEffectMeta _meta;
        private readonly PxFrame _frame;
        private readonly PxPainter _painter;
        private readonly PxSprite _sprite;
        private PxSprite _lightSprite;
        private GameObject _lightGo;
        private SpriteRenderer _lightSr;
        private byte[] _lightRgba;
        private readonly IPxEffect _fx;
        private readonly byte[] _rgba;
        private readonly GameObject _go;
        private readonly SpriteRenderer _sr;
        private readonly float _pivotX;
        private readonly float _pivotY;
        private readonly PxRenderLayer _layer;
        private readonly int _order;
        private readonly int _baseOrder;
        private readonly bool _domainField;
        private readonly float _hue;
        private readonly float _alpha;
        private float _life;
        private readonly float _delay;
        private float _t;
        // 常驻特效（实现 IPxPersistentEffect 的层，如六阶纯领域场）：寿命不按名义时长截断，等收域信号后演完再摘。
        private readonly IPxPersistentEffect _persistent;
        private bool _closeRequested;
        // 跟随单位（可空）：非空时每帧把贴图锚点重新对到该单位当前位置，偏移量按起播时的相对位移保持不变，
        // 这样施法者/目标被姿态轨推动（move_jump_offset/跳跃）时，特效跟着真单位走而不是钉死在起播点。
        private readonly Actor _follow;
        private readonly Vector2 _followOff;
        private readonly Vector2 _followSpawnPos;
        private readonly Vector2 _followSpawnFoot;
        private Vector2 _followLast;
        // 定向飞行（施法者→目标）绑定：锚在施法者脚下，按目标方向镜像/追踪，每帧把真实距离写回 IPxAimEffect。
        private readonly IPxAimEffect _aimFx;
        private readonly Actor _aimCaster;
        private readonly Actor _aimTarget;
        private readonly float _aimDirX;
        private readonly float _aimMaxRangePx;
        private readonly float _baseScale;

        /// <summary>技巧主演出层：舞台满员时优先挤掉被动常驻层，自己不被挤。</summary>
        internal readonly bool HighPriority;

        /// <summary>语义层（同层判定用：收域时只摘 Field 层，不误伤其它层）。</summary>
        internal readonly PxRenderLayer Layer;

        /// <summary>特效 id（同层判定用：同一单位同序号可能挂着别的地面层，收域/续层只认本律领域场那一层）。</summary>
        internal readonly string FxId;

        /// <summary>跟随的单位（可空）；收域/死亡时按此把残留层摘掉（<see cref="PxStage.StopFollowing"/>）。</summary>
        internal Actor Follow { get { return _follow; } }

        internal PxLayerView(string pEffectId, Vector2 pPos, float pWorldTiles,
            float pHue, float pAlpha, float pDelay, float pLifeOverride, PxRenderLayer pLayer,
            bool pHighPriority, Actor pFollow = null,
            Actor pAimCaster = null, Actor pAimTarget = null, float pAimDirX = 1f, float pAimMaxRangePx = 0f,
            bool pMirrorX = false, float pFitRadiusTiles = 0f, PxSealText pSeal = default(PxSealText))
        {
            HighPriority = pHighPriority;
            Layer = pLayer;
            _layer = pLayer;
            FxId = pEffectId;
            _meta = PxEffects.MetaOf(pEffectId);
            if (_meta == null) throw new ArgumentException("unknown px effect: " + pEffectId);
            _fx = PxEffects.Create(pEffectId);
            // 律名落印（law-seal）：宿主把本律的 2 字律名写进效果；不传文本走效果默认（不画字）。
            var sealFx = _fx as IPxSealTextEffect;
            if (sealFx != null && pSeal.HasValue) sealFx.SetSeal(pSeal.Text, pSeal.Water);
            _frame = new PxFrame(_meta.W, _meta.H);
            _painter = new PxPainter(_frame);
            // 锚点统一按离线预览的画家原点 (meta.Ox, meta.Oy)：Sprite pivot 的 y 自底往上量，所以是 1 - Oy/H；
            // x 也必须是 Ox/W（过去固定 0.5 会把 Ox≠W/2 的技巧整体横移，和预览对不上）。
            _pivotX = PxPlacement.PivotX(_meta.W, _meta.Ox);
            _pivotY = PxPlacement.PivotY(_meta.H, _meta.Oy);
            _sprite = new PxSprite(_frame, 1f, _pivotY, _pivotX);
            _rgba = new byte[_meta.W * _meta.H * 4];
            _hue = pHue;
            _alpha = Mathf.Clamp01(pAlpha);
            _delay = Mathf.Max(0f, pDelay);
            _life = pLifeOverride > 0f ? pLifeOverride : _meta.Duration;
            // 常驻层（纯领域场等）：不传寿命 = 一直驻留到收域信号（Held）；传了寿命（一次性播）仍按名义时长收尾。
            _persistent = _fx as IPxPersistentEffect;
            if (_persistent != null && pLifeOverride <= 0f)
            {
                _persistent.Held = true;
                _life = float.MaxValue;
            }

            _follow = pFollow;
            _domainField = _fx is IPxDomainFieldEffect;
            // 领域场：锚点只能是施法者脚底地面点（current_position），不取胸腹/飞行/跳跃，不挂目标/落点。
            _followLast = pFollow != null
                ? (_domainField ? FxAnchors.GroundFootOf(pFollow, pPos) : FxAnchors.Of(pFollow, pPos))
                : pPos;
            _followOff = _domainField ? Vector2.zero : pPos - _followLast;
            _followSpawnPos = pPos;
            _followSpawnFoot = _followLast;

            _go = new GameObject("pxfx_" + pEffectId);
            Code.Core.Safe.Run("PxStage", () => { _go.transform.SetParent(PxStage.Root, false); });
            _go.transform.position = new Vector3(pPos.x, pPos.y, 0f);
            // 纯领域场：层尺度不按画幅宽换算，而是按「领域圈半径 == TechniqueFieldSystem 的判定半径（格）」贴合，
            // 领域场可见圆面与脚下判定圈同一大小（同心），不靠固定倍数硬凑；与离线预览共用 PxPlacement。
            var fieldFx = _fx as IPxDomainFieldEffect;
            float diskRadiusPx = fieldFx != null ? fieldFx.DiskRadiusPx : 0f;
            float worldTiles = PxPlacement.ResolveWorldTiles(_meta.W, pWorldTiles, pFitRadiusTiles, diskRadiusPx);
            float ls = PxPlacement.LayerScale(_meta.W, worldTiles);
            _go.transform.localScale = new Vector3(pMirrorX ? -ls : ls, ls, 1f);
            _baseScale = ls;
            _aimFx = _fx as IPxAimEffect;
            _aimCaster = pAimCaster;
            _aimTarget = pAimTarget;
            _aimDirX = pAimDirX;
            _aimMaxRangePx = Mathf.Max(32f, pAimMaxRangePx);
            if (_aimFx != null && _aimCaster != null) ApplyAim();

            _sr = _go.AddComponent<SpriteRenderer>();
            _sr.sprite = _sprite.Sprite;
            // 两层合成（对齐离线预览 Composite(bg)）：底色层正常 alpha 混合，辉光层加色叠加。
            // 不能再把辉光折进直通 RGBA 的 alpha（那会让背景被 alpha 遮蔽、实机偏暗/硬边）。
            Material normal = CombatFxCore.NormalMaterial;
            if (normal == null) normal = CombatFxCore.AdditiveMaterial;
            if (normal != null) _sr.sharedMaterial = normal;
            // 语义层统一收口：Field / UnitGround 走地表层（低于 Objects 单位/树/建筑），其余走屏幕覆盖层（单位之上）。
            // 若运行时确实找不到低于 Objects 的排序层，CombatFxCore 会把地面槽退化到 Objects，此时改用负 order 保持"压在单位之下"。
            int layerId = PxStage.ResolveSortingLayerId(PxRenderLayers.SlotOf(pLayer));
            _sr.sortingLayerID = layerId >= 0 ? layerId : 0;
            _baseOrder = PxRenderLayers.DefaultOrderOf(pLayer);
            if (PxRenderLayers.SlotOf(pLayer) == PxSortingSlot.Ground && CombatFxCore.GroundFallbackToUnits)
                _baseOrder = PxRenderLayers.FallbackOrderOf(pLayer);
            _order = _baseOrder;
            _sr.sortingOrder = _order;
            _sr.enabled = false;
        }

        internal bool Done
        {
            get
            {
                if (_persistent != null && _closeRequested) return _persistent.CloseDone;
                return _t >= _delay + _life;
            }
        }

        /// <summary>已在收尾（收域演出中）：这段时间不再算「有心层」，续层/复检不会把它当新层跳过。</summary>
        internal bool Closing { get { return _closeRequested; } }

        /// <summary>是否常驻特效层（实现 IPxPersistentEffect，如六阶纯领域场）。</summary>
        internal bool Persistent { get { return _persistent != null; } }

        /// <summary>
        /// 请求收尾：常驻特效转入自己的收域段（层留下演完再摘，返回 true）；非常驻层返回 false 由调用方直接摘掉。
        /// </summary>
        internal bool RequestClose()
        {
            if (_closeRequested) return true;
            if (_persistent == null) return false;
            _closeRequested = true;
            _persistent.RequestClose();
            return true;
        }

        private static bool AimAlive(Actor pActor)
        {
            try { return pActor != null && pActor.isAlive(); }
            catch (Exception) { return false; }
        }

        /// <summary>定点飞行宿主：每帧重算施法者→目标的地面距离，镜像朝向并把真实距离/高差写回效果。</summary>
        private void ApplyAim()
        {
            if (_aimFx == null || _aimCaster == null || _go == null) return;
            Vector2 casterFoot, targetFoot = Vector2.zero;
            bool hasTarget = false;
            try
            {
                casterFoot = FxAnchors.Of(_aimCaster, _aimCaster.current_position);
                if (AimAlive(_aimTarget))
                {
                    targetFoot = FxAnchors.Of(_aimTarget, _aimTarget.current_position);
                    hasTarget = true;
                }
            }
            catch (Exception)
            {
                return;
            }
            float dirX = _aimDirX >= 0f ? 1f : -1f;
            float distPx = _aimMaxRangePx;
            float dyPx = 0f;
            if (hasTarget)
            {
                float dx = targetFoot.x - casterFoot.x;
                float dy = targetFoot.y - casterFoot.y;
                if (Mathf.Abs(dx) >= 0.05f) dirX = dx >= 0f ? 1f : -1f;
                distPx = Mathf.Clamp(Mathf.Abs(dx) * PxPlacement.PixelsPerTile, 32f, _aimMaxRangePx);
                dyPx = Mathf.Clamp(dy * PxPlacement.PixelsPerTile, -48f, 48f);
            }
            _go.transform.position = new Vector3(casterFoot.x, casterFoot.y, 0f);
            _go.transform.localScale = new Vector3(dirX >= 0f ? _baseScale : -_baseScale, _baseScale, 1f);
            _aimFx.SetAim(distPx, dyPx, hasTarget);
        }

        internal void Tick(float pDt)
        {
            float dt = Mathf.Max(0f, pDt);
            _t += dt;
            if (_aimFx != null) ApplyAim();
            if (_follow != null && _go != null)
            {
                Vector2 a = _domainField ? FxAnchors.GroundFootOf(_follow, _followLast) : FxAnchors.Of(_follow, _followLast);
                _followLast = a;
                if (_domainField)
                {
                    // 领域场逐帧跟随施法者脚底地面点（纯逻辑换算与单测同码）。
                    PxFootPoint fp = PxDomainAnchor.FollowFoot(
                        new PxFootPoint(_followSpawnPos.x, _followSpawnPos.y),
                        new PxFootPoint(_followSpawnFoot.x, _followSpawnFoot.y),
                        new PxFootPoint(a.x, a.y));
                    _go.transform.position = new Vector3(fp.X, fp.Y, 0f);
                }
                else
                {
                    _go.transform.position = new Vector3(a.x + _followOff.x, a.y + _followOff.y, 0f);
                }
            }
            // 常驻层（领域场）的主人死了：不等下一拍扫描，立刻转收域（演完收域散尽再摘）。
            if (_persistent != null && !_closeRequested && _follow != null && !AimAlive(_follow)) RequestClose();
            if (_t < _delay) return;
            if (!_sr.enabled) _sr.enabled = true;

            // 动画推进量与寿命共用同一个时钟：扣掉 delay 之前的部分后，按全量 dt 推进（120Hz 细分）。
            // 不能把动画步长另行封顶：高速档 / 掉帧时一帧 dt 可到 0.2s，动画被封顶就会比寿命慢数倍，
            // 寿命先到被拆掉 → 演到一半提前收场（看起来就是"残缺、和预览对不上"）。
            float adv = Mathf.Min(dt, _t - _delay);
            PxStageClock.Advance(_fx, adv);

            bool hasLight = PxRenderPipeline.RenderFrame(_frame, _painter, _fx, _meta, _rgba, ref _lightRgba, _hue, _alpha);
            _sprite.UploadRgba(_rgba);
            if (hasLight)
            {
                EnsureLightRenderer();
                if (_lightSr != null) _lightSr.enabled = true;
                if (_lightSprite != null) _lightSprite.UploadRgba(_lightRgba);
            }
            else if (_lightSr != null)
            {
                _lightSr.enabled = false;
            }
        }

        private void EnsureLightRenderer()
        {
            if (_lightSprite != null || _go == null) return;
            _lightSprite = new PxSprite(_frame, 1f, _pivotY, _pivotX);
            _lightGo = new GameObject("pxfx_light_" + _meta.Id);
            _lightGo.transform.SetParent(_go.transform, false);
            _lightGo.transform.localPosition = Vector3.zero;
            _lightGo.transform.localScale = Vector3.one;
            _lightSr = _lightGo.AddComponent<SpriteRenderer>();
            _lightSr.sprite = _lightSprite.Sprite;
            Material mat = CombatFxCore.AdditiveMaterial;
            if (mat == null) mat = CombatFxCore.NormalMaterial;
            if (mat != null) _lightSr.sharedMaterial = mat;
            _lightSr.sortingLayerID = _sr != null ? _sr.sortingLayerID : 0;
            // 辉光必须画在底色层之后（同层加法若先画会被底色 alpha 遮掉一部分）：恒为底色 order + 1，成对不分离（含地面兜底负 order）。
            _lightSr.sortingOrder = PxRenderLayers.LightOrderAfter(_baseOrder);
            _lightSr.enabled = false;
        }

        internal void Dispose()
        {
            Code.Core.Safe.Run("PxStage", () => { if (_lightSprite != null) _lightSprite.Dispose(); });
            Code.Core.Safe.Run("PxStage", () => { if (_lightGo != null) UnityEngine.Object.Destroy(_lightGo); });
            Code.Core.Safe.Run("PxStage", () => { _sprite.Dispose(); });
            Code.Core.Safe.Run("PxStage", () => { if (_go != null) UnityEngine.Object.Destroy(_go); });
        }
    }

    /// <summary>
    /// 像素演出的统一舞台：一层列表 + 一个根节点 + 预算。
    /// 由 CombatFxFramePatch 的既有帧拍驱动（与 AbilitySystemManager.Tick 同一处），不自己起轮询。
    /// </summary>
    public static class PxStage
    {
        /// <summary>
        /// 同时最多在跑的像素层数。手机端每层是一张独立 Texture2D 且每帧整张上传，
        /// 24 层是原定上限；1.5.9 一度抬到 48，复核时按移动端显存/内存口径收回 24——
        /// 预算不够时不再靠抬上限，改为让技巧主演出挤掉被动层。
        /// </summary>
        public const int MaxLive = 24;

        private static readonly List<PxLayerView> Live = new List<PxLayerView>(MaxLive);
        private static Transform _root;
        private static MapBox _boundWorld;

        /// <summary>排障统计：历史峰值 / 挤掉被动层次数 / 满员丢弃次数（写进 breadcrumb 的 frame 行）。</summary>
        public static int PeakCount;
        public static int EvictCount;
        public static int DropCount;

        internal static Transform Root
        {
            get
            {
                if (_root == null)
                {
                    GameObject go = new GameObject("GeneCultivationPxStage");
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    _root = go.transform;
                }
                return _root;
            }
        }

        public static int LiveCount { get { return Live.Count; } }

        /// <summary>世界尺寸换算口径：32 个特效像素 = 1 格，再乘层缩放。</summary>
        internal static float WorldTilesOf(PxEffectMeta pMeta, float pScale)
        {
            if (pMeta == null) return 1f;
            return PxPlacement.WorldTilesOf(pMeta.W, pScale);
        }

        /// <summary>起一层。特效 id 未注册直接返回 false（调用方负责回退，不抛）。</summary>
        public static bool Play(string pEffectId, Vector2 pPos, float pScale, float pHue, float pAlpha,
            float pDelay, float pLifeOverride, PxRenderLayer pLayer, bool? pGroundAlign = null, bool pHighPriority = false,
            Actor pFollow = null, bool pMirrorX = false, float pFitRadiusTiles = 0f,
            PxSealText pSeal = default(PxSealText))
        {
            BindWorld();
            PxEffectMeta meta = PxEffects.MetaOf(pEffectId);
            if (meta == null) return false;
            if (!IsFinite(pPos) || float.IsNaN(pScale) || float.IsInfinity(pScale)) return false;
            if (Live.Count >= MaxLive)
            {
                // 高优先级（技巧主演出）满员时挤掉最早的一层低优先级（被动常驻/命中反馈），
                // 否则大混战里被动层占满预算，技巧只能起一部分层或整条退回旧图元 → 看着"残缺"。
                if (!pHighPriority) return false;
                int victim = -1;
                for (int i = 0; i < Live.Count; i++)
                {
                    if (Live[i] != null && !Live[i].HighPriority) { victim = i; break; }
                }
                if (victim < 0) { DropCount++; return false; }
                Code.Core.Safe.Run("PxStage", () => { Live[victim].Dispose(); });
                Live.RemoveAt(victim);
                EvictCount++;
            }
            // 锚点统一按画布原点 (meta.Ox, meta.Oy) 对齐，pGroundAlign 仅为兼容旧调用保留。
            try
            {
                var view = new PxLayerView(pEffectId, pPos, WorldTilesOf(meta, pScale),
                    pHue, pAlpha, pDelay, pLifeOverride, pLayer, pHighPriority, pFollow,
                    null, null, 1f, 0f, pMirrorX, pFitRadiusTiles, pSeal);
                Live.Add(view);
                if (Live.Count > PeakCount) PeakCount = Live.Count;
                return true;
            }
            catch (Exception ex)
            {
                Code.Core.Safe.Report("PxStage", ex);
                return false;
            }
        }

        /// <summary>
        /// 起一层「定向飞行」特效：锚在施法者脚下并跟随，逐帧锁定目标单位（目标死了/无目标则沿施法者朝向飞满 pMaxRangePx 末端炸开）。
        /// 目标水平位置换算成画布像素（1 格=32px）交给特效，飞行/爆炸天然对齐真实目标；负缩放实现朝左镜像。
        /// </summary>
        public static bool PlayAimed(string pEffectId, Actor pCaster, Actor pTarget, float pCastDirX,
            float pMaxRangePx, float pScale, float pHue, float pAlpha, float pDelay, PxRenderLayer pLayer)
        {
            BindWorld();
            PxEffectMeta meta = PxEffects.MetaOf(pEffectId);
            if (meta == null || pCaster == null) return false;
            Vector2 foot;
            try { foot = FxAnchors.Of(pCaster, pCaster.current_position); } catch (Exception) { return false; }
            if (!IsFinite(foot) || float.IsNaN(pScale) || float.IsInfinity(pScale)) return false;
            if (Live.Count >= MaxLive)
            {
                int victim = -1;
                for (int i = 0; i < Live.Count; i++)
                {
                    if (Live[i] != null && !Live[i].HighPriority) { victim = i; break; }
                }
                if (victim < 0) { DropCount++; return false; }
                Code.Core.Safe.Run("PxStage", () => { Live[victim].Dispose(); });
                Live.RemoveAt(victim);
                EvictCount++;
            }
            try
            {
                float pMaxRange = Mathf.Max(32f, pMaxRangePx);
                var view = new PxLayerView(pEffectId, foot, WorldTilesOf(meta, pScale),
                    pHue, pAlpha, pDelay, 0f, pLayer, true, null,
                    pCaster, pTarget, pCastDirX, pMaxRange);
                Live.Add(view);
                if (Live.Count > PeakCount) PeakCount = Live.Count;
                return true;
            }
            catch (Exception ex)
            {
                Code.Core.Safe.Report("PxStage", ex);
                return false;
            }
        }

        /// <summary>把语义排序槽解析成 WorldBox 实际 Unity sortingLayerID。</summary>
        internal static int ResolveSortingLayerId(PxSortingSlot pSlot)
        {
            switch (pSlot)
            {
                case PxSortingSlot.Ground: return CombatFxCore.GroundLayerId;
                case PxSortingSlot.Units: return CombatFxCore.UnitLayerId;
                default: return CombatFxCore.ScreenLayerId;
            }
        }

        /// <summary>
        /// 世界切换时清场。必须在「起层之前」也调用（Play/PlayAimed 入口），不能只在 Tick 里做：
        /// 否则新世界里的第一层会在下一帧 Tick 被当成旧世界残留清掉（实机表现为进世界后第一发技能没特效）。
        /// </summary>
        private static void BindWorld()
        {
            MapBox world = World.world;
            if (!ReferenceEquals(world, _boundWorld))
            {
                _boundWorld = world;
                Clear();
            }
        }

        public static void Tick(float pDt)
        {
            BindWorld();
            if (pDt <= 0f || float.IsNaN(pDt) || float.IsInfinity(pDt) || Live.Count == 0) return;
            for (int i = Live.Count - 1; i >= 0; i--)
            {
                PxLayerView v = Live[i];
                if (v == null) { Live.RemoveAt(i); continue; }
                try { v.Tick(pDt); }
                catch (Exception ex)
                {
                    Code.Core.Safe.Report("PxStage", ex);
                    v.Dispose();
                    Live.RemoveAt(i);
                    continue;
                }
                if (v.Done)
                {
                    v.Dispose();
                    Live.RemoveAt(i);
                }
            }
        }

        private static bool IsFinite(Vector2 p)
        {
            return !float.IsNaN(p.x) && !float.IsNaN(p.y) && !float.IsInfinity(p.x) && !float.IsInfinity(p.y);
        }

        /// <summary>
        /// 停掉跟随某单位的像素层（pLayer 为空表示任意语义层；否则只停该语义层的层），返回摘掉的层数。
        /// 立即摘层（不走收尾演出）：用于续开前硬清理等场合；温柔收域走 <see cref="CloseFollowing"/>（常驻领域场演完收域再摘）。
        /// </summary>
        public static int StopFollowing(Actor pActor, PxRenderLayer? pLayer = null)
        {
            if (pActor == null) return 0;
            BindWorld();
            int n = 0;
            for (int i = Live.Count - 1; i >= 0; i--)
            {
                PxLayerView v = Live[i];
                if (v == null || !ReferenceEquals(v.Follow, pActor)) continue;
                if (pLayer.HasValue && v.Layer != pLayer.Value) continue;
                Code.Core.Safe.Run("PxStage", () => { v.Dispose(); });
                Live.RemoveAt(i);
                n++;
            }
            return n;
        }

        /// <summary>
        /// 收域（温柔版）：对跟随该单位、匹配语义层/特效 id 的层发收尾信号——常驻特效（纯领域场）留下演完「收域散尽」再摘；
        /// 非常驻层直接摘掉。返回处理的层数。
        /// </summary>
        public static int CloseFollowing(Actor pActor, PxRenderLayer? pLayer = null, string pFxId = null, bool pPersistentOnly = false)
        {
            if (pActor == null) return 0;
            BindWorld();
            int n = 0;
            for (int i = Live.Count - 1; i >= 0; i--)
            {
                PxLayerView v = Live[i];
                if (v == null || !ReferenceEquals(v.Follow, pActor)) continue;
                if (pLayer.HasValue && v.Layer != pLayer.Value) continue;
                if (pFxId != null && v.FxId != pFxId) continue;
                if (pPersistentOnly && !v.Persistent) continue;
                if (v.RequestClose()) { n++; continue; }
                Code.Core.Safe.Run("PxStage", () => { v.Dispose(); });
                Live.RemoveAt(i);
                n++;
            }
            return n;
        }

        /// <summary>该单位身上是否挂着一层「未在收尾」的匹配层（同语义层 + 可选特效 id）。</summary>
        public static bool HasFollowing(Actor pActor, PxRenderLayer? pLayer = null, string pFxId = null,
            bool pIncludeClosing = false, bool pPersistentOnly = false)
        {
            if (pActor == null) return false;
            BindWorld();
            for (int i = 0; i < Live.Count; i++)
            {
                PxLayerView v = Live[i];
                if (v == null || !ReferenceEquals(v.Follow, pActor)) continue;
                if (!pIncludeClosing && v.Closing) continue;
                if (pLayer.HasValue && v.Layer != pLayer.Value) continue;
                if (pFxId != null && v.FxId != pFxId) continue;
                if (pPersistentOnly && !v.Persistent) continue;
                return true;
            }
            return false;
        }

        public static void Clear()
        {
            for (int i = 0; i < Live.Count; i++)
            {
                Code.Core.Safe.Run("PxStage", () => { if (Live[i] != null) Live[i].Dispose(); });
            }
            Live.Clear();
        }
    }
}
