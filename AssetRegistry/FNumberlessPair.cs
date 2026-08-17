namespace UAssetRegistry;

/// <summary>无编号的 key-value 对（key 为 name 表索引）。</summary>
public class FNumberlessPair
{
    public readonly uint Key;
    public readonly FValueId Value;

    public FNumberlessPair(FAssetRegistryReader Ar)
    {
        Key = Ar.ReadUInt32();
        Value = new FValueId(Ar);
    }
}
