namespace UAssetRegistry;

/// <summary>tag 值的类型。</summary>
public enum EValueType
{
    AnsiString,
    WideString,
    NumberlessName,
    Name,
    NumberlessExportPath,
    ExportPath,
    LocalizedText
}

/// <summary>压缩的 tag 值句柄（3 bit 类型 + 29 bit 索引）。</summary>
public class FValueId
{
    private const int TypeBits = 3;
    private const int IndexBits = 32 - TypeBits;

    public readonly EValueType Type;
    public readonly int Index;

    public FValueId(FAssetRegistryReader Ar)
    {
        var id = Ar.ReadUInt32();
        Type = (EValueType)((id << IndexBits) >> IndexBits);
        Index = (int)id >> TypeBits;
    }
}
