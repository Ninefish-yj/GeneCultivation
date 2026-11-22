// ============================================================
// 文件: AbilityCodexPanel.SectDisasterTabs.cs
// 职责: 宗门页、灾难页，以及面板通用绘制组件（分隔线/信息行/进度条/跳转）
// ============================================================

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
		int num = _currentFontSize + 6;
		int num2 = _currentFontSize + 8;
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
			GUILayout.Height(Mathf.Max((float)num2, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 10f))
		});
		GUI.color = DSUITheme.AccentCyan;
		if (GUILayout.Button(UILocalization.Get("random_name"), (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(DSGUIStylePool.BtnWidth(80f)),
			GUILayout.Height(Mathf.Max((float)num2, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 10f))
		}))
		{
			_newSectName = SectManager.GenerateRandomSectName();
		}
		GUI.color = Color.white;
		GUI.color = DSUITheme.SuccessGreen;
		if (GUILayout.Button(UILocalization.Get("random_found"), (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(DSGUIStylePool.BtnWidth(100f)),
			GUILayout.Height(Mathf.Max((float)num2, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 10f))
		}))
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
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			// 组织名可点击：点击展开/收起组织详情（含创始人完整称号）
			bool isExpanded = _selectedSectId == item2.Id;
			GUI.color = isExpanded ? DSUITheme.AccentGold : Color.white;
			if (GUILayout.Button("\ud83c\udfdb\ufe0f <b>" + item2.Name + "</b>" + (isExpanded ? " ▲" : " ▼"), GUI.skin.label, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(Mathf.Max((float)(num + 4), Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f)) }))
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
				if (GUILayout.Button(val4.getName(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(Mathf.Max((float)(num - 2), Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f)) }))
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
				// 列表简洁显示：纯名字+境界，不显示称号（称号在组织详情中显示）
				string founderBaseName = Code.Realm.TitleSuffixManager.ExtractBaseName(item2.AncestorName);
				string founderTierName = (item2.AncestorTier > 0) ? UILocalization.GetTierName(item2.AncestorTier) : "";
				string founderDisplay = string.IsNullOrEmpty(founderTierName) ? founderBaseName : string.Format("{0}（{1}）", founderBaseName, founderTierName);
				GUILayout.Label(string.Format(UILocalization.Get("sect_founder"), founderDisplay), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			else
			{
				// 传承断裂：创始人名已失传，显示世界观标记（含断裂次数）
				GUILayout.Label(string.Format(UILocalization.Get("sect_founder_lost"), Mathf.Max(1, item2.Breaks)), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			GUILayout.Label(string.Format(UILocalization.Get("sect_founded"), item2.FoundingYear), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.Label(string.Format(UILocalization.Get("sect_heritage"), item2.HeritageGen), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(UILocalization.Get("sect_members"), item2.MemberIds.Count), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.Label(string.Format(UILocalization.Get("sect_contribution"), item2.TotalContribution), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.EndHorizontal();
			// 展开详情：创始人完整称号（含称号）+ 成员列表
			if (_selectedSectId == item2.Id)
			{
				GUILayout.Space(4f);
				DrawSeparator();
				// 创始人完整称号（含称号，列表中不显示的在这里显示）
				if (!string.IsNullOrEmpty(item2.AncestorName))
				{
					GUILayout.Label(string.Format(UILocalization.Get("sect_founder_full"), item2.AncestorName), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				}
				// 成员列表
				GUILayout.Label(UILocalization.Get("sect_member_list"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				foreach (long memberId in item2.MemberIds)
				{
					Actor member = FindActor(memberId);
					if (member != null)
					{
						int memberRank = Data.CultivationData.GetSectRank(member);
						string memberRankName = memberRank switch
						{
							1 => UILocalization.Get("sect_rank_probation"),
							2 => UILocalization.Get("sect_rank_member"),
							3 => UILocalization.Get("sect_rank_senior"),
							4 => UILocalization.Get("sect_rank_captain"),
							5 => UILocalization.Get("sect_rank_commander"),
							6 => UILocalization.Get("sect_rank_leader"),
							7 => UILocalization.Get("sect_rank_deputy"),
							8 => UILocalization.Get("sect_rank_guardian"),
							9 => UILocalization.Get("sect_rank_advisor"),
							10 => UILocalization.Get("sect_rank_heritor"),
							11 => UILocalization.Get("sect_rank_founder"),
							_ => UILocalization.Get("sect_rank_member")
						};
						GUI.color = DSUITheme.AccentGold;
						if (GUILayout.Button("  " + Code.Realm.TitleSuffixManager.GetBaseName(member) + "（" + memberRankName + "）", GUI.skin.label, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(Mathf.Max((float)(num - 2), Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f)) }))
						{
							ActionLibrary.openUnitWindow(member);
						}
						GUI.color = Color.white;
					}
				}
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
				GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format(UILocalization.Get("rift_info_fmt"), item.Id, item.X, item.Y), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				GUILayout.FlexibleSpace();
				GUI.color = DSUITheme.AccentGold;
				if (GUILayout.Button(UILocalization.Get("jump_btn"), (GUILayoutOption[])(object)new GUILayoutOption[2]
				{
					GUILayout.Width(DSGUIStylePool.BtnWidth(70f)),
					GUILayout.Height(Mathf.Max(20f, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))
				}))
				{
					JumpToPosition(item.X, item.Y);
					SetStatus(string.Format(UILocalization.Get("jump_to_rift"), item.Id));
				}
				GUI.color = Color.white;
				GUILayout.EndHorizontal();
				GUILayout.Label(string.Format(UILocalization.Get("rift_detail_fmt"), item.Power, item.Duration, item.BirthYear), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				float num = Mathf.Clamp01(item.Power / 100f);
				Rect rect = GUILayoutUtility.GetRect(0f, 6f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
				GUI.color = new Color(0.2f, 0.1f, 0.3f);
				GUI.DrawTexture(rect, (Texture)(object)Texture2D.whiteTexture);
				GUI.color = Color.Lerp(new Color(0.5f, 0f, 0.8f), new Color(1f, 0.2f, 0.2f), num);
				GUI.DrawTexture(new Rect((rect).x, (rect).y, (rect).width * num, (rect).height), (Texture)(object)Texture2D.whiteTexture);
				GUI.color = Color.white;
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
		return GUILayout.Button(new GUIContent(UILocalization.Get(textKey), UILocalization.Get(tipKey)), options);
	}

	private void DrawSeparator()
	{
		GUILayout.Space(10f);
		Rect rect = GUILayoutUtility.GetRect(0f, 1f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		Color color = GUI.color;
		GUI.color = DSUITheme.Separator;
		GUI.DrawTexture(rect, (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color;
		GUILayout.Space(10f);
	}

	private void DrawInfoRow(string label, string value, string valueColor = "#6bbfa0", int fontSize = 0)
	{
		// v0.26.48：走样式池（跟随字体倍率），高度由文字实测决定，不再写死 num+8
		int num = ((fontSize > 0) ? fontSize : _currentFontSize);
		// v0.59.13：标签色/默认值色改银灰副标/薄荷，匹配登神录 HUD 皮肤
		string text = "<color=#8a909c>" + label + ":</color> <color=" + valueColor + ">" + value + "</color>";
		GUIStyle st = Code.UI.DSGUIStylePool.Label(num, FontStyle.Normal, true);
		st.richText = true;
		GUILayout.Label(text, st, GUILayout.ExpandWidth(true));
	}

	private void DrawBar(float ratio, Color color)
	{
		ratio = Mathf.Clamp01(ratio);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Box("", (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(150f),
			GUILayout.Height(8f)
		});
		Rect lastRect = GUILayoutUtility.GetLastRect();
		GUI.color = color;
		GUI.DrawTexture(new Rect((lastRect).x + 1f, (lastRect).y + 1f, ((lastRect).width - 2f) * ratio, (lastRect).height - 2f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
	}

	private void SetStatus(string msg)
	{
		_statusMessage = msg;
		_statusTimer = 3f;
	}


	private static List<long> GetActiveIds()
	{
		// v0.47.0：走公开 API，不再每次反射 GetField（原来每个 GUI 事件 2~3 次 GetField + 可能 new List）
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
			catch
			{
			}
		}
		catch (Exception ex)
		{
			DSDebug.Warning("[GeneCultivation] JumpToActor Error: " + ex.Message);
		}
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
		{
			DSDebug.Warning("[GeneCultivation] JumpToPosition Error: " + ex.Message);
		}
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
