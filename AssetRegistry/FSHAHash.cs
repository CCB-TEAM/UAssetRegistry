namespace UAssetRegistry;

/// <summary>简化版 FSHAHash（20 字节）。</summary>
public class FSHAHash
{
    public const int Size = 20;

    public readonly byte[] Hash;

    public FSHAHash(byte[] hash) => Hash = hash;

    public static FSHAHash Read(FAssetRegistryArchive Ar) => new(Ar.ReadBytes(Size));

    public override string ToString() => Convert.ToHexString(Hash);
}
