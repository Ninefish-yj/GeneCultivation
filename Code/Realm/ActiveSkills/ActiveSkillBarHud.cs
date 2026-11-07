// ============================================================
// 主动技能按钮栏 HUD（v0.39.10）
// 选中单位时，屏幕右侧弹出技能按钮栏，点击释放大招
// ============================================================

using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm.Prototype;
using UnityEngine;

namespace Code.Realm.ActiveSkills
{
    public static class ActiveSkillBarHud
    {
        // 按钮尺寸
        private const float BTN_SIZE = 56f;
        private const float BTN_GAP = 8f;
        private const float MARGIN_RIGHT = 20f;
        private const float MARGIN_TOP = 120f;

        // 目标选择状态
        private static ActiveSkillType? _pendingSkill = null;

        /// <summary>OnGUI 入口</summary>
        public static void OnGUI()
        {
            try
            {
                // 获取当前选中的单位
                var selected = SelectedObjects.getSelectedNanoObject() as Actor;
                if (selected == null || !selected.isAlive())
                {
                    _pendingSkill = null;
                    return;
                }

                // 只显示给有境界的修者（8阶以上才解锁主动技能）
                int tier = CultivationData.GetRealmTier(selected);
                if (tier < 8)
                {
                    _pendingSkill = null;
                    return;
                }

                // 获取已解锁技能
                var unlocked = ActiveSkillRegistry.GetUnlockedSkills(selected);
                if (unlocked.Count == 0)
                {
                    _pendingSkill = null;
                    return;
                }

                DrawSkillBar(unlocked, selected);
                DrawTargetSelectionHint();
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[ActiveSkillHUD] 异常: " + e.Message);
            }
        }

        /// <summary>画技能按钮栏</summary>
        private static void DrawSkillBar(List<ActiveSkillType> skills, Actor caster)
        {
            float startY = MARGIN_TOP;
            float startX = Screen.width - MARGIN_RIGHT - BTN_SIZE;

            for (int i = 0; i < skills.Count; i++)
            {
                var type = skills[i];
                var def = ActiveSkillRegistry.Get(type);
                if (def == null) continue;

                Rect btnRect = new Rect(startX, startY + i * (BTN_SIZE + BTN_GAP), BTN_SIZE, BTN_SIZE);

                // 检查是否可用
                bool canCast = ActiveSkillManager.CanCast(caster, type);
                float cdRemaining = ActiveSkillManager.GetCooldownRemaining(caster, type);
                bool onCooldown = cdRemaining > 0f;

                // 按钮背景
                Color bgColor = canCast
                    ? new Color(0.25f, 0.35f, 0.55f, 0.9f)
                    : new Color(0.2f, 0.2f, 0.2f, 0.7f);
                GUI.backgroundColor = bgColor;

                // 高亮待释放的技能
                if (_pendingSkill == type)
                {
                    GUI.backgroundColor = new Color(0.86f, 0.66f, 0.16f, 0.95f);
                }

                GUIStyle btnStyle = new GUIStyle(GUI.skin.box);
                btnStyle.alignment = TextAnchor.MiddleCenter;
                btnStyle.fontSize = 10;
                btnStyle.normal.textColor = Color.white;

                // 按钮文字（技能名首字）
                string btnText = def.NameZh.Substring(0, 1);
                GUI.Box(btnRect, btnText, btnStyle);

                // 冷却遮罩（黑半透明）
                if (onCooldown)
                {
                    float cdRatio = cdRemaining / def.Cooldown;
                    Rect cdRect = new Rect(btnRect.x, btnRect.y, btnRect.width, btnRect.height * cdRatio);
                    GUI.color = new Color(0f, 0f, 0f, 0.6f);
                    GUI.DrawTexture(cdRect, Texture2D.whiteTexture);
                    GUI.color = Color.white;

                    // 冷却数字
                    GUIStyle cdStyle = new GUIStyle(GUI.skin.label);
                    cdStyle.alignment = TextAnchor.MiddleCenter;
                    cdStyle.fontSize = 12;
                    cdStyle.fontStyle = FontStyle.Bold;
                    cdStyle.normal.textColor = Color.white;
                    GUI.Label(btnRect, Mathf.Ceil(cdRemaining).ToString(), cdStyle);
                }

                // 点击检测
                if (GUI.Button(btnRect, "", GUIStyle.none))
                {
                    if (canCast)
                    {
                        OnSkillButtonClicked(type);
                    }
                }

                GUI.backgroundColor = Color.white;
            }
        }

        /// <summary>画目标选择提示</summary>
        private static void DrawTargetSelectionHint()
        {
            if (_pendingSkill == null) return;

            var def = ActiveSkillRegistry.Get(_pendingSkill.Value);
            if (def == null) return;

            // 屏幕底部提示文字
            GUIStyle hintStyle = new GUIStyle(GUI.skin.label);
            hintStyle.alignment = TextAnchor.LowerCenter;
            hintStyle.fontSize = 14;
            hintStyle.normal.textColor = new Color(1f, 0.9f, 0.5f, 1f);

            Rect hintRect = new Rect(0, Screen.height - 80, Screen.width, 40);
            GUI.Label(hintRect, $"点击目标释放【{def.NameZh}】（右键取消）", hintStyle);
        }

        /// <summary>技能按钮点击</summary>
        private static void OnSkillButtonClicked(ActiveSkillType type)
        {
            // 如果是自身增益类技能，直接释放
            var def = ActiveSkillRegistry.Get(type);
            if (def == null) return;

            // 自身增益类不需要选目标
            bool isSelfBuff = type == ActiveSkillType.BloodBerserk || type == ActiveSkillType.ShadowClone;
            if (isSelfBuff)
            {
                var selected = SelectedObjects.getSelectedNanoObject() as Actor;
                if (selected != null)
                {
                    ActiveSkillManager.Cast(selected, type, null);
                }
                return;
            }

            // 否则进入目标选择模式
            if (_pendingSkill == type)
            {
                _pendingSkill = null;   // 再点一下取消
            }
            else
            {
                _pendingSkill = type;
            }
        }

        /// <summary>世界地图点击处理（由 MapClickPatch 调用）</summary>
        public static void OnMapClicked(Actor clickedActor)
        {
            if (_pendingSkill == null) return;
            if (clickedActor == null) return;

            var caster = SelectedObjects.getSelectedNanoObject() as Actor;
            if (caster == null) return;

            // 释放技能
            ActiveSkillManager.Cast(caster, _pendingSkill.Value, clickedActor);
            _pendingSkill = null;
        }

        /// <summary>右键取消目标选择</summary>
        public static void OnRightClick()
        {
            _pendingSkill = null;
        }
    }
}
