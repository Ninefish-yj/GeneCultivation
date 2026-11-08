// ============================================================
// 主动技能按钮栏 HUD（v0.39.10）
// 有可用单位时弹出技能按钮栏，点击释放大招
// v0.39.21：按钮栏定位跟"被操控单位"（ControllableUnit）走；
//           没有操控单位时退回当前选中单位
// v0.39.22：归属单位统一由 GetSubject() 解析；8 个按钮改横排，
//           右侧放不下自动翻到单位左侧，不再被屏幕底边 clamp 拉起
// v0.39.23：显示口径收紧——只在"有被操控单位"时显示，
//           选中 Actor 但未操控不再弹栏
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
        private const float OFFSET_X = 80f;   // 按钮栏在单位右边偏移多少
        private const float OFFSET_Y = -30f;  // 按钮栏在单位垂直偏移多少

        // 目标选择状态
        private static ActiveSkillType? _pendingSkill = null;

        /// <summary>OnGUI 入口</summary>
        public static void OnGUI()
        {
            try
            {
                // Worldfall 兼容层：Worldfall 加载后技能由它的魔法面板显示，本模组不画按钮栏
                if (Code.Integration.WorldfallBridge.UseWorldfallPanel)
                {
                    _pendingSkill = null;
                    return;
                }

                // 归属单位：只认被操控单位，未操控不显示
                var subject = GetSubject();
                if (subject == null)
                {
                    _pendingSkill = null;
                    return;
                }

                // 获取已解锁技能
                var unlocked = ActiveSkillRegistry.GetUnlockedSkills(subject);
                if (unlocked.Count == 0)
                {
                    _pendingSkill = null;
                    return;
                }

                DrawSkillBar(unlocked, subject);
                DrawTargetSelectionHint();
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[ActiveSkillHUD] 异常: " + e.Message);
            }
        }

        /// <summary>
        /// 技能栏归属单位：只认"被操控单位"（摇杆操控的那个）。
        /// 没有操控单位（哪怕选中的是 Actor）一律返回 null → 整条栏不显示。
        /// 选中树/石头等非 Actor 不影响已操控单位的技能栏。
        /// </summary>
        private static Actor GetSubject()
        {
            if (!ControllableUnit.isControllingUnit())
            {
                return null;
            }

            var controlled = ControllableUnit.getControllableUnit();
            if (controlled == null || !controlled.isAlive())
            {
                return null;
            }
            return controlled;
        }

        /// <summary>画技能按钮栏（subject 决定技能数据，也决定画在哪）</summary>
        private static void DrawSkillBar(List<ActiveSkillType> skills, Actor subject)
        {
            // 把归属单位的世界坐标转成屏幕坐标（Actor 没有 x/y，用 current_position）
            Vector3 worldPos = new Vector3(subject.current_position.x, subject.current_position.y, 0f);
            Vector3 screenPos = World.world.camera.WorldToScreenPoint(worldPos);

            // 横排一整条：n 个按钮 + (n-1) 个间隔
            int count = skills.Count;
            float barWidth = count * BTN_SIZE + Mathf.Max(0, count - 1) * BTN_GAP;

            // OnGUI 坐标系是左上角 (0,0)，Unity 屏幕坐标系是左下角 (0,0)，需要翻转 Y
            float guiX = screenPos.x + OFFSET_X;
            float guiY = Screen.height - screenPos.y + OFFSET_Y;

            // 右边放不下就翻到单位左侧，再统一夹进屏幕内
            if (guiX + barWidth > Screen.width - 10f)
            {
                guiX = screenPos.x - barWidth - OFFSET_X;
            }
            guiX = Mathf.Clamp(guiX, 10f, Mathf.Max(10f, Screen.width - barWidth - 10f));
            guiY = Mathf.Clamp(guiY, 10f, Mathf.Max(10f, Screen.height - BTN_SIZE - 10f));

            for (int i = 0; i < count; i++)
            {
                var type = skills[i];
                var def = ActiveSkillRegistry.Get(type);
                if (def == null) continue;

                Rect btnRect = new Rect(guiX + i * (BTN_SIZE + BTN_GAP), guiY, BTN_SIZE, BTN_SIZE);

                // 检查是否可用
                bool canCast = ActiveSkillManager.CanCast(subject, type);
                float cdRemaining = ActiveSkillManager.GetCooldownRemaining(subject, type);
                bool onCooldown = cdRemaining > 0f;

                // 用原版 button 样式（金色边框+图标背景）
                GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
                btnStyle.alignment = TextAnchor.MiddleCenter;
                btnStyle.fontSize = 14;
                btnStyle.fontStyle = FontStyle.Bold;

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
                var subject = GetSubject();
                if (subject != null)
                {
                    ActiveSkillManager.Cast(subject, type, null);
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

            var caster = GetSubject();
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
