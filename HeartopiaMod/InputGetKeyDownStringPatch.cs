using System;
using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(typeof(Input), "GetKeyDown", new Type[] { typeof(string) })]
public class InputGetKeyDownStringPatch
{
	public static void Postfix(string name, ref bool __result)
	{
		if ((name == "f" || name == "F") && HeartopiaComplete.SimulateFKeyDown)
		{
			__result = true;
		}
	}
}
