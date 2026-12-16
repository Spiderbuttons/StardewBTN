using System.Collections.Generic;
using HarmonyLib;
using StardewValley;
using StardewValley.Locations;
using CollectionExtensions = System.Collections.Generic.CollectionExtensions;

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
                type: typeof(Dialogue),
                name: nameof(Dialogue.TryGetDialogue)
            ),
            prefix: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(Dialogue_TryGetDialogue_Prefix)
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
                methodName: nameof(Dictionary_TryGetValue_ReplacerTranspiler)
            )
        );
        
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(NPC),
                name: nameof(NPC.performTenMinuteUpdate)
            ),
            transpiler: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(Dictionary_TryGetValue_ReplacerTranspiler)
            )
        );
        
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(NPC),
                name: nameof(NPC.tryToGetMarriageSpecificDialogue)
            ),
            transpiler: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(Dictionary_TryGetValue_ReplacerTranspiler)
            )
        );
        
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(Event),
                name: nameof(Event.setUpSecretSantaCommands)
            ),
            transpiler: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(Dictionary_GetValueOrDefault_ReplacerTranspiler)
            )
        );
        
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(IslandSouth),
                name: nameof(IslandSouth.GetLocationOverrideDialogue)
            ),
            postfix: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(IslandSouth_GetLocationOverrideDialogue_Postfix)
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

    public static void Dialogue_TryGetDialogue_Prefix(NPC speaker, ref string translationKey)
    {
        if (StackableDialogue.StackableDialogueApi.TryGetRandomEntryFromBaseKey(speaker.Dialogue, translationKey, out var dialogue))
        {
            translationKey = dialogue.Key;
        }
    }

    public static string IslandSouth_GetLocationOverrideDialogue_Postfix(string translationKey, NPC character)
    {
        Game1.content.parseStringPath(translationKey, out var assetName, out var key);
        return StackableDialogue.StackableDialogueApi.TryGetRandomEntryFromBaseKey(character.Dialogue, key, out var dialogue) 
            ? $"{assetName}:{dialogue.Key}"
            : translationKey;
    }

    public static IEnumerable<CodeInstruction> Dictionary_TryGetValue_ReplacerTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return instructions.MethodReplacer(
            from: AccessTools.Method(typeof(Dictionary<string, string>), nameof(Dictionary<,>.TryGetValue)),
            to: AccessTools.Method(typeof(DialoguePatches), nameof(TryGetValue_Replacement))
        );
    }

    public static IEnumerable<CodeInstruction> Dictionary_GetValueOrDefault_ReplacerTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var getValueOrDefaultMethod = AccessTools.FirstMethod(
            type: typeof(CollectionExtensions),
            predicate: method => method.Name == nameof(CollectionExtensions.GetValueOrDefault) && method.GetParameters().Length == 2
        );
        
        return instructions.MethodReplacer(
            from: getValueOrDefaultMethod?.MakeGenericMethod(typeof(string), typeof(string)),
            to: AccessTools.Method(typeof(DialoguePatches), nameof(GetValueOrDefault_Replacement))
        );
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
    
    private static string? GetValueOrDefault_Replacement(this IReadOnlyDictionary<string, string> dictionary, string key)
    {
        if (dictionary is not IDictionary<string, string> dict || !StackableDialogue.StackableDialogueApi.TryGetRandomEntryFromBaseKey(dict, key, out var entry))
        {
            return dictionary.GetValueOrDefault(key);
        }

        return entry.Value;
    }
}