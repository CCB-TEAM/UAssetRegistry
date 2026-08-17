using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>带编号的 key-value 对（key 为 FName）。</summary>
public class FNumberedPair
{
    public readonly FName Key;
    public readonly FValueId Value;

    public FNumberedPair(FAssetRegistryReader Ar)
    {
        Key = Ar.ReadFName();
        Value = new FValueId(Ar);
    }

    public FNumberedPair(FName key, FValueId value)
    {
        Key = key;
        Value = value;
    }
}
