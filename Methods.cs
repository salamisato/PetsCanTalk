using StardewValley;
using StardewValley.Characters;
using System.Collections.Generic;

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

        /// <summary>The sheet names to try for an animal, most specific first. 
        /// For pets, it's name (ie. Miso), then breed (ie. Cat_2), then type (ie. Cat). 
        /// For horses and junimos, it's name (ie. Grover), then class name (ie. Horse).</summary>
        private static IEnumerable<string> GetSheetCandidates(NPC npc)
        {
            yield return npc.Name;
            if (npc is Pet pet)
            {
                yield return $"{pet.petType.Value}_{pet.whichBreed.Value}";
                yield return pet.petType.Value;
            }
            else
            {
                yield return npc.GetType().Name;
            }
        }

        /// <summary>Find the first sheet that exists under the given asset folder (e.g. "Portraits\\"). If none exist, falls back to the type name.</summary>
        private static string ResolveSheetName<T>(NPC npc, string folder)
        {
            foreach (var candidate in GetSheetCandidates(npc))
            {
                try
                {
                    Game1.content.Load<T>(folder + candidate);
                    return candidate;
                }
                catch
                {
                }
            }
            return GetTypeName(npc);
        }
    }
}
