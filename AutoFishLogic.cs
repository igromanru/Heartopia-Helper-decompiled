using System;
using System.Collections.Generic;
using System.IO;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AutoFishLogic
{
	public enum FishingState
	{
		Idle,
		Scanning,
		Casting,
		WaitingBite,
		Reeling,
		Cooldown
	}

	public static bool SimulateFishFKeyHeld = false;

	public static bool SimulateFishFKeyDown = false;

	public static bool SimulateFishFKeyUp = false;

	public static bool SimulateWKeyHeld = false;

	public static bool SimulateAKeyHeld = false;

	public static bool SimulateSKeyHeld = false;

	public static bool SimulateDKeyHeld = false;

	public static bool SimulateWKeyDown = false;

	public static bool SimulateAKeyDown = false;

	public static bool SimulateSKeyDown = false;

	public static bool SimulateDKeyDown = false;

	public static bool SimulateMouseButton0 = false;

	public static bool SimulateMouseButton0Down = false;

	public static bool SimulateMouseButton0Up = false;

	public static Vector3 SimulateMousePosition = Vector3.zero;

	public static bool OverrideMousePosition = false;

	public bool autoFishEnabled;

	public FishingState currentState;

	private float stateStartTime;

	private float lastScanTime;

	public float waitBiteTimeout = 30f;

	public float reelMaxDuration = 45f;

	public float cooldownDuration = 3f;

	public float fishShadowDetectRange = 5f;

	private GameObject targetFishShadow;

	private List<GameObject> nearbyFishShadows = new List<GameObject>();

	public int fishShadowCount;

	private bool holdSent;

	public float reelHoldDuration = 2.5f;

	public float reelPauseDuration = 0.5f;

	private float cycleTimer;

	private bool isHolding = true;

	private List<GameObject> heldButtons = new List<GameObject>();

	private List<PointerEventData> heldPointerDatas = new List<PointerEventData>();

	private bool castClickDone;

	private bool vfxActiveAtCastStart;

	private bool vfxBecameInactive;

	private int biteConfirmCount;

	private const int BITE_CONFIRM_THRESHOLD = 2;

	private const float MIN_WAIT_BEFORE_VFX_CHECK = 1f;

	private const string FISHING_PANEL_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)";

	private readonly string[] STRUGGLING_VFX_NAMES = new string[10] { "p_vfx_fishing_struggling_01_H(Clone)", "p_vfx_fishing_struggling_02_H(Clone)", "p_vfx_fishing_struggling_03_H(Clone)", "p_vfx_fishing_struggling_04_H(Clone)", "p_vfx_fishing_bite_01(Clone)", "p_vfx_fishing_bite_02(Clone)", "p_vfx_fishing_bite_03(Clone)", "p_vfx_fishing_bite_01_H(Clone)", "p_vfx_fishing_bite_02_H(Clone)", "p_vfx_fishing_bite_03_H(Clone)" };

	private const string SCOPE_VFX_NAME = "p_vfx_basic_scope_01_H(Clone)";

	public bool strugglingVfxVisible;

	public bool fishingPanelVisible;

	private bool fishingPanelWasActive;

	public bool autoAimEnabled = true;

	private float nextFishingPanelProbeAt;

	private bool cachedFishingPanelActive;

	private float nextStruggleVfxProbeAt;

	private bool cachedStrugglingVfxActive;

	public int fishAttemptCount;

	public int fishCaughtCount;

	public KeyCode autoFishHotkey = (KeyCode)291;

	public string autoFishHotkeyDisplayName = "F10";

	public bool isListeningForFishHotkey;

	private Func<GameObject> findPlayerRoot;

	private static readonly string _dbgLogPath = "d:\\SRC\\exedll\\.cursor\\debug.log";

	private static readonly bool _dbgLogEnabled = true;

	private static readonly int _dbgMinWriteIntervalMs = 40;

	private static long _dbgLastWriteAtMs = 0L;

	private static void DbgLog(string hypothesisId, string location, string message, string data = "{}")
	{
		try
		{
			if (_dbgLogEnabled)
			{
				long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				if (num - _dbgLastWriteAtMs >= _dbgMinWriteIntervalMs)
				{
					_dbgLastWriteAtMs = num;
					string text = "log_" + num + "_" + Random.Range(0, 99999);
					string contents = "{\"id\":\"" + text + "\",\"timestamp\":" + num + ",\"location\":\"" + location + "\",\"message\":\"" + message.Replace("\"", "'").Replace("\\", "\\\\") + "\",\"data\":" + data + ",\"hypothesisId\":\"" + hypothesisId + "\"}\n";
					File.AppendAllText(_dbgLogPath, contents);
				}
			}
		}
		catch
		{
		}
	}

	public AutoFishLogic(Func<GameObject> findPlayerRoot)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		this.findPlayerRoot = findPlayerRoot;
	}

	private bool IsFishingPanelActive()
	{
		if (Time.unscaledTime < nextFishingPanelProbeAt)
		{
			return cachedFishingPanelActive;
		}
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)");
		if ((Object)(object)val != (Object)null && val.activeInHierarchy)
		{
			fishingPanelVisible = true;
			cachedFishingPanelActive = true;
			nextFishingPanelProbeAt = Time.unscaledTime + 0.12f;
			return true;
		}
		try
		{
			GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status");
			if ((Object)(object)val2 != (Object)null)
			{
				for (int i = 0; i < val2.transform.childCount; i++)
				{
					Transform child = val2.transform.GetChild(i);
					if ((Object)(object)child != (Object)null && ((Component)child).gameObject.activeInHierarchy)
					{
						string text = ((Object)child).name.ToLower();
						if (text.Contains("fishing") && text.Contains("panel"))
						{
							fishingPanelVisible = true;
							cachedFishingPanelActive = true;
							nextFishingPanelProbeAt = Time.unscaledTime + 0.12f;
							return true;
						}
					}
				}
			}
		}
		catch
		{
		}
		fishingPanelVisible = false;
		cachedFishingPanelActive = false;
		nextFishingPanelProbeAt = Time.unscaledTime + 0.12f;
		return false;
	}

	private bool IsStrugglingVfxActiveRaw()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		string[] sTRUGGLING_VFX_NAMES = STRUGGLING_VFX_NAMES;
		for (int i = 0; i < sTRUGGLING_VFX_NAMES.Length; i++)
		{
			GameObject val = GameObject.Find(sTRUGGLING_VFX_NAMES[i]);
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				Vector3 position = val.transform.position;
				if (position.x != 0f || position.y != 0f || position.z != 0f)
				{
					return true;
				}
			}
		}
		try
		{
			GameObject[] array = Il2CppArrayBase<GameObject>.op_Implicit(Object.FindObjectsOfType<GameObject>());
			foreach (GameObject val2 in array)
			{
				if ((Object)(object)val2 == (Object)null || !val2.activeInHierarchy)
				{
					continue;
				}
				string text = ((Object)val2).name.ToLower();
				if (text.StartsWith("p_vfx_fishing_") && (text.Contains("struggling") || text.Contains("bite")))
				{
					Vector3 position2 = val2.transform.position;
					if (position2.x != 0f || position2.y != 0f || position2.z != 0f)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool IsStrugglingVfxActive()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if (Time.unscaledTime < nextStruggleVfxProbeAt)
		{
			strugglingVfxVisible = cachedStrugglingVfxActive;
			return cachedStrugglingVfxActive;
		}
		bool flag = false;
		string[] sTRUGGLING_VFX_NAMES = STRUGGLING_VFX_NAMES;
		for (int i = 0; i < sTRUGGLING_VFX_NAMES.Length; i++)
		{
			GameObject val = GameObject.Find(sTRUGGLING_VFX_NAMES[i]);
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				Vector3 position = val.transform.position;
				if (position.x != 0f || position.y != 0f || position.z != 0f)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			try
			{
				GameObject[] array = Il2CppArrayBase<GameObject>.op_Implicit(Object.FindObjectsOfType<GameObject>());
				foreach (GameObject val2 in array)
				{
					if ((Object)(object)val2 == (Object)null || !val2.activeInHierarchy)
					{
						continue;
					}
					string text = ((Object)val2).name.ToLower();
					if (text.StartsWith("p_vfx_fishing_") && (text.Contains("struggling") || text.Contains("bite")))
					{
						Vector3 position2 = val2.transform.position;
						if (position2.x != 0f || position2.y != 0f || position2.z != 0f)
						{
							flag = true;
							break;
						}
					}
				}
			}
			catch
			{
			}
		}
		cachedStrugglingVfxActive = flag;
		strugglingVfxVisible = flag;
		nextStruggleVfxProbeAt = Time.unscaledTime + 0.12f;
		return flag;
	}

	private bool IsFishBitingEdgeDetect()
	{
		bool flag = IsFishingPanelActive();
		if (!fishingPanelWasActive && flag)
		{
			DbgLog("H1", "IsFishBitingEdgeDetect:PANEL", "Bite via FishingPanel in edge detect!", "{\"panelWasActive\":false,\"panelNow\":true}");
			MelonLogger.Msg("[AutoFish] Bite detected via FishingPanel appearance!");
			return true;
		}
		if (!IsStrugglingVfxActive())
		{
			if (vfxActiveAtCastStart && !vfxBecameInactive)
			{
				vfxBecameInactive = true;
			}
			return false;
		}
		if (vfxActiveAtCastStart && !vfxBecameInactive)
		{
			return false;
		}
		DbgLog("H2", "IsFishBitingEdgeDetect:VFX", "Genuine VFX bite!", "{\"vfxActiveAtCastStart\":" + (vfxActiveAtCastStart ? "true" : "false") + ",\"vfxBecameInactive\":" + (vfxBecameInactive ? "true" : "false") + "}");
		return true;
	}

	public void Update()
	{
		if (autoFishEnabled)
		{
			switch (currentState)
			{
			case FishingState.Idle:
				TransitionTo(FishingState.Scanning);
				break;
			case FishingState.Scanning:
				UpdateScanning();
				break;
			case FishingState.Casting:
				UpdateCasting();
				break;
			case FishingState.WaitingBite:
				UpdateWaitingBite();
				break;
			case FishingState.Reeling:
				UpdateReeling();
				break;
			case FishingState.Cooldown:
				UpdateCooldown();
				break;
			}
		}
	}

	private void UpdateScanning()
	{
		if (Time.unscaledTime - lastScanTime >= 1.5f)
		{
			lastScanTime = Time.unscaledTime;
			ScanForFishShadows();
			if (fishShadowCount > 0)
			{
				fishAttemptCount++;
				TransitionTo(FishingState.Casting);
			}
		}
	}

	private void UpdateCasting()
	{
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		float num = Time.unscaledTime - stateStartTime;
		if (autoAimEnabled && (Object)(object)targetFishShadow == (Object)null)
		{
			ClearAllFlags();
			TransitionTo(FishingState.Scanning);
			return;
		}
		float num2 = 0.5f;
		if (autoAimEnabled && (Object)(object)targetFishShadow != (Object)null && num < num2)
		{
			AimPlayerAtFish();
		}
		float num3 = (autoAimEnabled ? num2 : 0f);
		if (!castClickDone && num >= num3)
		{
			castClickDone = true;
			SimulateFishFKeyDown = true;
			SimulateFishFKeyHeld = true;
			foreach (GameObject item in FindCastButtons())
			{
				try
				{
					ClickButtonOnce(item);
				}
				catch
				{
				}
			}
		}
		if (castClickDone && num >= num3 + 0.15f && SimulateFishFKeyHeld)
		{
			SimulateFishFKeyDown = false;
			SimulateFishFKeyHeld = false;
		}
		if (castClickDone && num >= num3 + 1.5f)
		{
			bool flag = IsFishingPanelActive();
			DbgLog("H29", "UpdateCasting:cast_verify", "Cast verification (edge detect)", "{\"panelActive\":" + (flag ? "true" : "false") + ",\"panelWasActive\":" + (fishingPanelWasActive ? "true" : "false") + ",\"t\":" + num + "}");
			if (flag && !fishingPanelWasActive)
			{
				MelonLogger.Msg("[AutoFish] Cast SUCCESS - FishingPanel APPEARED (edge detect), waiting for bite...");
				ClearAllFlags();
				TransitionTo(FishingState.WaitingBite);
				return;
			}
		}
		float num4 = (fishingPanelWasActive ? 2f : 5f);
		if (!castClickDone || !(num >= num3 + num4))
		{
			return;
		}
		bool flag2 = IsFishingPanelActive();
		float num5 = -1f;
		if ((Object)(object)targetFishShadow != (Object)null)
		{
			GameObject val = findPlayerRoot();
			if ((Object)(object)val != (Object)null)
			{
				num5 = Vector3.Distance(val.transform.position, targetFishShadow.transform.position);
			}
		}
		DbgLog("H39", "UpdateCasting:cast_timeout", "Cast timeout reached", "{\"panelActive\":" + (flag2 ? "true" : "false") + ",\"panelWasActive\":" + (fishingPanelWasActive ? "true" : "false") + ",\"t\":" + num + ",\"targetDist\":" + num5.ToString("F1") + ",\"castTimeout\":" + num4.ToString("F1") + "}");
		if (!flag2)
		{
			MelonLogger.Msg($"[AutoFish] Cast FAILED - no FishingPanel (fish dist: {num5:F1}m), going to cooldown.");
			ClearAllFlags();
			TransitionTo(FishingState.Cooldown);
			return;
		}
		MelonLogger.Msg("[AutoFish] Cast → WaitingBite (panel active)");
		DbgLog("H39", "UpdateCasting:proceed", "Proceeding to WaitingBite", "{\"panelWasActive\":" + (fishingPanelWasActive ? "true" : "false") + ",\"t\":" + num + "}");
		ClearAllFlags();
		TransitionTo(FishingState.WaitingBite);
	}

	private void AimPlayerAtFish()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)targetFishShadow == (Object)null || !targetFishShadow.activeInHierarchy)
		{
			return;
		}
		try
		{
			GameObject val = findPlayerRoot();
			if (!((Object)(object)val == (Object)null))
			{
				Vector3 position = val.transform.position;
				Vector3 val2 = targetFishShadow.transform.position - position;
				val2.y = 0f;
				if (((Vector3)(ref val2)).sqrMagnitude > 0.1f)
				{
					val.transform.rotation = Quaternion.LookRotation(val2);
				}
			}
		}
		catch
		{
		}
	}

	private void UpdateWaitingBite()
	{
		float num = Time.unscaledTime - stateStartTime;
		bool flag = IsFishingPanelActive();
		if ((num < 1f && (int)(num * 10f) % 10 == 0) || (flag && !fishingPanelWasActive))
		{
			DbgLog("H1,H5", "UpdateWaitingBite:panel", "Panel check in WaitBite", "{\"panelNow\":" + (flag ? "true" : "false") + ",\"panelWasActive\":" + (fishingPanelWasActive ? "true" : "false") + ",\"t\":" + num.ToString("F2") + "}");
		}
		if (flag && !fishingPanelWasActive)
		{
			MelonLogger.Msg($"[AutoFish] FishingPanel appeared at {num:F2}s - INSTANT REEL!");
			DbgLog("H1", "UpdateWaitingBite:BITE_PANEL", "BITE via FishingPanel - instant reel!", "{\"t\":" + num.ToString("F2") + "}");
			biteConfirmCount = 0;
			TransitionTo(FishingState.Reeling);
			return;
		}
		if (num >= 1f)
		{
			if (num >= 8f && vfxActiveAtCastStart && !vfxBecameInactive)
			{
				DbgLog("H39", "UpdateWaitingBite:vfx_stale_reset", "VFX stale 8s - force reset edge detection", "{\"t\":" + num.ToString("F2") + ",\"vfxActiveAtCastStart\":true,\"vfxBecameInactive\":false}");
				MelonLogger.Msg("[AutoFish] VFX stale for 8s - resetting edge detection");
				vfxActiveAtCastStart = false;
				vfxBecameInactive = true;
			}
			bool flag2 = IsFishBitingEdgeDetect();
			if (flag2)
			{
				DbgLog("H2", "UpdateWaitingBite:vfx", "VFX bite detected", "{\"biteDetected\":true,\"biteConfirmCount\":" + (biteConfirmCount + 1) + ",\"threshold\":" + 2 + ",\"t\":" + num.ToString("F2") + ",\"vfxAtStart\":" + (vfxActiveAtCastStart ? "true" : "false") + ",\"vfxBecameInactive\":" + (vfxBecameInactive ? "true" : "false") + "}");
			}
			if (flag2)
			{
				biteConfirmCount++;
				if (biteConfirmCount >= 2)
				{
					MelonLogger.Msg($"[AutoFish] Bite VFX confirmed ({biteConfirmCount}x) at {num:F2}s - REEL!");
					DbgLog("H2", "UpdateWaitingBite:BITE_VFX", "BITE via VFX confirmed - reel!", "{\"biteConfirmCount\":" + biteConfirmCount + ",\"t\":" + num.ToString("F2") + "}");
					biteConfirmCount = 0;
					TransitionTo(FishingState.Reeling);
					return;
				}
			}
			else if (biteConfirmCount > 0)
			{
				biteConfirmCount = 0;
			}
		}
		if (num >= waitBiteTimeout)
		{
			if (IsFishingPanelActive())
			{
				MelonLogger.Msg("[AutoFish] Bite timeout but FishingPanel is active - attempting reel!");
				biteConfirmCount = 0;
				TransitionTo(FishingState.Reeling);
			}
			else
			{
				MelonLogger.Msg("[AutoFish] Bite timeout, no panel detected. Going to cooldown.");
				biteConfirmCount = 0;
				TransitionTo(FishingState.Cooldown);
			}
		}
	}

	private void UpdateReeling()
	{
		float num = Time.unscaledTime - stateStartTime;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (num >= reelMaxDuration)
		{
			DoRelease();
			ClearAllFlags();
			fishCaughtCount++;
			DbgLog("H10", "UpdateReeling:timeout", "Reel TIMEOUT (max duration)", "{\"duration\":" + num.ToString("F2") + ",\"maxDuration\":" + reelMaxDuration.ToString("F1") + ",\"panelStillActive\":" + (IsFishingPanelActive() ? "true" : "false") + "}");
			MelonLogger.Msg($"[AutoFish] Reel max duration reached. Fish caught: {fishCaughtCount}");
			TransitionTo(FishingState.Cooldown);
			return;
		}
		bool flag = (Object)(object)targetFishShadow == (Object)null || !targetFishShadow.activeInHierarchy;
		bool flag2 = IsFishingPanelActive();
		if ((flag || !flag2) && num > 2f)
		{
			DbgLog("H18", "UpdateReeling:catch_signal", "Fish caught signal detected!", "{\"fishShadowGone\":" + (flag ? "true" : "false") + ",\"panelActive\":" + (flag2 ? "true" : "false") + ",\"totalTime\":" + num.ToString("F2") + ",\"holdSent\":" + (holdSent ? "true" : "false") + "}");
		}
		if ((flag || !flag2) && num > 3f)
		{
			DoRelease();
			ClearAllFlags();
			fishCaughtCount++;
			targetFishShadow = null;
			nearbyFishShadows.Clear();
			biteConfirmCount = 0;
			holdSent = false;
			castClickDone = false;
			fishingPanelWasActive = false;
			vfxActiveAtCastStart = false;
			vfxBecameInactive = false;
			DbgLog("H28", "UpdateReeling:fish_caught", "Fish caught! Go to COOLDOWN first", "{\"duration\":" + num.ToString("F2") + ",\"caughtCount\":" + fishCaughtCount + ",\"fishShadowGone\":" + (flag ? "true" : "false") + ",\"panelActive\":" + (flag2 ? "true" : "false") + "}");
			MelonLogger.Msg($"[AutoFish] ==== FISH CAUGHT! Cooldown then re-scan ==== Total: {fishCaughtCount}");
			TransitionTo(FishingState.Cooldown);
			return;
		}
		if (flag)
		{
			DoRelease();
			ClearAllFlags();
			return;
		}
		cycleTimer += unscaledDeltaTime;
		if (isHolding && cycleTimer >= reelHoldDuration)
		{
			bool flag3 = (Object)(object)targetFishShadow == (Object)null || !targetFishShadow.activeInHierarchy;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = IsStrugglingVfxActive();
			int val = 0;
			string text = "";
			try
			{
				GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)/skill_main_hold@go@w/Joy@ani");
				flag4 = (Object)(object)val2 != (Object)null && val2.activeInHierarchy;
			}
			catch
			{
			}
			try
			{
				GameObject val3 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)");
				flag5 = (Object)(object)val3 != (Object)null && val3.activeInHierarchy;
			}
			catch
			{
			}
			try
			{
				GameObject val4 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)");
				if ((Object)(object)val4 != (Object)null)
				{
					val = val4.transform.childCount;
					for (int i = 0; i < Math.Min(val, 5); i++)
					{
						text = text + ((Object)val4.transform.GetChild(i)).name + (((Component)val4.transform.GetChild(i)).gameObject.activeInHierarchy ? "(ON)" : "(OFF)") + ";";
					}
				}
			}
			catch
			{
			}
			DbgLog("H18-22", "UpdateReeling:deep_scan", "HOLD->PAUSE deep scan", "{\"totalTime\":" + num.ToString("F2") + ",\"panelActive\":" + (flag2 ? "true" : "false") + ",\"fishShadowGone\":" + (flag3 ? "true" : "false") + ",\"skillMainHoldActive\":" + (flag4 ? "true" : "false") + ",\"statusPanelActive\":" + (flag5 ? "true" : "false") + ",\"vfxActive\":" + (flag6 ? "true" : "false") + ",\"fpChildCount\":" + val + ",\"fpChildren\":\"" + text + "\"}");
			isHolding = false;
			cycleTimer = 0f;
			DoRelease();
			ClearAllFlags();
			holdSent = false;
			return;
		}
		if (!isHolding && cycleTimer >= reelPauseDuration)
		{
			DbgLog("H7", "UpdateReeling:cycle", "PAUSE -> HOLD", "{\"totalTime\":" + num.ToString("F2") + ",\"panelActive\":" + (flag2 ? "true" : "false") + "}");
			isHolding = true;
			cycleTimer = 0f;
			holdSent = false;
		}
		if (!isHolding)
		{
			return;
		}
		SimulateFishFKeyHeld = true;
		SimulateMouseButton0 = true;
		if (!holdSent)
		{
			SimulateFishFKeyDown = true;
			SimulateMouseButton0Down = true;
			List<GameObject> list = FindReelButtons();
			DbgLog("H17", "UpdateReeling:hold_start", "COMBO: F+Mouse+UI", "{\"reelBtnsCount\":" + list.Count + ",\"totalTime\":" + num.ToString("F2") + "}");
			if (list.Count > 0)
			{
				DoHoldDown(list);
			}
			holdSent = true;
		}
		else
		{
			SimulateFishFKeyDown = false;
			SimulateMouseButton0Down = false;
		}
	}

	private void UpdateCooldown()
	{
		if (Time.unscaledTime - stateStartTime >= cooldownDuration)
		{
			DoRelease();
			ClearAllFlags();
			targetFishShadow = null;
			nearbyFishShadows.Clear();
			biteConfirmCount = 0;
			holdSent = false;
			castClickDone = false;
			fishingPanelWasActive = false;
			vfxActiveAtCastStart = false;
			vfxBecameInactive = false;
			bool flag = IsFishingPanelActive();
			DbgLog("H13", "UpdateCooldown:reset", "FULL RESET before new round", "{\"time\":" + Time.unscaledTime + ",\"panelActive\":" + (flag ? "true" : "false") + "}");
			MelonLogger.Msg("[AutoFish] ==== NEW ROUND: All state reset ====");
			TransitionTo(FishingState.Scanning);
		}
	}

	private void TransitionTo(FishingState newState)
	{
		FishingState fishingState = currentState;
		currentState = newState;
		stateStartTime = Time.unscaledTime;
		string text = (((Object)(object)targetFishShadow != (Object)null) ? ((Object)targetFishShadow).name.Replace("\"", "'") : "null");
		DbgLog("H3", "TransitionTo", fishingState.ToString() + " -> " + newState, "{\"from\":\"" + fishingState.ToString() + "\",\"to\":\"" + newState.ToString() + "\",\"targetFish\":\"" + text + "\",\"time\":" + Time.unscaledTime + "}");
		switch (newState)
		{
		case FishingState.Reeling:
			holdSent = false;
			cycleTimer = 0f;
			isHolding = true;
			break;
		case FishingState.Scanning:
			targetFishShadow = null;
			nearbyFishShadows.Clear();
			lastScanTime = 0f;
			break;
		case FishingState.Casting:
			castClickDone = false;
			vfxActiveAtCastStart = IsStrugglingVfxActiveRaw();
			vfxBecameInactive = !vfxActiveAtCastStart;
			fishingPanelWasActive = IsFishingPanelActive();
			break;
		case FishingState.WaitingBite:
			fishingPanelWasActive = IsFishingPanelActive();
			vfxActiveAtCastStart = IsStrugglingVfxActiveRaw();
			vfxBecameInactive = !vfxActiveAtCastStart;
			biteConfirmCount = 0;
			DbgLog("H39", "TransitionTo:WaitingBite", "WaitingBite VFX state at start", "{\"panelWasActive\":" + (fishingPanelWasActive ? "true" : "false") + ",\"vfxActiveAtCastStart\":" + (vfxActiveAtCastStart ? "true" : "false") + ",\"vfxBecameInactive\":" + (vfxBecameInactive ? "true" : "false") + "}");
			MelonLogger.Msg($"[AutoFish] WaitingBite started: panelWasActive={fishingPanelWasActive}, vfxAtStart={vfxActiveAtCastStart}");
			break;
		}
		if (newState == FishingState.Cooldown || newState == FishingState.Idle)
		{
			DoRelease();
			ClearAllFlags();
		}
		MelonLogger.Msg($"[AutoFish] {fishingState} -> {newState}");
	}

	private List<GameObject> FindCastButtons()
	{
		List<GameObject> list = new List<GameObject>();
		string[] array = new string[5] { "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani", "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani/stick@frame/normal", "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_fish@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn" };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject val = GameObject.Find(array[i]);
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				list.Add(val);
			}
		}
		return list;
	}

	private List<GameObject> FindReelButtons()
	{
		List<GameObject> list = new List<GameObject>();
		string[] array = new string[4] { "GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)/skill_main_hold@go@w/Joy@ani", "GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)/skill_main_hold@go@w/Joy@ani/stick@frame/normal", "GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)/skill_main_hold@go@w/Joy@ani/joyAniRoot@ani/Icon", "GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)/skill_main_hold@go@w" };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject val = GameObject.Find(array[i]);
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				list.Add(val);
			}
		}
		try
		{
			GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/FishingPanel(Clone)");
			if ((Object)(object)val2 != (Object)null)
			{
				ScanPanelForButtons(val2, list);
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			try
			{
				GameObject val3 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status");
				if ((Object)(object)val3 != (Object)null)
				{
					for (int j = 0; j < val3.transform.childCount; j++)
					{
						Transform child = val3.transform.GetChild(j);
						if ((Object)(object)child != (Object)null && ((Component)child).gameObject.activeInHierarchy)
						{
							string text = ((Object)child).name.ToLower();
							if (text.Contains("fishing") || text.Contains("reel") || text.Contains("pull") || text.Contains("skill_main"))
							{
								ScanPanelForButtons(((Component)child).gameObject, list);
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		if (list.Count == 0)
		{
			try
			{
				GameObject val4 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot");
				if ((Object)(object)val4 != (Object)null)
				{
					Transform[] array2 = Il2CppArrayBase<Transform>.op_Implicit(val4.GetComponentsInChildren<Transform>(false));
					foreach (Transform val5 in array2)
					{
						if ((Object)(object)val5 == (Object)null || !((Component)val5).gameObject.activeInHierarchy)
						{
							continue;
						}
						string text2 = ((Object)val5).name.ToLower();
						if (text2.Contains("skill_main_hold") || (text2.Contains("fishing") && (text2.Contains("hold") || text2.Contains("reel") || text2.Contains("joy"))))
						{
							if (!list.Contains(((Component)val5).gameObject))
							{
								list.Add(((Component)val5).gameObject);
							}
							ScanPanelForButtons(((Component)val5).gameObject, list);
						}
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private void ScanPanelForButtons(GameObject panel, List<GameObject> btns)
	{
		try
		{
			Selectable[] array = Il2CppArrayBase<Selectable>.op_Implicit(panel.GetComponentsInChildren<Selectable>(false));
			foreach (Selectable val in array)
			{
				if ((Object)(object)val != (Object)null && ((Component)val).gameObject.activeInHierarchy && !btns.Contains(((Component)val).gameObject))
				{
					btns.Add(((Component)val).gameObject);
				}
			}
			EventTrigger[] array2 = Il2CppArrayBase<EventTrigger>.op_Implicit(panel.GetComponentsInChildren<EventTrigger>(false));
			foreach (EventTrigger val2 in array2)
			{
				if ((Object)(object)val2 != (Object)null && ((Component)val2).gameObject.activeInHierarchy && !btns.Contains(((Component)val2).gameObject))
				{
					btns.Add(((Component)val2).gameObject);
				}
			}
			Transform[] array3 = Il2CppArrayBase<Transform>.op_Implicit(panel.GetComponentsInChildren<Transform>(false));
			foreach (Transform val3 in array3)
			{
				if (!((Object)(object)val3 == (Object)null) && ((Component)val3).gameObject.activeInHierarchy)
				{
					string text = ((Object)val3).name.ToLower();
					if ((text.Contains("joy") || text.Contains("hold") || text.Contains("skill") || text.Contains("normal") || text.Contains("icon")) && !btns.Contains(((Component)val3).gameObject))
					{
						btns.Add(((Component)val3).gameObject);
					}
				}
			}
		}
		catch
		{
		}
	}

	private void ClickButtonOnce(GameObject target)
	{
		PointerEventData val = MakePointerData(target);
		ExecuteEvents.Execute<IPointerEnterHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerEnterHandler);
		ExecuteEvents.Execute<IPointerDownHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler);
		ExecuteEvents.Execute<IPointerUpHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler);
		ExecuteEvents.Execute<IPointerClickHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
		ExecuteEvents.ExecuteHierarchy<IPointerDownHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler);
		ExecuteEvents.ExecuteHierarchy<IPointerUpHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler);
		ExecuteEvents.ExecuteHierarchy<IPointerClickHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
		Button component = target.GetComponent<Button>();
		if ((Object)(object)component != (Object)null && ((Selectable)component).interactable)
		{
			((UnityEvent)component.onClick).Invoke();
		}
	}

	private void DoHoldDown(List<GameObject> targets)
	{
		DoRelease();
		foreach (GameObject target in targets)
		{
			try
			{
				PointerEventData val = MakePointerData(target);
				ExecuteEvents.Execute<IPointerEnterHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerEnterHandler);
				if (ExecuteEvents.Execute<IPointerDownHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler))
				{
					heldButtons.Add(target);
					heldPointerDatas.Add(val);
				}
				GameObject val2 = ExecuteEvents.ExecuteHierarchy<IPointerDownHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler);
				if ((Object)(object)val2 != (Object)null && (Object)(object)val2 != (Object)(object)target)
				{
					heldButtons.Add(val2);
					heldPointerDatas.Add(val);
				}
				ExecuteEvents.Execute<IBeginDragHandler>(target, (BaseEventData)(object)val, ExecuteEvents.beginDragHandler);
			}
			catch
			{
			}
		}
	}

	private void DoRelease()
	{
		for (int i = 0; i < heldButtons.Count; i++)
		{
			try
			{
				if ((Object)(object)heldButtons[i] != (Object)null)
				{
					PointerEventData val = ((i < heldPointerDatas.Count) ? heldPointerDatas[i] : MakePointerData(heldButtons[i]));
					ExecuteEvents.Execute<IPointerUpHandler>(heldButtons[i], (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler);
					ExecuteEvents.Execute<IEndDragHandler>(heldButtons[i], (BaseEventData)(object)val, ExecuteEvents.endDragHandler);
					ExecuteEvents.Execute<IPointerExitHandler>(heldButtons[i], (BaseEventData)(object)val, ExecuteEvents.pointerExitHandler);
				}
			}
			catch
			{
			}
		}
		heldButtons.Clear();
		heldPointerDatas.Clear();
	}

	private PointerEventData MakePointerData(GameObject target)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Vector2 zero = Vector2.zero;
		RectTransform component = target.GetComponent<RectTransform>();
		if ((Object)(object)component != (Object)null)
		{
			((Vector2)(ref zero))._002Ector(((Transform)component).position.x, ((Transform)component).position.y);
		}
		PointerEventData val = new PointerEventData(EventSystem.current)
		{
			button = (InputButton)0,
			position = zero,
			pressPosition = zero,
			pointerPress = target,
			rawPointerPress = target,
			pointerEnter = target,
			clickCount = 1,
			eligibleForClick = true
		};
		GraphicRaycaster componentInParent = target.GetComponentInParent<GraphicRaycaster>();
		val.pointerCurrentRaycast = new RaycastResult
		{
			gameObject = target,
			module = (BaseRaycaster)(object)componentInParent,
			screenPosition = zero
		};
		val.pointerPressRaycast = val.pointerCurrentRaycast;
		return val;
	}

	private void ScanForFishShadows()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		nearbyFishShadows.Clear();
		targetFishShadow = null;
		GameObject val = findPlayerRoot();
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		Vector3 position = val.transform.position;
		try
		{
			GameObject[] array = Il2CppArrayBase<GameObject>.op_Implicit(Object.FindObjectsOfType<GameObject>());
			foreach (GameObject val2 in array)
			{
				if (!((Object)(object)val2 == (Object)null) && val2.activeInHierarchy)
				{
					string name = ((Object)val2).name;
					if (name.StartsWith("p_fishshadow_shadow_") && name.EndsWith("(Clone)") && Vector3.Distance(position, val2.transform.position) <= fishShadowDetectRange)
					{
						nearbyFishShadows.Add(val2);
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[AutoFish] Scan: " + ex.Message);
		}
		fishShadowCount = nearbyFishShadows.Count;
		if (nearbyFishShadows.Count > 0)
		{
			float num = float.MaxValue;
			foreach (GameObject nearbyFishShadow in nearbyFishShadows)
			{
				if (!((Object)(object)nearbyFishShadow == (Object)null))
				{
					float num2 = Vector3.Distance(position, nearbyFishShadow.transform.position);
					if (num2 < num)
					{
						num = num2;
						targetFishShadow = nearbyFishShadow;
					}
				}
			}
			string text = (((Object)(object)targetFishShadow != (Object)null) ? ((Object)targetFishShadow).name.Replace("\"", "'") : "null");
			string text2 = "";
			foreach (GameObject nearbyFishShadow2 in nearbyFishShadows)
			{
				if ((Object)(object)nearbyFishShadow2 != (Object)null)
				{
					text2 = text2 + ((Object)nearbyFishShadow2).name.Replace("\"", "'") + ";";
				}
			}
			DbgLog("H4,H9", "ScanForFishShadows", "Found fish shadows", "{\"count\":" + fishShadowCount + ",\"target\":\"" + text + "\",\"bestDist\":" + num.ToString("F1") + ",\"allFish\":\"" + text2 + "\"}");
		}
		else
		{
			DbgLog("H9", "ScanForFishShadows", "No fish found in range", "{\"count\":0,\"maxRange\":" + fishShadowDetectRange.ToString("F1") + "}");
		}
	}

	private void ClearAllFlags()
	{
		SimulateFishFKeyHeld = false;
		SimulateFishFKeyDown = false;
		SimulateFishFKeyUp = false;
		SimulateMouseButton0 = false;
		SimulateMouseButton0Down = false;
		SimulateMouseButton0Up = false;
		OverrideMousePosition = false;
		SimulateWKeyHeld = (SimulateAKeyHeld = (SimulateSKeyHeld = (SimulateDKeyHeld = false)));
		SimulateWKeyDown = (SimulateAKeyDown = (SimulateSKeyDown = (SimulateDKeyDown = false)));
	}

	public void ToggleAutoFish()
	{
		autoFishEnabled = !autoFishEnabled;
		if (autoFishEnabled)
		{
			MelonLogger.Msg("[AutoFish] ON  *** BUILD=LOCAL_H39_20260210 ***");
			DbgLog("H23", "ToggleAutoFish", "Auto fish ENABLED - BUILD MARKER", "{\"build\":\"LOCAL_H39_20260210\",\"time\":" + Time.unscaledTime + "}");
			TransitionTo(FishingState.Scanning);
		}
		else
		{
			MelonLogger.Msg("[AutoFish] OFF");
			ForceStop();
		}
	}

	public void HandleHotkeyInput()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if (isListeningForFishHotkey)
		{
			foreach (KeyCode value in Enum.GetValues(typeof(KeyCode)))
			{
				if (Input.GetKeyDown(value) && (int)value != 0 && (int)value != 323 && (int)value != 324)
				{
					autoFishHotkey = value;
					autoFishHotkeyDisplayName = ((object)value/*cast due to .constrained prefix*/).ToString();
					isListeningForFishHotkey = false;
					break;
				}
			}
			return;
		}
		if (Input.GetKeyDown(autoFishHotkey))
		{
			ToggleAutoFish();
		}
	}

	public void ForceStop()
	{
		autoFishEnabled = false;
		DoRelease();
		ClearAllFlags();
		currentState = FishingState.Idle;
		targetFishShadow = null;
		nearbyFishShadows.Clear();
		biteConfirmCount = 0;
		holdSent = false;
		castClickDone = false;
		fishingPanelWasActive = false;
		vfxActiveAtCastStart = false;
		vfxBecameInactive = false;
		DbgLog("H11", "ForceStop", "Auto fish stopped - all state reset", "{\"time\":" + Time.unscaledTime + "}");
	}

	public void ResetStats()
	{
		fishAttemptCount = 0;
		fishCaughtCount = 0;
	}

	public string GetStatusString()
	{
		switch (currentState)
		{
		case FishingState.Idle:
			return "Idle";
		case FishingState.Scanning:
			return $"Scanning ({fishShadowCount})";
		case FishingState.Casting:
			return "Cast!";
		case FishingState.WaitingBite:
		{
			float num3 = Time.unscaledTime - stateStartTime;
			string arg2 = (strugglingVfxVisible ? " [VFX!]" : (fishingPanelVisible ? " [FP!]" : ""));
			return $"Waiting bite {num3:F0}s{arg2}";
		}
		case FishingState.Reeling:
		{
			float num2 = Time.unscaledTime - stateStartTime;
			string arg = (isHolding ? "HOLD" : "PAUSE");
			return $"REEL {arg} {num2:F1}s ({cycleTimer:F1}s)";
		}
		case FishingState.Cooldown:
		{
			float num = cooldownDuration - (Time.unscaledTime - stateStartTime);
			return $"Cooldown {num:F1}s";
		}
		default:
			return "?";
		}
	}

	public float GetStateTime()
	{
		return Time.unscaledTime - stateStartTime;
	}

	public string GetTargetInfo()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)targetFishShadow != (Object)null && targetFishShadow.activeInHierarchy)
		{
			GameObject val = findPlayerRoot();
			if ((Object)(object)val != (Object)null)
			{
				float num = Vector3.Distance(val.transform.position, targetFishShadow.transform.position);
				return $"Locked ({num:F1}m)";
			}
			return "Locked";
		}
		return "Searching...";
	}
}
