using System;
using HarmonyLib;
using HeartopiaMod;
using UnityEngine;

[HarmonyPatch(typeof(Input), "GetAxisRaw", new Type[] { typeof(string) })]
public class AutoFishGetAxisRawPatch
{
	public static void Postfix(string axisName, ref float __result)
	{
		if (HeartopiaComplete.ShouldBlockGameplayInput())
		{
			__result = 0f;
		}
		else
		{
			if (axisName == null)
			{
				return;
			}
			string text = axisName.ToLower();
			if (text == "horizontal")
			{
				if (AutoFishLogic.SimulateAKeyHeld)
				{
					__result = -1f;
				}
				else if (AutoFishLogic.SimulateDKeyHeld)
				{
					__result = 1f;
				}
			}
			else if (text == "vertical")
			{
				if (AutoFishLogic.SimulateSKeyHeld)
				{
					__result = -1f;
				}
				else if (AutoFishLogic.SimulateWKeyHeld)
				{
					__result = 1f;
				}
			}
		}
	}
}
