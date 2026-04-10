using System;
using System.Collections.Generic;
using MelonLoader;
using UnityEngine;
using UnityEngine.EventSystems;

namespace HeartopiaMod;

public static class InsectFarm
{
	private static bool insectFarmEnabled = false;

	private static float insectTeleportCooldown = 1.5f;

	private static bool autoInsectFarmAutoStopEnabled = false;

	private static int autoInsectFarmAutoStopHours = 0;

	private static int autoInsectFarmAutoStopMinutes = 0;

	private static int autoInsectFarmAutoStopSeconds = 0;

	private static string autoInsectFarmAutoStopHoursInput = "0";

	private static string autoInsectFarmAutoStopMinutesInput = "0";

	private static string autoInsectFarmAutoStopSecondsInput = "0";

	private static float autoInsectFarmAutoStopAt = -1f;

	private const float insectSimDuration = 0.6f;

	private static float insectTeleportOffset = 1f;

	private static float insectScanTimeout = 10f;

	private static List<Vector3> patrolLocations = new List<Vector3>
	{
		new Vector3(72.63f, 25.59f, -2.451f),
		new Vector3(65.529f, 26.348f, 32.722f),
		new Vector3(69.554f, 23.489f, 70.941f),
		new Vector3(13.055f, 25.171f, 79.288f),
		new Vector3(-22.724f, 23.678f, 88.086f),
		new Vector3(-54.698f, 21.164f, 86.624f),
		new Vector3(-97.321f, 20.629f, 113.111f),
		new Vector3(-91.336f, 25.547f, 69.312f),
		new Vector3(-109.31f, 19.931f, -40.587f),
		new Vector3(-90.82f, 19.002f, -96.76f),
		new Vector3(-82.552f, 27.026f, -153.556f),
		new Vector3(-21.354f, 15.274f, -101.155f),
		new Vector3(9.246f, 14.482f, -132.875f),
		new Vector3(58.208f, 19.692f, -137.3f),
		new Vector3(107.229f, 19.699f, -135.771f),
		new Vector3(158.384f, 24.081f, -97.293f),
		new Vector3(150.486f, 21.504f, -52.707f),
		new Vector3(185.881f, 20.919f, -20.343f),
		new Vector3(207.724f, 21.619f, 62.205f),
		new Vector3(170.22f, 31.484f, 89.347f),
		new Vector3(113.93f, 20.028f, 116.534f),
		new Vector3(50.2f, 22.68f, 165.194f),
		new Vector3(11.113f, 24.039f, 229.267f),
		new Vector3(-19.243f, 28.761f, 208.386f),
		new Vector3(-52.12f, 31.123f, 212.418f),
		new Vector3(-81.265f, 31.086f, 186.662f),
		new Vector3(-129.224f, 35.219f, 219.063f),
		new Vector3(-146.526f, 27.472f, 181.798f),
		new Vector3(-185.296f, 23.685f, 104.815f),
		new Vector3(-238.499f, 35.778f, 18.708f),
		new Vector3(-194.233f, 19.75f, -12.592f),
		new Vector3(-184.032f, 25.326f, -87.924f),
		new Vector3(-136.144f, 17.994f, -136.361f),
		new Vector3(-3.093f, 23.28f, 156.825f)
	};

	private static int patrolIndex = 0;

	private static float lastPatrolTeleportTime = 0f;

	private static float lastTeleportTime = 0f;

	private static bool insectSimulating = false;

	private static float insectSimStart = 0f;

	private static int insectSimFrame = 0;

	private static bool wasHostPaused = false;

	public static bool IsEnabled => insectFarmEnabled;

	public static float GetTeleportCooldown()
	{
		return insectTeleportCooldown;
	}

	public static void SetTeleportCooldown(float v)
	{
		insectTeleportCooldown = v;
	}

	public static float GetScanTimeout()
	{
		return insectScanTimeout;
	}

	public static void SetScanTimeout(float v)
	{
		insectScanTimeout = v;
	}

	public static float GetTeleportOffset()
	{
		return insectTeleportOffset;
	}

	public static void SetTeleportOffset(float v)
	{
		insectTeleportOffset = v;
	}

	public static float GetCatchCooldown()
	{
		return GetTeleportCooldown();
	}

