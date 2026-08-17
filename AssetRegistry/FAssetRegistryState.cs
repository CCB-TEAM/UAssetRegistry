using UAssetAPI;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>AssetRegistry.bin 解析入口（移植自 CUE4Parse 的 FAssetRegistryState）。</summary>
public class FAssetRegistryState
{
    /// <summary>文件版本（回写时用于选择序列化格式）。</summary>
    public FAssetRegistryVersionType Version { get; set; }
    /// <summary>bFilterEditorOnlyData（回写时需保持一致）。</summary>
    public bool FilterEditorOnly { get; set; }
    /// <summary>UE4 对象版本（回写时用于 ChunkIDs / PackageFlags 的格式判断）。</summary>
    public ObjectVersion Ver { get; set; } = ObjectVersion.VER_UE4_AUTOMATIC_VERSION;

    public FAssetData[] PreallocatedAssetDataBuffers;
    public FDependsNode[] PreallocatedDependsNodeDataBuffers;
    public FAssetPackageData[] PreallocatedPackageDataBuffers;

    public FAssetRegistryState()
    {
        PreallocatedAssetDataBuffers = Array.Empty<FAssetData>();
        PreallocatedDependsNodeDataBuffers = Array.Empty<FDependsNode>();
        PreallocatedPackageDataBuffers = Array.Empty<FAssetPackageData>();
        Version = FAssetRegistryVersionType.LatestVersion;
    }

    public FAssetRegistryState(UnrealBinaryReader Ar) : this()
    {
        var header = new FAssetRegistryHeader(Ar);
        Version = header.Version;
        FilterEditorOnly = header.bFilterEditorOnlyData;
        var version = header.Version;
        switch (version)
        {
            case < FAssetRegistryVersionType.HardSoftDependencies:
                Console.WriteLine($"Cannot read registry state before {version}");
                break;
            case < FAssetRegistryVersionType.FixedTags:
            {
                var nameTableReader = new FNameTableArchiveReader(Ar, header);
                Load(nameTableReader);
                break;
            }
            default:
            {
                var reader = new FAssetRegistryReader(Ar, header);
                reader.IsFilterEditorOnly = header.bFilterEditorOnlyData;
                Load(reader);
                break;
            }
        }
    }

    /// <summary>向状态中添加一个资产（用于手动建表 / 测试）。</summary>
    public void AddAsset(FAssetData asset)
    {
        var list = new List<FAssetData>(PreallocatedAssetDataBuffers) { asset };
        PreallocatedAssetDataBuffers = list.ToArray();
    }

    private void Load(FAssetRegistryArchive Ar)
    {
        Ver = Ar.Ver;
        PreallocatedAssetDataBuffers = Ar.ReadArray(() => new FAssetData(Ar));

        if (Ar.Header.Version < FAssetRegistryVersionType.RemovedMD5Hash)
            return; // 忽略其余部分

        if (Ar.Header.Version < FAssetRegistryVersionType.AddedDependencyFlags)
        {
            var localNumDependsNodes = Ar.ReadInt32();
            PreallocatedDependsNodeDataBuffers = new FDependsNode[localNumDependsNodes];
            for (var i = 0; i < localNumDependsNodes; i++)
            {
                PreallocatedDependsNodeDataBuffers[i] = new FDependsNode(i);
            }

            if (localNumDependsNodes > 0)
            {
                LoadDependencies_BeforeFlags(Ar);
            }
        }
        else
        {
            var dependencySectionSize = Ar.ReadInt64();
            var dependencySectionEnd = Ar.Position + dependencySectionSize;
            var localNumDependsNodes = Ar.ReadInt32();
            PreallocatedDependsNodeDataBuffers = new FDependsNode[localNumDependsNodes];
            for (var i = 0; i < localNumDependsNodes; i++)
            {
                PreallocatedDependsNodeDataBuffers[i] = new FDependsNode(i);
            }

            try
            {
                if (localNumDependsNodes > 0)
                {
                    LoadDependencies(Ar);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Failed to load PreallocatedDependsNodeDataBuffers: {e.Message}");
            }

            Ar.Position = dependencySectionEnd;
        }

        PreallocatedPackageDataBuffers = Ar.ReadArray(() => new FAssetPackageData(Ar));
    }

    private void LoadDependencies_BeforeFlags(FAssetRegistryArchive Ar)
    {
        foreach (var dependsNode in PreallocatedDependsNodeDataBuffers)
        {
            dependsNode.SerializeLoad_BeforeFlags(Ar);
        }
    }

    private void LoadDependencies(FAssetRegistryArchive Ar)
    {
        foreach (var dependsNode in PreallocatedDependsNodeDataBuffers)
        {
            dependsNode.SerializeLoad(Ar);
        }
    }
}
