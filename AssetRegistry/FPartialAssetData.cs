using UAssetAPI;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>部分资产数据（仅包名/资产名/资产类，用于快速枚举）。</summary>
public class FPartialAssetData
{
    public readonly FName PackageName;
    public readonly FName AssetName;
    public readonly FName AssetClass;

    public string ObjectPath => $"{PackageName}.{AssetName}";

    public FPartialAssetData(FAssetRegistryArchive Ar)
    {
        if (Ar.Header.Version < FAssetRegistryVersionType.RemoveAssetPathFNames)
            Ar.SkipFName();

        Ar.SkipFName();
        AssetClass = Ar.Header.Version >= FAssetRegistryVersionType.ClassPaths ? new FTopLevelAssetPath(Ar).AssetName : Ar.ReadFName();

        if (Ar.Header.Version < FAssetRegistryVersionType.RemovedMD5Hash)
            Ar.SkipFName();

        PackageName = Ar.ReadFName();
        AssetName = Ar.ReadFName();

        if (Ar.Header.Version >= FAssetRegistryVersionType.RemoveAssetPathFNames && !Ar.IsFilterEditorOnly)
            Ar.SkipFName();

        Ar.SkipTagsAndBundles();

        if (Ar.Ver >= ObjectVersion.VER_UE4_CHANGED_CHUNKID_TO_BE_AN_ARRAY_OF_CHUNKIDS)
        {
            var len = Ar.ReadInt32();
            Ar.Position += (long)len * sizeof(int); // SkipFixedArray(sizeof(int))
        }
        else if (Ar.Ver >= ObjectVersion.VER_UE4_ADDED_CHUNKID_TO_ASSETDATA_AND_UPACKAGE)
        {
            Ar.Position += sizeof(int);
        }

        if (Ar.Ver >= ObjectVersion.VER_UE4_COOKED_ASSETS_IN_EDITOR_SUPPORT)
        {
            Ar.Position += sizeof(uint);
        }
    }
}
