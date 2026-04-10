using System;
using HarmonyLib;
using HeartopiaMod;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetKey", new Type[] { typeof(KeyCode) })]
public class AutoFishGetKeyPatch
{
	public static void Postfix(KeyCode key, ref bool __result)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		if (HeartopiaComplete.ShouldBlockGameplayInput() && !HeartopiaComplete.IsMenuToggleKey(key))
		{
			__result = false;
		}
		else if ((int)key == 102 && AutoFishLogic.SimulateFishFKeyHeld)
		{
			__result = true;
		}
		else if ((int)key == 119 && AutoFishLogic.SimulateWKeyHeld)
		{
			__result = true;
		}
		else if ((int)key == 97 && AutoFishLogic.SimulateAKeyHeld)
		{
			__result = true;
		}
		else if ((int)key == 115 && AutoFishLogic.SimulateSKeyHeld)
		{
			__result = true;
		}
		else if ((int)key == 100 && AutoFishLogic.SimulateDKeyHeld)
		{
			__result = true;
		}
	}
}
