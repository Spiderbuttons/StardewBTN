using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using StardewValley;

namespace StackableDialogue.Interfaces;

public interface IStackableDialogueApi
{
    /// <summary>
    /// When given a base dialogue key, this will return a randomly chosen dialogue entry for that key, checking every Stackable Dialogue variant found in the NPCs dialogue Dictionary asset, if present.
    /// </summary>
    /// <param name="npc">The NPC to get the dialogue for.</param>
    /// <param name="key">The base key that the game would normally use to load dialogue.</param>
    /// <param name="dialogue">The dialogue entry that was randomly chosen.</param>
    /// <returns>Whether a dialogue entry was randomly chosen and returned. If this returns false, it means the base key was not present in the NPCs dialogue Dictionary asset at all or the <see cref="NPC.Dialogue"/> was <c>null</c> and thus nothing was returned.</returns>
    bool TryGetRandomDialogueFromBaseKey(NPC npc, string key, [NotNullWhen(true)] out IStackedDialogueEntry? dialogue);
    
    /// <summary>
    /// When given a base dialogue key, this will return all possible dialogue entries for that key, checking every Stackable Dialogue variant found in the NPCs dialogue Dictionary asset, if present.
    /// </summary>
    /// <param name="npc">The NPC to get the dialogue for.</param>
    /// <param name="key">The base key that the game would normally use to load dialogue.</param>
    /// <param name="dialogues">The dialogue entries that were found for this base key.</param>
    /// <returns>Whether any dialogue entries were found and returned. If this returns false, it means the key was not present in the NPCs dialogue Dictionary asset at all or the <see cref="NPC.Dialogue"/> was <c>null</c> and thus nothing was returned.</returns>
    /// <remarks>This will NOT return an entry for the base key itself if any returned entry is marked as <see cref="IStackedDialogueEntry.Initial"/>. This is because if any entry is marked as Initial, it effectively IS the base key entry.</remarks>
    bool TryGetAllPossibleDialoguesFromBaseKey(NPC npc, string key, [NotNullWhen(true)] out IList<IStackedDialogueEntry>? dialogues);
}

public interface IStackedDialogueEntry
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
    public string Dialogue { get; }
    
    /// <summary>
    /// Whether this dialogue entry was the initial appearance of this key in the Dictionary asset. If this is true, that means this dialogue entry would not have overwritten any existing dialogue, as it was the first time this key was used. If this is false, it means this dialogue entry was added to the Dictionary asset after another dialogue entry with the same base key was already present, and thus this dialogue entry would have overwritten the previous one.
    /// </summary>
    public bool Initial { get; }
    
    /// <summary>
    /// The UniqueId of the mod that added this dialogue, if applicable. If this is null, that means this dialogue was either already present in vanilla or another mod included it in the Dictionary's initial load (e.g. they did a Content Patcher Load action on the original Characters/Dialogue/&lt;NPC&gt; asset that included dialogue).
    /// </summary>
    public string? UniqueId { get; }
}