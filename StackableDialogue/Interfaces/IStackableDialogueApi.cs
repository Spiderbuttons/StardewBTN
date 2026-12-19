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
    /// The base dialogue key that the game would normally use to look up a value (i.e. without Stackable Dialogue's identifiers).
    /// </summary>
    /// <example>
    /// winter_4
    /// </example>
    public string BaseKey { get; }
    
    /// <summary>
    /// The value associated with this key.
    /// </summary>
    public string Value { get; }
    
    /// <summary>
    /// Whether this entry was the first time this entry's <see cref="BaseKey"/> was used in the dictionary. That is, if this is true, this entry was not going to overwrite an existing entry because there WAS no existing entry. This is always true for keys that were present when the asset was first Loaded (not edited!) and true for any entries added during editing (e.g. a Content Patcher EditData action) if the <see cref="BaseKey"/> was not already present in the dictionary.
    /// </summary>
    public bool FirstAppearance { get; }
    
    /// <summary>
    /// If this entry was loaded or edited into the Dictionary asset by a mod, this will be the UniqueId of that mod. If the key was already present in vanilla, the value of this property will be <c>Stardew Valley</c>.
    /// </summary>
    public string Origin { get; }
}