using System;
using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(typeof(Input), "GetKey", new Type[] { typeof(string) })]
public class InputGetKeyStringPatch
{
	public static void Postfix(string name, ref bool __result)
	{
		if ((name == "f" || name == "F") && HeartopiaComplete.SimulateFKeyHeld)
		{
			__result = true;
		}
	}
}
