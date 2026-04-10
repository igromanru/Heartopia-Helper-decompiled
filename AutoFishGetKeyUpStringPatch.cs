using System;
using HarmonyLib;
using HeartopiaMod;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetKeyUp", new Type[] { typeof(string) })]
public class AutoFishGetKeyUpStringPatch
{
	public static void Postfix(string name, ref bool __result)
	{
		if (HeartopiaComplete.ShouldBlockGameplayInput() && !HeartopiaComplete.IsMenuToggleKeyName(name))
		{
			__result = false;
		}
		else if (name != null && name.ToLower() == "f" && AutoFishLogic.SimulateFishFKeyUp)
		{
			__result = true;
		}
	}
}
