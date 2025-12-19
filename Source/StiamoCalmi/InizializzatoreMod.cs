using Verse; // Namespace fondamentale di RimWorld
using RimWorld;
using UnityEngine;

namespace StiamoCalmi
{
    // Questo attributo dice a RimWorld di inizializzare la classe all'avvio
    [StaticConstructorOnStartup]
    public static class InizializzatoreMod
    {
        static InizializzatoreMod()
        {
            // Questo apparirà nella console (tasto \ in gioco)
            // Log.Message("Calma Colono: Mod caricata con successo nella versione 1.6!");
            Log.Message("StiamoCalmi_ModLoaded".Translate());

            var harmony = new HarmonyLib.Harmony("kenciccio.StiamoCalmi");
            harmony.PatchAll(); // Cerca automaticamente tutte le classi con [HarmonyPatch]
            // Log.Message("Calma Colono: Patch Harmony applicate!");
            Log.Message("StiamoCalmi_PatchApplied".Translate());
        }
    }
}