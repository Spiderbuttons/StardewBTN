using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SpiderCore.Common.Logging;
// ReSharper disable StaticMemberInGenericType

namespace StackableDialogue;

public class StackingDictionary<TKey, TValue> : IDictionary<TKey, TValue> where TKey : notnull
{
    public const char KEY_SEPARATOR = '/';
    public static readonly string FIRST_MARKER = $"{KEY_SEPARATOR}FirstAppearance";
    public static readonly string LOADER_KEY = $"{StackableDialogue.UNIQUE_ID}{KEY_SEPARATOR}AssetLoader";
    
    private readonly IDictionary<TKey, TValue> _backingDictionary;
    private readonly string _editorId;
    private readonly string _loaderId;

    public StackingDictionary(IDictionary<TKey, TValue> backingDictionary, string editorId, string loaderId)
    {
        if (typeof(TKey) != typeof(string))
        {
            throw new InvalidOperationException($"StackingDictionary only supports string keys! Why was it given a '{typeof(TKey)}'?");
        }

        _editorId = editorId;
        _loaderId = loaderId;
        
        _backingDictionary = backingDictionary;
        _backingDictionary[(TKey)(object)LOADER_KEY] = (TValue)(object)_loaderId;
    }

    public TValue this[TKey key]
    {
        get => _backingDictionary[key];
        set
        {
            if (_editorId == _loaderId)
            {
                /*
                    If you're the one who loaded the asset to begin with, we assume you "own" it.
                    Thus, any key you are attempting to overwrite is done on purpose and allowed.
                    This assumption may fail if a mod mistakenly re-Loads a vanilla asset, but
                    that is what we call "not our problem." We still maintain knowledge of who
                    added this key vs. other keys because we can assume any key without identifiers
                    was added by the AssetLoader (see constructor). For vanilla assets the AssetLoader
                    is always set to "Stardew Valley" so this works in those cases too for telling
                    modded keys apart from vanilla keys. Again, assuming no one mistakenly re-Loads
                    a vanilla asset.
                */

                if (_backingDictionary.TryAdd(key, value)) return;
                _backingDictionary[key] = value;
                
                /*
                    In addition to the above, because of how "blank loads" are a thing in Stardew modding,
                    we need to do a bit more work. A mod with a custom NPC, for example, might load a blank
                    for their NPCs dialogue and then edit in the actual entries later. But unless priorities
                    are in play, another mod might add to their dictionary before they get to add their original
                    keys (this shouldn't happen if people are doing it right, but still). This means that if that
                    happens, the custom NPC might be the second mod to add their own keys to their own dictionary
                    and a different mod might claim the status of "first appearance" for some keys. Logically
                    you'd say that the person that created the dictionary should also be the "first appearance"
                    of every key in it. So if someone else already claimed "first appearance" before them, we
                    need to strip them of their "first appearance" status.
                */
                var firstAppearanceKey = _backingDictionary.Keys.FirstOrDefault(k =>
                    k is string s
                    && s.StartsWith((string)(object)key)
                    && s.EndsWith(FIRST_MARKER)
                );
                if (firstAppearanceKey == null) return;
                
                var firstAppearanceValue = _backingDictionary[firstAppearanceKey];
                _backingDictionary.Remove(firstAppearanceKey);
                
                if (firstAppearanceValue is null || firstAppearanceValue.Equals(value)) return;
                
                var newKey = (TKey)(object)((string)(object)firstAppearanceKey)[..^FIRST_MARKER.Length];
                _backingDictionary[newKey] = firstAppearanceValue;
                
                return;
            }
            
            var taggedKey = $"{key}{KEY_SEPARATOR}{StackableDialogue.UNIQUE_ID}{KEY_SEPARATOR}{_editorId}";
            if (_backingDictionary.TryAdd(key, value))
            {
                taggedKey += FIRST_MARKER;
            }
            
            _backingDictionary[(TKey)(object)taggedKey] = value;
        }
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return _backingDictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)_backingDictionary).GetEnumerator();
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        _backingDictionary.Add(item);
    }

    public void Clear()
    {
        _backingDictionary.Clear();
    }

    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        return _backingDictionary.Contains(item);
    }

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        _backingDictionary.CopyTo(array, arrayIndex);
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        return _backingDictionary.Remove(item);
    }

    public int Count => _backingDictionary.Count;

    public bool IsReadOnly => _backingDictionary.IsReadOnly;

    public void Add(TKey key, TValue value)
    {
        _backingDictionary.Add(key, value);
    }

    public bool ContainsKey(TKey key)
    {
        return _backingDictionary.ContainsKey(key);
    }

    public bool Remove(TKey key)
    {
        return _backingDictionary.Remove(key);
    }

    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        return _backingDictionary.TryGetValue(key, out value);
    }

    public ICollection<TKey> Keys => _backingDictionary.Keys;

    public ICollection<TValue> Values => _backingDictionary.Values;
}