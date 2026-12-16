using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using SpiderCore.Common.Logging;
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
        
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(NPC),
                name: nameof(NPC.tryToReceiveActiveObject)
            ),
            transpiler: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(NPC_tryToReceiveActiveObject_Transpiler)
            )
        );
        
        harmony.Patch(
            original: AccessTools.Method(
                type: typeof(Event),
                name: nameof(Event.checkAction)
            ),
            transpiler: new HarmonyMethod(
                methodType: typeof(DialoguePatches),
                methodName: nameof(NPC_tryToReceiveActiveObject_Transpiler)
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
    
    public static IEnumerable<CodeInstruction> NPC_tryToReceiveActiveObject_Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il, MethodBase original)
    {
        var code = instructions.ToList();
        try
        {
            var matcher = new CodeMatcher(code, il);

            string matchString = original.Name switch 
            {
                nameof(NPC.tryToReceiveActiveObject) => ":breakUp",
                nameof(Event.checkAction) => ":divorced",
                _ => throw new InvalidOperationException()
            };
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldstr, matchString)
            ).ThrowIfNotMatch($"Unable to find '{matchString}' string.");

            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Newobj,
                    AccessTools.Constructor(typeof(Dialogue), [typeof(NPC), typeof(string), typeof(bool)]))
            ).ThrowIfNotMatch($"Unable to find Dialogue constructor.");

            matcher.Advance(-1);
            
            CodeInstruction npcLoader = original.Name switch 
            {
                nameof(NPC.tryToReceiveActiveObject) => new CodeInstruction(OpCodes.Ldarg_0),
                nameof(Event.checkAction) => new CodeInstruction(OpCodes.Ldloc_S, 36),
                _ => throw new InvalidOperationException()
            };
            matcher.InsertAndAdvance(
                npcLoader,
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(DialoguePatches), nameof(Dialogue_Constructor_Precept)))
            );

            return matcher.InstructionEnumeration();
        }
        catch (Exception e)
        {
            Log.Error($"Failed to transpile {original.DeclaringType?.FullName}::{original.Name}(): {e}");
            return code;
        }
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

    private static string Dialogue_Constructor_Precept(string translationKey, NPC npc)
    {
        Game1.content.parseStringPath(translationKey, out var assetName, out var key);
        return StackableDialogue.StackableDialogueApi.TryGetRandomEntryFromBaseKey(npc.Dialogue, key, out var dialogue)
            ? $"{assetName}:{dialogue.Key}"
            : translationKey;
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