using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SpiderCore.Common.Logging;

namespace StackableDialogue;

public class StackingDictionary<TKey, TValue> : IDictionary<TKey, TValue> where TKey : notnull
{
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
        
        Log.Warn("Initializing StackingDictionary with editorId: " + _editorId + " and loaderId: " + _loaderId);
        
        _backingDictionary = backingDictionary;
        _backingDictionary[(TKey)(object)$"{StackableDialogue.UNIQUE_ID}/AssetLoader"] = (TValue)(object)_loaderId;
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
                _backingDictionary[key] = value;
                return;
            }
            
            var taggedKey = $"{key}/{StackableDialogue.UNIQUE_ID}/{_editorId}";
            if (_backingDictionary.TryAdd(key, value))
            {
                taggedKey += "/FirstAppearance";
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