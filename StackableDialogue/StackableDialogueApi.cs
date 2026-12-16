using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using StackableDialogue.Interfaces;
using StardewValley;
using StardewValley.Extensions;

namespace StackableDialogue;

public class StackableDialogueApi : IStackableDialogueApi
{
    public bool TryGetRandomEntryFromBaseKey(IDictionary<string, string>? dictionary, string key, [NotNullWhen(true)] out IStackedDictionaryEntry? dialogue)
    {
        if (!TryGetAllPossibleEntriesFromBaseKey(dictionary, key, out var dialogues))
        {
            dialogue = null;
            return false;
        }
        
        int index = Game1.random.Next(dialogues.Count);
        dialogue = dialogues[index];
        return true;
    }

    public bool TryGetAllPossibleEntriesFromBaseKey(IDictionary<string, string>? dictionary, string key, [NotNullWhen(true)] out IList<IStackedDictionaryEntry>? dialogues)
    {
        dialogues = null;

        if (dictionary is null || !dictionary.TryGetValue(key, out var value)) return false;
        
        List<IStackedDictionaryEntry> possibleDialogues = [new StackedDictionaryEntry(
            key: key,
            baseKey: key,
            value: value,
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
            
            possibleDialogues.Add(new StackedDictionaryEntry(
                key: entryKey,
                baseKey: key,
                value: entryValue,
                initial: isInitial,
                uniqueId: entryKey.Split('/')[2]
            ));
        }

        dialogues = possibleDialogues;
        return true;
    }
}

public class StackedDictionaryEntry(string key, string baseKey, string value, bool initial, string? uniqueId)
    : IStackedDictionaryEntry
{
    public string Key { get; } = key;
    public string BaseKey { get; } = baseKey;
    public string Value { get; } = value;
    public bool Initial { get; } = initial;
    public string? UniqueId { get; } = uniqueId;

    public override string ToString()
    {
        return $"{{Key: {Key}, BaseKey: {BaseKey}, Dialogue: \"{Value}\", Initial: {Initial}, UniqueId: {UniqueId ?? "null"}}}";
    }
}