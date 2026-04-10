using System;
using HarmonyLib;
using HeartopiaMod;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetKey", new Type[] { typeof(string) })]
public class AutoFishGetKeyStringPatch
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
			if (text == "f" && AutoFishLogic.SimulateFishFKeyHeld)
			{
				__result = true;
			}
			else if (text == "w" && AutoFishLogic.SimulateWKeyHeld)
			{
				__result = true;
			}
			else if (text == "a" && AutoFishLogic.SimulateAKeyHeld)
			{
				__result = true;
			}
			else if (text == "s" && AutoFishLogic.SimulateSKeyHeld)
			{
				__result = true;
			}
			else if (text == "d" && AutoFishLogic.SimulateDKeyHeld)
			{
				__result = true;
			}
		}
	}
}
