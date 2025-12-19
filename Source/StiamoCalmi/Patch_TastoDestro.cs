using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.AI;

namespace StiamoCalmi
{
    [HarmonyPatch(typeof(FloatMenuMakerMap), "GetOptions")]
    public static class Patch_TastoDestro
    {
        public static void Postfix(ref List<FloatMenuOption> __result, List<Pawn> selectedPawns, Vector3 clickPos, ref FloatMenuContext context)
        {
            Pawn negoziatore = selectedPawns.FirstOrDefault();
            if (negoziatore == null) return;

            IntVec3 c = IntVec3.FromVector3(clickPos);
            Pawn bersaglio = c.GetFirstPawn(negoziatore.Map);

            HediffDef cooldownDef = DefDatabase<HediffDef>.GetNamed("CalmaCooldown_Hediff", false);

            if (bersaglio != null && 
                bersaglio != negoziatore && 
                bersaglio.InMentalState && 
                !negoziatore.WorkTagIsDisabled(WorkTags.Social) && 
                negoziatore.health.capacities.CapableOf(PawnCapacityDefOf.Talking) &&
                (cooldownDef == null || !bersaglio.health.hediffSet.HasHediff(cooldownDef)))
            {
                // Creiamo l'opzione del menu
                FloatMenuOption opzioneCalma = new FloatMenuOption(
                    // "Tenta di calmare " + bersaglio.LabelShort,
                    "StiamoCalmi_TryToCalm".Translate(bersaglio.LabelShort),
                    delegate {
                        // --- QUI COLLEGIAMO IL JOB ---

                        // 1. Cerchiamo la definizione del lavoro che abbiamo scritto nell'XML
                        JobDef defDelLavoro = JobDefOf_Calma.StiamoCalmi_Job;
                        // NOTA: Se JobDefOf non lo trova automaticamente, usa:
                        // JobDef defDelLavoro = DefDatabase<JobDef>.GetNamed("StiamoCalmi_Job");

                        // 2. Creiamo l'istanza del Job assegnando il bersaglio a "TargetA"
                        Job jobCalma = JobMaker.MakeJob(defDelLavoro, bersaglio);

                        // 3. Diciamo al colono di interrompere quello che sta facendo e fare QUESTO
                        negoziatore.jobs.TryTakeOrderedJob(jobCalma, JobTag.Misc);
                    },
                    MenuOptionPriority.High,
                    null,
                    bersaglio
                );

                __result.Add(opzioneCalma);
            }
        }
    }
}