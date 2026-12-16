using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using SpiderCore.Common.Logging;
using StardewValley;
using StardewValley.Extensions;

namespace StackableDialogue.Patches;

public static class DialoguePatches
{
    public static void Patch(Harmony harmony)
    {
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(NPC),
                name: nameof(NPC.TryGetDialogue),
                parameters: [typeof(string)]
            ),
            prefix: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(NPC_TryGetDialogue_Prefix)
            )
        );

        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(NPC),
                name: nameof(NPC.TryGetDialogue),
                parameters: [typeof(string), typeof(object[])]
            ),
            prefix: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(NPC_TryGetDialogue_Prefix)
            )
        );
        
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(NPC),
                name: nameof(NPC.arriveAt)
            ),
            transpiler: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(NPC_DialogueTryGetValue_Transpiler)
            )
        );
        
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(NPC),
                name: nameof(NPC.performTenMinuteUpdate)
            ),
            transpiler: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(NPC_DialogueTryGetValue_Transpiler)
            )
        );
    }

    public static void NPC_TryGetDialogue_Prefix(NPC __instance, ref string key)
    {
        // Dictionary<string, string> dialogue = __instance.Dialogue;
        // if (dialogue is null || !dialogue.ContainsKey(key)) return;
        //
        // HashSet<string> possibleKeys = [key];
        // foreach (var entryKey in dialogue.Keys)
        // {
        //     if (!entryKey.StartsWith($"{key}/{ModEntry.UNIQUE_ID}/")) continue;
        //     
        //     if (dialogue[entryKey].EqualsIgnoreCase(dialogue[key]) && !entryKey.EndsWith("/Initial"))
        //     {
        //         continue;
        //     }
        //     
        //     possibleKeys.Add(entryKey);
        //     if (entryKey.EndsWith("/Initial"))
        //     {
        //         possibleKeys.Remove(key);
        //     }
        // }
        //
        // if (possibleKeys.Count <= 1) return;
        //
        // Log.Info($"Possible dialogue for base key '{key}' in NPC '{__instance.Name}':");
        // foreach (var possKey in possibleKeys)
        // {
        //     Log.Debug($"\e[31m{possKey}\e[0m: \e[36m{dialogue[possKey]}\e[0m");
        // }
        //
        // int index = Game1.random.Next(possibleKeys.Count);
        // Log.Debug("Chosen Dialogue:");
        // Log.Debug($"\e[32m{possibleKeys.ElementAt(index)}\e[0m: \e[36m{dialogue[possibleKeys.ElementAt(index)]}\e[0m");
        // key = possibleKeys.ElementAt(index);
    }

    // [HarmonyTranspiler, HarmonyPatch(MethodType.Getter), HarmonyPatch(nameof(NPC.Dialogue))]
    // public static IEnumerable<CodeInstruction> NPC_Dialogue_Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il, MethodBase original)
    // {
    //     var code = instructions.ToList();
    //     try
    //     {
    //         var matcher = new CodeMatcher(code, il);
    //
    //         Log.Instructions(matcher.InstructionEnumeration(), code);
    //
    //         return matcher.InstructionEnumeration();
    //     }
    //     catch (Exception e)
    //     {
    //         Log.Error($"Failed to transpile {original.DeclaringType?.FullName}::{original.Name}(): {e}");
    //         return code;
    //     }
    // }
}