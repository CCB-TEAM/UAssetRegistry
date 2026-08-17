using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>单个资产的注册表数据。</summary>
public class FAssetData
{
    public readonly FName PackageName;
    public readonly FName PackagePath;
    public readonly FName AssetName;
    public readonly FName AssetClass;

    public IDictionary<FName, string> TagsAndValues = new Dictionary<FName, string>();
    public FAssetBundleData? TaggedAssetBundles;

    public readonly int[] ChunkIDs;
    public readonly EPackageFlags PackageFlags;

    private static readonly RegistryNameMap DummyMap = new();

    /// <summary>
    /// 手动构造 FAssetData（用于测试 / 程序化建表）。
    /// FName 以 dummy 形式创建（值直接内联，不绑定具体 name map），写回时由 writer 统一收集。
    /// </summary>
    public FAssetData(
        string packageName,
        string packagePath,
        string assetName,
        string assetClass,
        IDictionary<string, string>? tagsAndValues = null,
        int[]? chunkIDs = null,
        EPackageFlags packageFlags = EPackageFlags.PKG_None)
    {
        PackageName = FName.DefineDummy(DummyMap, packageName);
        PackagePath = FName.DefineDummy(DummyMap, packagePath);
        AssetName = FName.DefineDummy(DummyMap, assetName);
        AssetClass = FName.DefineDummy(DummyMap, assetClass);
        TagsAndValues = tagsAndValues is null
            ? new Dictionary<FName, string>()
            : tagsAndValues.ToDictionary(kv => FName.DefineDummy(DummyMap, kv.Key), kv => kv.Value);
        TaggedAssetBundles = null;
        ChunkIDs = chunkIDs ?? Array.Empty<int>();
        PackageFlags = packageFlags;
    }

    public FAssetData(FAssetRegistryArchive Ar)
    {
        if (Ar.Header.Version < FAssetRegistryVersionType.RemoveAssetPathFNames)
        {
            Ar.SkipFName(); // oldObjectPath
        }

        PackagePath = Ar.ReadFName();
        AssetClass = Ar.Header.Version >= FAssetRegistryVersionType.ClassPaths ? new FTopLevelAssetPath(Ar).AssetName : Ar.ReadFName();

        if (Ar.Header.Version < FAssetRegistryVersionType.RemovedMD5Hash)
        {
            Ar.SkipFName(); // oldGroupNames
        }

        PackageName = Ar.ReadFName();
        AssetName = Ar.ReadFName();

        if (Ar.Header.Version >= FAssetRegistryVersionType.RemoveAssetPathFNames && !Ar.IsFilterEditorOnly)
        {
            Ar.ReadFName(); // OptionalOuterPath, always "None"
        }

        Ar.SerializeTagsAndBundles(this);

        if (Ar.Ver >= ObjectVersion.VER_UE4_CHANGED_CHUNKID_TO_BE_AN_ARRAY_OF_CHUNKIDS)
        {
            ChunkIDs = Ar.ReadArray(Ar.ReadInt32);
        }
        else if (Ar.Ver >= ObjectVersion.VER_UE4_ADDED_CHUNKID_TO_ASSETDATA_AND_UPACKAGE)
        {
            ChunkIDs = new[] { Ar.ReadInt32() };
        }
        else
        {
            ChunkIDs = Array.Empty<int>();
        }

        PackageFlags = Ar.Ver >= ObjectVersion.VER_UE4_COOKED_ASSETS_IN_EDITOR_SUPPORT
            ? (EPackageFlags)Ar.ReadUInt32()
            : EPackageFlags.PKG_None;
    }

    public string ObjectPath => $"{PackageName}.{AssetName}";
}
