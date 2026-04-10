using System;
using MelonLoader;
using UnityEngine;

public class AutoFishFarm
{
	public enum FarmState
	{
		Idle,
		TeleportToSpot,
		WaitAfterTeleport,
		ScanningForFish,
		FishingAtSpot,
		PostCatch
	}

	public bool farmEnabled;

	public FarmState currentFarmState;

	public int currentSpotIndex;

	private float stateStartTime;

	private int caughtCountAtStart;

	public float scanTimeout = 8f;

	public float teleportDelay = 2f;

	public float postCatchDelay = 2f;

	public int spotsVisited;

	public int spotsWithFish;

	public int totalFishCaught;

	private AutoFishLogic fishLogic;

	private Action<Vector3> teleportAction;

	public static readonly Vector3[] fishingSpotPositions = (Vector3[])(object)new Vector3[74]
	{
		new Vector3(7.6f, 23.7f, 80.9f),
		new Vector3(-31f, 20.4f, 86.7f),
		new Vector3(-69.7f, 20.1f, 85.1f),
		new Vector3(-75.2f, 20.3f, 83.8f),
		new Vector3(-73.1f, 20f, 102.5f),
		new Vector3(-88.1f, 20f, 100.9f),
		new Vector3(-91.6f, 20.2f, 101.6f),
		new Vector3(-99.4f, 20f, 112.8f),
		new Vector3(-106.9f, 19.8f, 117.7f),
		new Vector3(-119.2f, 19.5f, 120f),
		new Vector3(-75.9f, 24.9f, 57.2f),
		new Vector3(-81.5f, 25.1f, 58f),
		new Vector3(-93.2f, 25f, 58.3f),
		new Vector3(-100.7f, 25.3f, 53.7f),
		new Vector3(-104.5f, 24.9f, 47.1f),
		new Vector3(-98f, 24.9f, 41.2f),
		new Vector3(-103.2f, 19.3f, -41.6f),
		new Vector3(-103.2f, 19.3f, -47.9f),
		new Vector3(-99f, 19.3f, -53.7f),
		new Vector3(-86f, 19.6f, -56.8f),
		new Vector3(-87.5f, 19.7f, -49.6f),
		new Vector3(-90.4f, 19.4f, -47.3f),
		new Vector3(-63.8f, 17.4f, -85.4f),
		new Vector3(-72.2f, 18.4f, -78.8f),
		new Vector3(-85.2f, 18.5f, -81.1f),
		new Vector3(-136f, 10.8f, -164.4f),
		new Vector3(80.3f, 21.7f, 2f),
		new Vector3(83.4f, 21.6f, 9.2f),
		new Vector3(83.2f, 21.6f, 14.3f),
		new Vector3(79f, 22f, 28.6f),
		new Vector3(81.1f, 22.2f, 33.5f),
		new Vector3(79.3f, 22.1f, 40.1f),
		new Vector3(78.9f, 21.8f, 47.1f),
		new Vector3(74.9f, 21.8f, 59.4f),
		new Vector3(74.8f, 21.5f, -22.9f),
		new Vector3(70.7f, 21.5f, -37.1f),
		new Vector3(65.2f, 21.5f, -33f),
		new Vector3(177.1f, 31.2f, 94.4f),
		new Vector3(181.8f, 31.2f, 89.2f),
		new Vector3(177.2f, 31.4f, 82.7f),
		new Vector3(158.5f, 21.1f, 19.7f),
		new Vector3(156.3f, 21.3f, 11.9f),
		new Vector3(166.4f, 21.2f, 3.1f),
		new Vector3(-34.8f, 10.6f, -142.6f),
		new Vector3(-30f, 11.3f, 154.9f),
		new Vector3(-39.6f, 11.3f, -161f),
		new Vector3(-30.5f, 10.8f, 130.2f),
		new Vector3(-23.7f, 11f, 131.1f),
		new Vector3(-17.9f, 11.1f, -134.8f),
		new Vector3(-11.2f, 10.7f, -134.6f),
		new Vector3(-5.4f, 11f, -148.6f),
		new Vector3(-3.9f, 10.9f, -155.1f),
		new Vector3(-2.6f, 10.9f, -158.5f),
		new Vector3(2.8f, 10.9f, -159.8f),
		new Vector3(11.1f, 10.7f, -154.1f),
		new Vector3(19.6f, 10.6f, -155.7f),
		new Vector3(25.1f, 10.7f, -155.8f),
		new Vector3(27.4f, 10.8f, -154f),
		new Vector3(42.5f, 11.1f, -166.9f),
		new Vector3(30f, 12.4f, -168.6f),
		new Vector3(17.1f, 11.5f, -173.7f),
		new Vector3(16f, 11.5f, -174.1f),
		new Vector3(15.3f, 11.5f, -175.9f),
		new Vector3(16.2f, 11.5f, -177.3f),
		new Vector3(22.5f, 10.5f, -178.1f),
		new Vector3(22.8f, 10.5f, -180f),
		new Vector3(22.7f, 10.6f, -182.6f),
		new Vector3(26.9f, 11.5f, -186.9f),
		new Vector3(23.5f, 11.5f, -187.6f),
		new Vector3(20.2f, 11.5f, -188.3f),
		new Vector3(18.2f, 11.5f, -189.6f),
		new Vector3(15.7f, 11.5f, -188.9f),
		new Vector3(16f, 11.5f, -186.6f),
		new Vector3(18f, 11.5f, -186.2f)
	};

