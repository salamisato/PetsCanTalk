using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Characters;
using HarmonyLib;

namespace PetsCanTalk 
{
    public partial class ModEntry
    {
        // Horses
        [HarmonyPatch(typeof(Horse), nameof(Horse.canTalk))]
        public class Horse_canTalk_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                if (!Config.ModEnabled)
                    return true;
                __result = true;
                return false;
            }

        }
        [HarmonyPatch(typeof(Horse), nameof(Horse.checkAction))]
        public class Horse_checkAction_Patch
        {
            public static bool Prefix(Horse __instance, ref bool __result, Farmer who, GameLocation l)
            {
                if (!Config.ModEnabled || __instance.CurrentDialogue is null || __instance.CurrentDialogue.Count == 0 || __instance.Name.Length <= 0)
                    return true;
                var method = typeof(NPC).GetMethod("checkAction");
                var ftn = method.MethodHandle.GetFunctionPointer();
                var func = (Func<Farmer, GameLocation, bool>)Activator.CreateInstance(typeof(Func<Farmer, GameLocation, bool>), __instance, ftn);
                __result = func.Invoke(who, l);
                return false;
            }

        }

        // Junimos
        [HarmonyPatch(typeof(Junimo), nameof(Junimo.canTalk))]
        public class Junimo_canTalk_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                if (!Config.ModEnabled)
                    return true;
                __result = true;
                return false;
            }

        }

        // Harvest hut junimos
        [HarmonyPatch(typeof(JunimoHarvester), nameof(JunimoHarvester.canTalk))]
        public class JunimoHarvester_canTalk_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                if (!Config.ModEnabled || !Config.JunimoEnabled)
                    return true;
                __result = true;
                return false;
            }

        }

        // Pets
        [HarmonyPatch(typeof(Pet), nameof(Pet.canTalk))]
        public class Pet_canTalk_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                if (!Config.ModEnabled)
                    return true;
                __result = true;
                return false;
            }

        }
        [HarmonyPatch(typeof(Pet), nameof(Pet.checkAction))]
        public class Pet_checkAction_Patch
        {
            public static bool Prefix(Pet __instance, ref bool __result, Farmer who, GameLocation l)
            {
                if (!Config.ModEnabled || __instance.CurrentDialogue is null || __instance.CurrentDialogue.Count == 0 || __instance.Name.Length <= 0)
                    return true;
                var method = typeof(NPC).GetMethod("checkAction");
                var ftn = method.MethodHandle.GetFunctionPointer();
                var func = (Func<Farmer, GameLocation, bool>)Activator.CreateInstance(typeof(Func<Farmer, GameLocation, bool>), __instance, ftn);
                __result = func.Invoke(who, l);
                return false;
            }

        }

        // Allows dialogue for pets, horses, and junimos.
        [HarmonyPatch(typeof(NPC), nameof(NPC.Dialogue))]
        [HarmonyPatch(MethodType.Getter)]
        public class NPC_Dialogue_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling NPC.Dialogue");
                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].opcode == OpCodes.Isinst)
                    {
                        SMonitor.Log($"adding check for {codes[i].operand}");
                        codes.Insert(i + 1, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(CheckType))));
                        codes.Insert(i + 1, new CodeInstruction(OpCodes.Ldarg_0));
                    }
                }

                return codes.AsEnumerable();
            }
        }

        // Loads dialogue for pets, horses, and junimos the same way it loads for villagers.
        [HarmonyPatch(typeof(NPC), nameof(NPC.CurrentDialogue), MethodType.Getter)]
        public class NPC_CurrentDialogue_Patch
        {
            private static readonly MethodInfo LoadCurrentDialogue = AccessTools.Method(typeof(NPC), "loadCurrentDialogue");

            public static bool Prefix(NPC __instance, ref Stack<Dialogue> __result)
            {
                if (!Config.ModEnabled || __instance.IsVillager || !IsAnimal(__instance) || __instance.TemporaryDialogue != null)
                    return true;

                Game1.npcDialogues ??= new Dictionary<string, Stack<Dialogue>>();
                if (!Game1.npcDialogues.TryGetValue(__instance.Name, out var stack) || stack == null)
                {
                    stack = (Stack<Dialogue>)LoadCurrentDialogue.Invoke(__instance, null);
                    Game1.npcDialogues[__instance.Name] = stack;
                }
                __result = stack;
                return false;
            }
        }

        // Loads a portrait for pets, horses, and junimos 
        [HarmonyPatch(typeof(NPC), nameof(NPC.Portrait), MethodType.Getter)]
        public class NPC_Portrait_Patch
        {
            private static readonly HashSet<string> failed = new();

            public static void Postfix(NPC __instance, ref Texture2D __result)
            {
                if (__result != null || !Config.ModEnabled || __instance.IsVillager || !IsAnimal(__instance))
                    return;
                string asset = "Portraits\\" + __instance.getTextureName();
                if (failed.Contains(asset))
                    return;
                try
                {
                    __result = Game1.content.Load<Texture2D>(asset);
                    __instance.Portrait = __result;
                }
                catch (Exception ex)
                {
                    failed.Add(asset);
                    SMonitor.Log($"Couldn't load {asset}: {ex.Message}", StardewModdingAPI.LogLevel.Warn);
                }
            }
        }

        [HarmonyPatch(typeof(NPC), nameof(NPC.getTextureName))]
        public class NPC_getTextureName_Patch
        {
            public static bool Prefix(NPC __instance, ref string __result)
            {
                if (!Config.ModEnabled || !IsAnimal(__instance))
                    return true;
                if (genericPortraitList.TryGetValue(__instance, out var b))
                {
                    __result = b ? GetTypeName(__instance) : __instance.Name;
                    return false;
                }
                try
                {
                    Game1.content.Load<Texture2D>("Portraits\\" + __instance.Name);
                    genericPortraitList.Add(__instance, false);
                    __result = __instance.Name;
                }
                catch
                {
                    genericPortraitList.Add(__instance, true);
                    __result = GetTypeName(__instance);
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(NPC), nameof(NPC.GetDialogueSheetName))]
        public class NPC_GetDialogueSheetName_Patch
        {
            public static bool Prefix(NPC __instance, ref string __result)
            {
                if (!Config.ModEnabled || !IsAnimal(__instance))
                    return true;
                if (genericDialogueList.TryGetValue(__instance, out var b))
                {
                    __result = b ? GetTypeName(__instance) : __instance.Name;
                    return false;
                }
                try
                {
                    Game1.content.Load<Dictionary<string, string>>("Characters\\Dialogue\\" + __instance.Name);
                    genericDialogueList.Add(__instance, false);
                    __result = __instance.Name;
                }
                catch
                {
                    genericDialogueList.Add(__instance, true);
                    __result = GetTypeName(__instance);
                }
                return false;
            }
        }
    }
}