using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using StardewValley;

namespace StackableDialogue.Interfaces;

public interface IStackableDialogueApi
{
    /// <summary>
    /// When given a base key, this will return a randomly chosen entry for that key, checking every Stackable Dialogue variant found in that dictionary, if present.
    /// </summary>
    /// <param name="dictionary">The dictionary to get the entry from.</param>
    /// <param name="key">The base key that would normally be used when Stackable Dialogue is not in play.</param>
    /// <param name="dialogue">The entry that was randomly chosen.</param>
    /// <returns>Whether a dialogue entry was randomly chosen and returned. If this returns false, it means the base key was not present in the dictionary at all or the dictionary was null and thus nothing was returned.</returns>
    bool TryGetRandomEntryFromBaseKey(IDictionary<string,string> dictionary, string key, [NotNullWhen(true)] out IStackedDictionaryEntry? dialogue);
    
    /// <summary>
    /// When given a base key, this will return all possible entries for that key, checking every Stackable Dialogue variant found in that dictionary, if present.
    /// </summary>
    /// <param name="dictionary">The dictionary to get the entries from.</param>
    /// <param name="key">The base key that would normally be used when Stackable Dialogue is not in play.</param>
    /// <param name="dialogues">The entries that were found for this base key.</param>
    /// <returns>Whether any entries were found and returned. If this returns false, it means the key was not present in the dictionary at all or the dictionary was <c>null</c> and thus nothing was returned.</returns>
    /// <remarks>This will NOT return an entry for the base key itself if any returned entry is marked as <see cref="IStackedDictionaryEntry.Initial"/>. This is because if any entry is marked as Initial, it effectively IS the base key entry.</remarks>
    bool TryGetAllPossibleEntriesFromBaseKey(IDictionary<string, string> dictionary, string key, [NotNullWhen(true)] out IList<IStackedDictionaryEntry>? dialogues);
}

public interface IStackedDictionaryEntry
{
    /// <summary>
    /// The stacked dialogue key as it appears in the Dictionary asset (i.e. including Stackable Dialogue's identifiers).
    /// </summary>
    /// <example>
    /// winter_4/Spiderbuttons.StackableDialogue/UniqueId
    /// </example>
    /// <remarks>
    /// This may be identical to <see cref="BaseKey"/> if there was no stacked dialogue for this key.
    /// </remarks>
    public string Key { get; }
    
    /// <summary>
    /// The base dialogue key that the game would normally use to look up dialogue (i.e. without Stackable Dialogue's identifiers).
    /// </summary>
    /// <example>
    /// winter_4
    /// </example>
    public string BaseKey { get; }
    
    /// <summary>
    /// The dialogue value associated with this key.
    /// </summary>
    public string Value { get; }
    
    /// <summary>
    /// Whether this dialogue entry was the initial appearance of this key in the Dictionary asset. If this is true, that means this dialogue entry would not have overwritten any existing dialogue, as it was the first time this key was used. If this is false, it means this dialogue entry was added to the Dictionary asset after another dialogue entry with the same base key was already present, and thus this dialogue entry would have overwritten the previous one.
    /// </summary>
    public bool Initial { get; }
    
    /// <summary>
    /// The UniqueId of the mod that added this dialogue, if applicable. If this is null, that means this dialogue was either already present in vanilla or another mod included it in the Dictionary's initial load (e.g. they did a Content Patcher Load action on the original Characters/Dialogue/&lt;NPC&gt; asset that included dialogue).
    /// </summary>
    public string? UniqueId { get; }
}