using System;
using System.Collections.Generic;
using Code.Core;
using Code.UI;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 演武（F8）：选中任意存活单位，依次演示 9 条近战/位移类技巧的本体动作与受击姿态。
    /// 本体动作走真实单位姿态轨（ActorPosture + PostureTracks：施法者本人前倾/后仰/挤压拉伸/前探/腾空），
    /// 靶子受击走 CombatImpactPose；不走境界、途径、冷却与代价校验，也不结算伤害——只为直接看动作手感。
    /// 旁边没有可当靶子的单位时会临时生成一个人类木桩；演武结束不删除它（只是个普通村民）。
    /// </summary>
    public static class TechniqueDemo
    {
        private struct Step
        {
            public string Id;
            public ImpactLevel Impact;
        }

        // 演示顺序：先六条近战（轻颤→后仰→击飞→轻颤→后仰→后仰），再三招身法。
        private static readonly Step[] Plan =
        {
            new Step { Id = "tq_liaoren", Impact = ImpactLevel.Fluster },
            new Step { Id = "tq_ronggu", Impact = ImpactLevel.Stagger },
            new Step { Id = "tq_hengsao", Impact = ImpactLevel.Launch },
            new Step { Id = "tq_xinyan", Impact = ImpactLevel.Fluster },
            new Step { Id = "tq_yaxin", Impact = ImpactLevel.Stagger },
            new Step { Id = "tq_bohui", Impact = ImpactLevel.Stagger },
            new Step { Id = "tq_tuihuo", Impact = ImpactLevel.None },
            new Step { Id = "tq_huibu", Impact = ImpactLevel.None },
            new Step { Id = "tq_nifeng", Impact = ImpactLevel.None },
        };

        private const float StepGap = 1.05f;
        private const float FirstDelay = 0.25f;
        // 近战峰值落在 Wind(0.05) + Hit(0.09)，受击姿态就压在这个时刻。
        private const float HitDelay = 0.14f;
        private const float MaxRange = 6f;

        private struct Pending
        {
            public float At;
            public Actor Victim;
            public Vector2 Dir;
            public ImpactLevel Level;
        }

        private static bool _active;
        private static Actor _caster;
        private static Actor _dummy;
        private static int _index;
        private static float _wait;
        private static float _clock;
        private static readonly List<Pending> _pending = new List<Pending>(4);

        public static bool IsActive { get { return _active; } }

        /// <summary>F8 入口：未开始时以 pUnit 为主角开演，进行中再按则收场。</summary>
        public static bool Toggle(Actor pUnit)
        {
            if (_active) { Stop(UILocalization.Tr("演武结束", "Demo ended")); return true; }
            return Start(pUnit);
        }

        private static bool Start(Actor pUnit)
        {
            if (pUnit == null || !pUnit.isAlive()) { Notify(UILocalization.Tr("先选中一个存活单位，再按 F8", "Select a living unit first, then press F8")); return false; }
            if (World.world == null || World.world.isPaused()) { Notify(UILocalization.Tr("世界暂停中，先恢复运行再按 F8", "The world is paused. Resume it before pressing F8")); return false; }

            _caster = pUnit;
            _index = 0;
            _wait = FirstDelay;
            _clock = 0f;
            _pending.Clear();
            _dummy = FindDummy(pUnit);
            if (_dummy == null) _dummy = SpawnDummy(pUnit);
            _active = true;

            Notify(_dummy != null
                ? UILocalization.Tr("开始演武：9 条近战/身法招式依次演示，再按 F8 停止", "Demo started: 9 melee/movement techniques play in order; press F8 to stop")
                : UILocalization.Tr("开始演武：附近没能立起木桩，只演自身动作，再按 F8 停止", "Demo started: no dummy nearby, showing self motion only; press F8 to stop"));
            return true;
        }

        private static void Stop(string pMessage)
        {
            if (_active)
            {
                Code.Core.Safe.Run("TechniqueDemo", () => { ActorMotion.Cancel(_caster); });
                Code.Core.Safe.Run("TechniqueDemo", () => { ActorMotion.Cancel(_dummy); });
                Code.Core.Safe.Run("TechniqueDemo", () => { ActorPosture.Cancel(_caster); });
                Code.Core.Safe.Run("TechniqueDemo", () => { ActorPosture.Cancel(_dummy); });
                Code.Core.Safe.Run("TechniqueDemo", () => { ActionShow.Cancel(_caster); });
            }
            _active = false;
            _caster = null;
            _dummy = null;
            _pending.Clear();
            Notify(pMessage);
        }

        public static void ClearAll()
        {
            _active = false;
            _caster = null;
            _dummy = null;
            _pending.Clear();
            _index = 0;
            _wait = 0f;
            _clock = 0f;
        }

        public static void Tick(float dt)
        {
            if (!_active || dt <= 0f) return;
            if (World.world == null || _caster == null || !_caster.isAlive()) { Stop(UILocalization.Tr("演武结束", "Demo ended")); return; }
            if (_dummy != null && !_dummy.isAlive()) { Stop(UILocalization.Tr("木桩倒下，演武结束", "The dummy fell; demo ended")); return; }

            _clock += dt;
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                Pending p = _pending[i];
                if (_clock < p.At) continue;
                _pending.RemoveAt(i);
                if (p.Victim == null || !p.Victim.isAlive() || p.Level == ImpactLevel.None) continue;
                try
                {
                    CombatImpactPose.Force(p.Victim, p.Dir, p.Level);
                    p.Victim.startShake(0.16f, 0.05f, true, true);
                }
                catch (Exception ex) { Code.Core.Safe.Report("TechniqueDemo", ex); }
            }

            _wait -= dt;
            if (_wait <= 0f) PlayNext();
        }

        private static void PlayNext()
        {
            if (_index >= Plan.Length) { Stop(UILocalization.Tr("演武完成：9 招演示结束", "Demo complete: all 9 techniques shown")); return; }
            Step step = Plan[_index];
            _index++;
            _wait = StepGap;

            TechniqueDef def = TechniqueDb.Get(step.Id);
            if (def == null) { Notify(UILocalization.Tr("名册缺少 " + step.Id + "，跳过", "Missing from roster: " + step.Id + ", skipped")); _wait = 0.2f; return; }

            if (_dummy != null)
            {
                float dist = Vector2.Distance(_caster.current_position, _dummy.current_position);
                if (dist > MaxRange) { Stop(UILocalization.Tr("木桩离得太远，演武结束", "The dummy is too far away; demo ended")); return; }
            }

            bool ok;
            string reason;
            try { ok = TechniqueCaster.CastDemo(_caster, def, _dummy, out reason); }
            catch (Exception ex)
            {
                Code.Core.Safe.Report("TechniqueDemo", ex);
                ok = false;
                reason = ex.Message;
            }
            if (!ok) { Notify(UILocalization.Tr(DisplayName(def) + " 未演示：" + reason, DisplayName(def) + " not shown: " + reason)); _wait = 0.2f; return; }

            string tag = UILocalization.IsEnglishUI
                ? (step.Impact == ImpactLevel.Launch ? " (Launch)"
                    : step.Impact == ImpactLevel.Stagger ? " (Stagger)"
                    : step.Impact == ImpactLevel.Fluster ? " (Fluster)" : " (Mobility)")
                : (step.Impact == ImpactLevel.Launch ? "（击飞）"
                    : step.Impact == ImpactLevel.Stagger ? "（后仰）"
                    : step.Impact == ImpactLevel.Fluster ? "（轻颤）" : "（身法）");
            Notify(_index + "/" + Plan.Length + " " + DisplayName(def) + tag);

            if (step.Impact != ImpactLevel.None && _dummy != null && _dummy.isAlive())
            {
                Vector2 away = _dummy.current_position - _caster.current_position;
                if (away.sqrMagnitude < 0.0001f) away = new Vector2(1f, 0f);
                away.Normalize();
                _pending.Add(new Pending { At = _clock + HitDelay, Victim = _dummy, Dir = away, Level = step.Impact });
            }
        }

        private static Actor FindDummy(Actor pCaster)
        {
            Actor best = null;
            float bestD = 4.5f;
            try
            {
                List<Actor> list = World.world.units.getSimpleList();
                if (list == null) return null;
                for (int i = 0; i < list.Count; i++)
                {
                    Actor a = list[i];
                    if (a == null || a == pCaster || !a.isAlive()) continue;
                    float d = Vector2.Distance(a.current_position, pCaster.current_position);
                    if (d < bestD) { bestD = d; best = a; }
                }
            }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueDemo", ex); }
            return best;
        }

        private static Actor SpawnDummy(Actor pCaster)
        {
            try
            {
                int cx = Mathf.RoundToInt(pCaster.current_position.x);
                int cy = Mathf.RoundToInt(pCaster.current_position.y);
                int[] offsets = { 2, -2, 1, -1 };
                for (int i = 0; i < offsets.Length; i++)
                {
                    WorldTile tile = World.world.GetTileSimple(cx + offsets[i], cy);
                    if (tile == null || tile.Type == null || tile.Type.liquid) continue;
                    Actor a = World.world.units.spawnNewUnitByPlayer("human", tile, pSpawnSound: false);
                    if (a != null && a.isAlive()) return a;
                }
            }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueDemo", ex); }
            return null;
        }

        private static string DisplayName(TechniqueDef pDef)
        {
            if (pDef == null) return string.Empty;
            if (UILocalization.IsEnglishUI && !string.IsNullOrEmpty(pDef.NameEn)) return pDef.NameEn;
            return pDef.NameZh ?? string.Empty;
        }

        private static void Notify(string pMessage)
        {
            try { DSNotificationManager.NotifyInfo(UILocalization.Tr("演武　", "Demo  ") + pMessage); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueDemo", ex); }
        }
    }
}