
using System;
using System.Collections.Generic;
using Code.UI;
using System.Reflection;
using Code.Combat;
using Code.Core;
using Code.Data;
using Code.Disaster;
using Code.Dimension;
using Code.Realm;
using Code.Sect;
using Code.Traits;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityCodexPanel
    {
	private void DrawTabSect()
	{
		// 新版超能组织面板（总览/成员/研究/行动/关系/传承），实现在 AbilityCodexPanel.OrgPanel.cs
		DrawOrgPanel();
	}

	private void DrawTabDisaster()
	{
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
		DrawPageIntro(UILocalization.Get(TabKeys[(int)Tab.Disaster]), Bi(UILocalization.Get("codex_world_threat"), "Records of world-threatening disasters"));
		GUILayout.BeginVertical(CosmicWidgets.PanelStyle());
		float barrierIntegrity = DisasterManager.GetBarrierIntegrity();
		float barrierDecayRate = DisasterManager.GetBarrierDecayRate();
		List<VoidRift> activeRifts = DisasterManager.GetActiveRifts();
		DSGUIHelper.ColoredLabel(UILocalization.Get("heaven_barrier"), CosmicCanvas.Gold, _currentFontSize, FontStyle.Bold);
		GUILayout.Space(SpacingSmall);
		GUILayout.Label(string.Format(UILocalization.Get("barrier_integrity_fmt"), barrierIntegrity, DisasterManager.GetBarrierStatus()), DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.Space(SpacingMedium);
		DrawBar(barrierIntegrity / 100f, (barrierIntegrity >= 60f) ? Color.green : ((barrierIntegrity >= 30f) ? Color.yellow : Color.red));
		GUILayout.Space(SpacingMedium);
		DrawMetricPair(string.Format(UILocalization.Get("annual_decay_fmt"), barrierDecayRate),
			string.Format(UILocalization.Get("rift_threshold"), DisasterManager.GetRiftSpawnThreshold()),
			DSUITheme.SecondaryText, _currentFontSize - 1);
		GUILayout.EndVertical();
		GUILayout.Space(SpacingMedium);
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("void_rifts_fmt"), activeRifts.Count), CosmicCanvas.Gold, _currentFontSize, FontStyle.Bold);
		GUILayout.Space(SpacingSmall);
		if (activeRifts.Count == 0)
		{
			GUILayout.Label(UILocalization.Get("no_rifts"), DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		else
		{
			foreach (VoidRift item in activeRifts)
			{
				GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), Array.Empty<GUILayoutOption>());
				string title = string.Format(UILocalization.Get("rift_info_fmt"), item.Id, item.X, item.Y);
				string jump = UILocalization.Get("jump_btn");
				float buttonWidth = Mathf.Min(CodexCardWidth, CosmicWidgets.PillW(_currentFontSize - 2, jump, 64f));
				GUIStyle heading = DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Bold, true, TextAnchor.MiddleLeft);
				bool inline = heading.CalcSize(new GUIContent(title)).x + SpacingMedium + buttonWidth <= CodexCardWidth;
				if (inline) GUILayout.BeginHorizontal();
				GUILayout.Label(title, heading, GUILayout.ExpandWidth(true));
				GUILayout.Space(SpacingMedium);
				if (SizedButton(jump, _currentFontSize - 2, false, buttonWidth))
				{
					JumpToPosition(item.X, item.Y);
					SetStatus(string.Format(UILocalization.Get("jump_to_rift"), item.Id));
				}
				if (inline) GUILayout.EndHorizontal();
				GUILayout.Space(SpacingMedium);
				GUILayout.Label(string.Format(UILocalization.Get("rift_detail_fmt"), item.Power, item.Duration, item.BirthYear), DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				GUILayout.Space(SpacingSmall);
				float num = Mathf.Clamp01(item.Power / 100f);
				float rH = Mathf.Max(5f, UIScale.Px(6f));
				Rect rect = GUILayoutUtility.GetRect(0f, rH, GUILayout.ExpandWidth(true), GUILayout.Height(rH));
				CosmicWidgets.ProgressTrack(rect, num,
					Color.Lerp(new Color(0.62f, 0.35f, 0.92f), CosmicCanvas.Danger, num));
				GUILayout.EndVertical();
				GUILayout.Space(SpacingMedium);
			}
		}
		DrawSeparator();
		for (int i = 1; i <= 4; i++)
		{
			if (i > 1) GUILayout.Space(SpacingMedium);
			DSGUIHelper.ColoredLabel(UILocalization.Get("disaster_" + i), DSUITheme.SecondaryText, _currentFontSize - 1);
		}
		Code.UI.DSUIScroll.End();
	}

	private bool TipButton(string textKey, string tipKey, params GUILayoutOption[] options)
	{
		bool hit = PillBtn(UILocalization.Get(textKey), _currentFontSize - 2);
		if (hit) return true;
		Rect last = GUILayoutUtility.GetLastRect();
		if (last.Contains(Event.current != null ? Event.current.mousePosition : Vector2.zero))
			GUI.tooltip = UILocalization.Get(tipKey);
		return false;
	}

	private void DrawSeparator()
	{
		GUILayout.Space(SpacingMedium);
		Rect rect = GUILayoutUtility.GetRect(0f, 1f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		Color color = GUI.color;
		GUI.color = CosmicCanvas.Hairline;
		GUI.DrawTexture(rect, (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color;
		GUILayout.Space(SpacingMedium);
	}

	private void DrawInfoRow(string label, string value, string valueColor = "#6bbfa0", int fontSize = 0)
	{
		int num = ((fontSize > 0) ? fontSize : _currentFontSize);
		string text = "<color=#8a909c>" + label + ":</color> <color=" + valueColor + ">" + value + "</color>";
		GUIStyle st = DSGUIStylePool.LabelRich(num, FontStyle.Normal, true, TextAnchor.UpperLeft);
		GUILayout.Label(text, st, GUILayout.ExpandWidth(true));
	}

	/// <summary>组织等级行：等级名、库藏、距下一级进度条与缺口。</summary>
	private void DrawSectLevelRow(SectData sect)
	{
		if (sect == null) return;
		int level = SectManager.GetSectLevel(sect);
		float power = SectManager.GetPower(sect);
		bool maxLevel = level >= SectLevel.MaxLevel;
		float nextReq = maxLevel ? SectLevel.GetInfo(level).PowerRequired : SectLevel.GetInfo(level + 1).PowerRequired;
		float ratio = maxLevel ? 1f : Mathf.Clamp01(power / Mathf.Max(1f, nextReq));

		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		DrawInfoRow(UILocalization.Get("sect_level_label"),
			string.Format(UILocalization.Get("sect_level_fmt"), level, UILocalization.Get("sect_level_name_" + level)), "#FFD700");
		DrawInfoRow(UILocalization.Get("sect_treasury_label"), sect.Treasury.ToString("F0"), "#6bbfa0");
		GUILayout.EndHorizontal();
		DrawBar(ratio, maxLevel ? DSUITheme.AccentGold : DSUITheme.AccentGold);
		if (!maxLevel)
		{
			GUILayout.Label(string.Format(UILocalization.Get("sect_level_next_fmt"),
				SectLevel.GetNextGap(level, power).ToString("F0"), UILocalization.Get("sect_level_name_" + (level + 1))),
				DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
	}

	private void DrawBar(float ratio, Color color)
	{
		ratio = Mathf.Clamp01(ratio);
		float h = Mathf.Max(5f, UIScale.Px(6f));
		Rect slot = GUILayoutUtility.GetRect(0f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
		CosmicWidgets.ProgressTrack(slot, ratio, color);
	}

	private void SetStatus(string msg)
	{
		_statusMessage = msg;
		_statusTimer = 3f;
	}


	private static List<long> GetActiveIds()
	{
		return AnnualTickManager.GetActiveCultivatorIds() ?? new List<long>();
	}

	private void JumpToActor(Actor actor)
	{
		if (actor == null)
		{
			return;
		}
		try
		{
			JumpToPosition(((BaseSimObject)actor).current_position.x, ((BaseSimObject)actor).current_position.y);
			try
			{
				if (World.world != null && World.world.units != null)
				{
					FieldInfo field = typeof(World).GetField("selected_actor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null)
					{
						field.SetValue(World.world, actor);
					}
				}
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityCodexPanel", __safeEx); }
		}
		catch (Exception ex)
		{ Code.Core.Safe.Report("AbilityCodexPanel", ex); }
	}

	private void JumpToPosition(float x, float y)
	{
		try
		{
			if (Camera.main != null)
			{
				Vector3 position = new Vector3(x, y, ((Component)Camera.main).transform.position.z);
				((Component)Camera.main).transform.position = position;
			}
			if (!(MapBox.instance != null))
			{
				return;
			}
			FieldInfo field = typeof(MapBox).GetField("mainCamera", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				object value = field.GetValue(MapBox.instance);
				Camera val = (Camera)((value is Camera) ? value : null);
				if (val != null)
				{
					((Component)val).transform.position = new Vector3(x, y, ((Component)val).transform.position.z);
				}
			}
		}
		catch (Exception ex)
		{ Code.Core.Safe.Report("AbilityCodexPanel", ex); }
	}

	private static Actor FindActor(long id)
	{
		return SystemManagerExtensions.FindActorById(id);
	}

	private static string GetTierName(int tier)
	{
		return UILocalization.GetTierName(tier);
	}

    }
}
