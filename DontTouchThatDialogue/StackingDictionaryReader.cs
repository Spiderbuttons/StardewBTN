using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace DontTouchThatDialogue;

public class StackingDictionaryReader : ContentTypeReader<StackingDictionary>
{
    public override bool CanDeserializeIntoExistingObject => true;
    
    protected override StackingDictionary Read(ContentReader input, StackingDictionary? existingInstance)
    {
        int count = input.ReadInt32();
        StackingDictionary? dictionary = existingInstance;
        if (dictionary == null)
        {
            dictionary = new StackingDictionary();
        }
        else
        {
            dictionary.Clear();
        }
        for (int i = 0; i < count; i++)
        {
            string key;
            {
                int readerType = input.Read7BitEncodedInt();
                key = ((readerType > 0) ? input.ReadObject<string>(input.TypeReaders[readerType - 1]) : null);
            }
            string value;
            {
                int readerType2 = input.Read7BitEncodedInt();
                value = ((readerType2 > 0) ? input.ReadObject<string>(input.TypeReaders[readerType2 - 1]) : null);
            }
            dictionary.Add(key, value);
        }
        return dictionary;
    }
}