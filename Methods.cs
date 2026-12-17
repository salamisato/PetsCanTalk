using StardewValley;
using StardewValley.Characters;

namespace PetsCanTalk 
{
    public partial class ModEntry
    {
        private static bool IsAnimal(NPC instance)
        {
            return (Config.HorseEnabled && instance is Horse) || (Config.PetEnabled && instance is Pet) || (Config.JunimoEnabled && (instance is Junimo || instance is JunimoHarvester));
        }

        private static object CheckType(object inst, NPC __instance)
        {
            if (!Config.ModEnabled || !IsAnimal(__instance))
                return inst;
            return null;
        }

        private static string GetTypeName(NPC npc)
        {
            return npc is Pet pet ? pet.petType.Value : npc.GetType().Name;
        }
    }
}