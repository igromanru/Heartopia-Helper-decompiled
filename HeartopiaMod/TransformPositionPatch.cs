using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public static class TransformPositionPatch
{
	public static bool SetPositionPrefix(Transform __instance, ref Vector3 value)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance == (Object)null || (Object)(object)((Component)__instance).gameObject == (Object)null)
		{
			return true;
		}
		GameObject localPlayer = HeartopiaComplete.GetLocalPlayer();
		string name = ((Object)((Component)__instance).gameObject).name;
		if (HeartopiaComplete.OverridePlayerPosition && (Object)(object)((Component)__instance).gameObject == (Object)(object)localPlayer)
		{
			value = HeartopiaComplete.OverridePosition;
		}
		if (HeartopiaComplete.OverrideCameraPosition && name == "Main Camera")
		{
			value = HeartopiaComplete.CameraOverridePos;
		}
		return true;
	}
}
