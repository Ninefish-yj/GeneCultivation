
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
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
		List<SectData> allSects = SectManager.GetAllSects();
		float num3 = Mathf.Clamp(((_windowRect).width - NavWidth - LeftPanelWidth) * 0.25f, 100f, 200f);
		GUILayout.Label(string.Format(UILocalization.Get("sect_total_fmt"), allSects.Count), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		int num4 = 0;
		foreach (SectData item in allSects)
		{
			num4 += item.MemberIds.Count;
			}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		DrawInfoRow("\ud83d\udccb " + UILocalization.Get("total_members"), num4.ToString(), "#FFD700");
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label("\ud83c\udfdb\ufe0f " + UILocalization.Get("found_sect_title"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		_newSectName = GUILayout.TextField(_newSectName, (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(num3),
			GUILayout.Height(UIScale.FitRow(_currentFontSize, 24f, 2f))
		});
		GUI.color = Color.white;
		if (PillBtn(UILocalization.Get("random_name"), _currentFontSize - 2, false, 76f))
		{
			_newSectName = SectManager.GenerateRandomSectName();
		}
		GUI.color = Color.white;
		GUI.color = Color.white;
		if (PillBtn(UILocalization.Get("random_found"), _currentFontSize - 2, true, 96f))
		{
			List<Actor> list = new List<Actor>();
			foreach (long activeId in GetActiveIds())
			{
				Actor val = FindActor(activeId);
				if (val != null)
				{
					int realmTier = CultivationData.GetRealmTier(val);
					string sectId = CultivationData.GetSectId(val);
					if (realmTier >= 1 && string.IsNullOrEmpty(sectId))
					{
						list.Add(val);
					}
				}
			}
			if (list.Count > 0)
			{
				Actor val2 = list[UnityEngine.Random.Range(0, list.Count)];
				string text = (string.IsNullOrEmpty(_newSectName) || _newSectName == UILocalization.Get("new_sect_name")) ? SectManager.GenerateRandomSectName() : _newSectName;
				SectData sectData = SectManager.FoundSect(val2, text);
				SetStatus((sectData != null) ? string.Format(UILocalization.Get("sect_founded_by"), Code.Realm.TitleSuffixManager.GetBaseName(val2), text) : UILocalization.Get("found_fail"));
				_newSectName = "";
			}
			else
			{
				SetStatus(UILocalization.Get("no_available_user"));
			}
		}
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label(string.Format("\ud83c\udfdb\ufe0f {0} ({1})", UILocalization.Get("sect_list"), allSects.Count), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		if (allSects.Count == 0)
		{
			GUILayout.Label(UILocalization.Get("no_sect_hint"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		foreach (SectData item2 in allSects)
		{
			GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			bool isExpanded = _selectedSectId == item2.Id;
			GUI.color = isExpanded ? DSUITheme.AccentGold : Color.white;
			GUIStyle sectHeadStyle = DSGUIStylePool.LabelRich(_currentFontSize, FontStyle.Normal, false, TextAnchor.MiddleLeft);
			if (GUILayout.Button("\ud83c\udfdb\ufe0f <b>" + item2.Name + "</b>" + (isExpanded ? " ▲" : " ▼"), sectHeadStyle, GUILayout.Height(UIScale.FitRow(_currentFontSize, 24f, 2f))))
			{
				_selectedSectId = isExpanded ? null : item2.Id;
			}
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			Actor val4 = FindActor(item2.MasterId);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(UILocalization.Get("sect_leader"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			if (val4 != null)
			{
				GUI.color = DSUITheme.AccentGold;
				if (GUILayout.Button(val4.getName(), DSGUIStylePool.Button(_currentFontSize), GUILayout.Height(UIScale.FitRow(_currentFontSize, 22f, 0f))))
				{
					ActionLibrary.openUnitWindow(val4);
				}
				GUI.color = Color.white;
			}
			else
			{
				GUILayout.Label(UILocalization.Get("none_label"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			GUILayout.FlexibleSpace();
			if (!string.IsNullOrEmpty(item2.AncestorName))
			{
				string founderBaseName = Code.Realm.TitleSuffixManager.ExtractBaseName(item2.AncestorName);
				string founderTierName = (item2.AncestorTier > 0) ? UILocalization.GetTierName(item2.AncestorTier) : "";
				string founderDisplay = string.IsNullOrEmpty(founderTierName) ? founderBaseName : string.Format("{0}（{1}）", founderBaseName, founderTierName);
				GUILayout.Label(string.Format(UILocalization.Get("sect_founder"), founderDisplay), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			else
			{
				GUILayout.Label(string.Format(UILocalization.Get("sect_founder_lost"), Mathf.Max(1, item2.Breaks)), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			GUILayout.Label(string.Format(UILocalization.Get("sect_founded"), item2.FoundingYear), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.Label(string.Format(UILocalization.Get("sect_heritage"), item2.HeritageGen), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(UILocalization.Get("sect_members"), item2.MemberIds.Count), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.Label(string.Format(UILocalization.Get("sect_contribution"), SectManager.GetMemberContributionSum(item2)), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.EndHorizontal();
			DrawSectLevelRow(item2);
			if (_selectedSectId == item2.Id)
			{
				GUILayout.Space(4f);
				DrawSeparator();
				if (!string.IsNullOrEmpty(item2.AncestorName))
				{
					GUILayout.Label(string.Format(UILocalization.Get("sect_founder_full"), item2.AncestorName), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				}
				GUILayout.Label(UILocalization.Get("sect_member_list"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				foreach (long memberId in item2.MemberIds)
				{
					Actor member = FindActor(memberId);
					if (member == null) continue;
					int memberRank = Data.CultivationData.GetSectRank(member);
					string memberRankName = SectManager.GetRankName(memberRank);
					float memberContrib = Data.CultivationData.GetSectContribution(member);
					bool isLeader = item2.MasterId == memberId;

					GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
					GUI.color = DSUITheme.AccentGold;
					if (GUILayout.Button("  " + Code.Realm.TitleSuffixManager.GetBaseName(member) + "（" + memberRankName + "）· " +
						string.Format(UILocalization.Get("sect_contribution_short"), memberContrib.ToString("F0")),
						DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, false, TextAnchor.MiddleLeft),
						GUILayout.Height(UIScale.FitRow(_currentFontSize, 22f, 0f)), GUILayout.ExpandWidth(true)))
					{
						ActionLibrary.openUnitWindow(member);
					}
					GUI.color = Color.white;
					if (!isLeader)
					{
						if (PillBtn(UILocalization.Get("sect_btn_appoint"), _currentFontSize - 2, false, 64f)) TryAppointMember(member);
						if (PillBtn(UILocalization.Get("sect_btn_expel"), _currentFontSize - 2, false, 60f)) ExpelMember(member);
					}
					GUILayout.EndHorizontal();
				}

				GUILayout.Space(4f);
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (PillBtn(UILocalization.Get("sect_btn_challenge"), _currentFontSize - 2, true, 80f)) ChallengeRival(item2);
				if (PillBtn(UILocalization.Get("sect_btn_abdicate"), _currentFontSize - 2, false, 80f)) AbdicateSectLeader(item2);
				GUILayout.EndHorizontal();
				GUILayout.Label(UILocalization.Get("sect_contrib_help"), DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			GUILayout.Space(12f);
			GUILayout.EndVertical();
		}
			Code.UI.DSUIScroll.End();
		}

	private void DrawTabDisaster()
	{
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
		float barrierIntegrity = DisasterManager.GetBarrierIntegrity();
		float barrierDecayRate = DisasterManager.GetBarrierDecayRate();
		List<VoidRift> activeRifts = DisasterManager.GetActiveRifts();
		GUILayout.Label(UILocalization.Get("heaven_barrier"), DSGUIStylePool.Label(12, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
		GUILayout.Label(string.Format(UILocalization.Get("barrier_integrity_fmt"), barrierIntegrity, DisasterManager.GetBarrierStatus()), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		DrawBar(barrierIntegrity / 100f, (barrierIntegrity >= 60f) ? Color.green : ((barrierIntegrity >= 30f) ? Color.yellow : Color.red));
		GUILayout.Label(string.Format(UILocalization.Get("annual_decay_fmt"), barrierDecayRate), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.Label(string.Format(UILocalization.Get("rift_threshold"), DisasterManager.GetRiftSpawnThreshold()), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.Space(12f);
		DrawSeparator();
		GUILayout.Label(string.Format(UILocalization.Get("void_rifts_fmt"), activeRifts.Count), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		if (activeRifts.Count == 0)
		{
			GUILayout.Label(UILocalization.Get("no_rifts"), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		else
		{
			foreach (VoidRift item in activeRifts)
			{
				GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format(UILocalization.Get("rift_info_fmt"), item.Id, item.X, item.Y), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				GUILayout.FlexibleSpace();
				GUI.color = Color.white;
				if (PillBtn(UILocalization.Get("jump_btn"), _currentFontSize - 2, false, 64f))
				{
					JumpToPosition(item.X, item.Y);
					SetStatus(string.Format(UILocalization.Get("jump_to_rift"), item.Id));
				}
				GUI.color = Color.white;
				GUILayout.EndHorizontal();
				GUILayout.Label(string.Format(UILocalization.Get("rift_detail_fmt"), item.Power, item.Duration, item.BirthYear), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				float num = Mathf.Clamp01(item.Power / 100f);
				float rH = Mathf.Max(5f, UIScale.Px(6f));
				Rect rect = GUILayoutUtility.GetRect(0f, rH, GUILayout.ExpandWidth(true), GUILayout.Height(rH));
				CosmicWidgets.ProgressTrack(rect, num,
					Color.Lerp(new Color(0.62f, 0.35f, 0.92f), CosmicCanvas.Danger, num));
				GUILayout.EndVertical();
				GUILayout.Space(10f);
			}
		}
		GUILayout.Space(12f);
		DrawSeparator();
		GUIStyle disasterS = DSGUIStylePool.Label(12, FontStyle.Normal, true);
		GUILayout.Label(UILocalization.Get("disaster_1"), disasterS, GUILayout.ExpandWidth(true));
		GUILayout.Label(UILocalization.Get("disaster_2"), disasterS, GUILayout.ExpandWidth(true));
		GUILayout.Label(UILocalization.Get("disaster_3"), disasterS, GUILayout.ExpandWidth(true));
		GUILayout.Label(UILocalization.Get("disaster_4"), disasterS, GUILayout.ExpandWidth(true));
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
		GUILayout.Space(10f);
		Rect rect = GUILayoutUtility.GetRect(0f, 1f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		Color color = GUI.color;
		GUI.color = CosmicCanvas.Hairline;
		GUI.DrawTexture(rect, (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color;
		GUILayout.Space(10f);
	}

	private void DrawInfoRow(string label, string value, string valueColor = "#6bbfa0", int fontSize = 0)
	{
		int num = ((fontSize > 0) ? fontSize : _currentFontSize);
		string text = "<color=#8a909c>" + label + ":</color> <color=" + valueColor + ">" + value + "</color>";
		GUIStyle st = Code.UI.DSGUIStylePool.Label(num, FontStyle.Normal, true);
		st.richText = true;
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
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		float h = Mathf.Max(5f, UIScale.Px(6f));
		float w = Mathf.Min(150f, Mathf.Max(60f, UIScale.Px(150f)));
		Rect slot = GUILayoutUtility.GetRect(w, h, GUILayout.Width(w), GUILayout.Height(h));
		CosmicWidgets.ProgressTrack(slot, ratio, color);
		GUILayout.EndHorizontal();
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
