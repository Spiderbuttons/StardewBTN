using System;
using System.Collections.Generic;
using System.Linq;
using SpiderCore.Common.Logging;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Framework.Content;

#pragma warning disable CS8714 // The type cannot be used as type parameter in the generic type or method. Nullability of type argument doesn't match 'notnull' constraint.

namespace StackableDialogue;

public static class AssetEditWrapper
{
    private sealed class WrappedAssetData(IAssetData original, string editorId, string loaderId) : IAssetData
    {
        public object Data => new StackingDictionary<string, string>((original.Data as IDictionary<string, string>)!, editorId: editorId, loaderId: loaderId);

        public string? Locale => original.Locale;

        public IAssetName Name => original.Name;

        public IAssetName NameWithoutLocale => original.NameWithoutLocale;

        public Type DataType => original.DataType;

        public IAssetDataForDictionary<TKey, TValue> AsDictionary<TKey, TValue>() => new WrappedAssetDataForDictionary<TKey, TValue>(original.AsDictionary<TKey, TValue>(), editorId: editorId, loaderId: loaderId);

        public IAssetDataForImage AsImage() => original.AsImage();

        public IAssetDataForMap AsMap() => original.AsMap();

        public TData GetData<TData>() => original.GetData<TData>();

        public void ReplaceWith(object value) => original.ReplaceWith(value);
    }

    private sealed class WrappedAssetDataForDictionary<TKey, TValue>(IAssetDataForDictionary<TKey, TValue> original, string editorId, string loaderId) : IAssetDataForDictionary<TKey, TValue> where TKey : notnull
    {
        public IDictionary<TKey, TValue> Data => new StackingDictionary<TKey, TValue>(original.Data, editorId: editorId, loaderId: loaderId);

        public string? Locale => original.Locale;

        public IAssetName Name => original.Name;

        public IAssetName NameWithoutLocale => original.NameWithoutLocale;

        public Type DataType => original.DataType;
        
        public void ReplaceWith(IDictionary<TKey, TValue> value) => original.ReplaceWith(value);
    }

    public static void AssetRequestedEventArgs_Edit_Prefix(AssetRequestedEventArgs __instance, ref Action<IAssetData> apply, AssetEditPriority priority = AssetEditPriority.Default, string? onBehalfOf = null)
    {
        if (!__instance.DataType.IsAssignableTo(typeof(IDictionary<string, string>)) ||
            !__instance.NameWithoutLocale.IsDirectlyUnderPath("Characters/Dialogue")) return;

        var loaders = __instance.LoadOperations;
        string loaderId = "Stardew Valley";
        if (loaders.Any() && AssertMaxOneRequiredLoader(loaders))
        {
            AssetLoadOperation? highestPriority = loaders.MaxBy(op => op.Priority);
            loaderId = highestPriority?.OnBehalfOf?.Manifest.UniqueID
                       ?? highestPriority?.Mod.Manifest.UniqueID
                       ?? "Stardew Valley";
        }

        var originalApply = apply;
        apply = asset =>
        {
            Log.Debug($"Editor: {onBehalfOf ?? __instance.GetMod().Manifest.UniqueID}, Loader: {loaderId}");
            var wrappedAsset = new WrappedAssetData(asset, editorId: onBehalfOf ?? __instance.GetMod().Manifest.UniqueID, loaderId: loaderId);
            originalApply(wrappedAsset);
        };
    }
    
    private static bool AssertMaxOneRequiredLoader(List<AssetLoadOperation> loaders)
    {
        var required = loaders.Where(p => p.Priority == AssetLoadPriority.Exclusive);
        return required.Count() <= 1;
    }
}