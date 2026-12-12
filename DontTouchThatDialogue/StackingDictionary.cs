using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SpiderCore.Common.Logging;

namespace DontTouchThatDialogue;

public class StackingDictionary<TKey, TValue> : IDictionary<TKey, TValue> where TKey : notnull
{
    private readonly IDictionary<TKey, TValue> _backingDictionary;
    private readonly IDictionary<TKey, int> _keyCounts = new Dictionary<TKey, int>();

    public StackingDictionary(IDictionary<TKey, TValue> backingDictionary)
    {
        if (typeof(TKey) != typeof(string))
        {
            throw new InvalidOperationException($"StackingDictionary only supports string keys! Why was it given a '{typeof(TKey)}'?");
        }
        _backingDictionary = backingDictionary;
    }

    public TValue this[TKey key]
    {
        get => _backingDictionary[key];
        set
        {
            if (_backingDictionary.TryAdd(key, value)) return;
            
            if (!_keyCounts.TryAdd(key, 1))
            {
                _keyCounts[key]++;
            }

            var newKey = $"{key}#{_keyCounts[key]}";
            _backingDictionary[(TKey)(object)newKey] = value;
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