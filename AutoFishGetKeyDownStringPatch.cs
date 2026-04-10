using System;
using HarmonyLib;
using HeartopiaMod;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetKeyDown", new Type[] { typeof(string) })]
public class AutoFishGetKeyDownStringPatch
{
	public static void Postfix(string name, ref bool __result)
	{
		if (HeartopiaComplete.ShouldBlockGameplayInput() && !HeartopiaComplete.IsMenuToggleKeyName(name))
		{
			__result = false;
		}
		else if (name != null)
		{
			string text = name.ToLower();
			if (text == "f" && AutoFishLogic.SimulateFishFKeyDown)
			{
				__result = true;
			}
			else if (text == "w" && AutoFishLogic.SimulateWKeyDown)
			{
				__result = true;
			}
			else if (text == "a" && AutoFishLogic.SimulateAKeyDown)
			{
				__result = true;
			}
			else if (text == "s" && AutoFishLogic.SimulateSKeyDown)
			{
				__result = true;
			}
			else if (text == "d" && AutoFishLogic.SimulateDKeyDown)
			{
				__result = true;
			}
		}
	}
}
