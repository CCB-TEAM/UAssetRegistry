using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>UE5 的 FTopLevelAssetPath（PackageName + AssetName 两个 FName）。</summary>
public class FTopLevelAssetPath
{
    public readonly FName PackageName;
    public readonly FName AssetName;

    public FTopLevelAssetPath(FAssetRegistryArchive Ar)
    {
        PackageName = Ar.ReadFName();
        AssetName = Ar.ReadFName();
    }

    public FTopLevelAssetPath(FName packageName, FName assetName)
    {
        PackageName = packageName;
        AssetName = assetName;
    }

    public override string ToString()
    {
        var pkg = PackageName.Value?.Value;
        if (string.IsNullOrEmpty(pkg) || pkg == "None") return string.Empty;

        var asset = AssetName.Value?.Value;
        return string.IsNullOrEmpty(asset) || asset == "None" ? pkg : $"{pkg}.{asset}";
    }
}
