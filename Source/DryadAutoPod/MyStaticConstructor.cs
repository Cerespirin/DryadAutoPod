using HarmonyLib;
using Verse;

namespace Cerespirin.DryadAutoPod
{
	[StaticConstructorOnStartup]
	public static class MyStaticConstructor
	{
		static MyStaticConstructor()
		{
			Harmony harmony = new Harmony("rimworld.cerespirin.dryadautopod");
			harmony.PatchAll();
		}
	}
}
