using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using SpiderCore.Common.Logging;
using StardewValley;

namespace DontTouchThatDialogue.Patches;

[HarmonyPatch(typeof(NPC))]
public class NpcPatches
{
    [HarmonyTranspiler, HarmonyPatch(MethodType.Getter), HarmonyPatch(nameof(NPC.Dialogue))]
    public static IEnumerable<CodeInstruction> NPC_Dialogue_Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il, MethodBase original)
    {
        var code = instructions.ToList();
        try
        {
            var matcher = new CodeMatcher(code, il);

            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(op => op.LoadsField(AccessTools.Field(typeof(Game1), nameof(Game1.content)))),
                new CodeMatch(OpCodes.Ldloc_0),
                new CodeMatch(OpCodes.Callvirt)
            ).ThrowIfNotMatch($"Failed to find entry point.");
            
            matcher.SetInstruction(
                new CodeInstruction(
                    opcode: OpCodes.Callvirt,
                    operand: AccessTools.Method(
                        type: typeof(LocalizedContentManager),
                        name: nameof(LocalizedContentManager.Load),
                        parameters: [typeof(string)],
                        generics: [typeof(IDictionary<string, string>)]
                    )
                )
            );

            Log.Instructions(matcher.InstructionEnumeration(), code);

            return matcher.InstructionEnumeration();
        }
        catch (Exception e)
        {
            Log.Error($"Failed to transpile {original.DeclaringType?.FullName}::{original.Name}(): {e}");
            return code;
        }
    }
}