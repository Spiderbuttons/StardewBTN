using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using StackableDialogue.Interfaces;
using StardewValley;
using StardewValley.Extensions;

namespace StackableDialogue;

public class StackableDialogueApi : IStackableDialogueApi
{
    public bool TryGetRandomDialogueFromBaseKey(NPC npc, string key, [NotNullWhen(true)] out IStackedDialogueEntry? dialogue)
    {
        if (!TryGetAllPossibleDialoguesFromBaseKey(npc, key, out var dialogues))
        {
            dialogue = null;
            return false;
        }
        
        int index = Game1.random.Next(dialogues.Count);
        dialogue = dialogues[index];
        return true;
    }

    public bool TryGetAllPossibleDialoguesFromBaseKey(NPC npc, string key, [NotNullWhen(true)] out IList<IStackedDialogueEntry>? dialogues)
    {
        dialogues = null;
        
        Dictionary<string, string> dictionary = npc.Dialogue;
        if (dictionary is null || !dictionary.TryGetValue(key, out var value)) return false;
        
        List<IStackedDialogueEntry> possibleDialogues = [new StackedDialogueEntry(
            key: key,
            baseKey: key,
            dialogue: value,
            initial: true,
            uniqueId: null
        )];
        
        foreach (var (entryKey, entryValue) in dictionary)
        {
            if (!entryKey.StartsWith($"{key}/{StackableDialogue.UNIQUE_ID}/")) continue;
            
            if (entryValue.EqualsIgnoreCase(value) && !entryKey.EndsWith("/Initial"))
            {
                continue;
            }
            
            bool isInitial = entryKey.EndsWith("/Initial");
            
            // We remove the base key if we find an initial one because, due to the way StackableDictionary works,
            // mod-added entries get both the base key AND identified keys added to the dictionary, even if the
            // base key was not previously present. Therefore, any key marked "Initial" effectively IS the base
            // key, but we'd rather return this one with all the identifiers in case those identifiers are useful.
            if (isInitial && possibleDialogues.Count == 1) possibleDialogues.RemoveAt(0);
            
            possibleDialogues.Add(new StackedDialogueEntry(
                key: entryKey,
                baseKey: key,
                dialogue: entryValue,
                initial: isInitial,
                uniqueId: entryKey.Split('/')[2]
            ));
        }

        dialogues = possibleDialogues;
        return true;
    }
}

public class StackedDialogueEntry(string key, string baseKey, string dialogue, bool initial, string? uniqueId)
    : IStackedDialogueEntry
{
    public string Key { get; } = key;
    public string BaseKey { get; } = baseKey;
    public string Dialogue { get; } = dialogue;
    public bool Initial { get; } = initial;
    public string? UniqueId { get; } = uniqueId;

    public override string ToString()
    {
        return $"{{Key: {Key}, BaseKey: {BaseKey}, Dialogue: \"{Dialogue}\", Initial: {Initial}, UniqueId: {UniqueId ?? "null"}}}";
    }
}