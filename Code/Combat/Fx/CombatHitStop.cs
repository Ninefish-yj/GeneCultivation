using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 命中顿帧 + 震屏的统一触发点（战斗手感升级 · 样板 C）。
    ///
    /// 只做「什么时候掐一下、掐多久、什么时候抖一下」，不碰结算：
    ///   · 顿帧复用现成的 <see cref="CombatFxCinema.Freeze"/>（跳模拟步，受 EnableFocusCinema 总开关管）；
    ///   · 震屏走原版 <c>MapBox.startShake</c>；
    ///   · 门槛（缺一不可）：世界在跑、非高倍速、相机缩放 ≤ <see cref="MaxZoom"/>、命中点在屏内；
    ///   · 全局冷却 <see cref="GlobalCooldown"/>：混战里多个人同时挨打也只掐一次，避免「一顿一顿」。
    /// 分级与时长对齐动作游戏通用口径：轻颤不顿帧，后仰约 2~3 帧，击飞约 4~5 帧（60fps 口径）。
    /// </summary>
    public static class CombatHitStop
    {
        /// <summary>相机缩放上限：拉远看国战时不掐世界（只保留受击姿态）。</summary>
        public const float MaxZoom = 60f;

        /// <summary>全局冷却（秒，真实时间）：顿帧与震屏共用一把闸。</summary>
        public const float GlobalCooldown = 1.2f;

        /// <summary>后仰（Stagger）顿帧时长（秒）。</summary>
        public const float StaggerFreeze = 0.04f;

        /// <summary>击飞（Launch）顿帧时长（秒）。</summary>
        public const float LaunchFreeze = 0.075f;

        /// <summary>动作演出层「命中顿帧」的独立冷却（秒，真实时间）：与受击顿帧/震屏共用不抢闸，但也不叠加成连续卡顿。</summary>
        public const float ActionCooldown = 0.45f;

        private static float _nextFreezeAt;
        private static float _nextShakeAt;
        private static float _nextActionFreezeAt;

        /// <summary>
        /// 动作演出层的命中顿帧：招式自带的「命中瞬间掐一下」。
        /// 门槛与 <see cref="Trigger"/> 相同（世界在跑、非高倍速、相机缩放 ≤ <see cref="MaxZoom"/>、命中点在屏内），
        /// 走自己的冷却闸 <see cref="ActionCooldown"/>；不震屏（震屏交给招式自己的其它通道）。
        /// </summary>
        public static bool ActionFreeze(Vector2 pAt, float pSeconds)
        {
            if (pSeconds <= 0f) return false;
            if (World.world == null || World.world.isPaused()) return false;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return false;

            Camera cam = Camera.main;
            if (cam == null || cam.orthographicSize > MaxZoom) return false;
            if (!CombatFxCore.OnScreen(pAt, 0.1f)) return false;

            float now = Time.unscaledTime;
            if (now < _nextActionFreezeAt) return false;
            _nextActionFreezeAt = now + ActionCooldown;
            CombatFxCinema.Freeze(pSeconds);
            return true;
        }

        /// <summary>命中回调：按受击分级触发顿帧/震屏。Fluster 及以下什么都不做。</summary>
        public static void Trigger(Code.Combat.Moves.ImpactLevel pLevel, Vector2 pAt)
        {
            if (pLevel < Code.Combat.Moves.ImpactLevel.Stagger) return;
            if (World.world == null || World.world.isPaused()) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;

            Camera cam = Camera.main;
            if (cam == null || cam.orthographicSize > MaxZoom) return;
            if (!CombatFxCore.OnScreen(pAt, 0.1f)) return;

            float now = Time.unscaledTime;
            bool launch = pLevel >= Code.Combat.Moves.ImpactLevel.Launch;

            if (now >= _nextFreezeAt)
            {
                _nextFreezeAt = now + GlobalCooldown;
                CombatFxCinema.Freeze(launch ? LaunchFreeze : StaggerFreeze);
            }

            if (now >= _nextShakeAt)
            {
                _nextShakeAt = now + GlobalCooldown;
                Code.Core.Safe.Run("CombatHitStop", () =>
                {
                    World.world.startShake(launch ? 0.18f : 0.10f, 0.02f, launch ? 2.4f : 1.2f);
                });
            }
        }

        /// <summary>世界清空/切图时复位闸门（不碰世界本身）。</summary>
        public static void Clear()
        {
            _nextFreezeAt = 0f;
            _nextShakeAt = 0f;
            _nextActionFreezeAt = 0f;
        }
    }
}