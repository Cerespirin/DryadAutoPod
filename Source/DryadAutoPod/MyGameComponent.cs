using Verse;

namespace Cerespirin.DryadAutoPod
{
	public class MyGameComponent : GameComponent
	{
		public static MyGameComponent Cached
		{
			get
			{
				if (cachedComponent == null)
				{
					cachedComponent = Current.Game.GetComponent<MyGameComponent>();
				}
				return cachedComponent;
			}
		}

		[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Is part of a shipped public API.")]
		public MyGameComponent(Game game) { }

		public override void ExposeData()
		{
			Scribe_Values.Look(ref dryadAutoPod, "dryadAutoPod");
		}

		public bool dryadAutoPod = false;
		private static MyGameComponent cachedComponent;
	}
}
