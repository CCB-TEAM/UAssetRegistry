namespace UAssetRegistry;

/// <summary>简化版 FPackageFileVersion（UE4 + UE5 双版本号）。</summary>
public class FPackageFileVersion
{
    public readonly int FileVersionUE4;
    public readonly int FileVersionUE5;

    public FPackageFileVersion(int ue4Version, int ue5Version)
    {
        FileVersionUE4 = ue4Version;
        FileVersionUE5 = ue5Version;
    }

    public static FPackageFileVersion CreateUE4Version(int ue4Version) => new(ue4Version, 0);

    public override string ToString() => FileVersionUE5 > 0 ? $"UE5.{FileVersionUE5} (UE4.{FileVersionUE4})" : $"UE4.{FileVersionUE4}";
}
