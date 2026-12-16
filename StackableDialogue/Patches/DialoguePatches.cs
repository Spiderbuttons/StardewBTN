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
        if (StackableDialogue.StackableDialogueApi.TryGetRandomEntryFromBaseKey(__instance.Dialogue, key, out var dialogue))
        {
            key = dialogue.Key;
        }
    }

    private static bool TryGetValue_Replacement(this Dictionary<string, string> dictionary, string key, out string? value)
    {
        if (!StackableDialogue.StackableDialogueApi.TryGetRandomEntryFromBaseKey(dictionary, key, out var entry))
        {
            return dictionary.TryGetValue(key, out value);
        }

        value = entry.Value;
        return true;

    }
    
    public static IEnumerable<CodeInstruction> NPC_DialogueTryGetValue_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        return instructions.MethodReplacer(
            from: AccessTools.Method(typeof(Dictionary<string, string>), nameof(Dictionary<,>.TryGetValue)),
            to: AccessTools.Method(typeof(DialoguePatches), nameof(TryGetValue_Replacement))
        );
    }
}