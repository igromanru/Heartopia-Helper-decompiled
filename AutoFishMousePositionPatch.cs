using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(Input), "get_mousePosition")]
public class AutoFishMousePositionPatch
{
	public static void Postfix(ref Vector3 __result)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (AutoFishLogic.OverrideMousePosition)
		{
			__result = AutoFishLogic.SimulateMousePosition;
		}
	}
}
