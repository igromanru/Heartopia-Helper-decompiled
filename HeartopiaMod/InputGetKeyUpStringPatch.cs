using System;
using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(typeof(Input), "GetKeyUp", new Type[] { typeof(string) })]
public class InputGetKeyUpStringPatch
{
	public static void Postfix(string name, ref bool __result)
	{
		if ((name == "f" || name == "F") && HeartopiaComplete.SimulateFKeyUp)
		{
			__result = true;
		}
	}
}