	public AutoFishFarm(AutoFishLogic fishLogic, Action<Vector3> teleportAction)
	{
		this.fishLogic = fishLogic;
		this.teleportAction = teleportAction;
	}

	public void Update()
	{
		if (farmEnabled && fishLogic != null)
		{
			switch (currentFarmState)
			{
			case FarmState.TeleportToSpot:
				DoTeleportToSpot();
				break;
			case FarmState.WaitAfterTeleport:
				UpdateWaitAfterTeleport();
				break;
			case FarmState.ScanningForFish:
				UpdateScanningForFish();
				break;
			case FarmState.FishingAtSpot:
				UpdateFishingAtSpot();
				break;
			case FarmState.PostCatch:
				UpdatePostCatch();
				break;
			}
		}
	}

	private void DoTeleportToSpot()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (fishingSpotPositions.Length != 0)
		{
			if (fishLogic.autoFishEnabled)
			{
				fishLogic.ForceStop();
			}
			Vector3 val = fishingSpotPositions[currentSpotIndex];
			MelonLogger.Msg($"[FishFarm] Teleporting to spot #{currentSpotIndex + 1}/{fishingSpotPositions.Length} ({val.x:F1}, {val.y:F1}, {val.z:F1})");
			teleportAction?.Invoke(val);
			TransitionTo(FarmState.WaitAfterTeleport);
		}
	}

	private void UpdateWaitAfterTeleport()
	{
		if (Time.unscaledTime - stateStartTime >= teleportDelay)
		{
			caughtCountAtStart = fishLogic.fishCaughtCount;
			if (!fishLogic.autoFishEnabled)
			{
				fishLogic.ToggleAutoFish();
			}
			MelonLogger.Msg($"[FishFarm] Arrived at spot #{currentSpotIndex + 1}, scanning for fish...");
			TransitionTo(FarmState.ScanningForFish);
		}
	}

	private void UpdateScanningForFish()
	{
		float num = Time.unscaledTime - stateStartTime;
		if (fishLogic.currentState == AutoFishLogic.FishingState.Casting || fishLogic.currentState == AutoFishLogic.FishingState.WaitingBite || fishLogic.currentState == AutoFishLogic.FishingState.Reeling)
		{
			spotsWithFish++;
			MelonLogger.Msg($"[FishFarm] Fish found at spot #{currentSpotIndex + 1}! Fishing...");
			TransitionTo(FarmState.FishingAtSpot);
		}
		else if (num >= scanTimeout)
		{
			MelonLogger.Msg($"[FishFarm] No fish at spot #{currentSpotIndex + 1}, moving on...");
			if (fishLogic.autoFishEnabled)
			{
				fishLogic.ForceStop();
			}
			MoveToNextSpot();
		}
	}

	private void UpdateFishingAtSpot()
	{
		if (fishLogic.fishCaughtCount > caughtCountAtStart)
		{
			totalFishCaught++;
			MelonLogger.Msg($"[FishFarm] Fish caught at spot #{currentSpotIndex + 1}! Total: {totalFishCaught}");
			if (fishLogic.autoFishEnabled)
			{
				fishLogic.ForceStop();
			}
			TransitionTo(FarmState.PostCatch);
		}
		else if (Time.unscaledTime - stateStartTime >= 120f)
		{
			MelonLogger.Msg("[FishFarm] Fishing timeout at spot, moving on...");
			if (fishLogic.autoFishEnabled)
			{
				fishLogic.ForceStop();
			}
			MoveToNextSpot();
		}
	}

	private void UpdatePostCatch()
	{
		if (Time.unscaledTime - stateStartTime >= postCatchDelay)
		{
			MoveToNextSpot();
		}
	}

	private void MoveToNextSpot()
	{
		currentSpotIndex = (currentSpotIndex + 1) % fishingSpotPositions.Length;
		spotsVisited++;
		TransitionTo(FarmState.TeleportToSpot);
	}

	private void TransitionTo(FarmState newState)
	{
		currentFarmState = newState;
		stateStartTime = Time.unscaledTime;
	}

	public void ToggleFarm()
	{
		farmEnabled = !farmEnabled;
		if (farmEnabled)
		{
			MelonLogger.Msg("[FishFarm] ENABLED - Auto teleport fishing started!");
			spotsVisited = 0;
			spotsWithFish = 0;
			totalFishCaught = 0;
			TransitionTo(FarmState.TeleportToSpot);
		}
		else
		{
			StopFarm();
		}
	}

	public void StopFarm()
	{
		farmEnabled = false;
		currentFarmState = FarmState.Idle;
		if (fishLogic != null && fishLogic.autoFishEnabled)
		{
			fishLogic.ForceStop();
		}
		MelonLogger.Msg("[FishFarm] STOPPED");
	}

	public string GetFarmStatusString()
	{
		return currentFarmState switch
		{
			FarmState.Idle => "Idle", 
			FarmState.TeleportToSpot => $"Teleporting to #{currentSpotIndex + 1}", 
			FarmState.WaitAfterTeleport => $"Arriving... {Time.unscaledTime - stateStartTime:F1}s", 
			FarmState.ScanningForFish => $"Scanning #{currentSpotIndex + 1} ({Time.unscaledTime - stateStartTime:F0}s/{scanTimeout:F0}s)", 
			FarmState.FishingAtSpot => $"Fishing at #{currentSpotIndex + 1}...", 
			FarmState.PostCatch => "Fish caught! Moving...", 
			_ => "?", 
		};
	}
}
