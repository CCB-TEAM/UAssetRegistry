namespace UAssetRegistry;

/// <summary>FMD5Hash（16 字节，可能为空）。</summary>
public class FMD5Hash
{
    public readonly byte[]? Hash;

    public FMD5Hash(FAssetRegistryArchive Ar)
    {
        Hash = Ar.ReadUInt32() != 0 ? Ar.ReadBytes(16) : null;
    }

    public override string ToString() => Hash is null ? "<null>" : Convert.ToHexString(Hash);
}
