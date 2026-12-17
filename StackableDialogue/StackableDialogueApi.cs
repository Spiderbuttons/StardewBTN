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

        if (!dictionary.TryGetValue($"{StackableDialogue.UNIQUE_ID}/AssetLoader", out var owner))
        {
            owner = "Stardew Valley";
        }
        List<IStackedDictionaryEntry> possibleDialogues = [new StackedDictionaryEntry(
            key: key,
            baseKey: key,
            value: value,
            firstAppearance: true,
            owner: owner
        )];
        
        foreach (var (entryKey, entryValue) in dictionary)
        {
            if (!entryKey.StartsWith($"{key}/{StackableDialogue.UNIQUE_ID}/")) continue;
            
            if (entryValue.EqualsIgnoreCase(value) && !entryKey.EndsWith("/FirstAppearance"))
            {
                continue;
            }
            
            bool isFirstAppearance = entryKey.EndsWith("/FirstAppearance");
            
            /*
                We remove the base key if we find an initial one because, due to the way StackableDictionary works,
                newly-added (i.e. not present on initial load) entries get both the base key AND identified keys
                added to the dictionary, even if the base key was not previously present. Therefore, any key marked
                "FirstAppearance" effectively IS the base key, but we'd rather return this one with all the
                identifiers in case those identifiers are useful.
            */
            if (isFirstAppearance && possibleDialogues.Count == 1) possibleDialogues.RemoveAt(0);
            
            possibleDialogues.Add(new StackedDictionaryEntry(
                key: entryKey,
                baseKey: key,
                value: entryValue,
                firstAppearance: isFirstAppearance,
                owner: entryKey.Split('/')[2]
            ));
        }

        dialogues = possibleDialogues;
        return true;
    }
}

public class StackedDictionaryEntry(string key, string baseKey, string value, bool firstAppearance, string owner)
    : IStackedDictionaryEntry
{
    public string Key { get; } = key;
    public string BaseKey { get; } = baseKey;
    public string Value { get; } = value;
    public bool FirstAppearance { get; } = firstAppearance;
    public string Owner { get; } = owner;

    public override string ToString()
    {
        return $"{{Key: {Key}, BaseKey: {BaseKey}, Dialogue: \"{Value}\", Initial: {FirstAppearance}, UniqueId: {Owner}}}";
    }
}