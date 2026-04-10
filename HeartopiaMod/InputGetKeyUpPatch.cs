using System;
using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(typeof(Input), "GetKeyUp", new Type[] { typeof(KeyCode) })]
public class InputGetKeyUpPatch
{
	public static void Postfix(KeyCode key, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		if ((int)key == 102 && HeartopiaComplete.SimulateFKeyUp)
		{
			__result = true;
		}
	}
}
