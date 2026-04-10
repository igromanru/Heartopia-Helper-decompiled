using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public static class CharacterRotationPatch
{
	public static bool SetRotationPrefix(Transform __instance, ref Quaternion value)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance == (Object)null || (Object)(object)((Component)__instance).gameObject == (Object)null)
		{
			return true;
		}
		if (HeartopiaComplete.OverridePlayerRotation && ((Object)((Component)__instance).gameObject).name == "p_player_skeleton(Clone)")
		{
			value = HeartopiaComplete.PlayerOverrideRot;
		}
		return true;
	}
}
