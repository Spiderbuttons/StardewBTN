using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SpiderCore.Common.Logging;

namespace DontTouchThatDialogue;

// public class StackingDictionary : Dictionary<string, string>
// {
//     public new string this[string key]
//     {
//         get => base[key];
//         set
//         {
//             // if the key exists, append a GUID to the key and insert it
//             if (base.ContainsKey(key))
//             {
//                 Log.Critical($"Key '{key}' already exists in StackingDictionary. Appending a GUID to the key.");
//                 string newKey = $"{key}_{Guid.NewGuid()}";
//                 base[newKey] = value;
//             }
//             else
//             {
//                 Log.Success($"Adding key '{key}' to StackingDictionary.");
//                 base[key] = value;
//             }
//         }
//     }
// }

public class StackingDictionary(IDictionary<string, string> backingDictionary) : IDictionary<string, string>
{
    private readonly IDictionary<string, string> _backingDictionary = backingDictionary;
    
    public string this[string key]
    {
        get => _backingDictionary[key];
        set
        {
            if (_backingDictionary.ContainsKey(key))
            {
                Log.Critical($"Key '{key}' already exists in StackingDictionary. Appending a GUID to the key.");
                string newKey = $"{key}_{Guid.NewGuid()}";
                _backingDictionary[newKey] = value;
            }
            else
            {
                Log.Success($"Adding key '{key}' to StackingDictionary.");
                _backingDictionary[key] = value;
            }
        }
    }

    public StackingDictionary() : this(new Dictionary<string, string>())
    {
    }
    
    public static implicit operator StackingDictionary(Dictionary<string, string> dictionary)
    {
        return new StackingDictionary(dictionary);
    }
    
    public static implicit operator Dictionary<string, string>(StackingDictionary stackingDictionary)
    {
        return new Dictionary<string, string>(stackingDictionary._backingDictionary);
    }

    public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
    {
        return _backingDictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)_backingDictionary).GetEnumerator();
    }

    public void Add(KeyValuePair<string, string> item)
    {
        _backingDictionary.Add(item);
    }

    public void Clear()
    {
        _backingDictionary.Clear();
    }

    public bool Contains(KeyValuePair<string, string> item)
    {
        return _backingDictionary.Contains(item);
    }

    public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex)
    {
        _backingDictionary.CopyTo(array, arrayIndex);
    }

    public bool Remove(KeyValuePair<string, string> item)
    {
        return _backingDictionary.Remove(item);
    }

    public int Count => _backingDictionary.Count;

    public bool IsReadOnly => _backingDictionary.IsReadOnly;

    public void Add(string key, string value)
    {
        _backingDictionary.Add(key, value);
    }

    public bool ContainsKey(string key)
    {
        return _backingDictionary.ContainsKey(key);
    }

    public bool Remove(string key)
    {
        return _backingDictionary.Remove(key);
    }

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out string value)
    {
        return _backingDictionary.TryGetValue(key, out value);
    }

    public ICollection<string> Keys => _backingDictionary.Keys;

    public ICollection<string> Values => _backingDictionary.Values;
}