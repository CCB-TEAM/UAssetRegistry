using UAssetAPI;

namespace UAssetRegistry;

/// <summary>仅解析资产数据的 AssetRegistry 状态（不解析依赖关系）。</summary>
public class FPartialAssetRegistryState
{
    public FPartialAssetData[] PreallocatedAssetDataBuffers = Array.Empty<FPartialAssetData>();

    public FPartialAssetRegistryState() { }

    public FPartialAssetRegistryState(UnrealBinaryReader Ar)
    {
        var header = new FAssetRegistryHeader(Ar);
        switch (header.Version)
        {
            case < FAssetRegistryVersionType.AddAssetRegistryState:
                Console.WriteLine($"Cannot read registry state before {header.Version}");
                break;
            case < FAssetRegistryVersionType.FixedTags:
            {
                var nameTableReader = new FNameTableArchiveReader(Ar, header);
                PreallocatedAssetDataBuffers = nameTableReader.ReadArray(() => new FPartialAssetData(nameTableReader));
                break;
            }
            default:
            {
                var reader = new FAssetRegistryReader(Ar, header);
                reader.IsFilterEditorOnly = header.bFilterEditorOnlyData;
                PreallocatedAssetDataBuffers = reader.ReadArray(() => new FPartialAssetData(reader));
                break;
            }
        }
    }
}
