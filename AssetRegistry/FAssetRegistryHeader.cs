using UAssetAPI;

namespace UAssetRegistry;

/// <summary>AssetRegistry 文件头（16 字节 magic GUID + 版本号 + bFilterEditorOnlyData）。</summary>
public class FAssetRegistryHeader
{
    /// <summary>AssetRegistry 的 magic GUID（与 UE / CUE4Parse 一致）。</summary>
    private static readonly FGuid Guid = new(0x717F9EE7, 0xE9B0493A, 0x88B39132, 0x1B388107);

    public FAssetRegistryVersionType Version;
    public bool bFilterEditorOnlyData;

    public FAssetRegistryHeader(UnrealBinaryReader Ar)
    {
        var guid = FGuid.Read(Ar);
        Version = guid == Guid
            ? (FAssetRegistryVersionType)Ar.ReadInt32()
            : FAssetRegistryVersionType.PreVersioning;

        if (Version == FAssetRegistryVersionType.PreVersioning)
            Ar.BaseStream.Position = 0; // 旧格式文件，回退到起点

        bFilterEditorOnlyData = Version >= FAssetRegistryVersionType.AddedHeader && Ar.ReadBooleanInt();
    }

    public FAssetRegistryHeader(FAssetRegistryVersionType version, bool filterEditorOnlyData)
    {
        Version = version;
        bFilterEditorOnlyData = filterEditorOnlyData;
    }
}
