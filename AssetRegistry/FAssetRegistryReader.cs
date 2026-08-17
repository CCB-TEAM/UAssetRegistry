using System.Text;
using UAssetAPI;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>新版（FixedTags 及以后）AssetRegistry 读取器，使用 FName 批量表 + FStore tag 存储。</summary>
public class FAssetRegistryReader : FAssetRegistryArchive
{
    private const uint AssetRegistryNumberedNameBit = 0x80000000u; // int32 max

    public readonly FStore Tags;

    public FAssetRegistryReader(UnrealBinaryReader Ar, FAssetRegistryHeader header) : base(Ar, header)
    {
        LoadNameBatch(Ar);
        Tags = new FStore(this);
    }

    /// <summary>读取 FName 批量表（移植自 CUE4Parse 的 FNameEntrySerialized.LoadNameBatch）。</summary>
    private void LoadNameBatch(UnrealBinaryReader Ar)
    {
        var num = Ar.ReadInt32();
        if (num == 0) return;

        Ar.BaseStream.Position += sizeof(uint);              // numStringBytes
        Ar.BaseStream.Position += sizeof(ulong);             // hashVersion
        Ar.BaseStream.Position += num * (long)sizeof(ulong); // hashes

        var headers = new FSerializedNameHeader[num];
        for (var i = 0; i < num; i++)
        {
            var b0 = Ar.ReadByte();
            var b1 = Ar.ReadByte();
            headers[i] = new FSerializedNameHeader(b0, b1);
        }

        var entries = new string[num];
        for (var i = 0; i < num; i++)
        {
            var header = headers[i];
            var length = (int)header.Length;
            entries[i] = header.IsUtf16
                ? Encoding.Unicode.GetString(Ar.ReadBytes(length * 2))
                : Encoding.UTF8.GetString(Ar.ReadBytes(length));
        }

        NameTable = entries;
        NameMap.SetNames(entries);
    }

    public override void SkipFName()
    {
        var index = BaseReader.ReadUInt32();
        if ((index & AssetRegistryNumberedNameBit) > 0u) Position += 4;
    }

    public override FName ReadFName()
    {
        var index = BaseReader.ReadUInt32();
        var number = 0u;
        if ((index & AssetRegistryNumberedNameBit) > 0u)
        {
            index -= AssetRegistryNumberedNameBit;
            number = BaseReader.ReadUInt32();
        }

        if (index >= NameTable.Length)
        {
            throw new InvalidDataException($"FName could not be read, requested index {index}, name map size {NameTable.Length}");
        }

        return new FName(NameMap, (int)index, (int)number);
    }

    public override void SkipTagsAndBundles()
    {
        Position += 8;
        var len = ReadInt32();
        for (var i = 0; i < len; i++)
        {
            SkipFName();
            var bundleAssetsLength = ReadInt32();
            for (var j = 0; j < bundleAssetsLength; j++)
            {
                SkipFName();
                if (Header.Version >= FAssetRegistryVersionType.ClassPaths)
                    SkipFName();
                SkipFString();
            }
        }
    }

    public override void SerializeTagsAndBundles(FAssetData assetData)
    {
        var size = BaseReader.ReadUInt64();
        var ret = new Dictionary<FName, string>();
        var mapHandle = FPartialMapHandle.MakeFullHandle(Tags, size);
        foreach (var m in mapHandle.GetEnumerable())
        {
            ret[m.Key] = FValueHandle.GetString(Tags, m.Value) ?? $"UNK_Value_{m.Value.Index}";
        }

        assetData.TagsAndValues = ret;
        assetData.TaggedAssetBundles = new FAssetBundleData(this);
    }
}

/// <summary>FName 批量表条目头（2 字节，与 UE 的 FSerializedNameHeader 一致）。</summary>
public readonly struct FSerializedNameHeader
{
    private readonly byte _data0;
    private readonly byte _data1;

    public FSerializedNameHeader(byte data0, byte data1)
    {
        _data0 = data0;
        _data1 = data1;
    }

    public bool IsUtf16 => (_data0 & 0x80u) != 0;
    public uint Length => ((uint)(_data0 & 0x7Fu) << 8) + _data1;
}
