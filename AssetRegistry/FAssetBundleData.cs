namespace UAssetRegistry;

/// <summary>资产 bundle 数据（FAssetData.TaggedAssetBundles）。</summary>
public class FAssetBundleData
{
    public readonly FAssetBundleEntry[] Bundles;

    public FAssetBundleData()
    {
        Bundles = Array.Empty<FAssetBundleEntry>();
    }

    public FAssetBundleData(FAssetRegistryArchive Ar)
    {
        Bundles = Ar.ReadArray(() => new FAssetBundleEntry(Ar));
    }
}
