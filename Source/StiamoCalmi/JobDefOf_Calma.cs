using RimWorld;
using Verse;

namespace StiamoCalmi
{
    [DefOf] // Questo attributo dice a RimWorld di riempire i campi all'avvio
    public static class JobDefOf_Calma
    {
        // Il nome della variabile DEVE essere uguale al <defName> nell'XML
        public static JobDef StiamoCalmi_Job;

        static JobDefOf_Calma()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(JobDefOf_Calma));
        }
    }
}