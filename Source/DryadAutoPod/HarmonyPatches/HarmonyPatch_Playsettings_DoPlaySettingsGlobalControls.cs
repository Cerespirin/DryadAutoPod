using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Cerespirin.DryadAutoPod
{
	[HarmonyPatch(typeof(PlaySettings), nameof(PlaySettings.DoPlaySettingsGlobalControls))]
	public static class HarmonyPatch_PlaySettings_DoPlaySettingsGlobalControls
	{
		public static void Postfix(WidgetRow row, bool worldView)
		{
			if (!worldView)
			{
				row.ToggleableIcon(ref MyGameComponent.Cached.dryadAutoPod, iconCached, "DryadAutoPod_PlaySetting_ToggleAutoPod".Translate(), SoundDefOf.Mouseover_ButtonToggle);
			}
		}

		public static readonly Texture2D iconCached = Widgets.GetIconFor(ThingDefOf.DryadHealingPod);
	}
}
