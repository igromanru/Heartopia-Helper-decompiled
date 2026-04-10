using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public static class TransformRotationPatch
{
	public static bool SetRotationPrefix(Transform __instance, ref Quaternion value)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance == (Object)null || (Object)(object)((Component)__instance).gameObject == (Object)null)
		{
			return true;
		}
		if (HeartopiaComplete.OverrideCameraPosition && ((Object)((Component)__instance).gameObject).name == "Main Camera")
		{
			value = HeartopiaComplete.CameraOverrideRot;
		}
		return true;
	}
}
