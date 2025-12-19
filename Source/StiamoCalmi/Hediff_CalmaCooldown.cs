using Verse;
using RimWorld;

namespace StiamoCalmi
{
    // Ereditiamo da HediffWithComps così manteniamo il timer dei ticks
    public class Hediff_CalmaCooldown : HediffWithComps
    {
        // Questo metodo viene chiamato dal gioco quando l'Hediff sparisce
        public override void PostRemoved()
        {
            base.PostRemoved(); // Eseguiamo prima la logica originale

            // 'pawn' è una variabile interna della classe Hediff 
            // che punta al colono che ha appena perso il cooldown.
            if (pawn != null && pawn.InMentalState)
            {
                // Qui componi il tuo messaggio
                //string testoMessaggio = "È nuovamente possibile cercare di far ragionare " + pawn.LabelShort;
                string testoMessaggio = "StiamoCalmi_Cooldown_Finished".Translate(pawn.LabelShort);

                // Invia il messaggio al giocatore (tipo neutro o positivo)
                Messages.Message(testoMessaggio, pawn, MessageTypeDefOf.NeutralEvent);
            }
        }
    }
}