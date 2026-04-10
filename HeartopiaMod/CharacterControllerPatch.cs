using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(typeof(CharacterController), "Move")]
public static class CharacterControllerPatch
{
	public static bool MovePrefix(CharacterController __instance, ref Vector3 motion)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (HeartopiaComplete.OverridePlayerPosition && (Object)(object)__instance != (Object)null && (Object)(object)((Component)__instance).gameObject == (Object)(object)HeartopiaComplete.GetLocalPlayer())
		{
			Vector3 position = ((Component)__instance).transform.position;
			Vector3 val = HeartopiaComplete.OverridePosition - position;
			motion = val;
		}
		else if ((Object)(object)__instance != (Object)null && (Object)(object)((Component)__instance).gameObject == (Object)(object)HeartopiaComplete.GetLocalPlayer() && HeartopiaComplete.ShouldBlockGameplayInput())
		{
			motion = Vector3.zero;
		}
		return true;
	}
}
