using System.Collections.Generic;
using Verse;
using Verse.AI;
using RimWorld;

namespace StiamoCalmi
{
    public class JobDriver_StiamoCalmi : JobDriver
    {
        private int timerFrasi = 0; // Contatore per i messaggi

        // 1. Determina se il colono può iniziare il lavoro
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            // Prenota il bersaglio (TargetA) affinché altri non interagiscano nello stesso modo
            return this.pawn.Reserve(this.job.targetA, this.job, 1, -1, null, errorOnFailed);
        }

        // 2. Definisce la sequenza di azioni
        protected override IEnumerable<Toil> MakeNewToils()
        {
            // Fallimento se il bersaglio sparisce o non è più in crisi
            this.FailOnDespawnedOrNull(TargetIndex.A);

            // TOIL 1: Cammina verso il bersaglio
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

            // TOIL 2: Aspetta e "parla"
            Toil parla = new Toil();
            parla.initAction = delegate
            {
                timerFrasi = 0; // Resetta il timer all'inizio
                Log.Message("StiamoCalmi_StartToTalk".Translate(pawn.LabelShort, TargetA.Thing.LabelShort));
            };

            parla.tickAction = delegate
            {
                // Recuperiamo il bersaglio in modo sicuro
                Pawn bersaglio = TargetA.Thing as Pawn;
                if (bersaglio == null) return;

                // 1. Entrambi si guardano in faccia
                pawn.rotationTracker.FaceCell(bersaglio.Position);
                bersaglio.rotationTracker.FaceCell(pawn.Position);

                // 2. Gestione del dialogo (timer basato sui Tick)
                timerFrasi++;

                // Ogni 150 Tick (circa 2.5 secondi) parla il Negoziatore
                if (timerFrasi % 150 == 0)
                {
                    int rand = UnityEngine.Random.Range(1, 5);
                    MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, ("StiamoCalmi_Frase" + rand).Translate(), 2.5f);
                }

                // A metà tra i messaggi del negoziatore (dopo 75 Tick), risponde il Bersaglio
                if (timerFrasi % 150 == 75)
                {
                    int randB = UnityEngine.Random.Range(1, 5);
                    MoteMaker.ThrowText(bersaglio.DrawPos, bersaglio.Map, ("StiamoCalmi_Risposta" + randB).Translate(), 2.0f);
                }
            };

            parla.defaultCompleteMode = ToilCompleteMode.Delay;
            parla.defaultDuration = 450;
            yield return parla;

            // TOIL 3: Il calcolo finale (Successo/Fallimento)
            yield return Toils_General.Do(delegate
            {
                Pawn bersaglio = (Pawn)job.targetA.Thing;

                if (bersaglio != null && bersaglio.InMentalState)
                {
                    // 1. Probabilità base sulla Skill Sociale
                    float livelloSociale = pawn.skills.GetSkill(SkillDefOf.Social).Level;
                    float probSuccesso = 0.15f + (livelloSociale / 20f) * 0.65f;

                    // 2. Bonus Tratto "Gentile"
                    if (pawn.story?.traits != null && pawn.story.traits.HasTrait(TraitDefOf.Kind))
                    {
                        probSuccesso += 0.20f;
                    }

                    // 3. Controllo Ispirazione (Recupero dinamico per evitare errori di compilazione)
                    bool successoGarantito = false;
                    if (pawn.Inspired)
                    {
                        // Cerchiamo l'ispirazione per nome interno (Inspired_SocialTrade è il defName standard)
                        if (pawn.InspirationDef == DefDatabase<InspirationDef>.GetNamed("Inspired_SocialTrade", false))
                        {
                            successoGarantito = true;
                            pawn.mindState.inspirationHandler.EndInspiration(pawn.InspirationDef);
                        }
                    }

                    // 4. Risultato finale
                    if (successoGarantito || Rand.Value < probSuccesso)
                    {
                        bersaglio.MentalState.RecoverFromState();
                        pawn.skills.Learn(SkillDefOf.Social, 150f);
                        // Messages.Message(pawn.LabelShort + " ha calmato " + bersaglio.LabelShort + (successoGarantito ? " (Ispirazione!)" : ""), bersaglio, MessageTypeDefOf.PositiveEvent);
                        Messages.Message("StiamoCalmi_CalmSuccess".Translate(pawn.LabelShort, bersaglio.LabelShort), bersaglio, MessageTypeDefOf.PositiveEvent);
                    }
                    else
                    {
                        pawn.skills.Learn(SkillDefOf.Social, 50f);

                        // Applichiamo il malus (AnnoyingConversation è un ThoughtDef standard)
                        ThoughtDef malusDef = DefDatabase<ThoughtDef>.GetNamed("AnnoyingConversation", false);
                        if (malusDef != null && bersaglio.needs?.mood?.thoughts != null)
                        {
                            bersaglio.needs.mood.thoughts.memories.TryGainMemory(malusDef, pawn);
                        }

                        // Messages.Message(pawn.LabelShort + " ha fallito nel calmare " + bersaglio.LabelShort + ".", bersaglio, MessageTypeDefOf.NegativeEvent);
                        Messages.Message("StiamoCalmi_CalmFail".Translate(pawn.LabelShort, bersaglio.LabelShort), bersaglio, MessageTypeDefOf.NegativeEvent);
                    }

                    HediffDef cooldownDef = DefDatabase<HediffDef>.GetNamed("CalmaCooldown_Hediff", false);
                    if (cooldownDef != null)
                    {
                        bersaglio.health.AddHediff(cooldownDef);
                    }
                }
            });           
        }
    }
}