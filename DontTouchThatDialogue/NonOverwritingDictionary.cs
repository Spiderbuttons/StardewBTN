using System;
using System.Collections.Generic;

namespace DontTouchThatDialogue;

public class NonOverwritingDictionary<TKey, TValue> : Dictionary<TKey, TValue> where TKey : IComparable<string?>
{
    public TValue this[TKey key] 
    {
        get => base[key];
        set
        {
            if (ContainsKey(key))
            {
                throw new ArgumentException($"An item with the same key has already been added. Key: {key}");
            }
            base[key] = value;
        }
    }
}