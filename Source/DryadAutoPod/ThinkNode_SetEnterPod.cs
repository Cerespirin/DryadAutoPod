using RimWorld;
using System.Linq;
using Verse;
using Verse.AI;

namespace Cerespirin.DryadAutoPod
{
	public class ThinkNode_SetEnterPod : ThinkNode
	{
		public override ThinkResult TryIssueJobPackage(Pawn pawn, JobIssueParams jobParams)
		{
			if (MyGameComponent.Cached.dryadAutoPod && !pawn.mindState.returnToHealingPod && pawn.health.hediffSet.hediffs.Any(h => h.def.isInfection || h.def.chronic || h.IsPermanent() || h.def == HediffDefOf.MissingBodyPart))
			{
				pawn.mindState.returnToHealingPod = true;
			}

			return ThinkResult.NoJob;
		}
	}
}
