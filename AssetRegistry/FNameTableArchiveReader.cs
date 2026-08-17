using UAssetAPI;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>旧版（AddAssetRegistryState 至 FixedTags 之间）AssetRegistry 读取器，使用偏移定位的 FName 表。</summary>
public class FNameTableArchiveReader : FAssetRegistryArchive
{
    public FNameTableArchiveReader(UnrealBinaryReader Ar, FAssetRegistryHeader header) : base(Ar, header)
    {
        if (header.Version < FAssetRegistryVersionType.AddAssetRegistryState) return;

        var nameOffset = Ar.ReadInt64();
        if (nameOffset > Ar.BaseStream.Length)
            throw new ArgumentOutOfRangeException(nameof(nameOffset), "Archive is corrupted");

        if (nameOffset > 0)
        {
            var originalOffset = Ar.BaseStream.Position;
            Ar.BaseStream.Position = nameOffset;

            var nameCount = Ar.ReadInt32();
            if (nameCount < 0)
                throw new ArgumentOutOfRangeException(nameof(nameCount), "Archive is corrupted");

            var maxReservation = (Ar.BaseStream.Length - Ar.BaseStream.Position) / sizeof(int);
            var count = (int)Math.Min(nameCount, maxReservation);

            var names = new string[count];
            for (var i = 0; i < count; i++)
            {
                var s = Ar.ReadFString();
                names[i] = (s?.Value ?? string.Empty).Trim();
            }

            NameTable = names;
            NameMap.SetNames(names);

            Ar.BaseStream.Position = originalOffset;
        }
    }

    public override void SkipFName() => Position += 8;

    public override FName ReadFName()
    {
        if (Header.Version < FAssetRegistryVersionType.AddAssetRegistryState)
            return FName.FromString(NameMap, ReadFString());

        var nameIndex = BaseReader.ReadInt32();
        var number = BaseReader.ReadInt32();

        if (nameIndex < 0 || nameIndex >= NameTable.Length)
        {
            throw new InvalidDataException($"FName could not be read, requested index {nameIndex}, name map size {NameTable.Length}");
        }

        return new FName(NameMap, nameIndex, number);
    }

    public override void SkipTagsAndBundles()
    {
        var size = ReadInt32();
        for (var i = 0; i < size; i++)
        {
            SkipFName();
            SkipFString();
        }
    }

    public override void SerializeTagsAndBundles(FAssetData assetData)
    {
        var size = BaseReader.ReadInt32();
        var ret = new Dictionary<FName, string>();
        for (var i = 0; i < size; i++)
        {
            ret[ReadFName()] = ReadFString();
        }

        assetData.TagsAndValues = ret;
        assetData.TaggedAssetBundles = new FAssetBundleData();
    }
}
