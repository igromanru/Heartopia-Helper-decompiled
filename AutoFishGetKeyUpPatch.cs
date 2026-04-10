using System;
using HarmonyLib;
using HeartopiaMod;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetKeyUp", new Type[] { typeof(KeyCode) })]
public class AutoFishGetKeyUpPatch
{
	public static void Postfix(KeyCode key, ref bool __result)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (HeartopiaComplete.ShouldBlockGameplayInput() && !HeartopiaComplete.IsMenuToggleKey(key))
		{
			__result = false;
		}
		else if ((int)key == 102 && AutoFishLogic.SimulateFishFKeyUp)
		{
			__result = true;
		}
	}
}
