using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>资产标识符（依赖关系中的节点标识）。</summary>
public class FAssetIdentifier
{
    public readonly FName? PackageName;
    public readonly FName? PrimaryAssetType;
    public readonly FName? ObjectName;
    public readonly FName? ValueName;

    public FAssetIdentifier(FAssetRegistryArchive Ar)
    {
        var fieldBits = Ar.ReadByte();
        if ((fieldBits & (1 << 0)) != 0) PackageName = Ar.ReadFName();
        if ((fieldBits & (1 << 1)) != 0) PrimaryAssetType = Ar.ReadFName();
        if ((fieldBits & (1 << 2)) != 0) ObjectName = Ar.ReadFName();
        if ((fieldBits & (1 << 3)) != 0) ValueName = Ar.ReadFName();
    }
}