	public static void SetCatchCooldown(float v)
	{
		SetTeleportCooldown(v);
	}

	public static float GetScanRange()
	{
		return GetScanTimeout();
	}

	public static void SetScanRange(float v)
	{
		SetScanTimeout(v);
	}

	public static int GetBatchSize()
	{
		return 1;
	}

	public static void SetBatchSize(int v)
	{
	}

	public static float DrawTab(HeartopiaComplete host, int startY)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			fontSize = 12
		};
		if (host.UI_DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 35f), "Equip Net"))
		{
			host.StartToolEquipRequest(2);
		}
		num += 45;
		string label = (insectFarmEnabled ? "DISABLE INSECT CATCHING" : "ENABLE INSECT CATCHING");
		if (host.UI_DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 40f), label))
		{
			insectFarmEnabled = !insectFarmEnabled;
			host.UI_AddMenuNotification("Insect Farm " + (insectFarmEnabled ? "Enabled" : "Disabled"), insectFarmEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			if (insectFarmEnabled)
			{
				host.showInsectRadar = true;
				host.isRadarActive = true;
				host.RunRadar();
				int num2 = GetAutoInsectFarmAutoStopSeconds();
				if (autoInsectFarmAutoStopEnabled && num2 > 0)
				{
					autoInsectFarmAutoStopAt = Time.unscaledTime + (float)num2;
					host.UI_AddMenuNotification("Insect Farm auto-stop set: " + host.FormatDurationHms(num2), new Color(0.55f, 0.88f, 1f));
				}
				else
				{
					autoInsectFarmAutoStopAt = -1f;
				}
			}
			else
			{
				host.showInsectRadar = false;
				autoInsectFarmAutoStopAt = -1f;
			}
		}
		num += 50;
		GUI.Label(new Rect(20f, (float)num, 360f, 24f), "Status: " + (insectFarmEnabled ? "Running" : "Idle"));
		num += 28;
		autoInsectFarmAutoStopEnabled = host.UI_DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), autoInsectFarmAutoStopEnabled, "Auto Stop Timer");
		num += 30;
		if (autoInsectFarmAutoStopEnabled)
		{
			GUIStyle val2 = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12
			};
			GUI.Label(new Rect(20f, (float)num, 260f, 18f), "Timer (HH:MM:SS)", val2);
			num += 20;
			GUI.Label(new Rect(20f, (float)num, 45f, 20f), "H", val2);
			autoInsectFarmAutoStopHoursInput = GUI.TextField(new Rect(35f, (float)num, 55f, 22f), autoInsectFarmAutoStopHoursInput, 2);
			GUI.Label(new Rect(95f, (float)num, 10f, 20f), ":", val2);
			GUI.Label(new Rect(108f, (float)num, 45f, 20f), "M", val2);
			autoInsectFarmAutoStopMinutesInput = GUI.TextField(new Rect(123f, (float)num, 55f, 22f), autoInsectFarmAutoStopMinutesInput, 2);
			GUI.Label(new Rect(183f, (float)num, 10f, 20f), ":", val2);
			GUI.Label(new Rect(196f, (float)num, 45f, 20f), "S", val2);
			autoInsectFarmAutoStopSecondsInput = GUI.TextField(new Rect(211f, (float)num, 55f, 22f), autoInsectFarmAutoStopSecondsInput, 2);
			num += 28;
			if (int.TryParse(autoInsectFarmAutoStopHoursInput, out var result))
			{
				autoInsectFarmAutoStopHours = Mathf.Clamp(result, 0, 23);
				autoInsectFarmAutoStopHoursInput = autoInsectFarmAutoStopHours.ToString();
			}
			if (int.TryParse(autoInsectFarmAutoStopMinutesInput, out result))
			{
				autoInsectFarmAutoStopMinutes = Mathf.Clamp(result, 0, 59);
				autoInsectFarmAutoStopMinutesInput = autoInsectFarmAutoStopMinutes.ToString();
			}
			if (int.TryParse(autoInsectFarmAutoStopSecondsInput, out result))
			{
				autoInsectFarmAutoStopSeconds = Mathf.Clamp(result, 0, 59);
				autoInsectFarmAutoStopSecondsInput = autoInsectFarmAutoStopSeconds.ToString();
			}
			int num3 = GetAutoInsectFarmAutoStopSeconds();
			if (num3 <= 0)
			{
				Color color = GUI.color;
				GUI.color = new Color(1f, 0.45f, 0.45f);
				GUI.Label(new Rect(20f, (float)num, 300f, 20f), "Set at least 1 second to enable auto-stop.", val2);
				GUI.color = color;
				num += 24;
			}
			else
			{
				GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Auto-stop after: " + host.FormatDurationHms(num3), val2);
				num += 22;
				if (insectFarmEnabled && autoInsectFarmAutoStopAt > 0f)
				{
					int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(autoInsectFarmAutoStopAt - Time.unscaledTime));
					GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Time remaining: " + host.FormatDurationHms(totalSeconds), val2);
					num += 22;
				}
			}
		}
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Teleport Cooldown: {insectTeleportCooldown:F1}s", val);
		num += 22;
		float num4 = insectTeleportCooldown;
		insectTeleportCooldown = host.UI_DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), insectTeleportCooldown, 0.2f, 10f);
		if (Math.Abs(insectTeleportCooldown - num4) > 0.0001f)
		{
			SetTeleportCooldown(insectTeleportCooldown);
			try
			{
				host.UI_SaveKeybinds();
			}
			catch
			{
			}
		}
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Scan Timeout: {insectScanTimeout:F1}s", val);
		num += 22;
		float num5 = insectScanTimeout;
		insectScanTimeout = host.UI_DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), insectScanTimeout, 1f, 30f);
		if (Math.Abs(insectScanTimeout - num5) > 0.0001f)
		{
			SetScanTimeout(insectScanTimeout);
			try
			{
				host.UI_SaveKeybinds();
			}
			catch
			{
			}
		}
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 360f, 20f), $"Auto-Repair (Paused TP Farm): {host.GetResourceAutoRepairPauseSeconds():F0}s", val);
		num += 22;
		float resourceAutoRepairPauseSeconds = host.GetResourceAutoRepairPauseSeconds();
		resourceAutoRepairPauseSeconds = host.UI_DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), resourceAutoRepairPauseSeconds, 0f, 60f);
		if (resourceAutoRepairPauseSeconds != host.GetResourceAutoRepairPauseSeconds())
		{
			host.SetResourceAutoRepairPauseSeconds(resourceAutoRepairPauseSeconds);
			try
			{
				host.UI_SaveKeybinds();
			}
			catch
			{
			}
		}
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Teleport Offset: {insectTeleportOffset:F2}m", val);
		num += 22;
		float num6 = insectTeleportOffset;
		insectTeleportOffset = host.UI_DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), insectTeleportOffset, 0f, 5f);
		if (Math.Abs(insectTeleportOffset - num6) > 0.0001f)
		{
			SetTeleportOffset(insectTeleportOffset);
			try
			{
				host.UI_SaveKeybinds();
			}
			catch
			{
			}
		}
		num += 30;
		return num;
	}

	public static void Update(HeartopiaComplete host)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!insectFarmEnabled)
			{
				return;
			}
			if (autoInsectFarmAutoStopEnabled && autoInsectFarmAutoStopAt > 0f && Time.unscaledTime >= autoInsectFarmAutoStopAt)
			{
				insectFarmEnabled = false;
				host.UI_AddMenuNotification("Insect Farm auto-stopped (timer)", new Color(1f, 0.75f, 0.45f));
				autoInsectFarmAutoStopAt = -1f;
			}
			else
			{
				if (Time.unscaledTime - lastTeleportTime < insectTeleportCooldown)
				{
					return;
				}
				List<Vector3> list = host.GetTrackedInsectPositions() ?? new List<Vector3>();
				GameObject playerObject = host.GetPlayerObject();
				Vector3 val = (((Object)(object)playerObject != (Object)null) ? playerObject.transform.position : (((Object)(object)Camera.main != (Object)null) ? ((Component)Camera.main).transform.position : Vector3.zero));
				try
				{
					if (host.IsResourceRepairPaused())
					{
						if (!wasHostPaused)
						{
							wasHostPaused = true;
							StopSimulateFSequence();
							TryUseDirectButton(host);
						}
						return;
					}
					wasHostPaused = false;
				}
				catch
				{
				}
				if (list != null && list.Count > 0)
				{
					Vector3 targetPos = Vector3.zero;
					float num = float.MaxValue;
					foreach (Vector3 item in list)
					{
						float num2 = Vector3.Distance(val, item);
						if (num2 < num)
						{
							num = num2;
							targetPos = item;
						}
					}
					if (num < float.MaxValue)
					{
						host.TeleportToLocationWithOffset(targetPos, insectTeleportOffset);
						lastTeleportTime = Time.unscaledTime;
						lastPatrolTeleportTime = Time.unscaledTime;
						StartSimulateFSequence(host);
					}
				}
				else if (Time.unscaledTime - lastPatrolTeleportTime >= insectScanTimeout && patrolLocations != null && patrolLocations.Count > 0)
				{
					Vector3 targetPos2 = patrolLocations[patrolIndex % patrolLocations.Count];
					patrolIndex = (patrolIndex + 1) % patrolLocations.Count;
					host.TeleportToLocationWithOffset(targetPos2, 0f);
					lastTeleportTime = Time.unscaledTime;
					lastPatrolTeleportTime = Time.unscaledTime;
				}
				if (insectSimulating)
				{
					if (Time.unscaledTime - insectSimStart > 0.6f)
					{
						StopSimulateFSequence();
					}
					else
					{
						UpdateSimulateFSequence(host);
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[InsectFarm] Update error: " + ex.Message);
		}
	}

	private static void TryInteract(HeartopiaComplete host)
	{
		try
		{
			if ((Object)(object)EventSystem.current != (Object)null && ((Behaviour)EventSystem.current).enabled)
			{
				host.UI_DirectClickInteractButton();
			}
		}
		catch
		{
		}
	}

	public static bool TryUseDirectButton(HeartopiaComplete host)
	{
		try
		{
			if ((Object)(object)EventSystem.current != (Object)null && ((Behaviour)EventSystem.current).enabled)
			{
				host.UI_DirectClickInteractButton();
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static void StartSimulateFSequence(HeartopiaComplete host)
	{
		insectSimulating = true;
		insectSimStart = Time.unscaledTime;
		insectSimFrame = 0;
		HeartopiaComplete.SimulateFKeyDown = true;
		HeartopiaComplete.SimulateFKeyHeld = true;
		HeartopiaComplete.SimulateFKeyUp = false;
		TryUseDirectButton(host);
	}

	private static void UpdateSimulateFSequence(HeartopiaComplete host)
	{
		insectSimFrame++;
		int num = insectSimFrame % 6;
		if (num == 0)
		{
			HeartopiaComplete.SimulateFKeyDown = true;
			HeartopiaComplete.SimulateFKeyHeld = true;
			HeartopiaComplete.SimulateFKeyUp = false;
		}
		else if (num <= 3)
		{
			HeartopiaComplete.SimulateFKeyDown = false;
			HeartopiaComplete.SimulateFKeyHeld = true;
			HeartopiaComplete.SimulateFKeyUp = false;
		}
		else if (num == 4)
		{
			HeartopiaComplete.SimulateFKeyDown = false;
			HeartopiaComplete.SimulateFKeyHeld = false;
			HeartopiaComplete.SimulateFKeyUp = true;
		}
		else
		{
			HeartopiaComplete.SimulateFKeyDown = false;
			HeartopiaComplete.SimulateFKeyHeld = false;
			HeartopiaComplete.SimulateFKeyUp = false;
		}
		TryUseDirectButton(host);
	}

	private static void StopSimulateFSequence()
	{
		insectSimulating = false;
		HeartopiaComplete.SimulateFKeyHeld = false;
		HeartopiaComplete.SimulateFKeyDown = false;
		HeartopiaComplete.SimulateFKeyUp = false;
		insectSimFrame = 0;
	}

	public static void ForceStop(HeartopiaComplete host = null)
	{
		insectFarmEnabled = false;
		autoInsectFarmAutoStopAt = -1f;
		StopSimulateFSequence();
		wasHostPaused = false;
		if (host != null)
		{
			host.showInsectRadar = false;
		}
	}

	private static int GetAutoInsectFarmAutoStopSeconds()
	{
		return Math.Max(0, autoInsectFarmAutoStopHours) * 3600 + Math.Max(0, autoInsectFarmAutoStopMinutes) * 60 + Math.Max(0, autoInsectFarmAutoStopSeconds);
	}
}
