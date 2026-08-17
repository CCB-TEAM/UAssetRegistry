using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>资产 bundle 条目。</summary>
public class FAssetBundleEntry
{
    public readonly FName BundleName;
    public readonly FSoftObjectPath[] BundleAssets;

    public FAssetBundleEntry(FAssetRegistryArchive Ar)
    {
        BundleName = Ar.ReadFName();
        BundleAssets = Ar.ReadArray(() =>
        {
            var pathName = Ar.Header.Version >= FAssetRegistryVersionType.ClassPaths
                ? new FTopLevelAssetPath(Ar).ToString()
                : Ar.ReadFName().ToString();
            return new FSoftObjectPath(pathName, Ar.ReadFString());
        });
    }
}
