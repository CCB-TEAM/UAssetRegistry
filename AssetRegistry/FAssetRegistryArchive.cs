using UAssetAPI;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>
/// AssetRegistry 解析的读取器抽象基类。
/// 底层读取原语全部委托给 UAssetAPI 的 UnrealBinaryReader（对应 CUE4Parse 的 FArchive），
/// FName 使用 UAssetAPI 的 FName + 自定义 INameMap（RegistryNameMap）。
/// </summary>
public abstract class FAssetRegistryArchive
{
    /// <summary>底层 UAssetAPI 读取器。</summary>
    public readonly UnrealBinaryReader BaseReader;

    public FAssetRegistryHeader Header;

    /// <summary>FName 表（供 UAssetAPI.FName 使用）。</summary>
    public RegistryNameMap NameMap;

    /// <summary>FName 表字符串（便捷访问）。</summary>
    public string[] NameTable = Array.Empty<string>();

    public bool IsFilterEditorOnly { get; set; }

    /// <summary>
    /// UE4 对象版本。AssetRegistry.bin 本身不携带该信息，
    /// 默认取最新（VER_UE4_AUTOMATIC_VERSION），可按需覆盖。
    /// </summary>
    public ObjectVersion Ver { get; set; } = ObjectVersion.VER_UE4_AUTOMATIC_VERSION;

    protected FAssetRegistryArchive(UnrealBinaryReader reader, FAssetRegistryHeader header)
    {
        BaseReader = reader;
        Header = header;
        NameMap = new RegistryNameMap();
    }

    public long Position
    {
        get => BaseReader.BaseStream.Position;
        set => BaseReader.BaseStream.Position = value;
    }

    public long Length => BaseReader.BaseStream.Length;

    // ---- 原始读取原语（转发给 UAssetAPI.UnrealBinaryReader）----
    public byte ReadByte() => BaseReader.ReadByte();
    public int ReadInt32() => BaseReader.ReadInt32();
    public uint ReadUInt32() => BaseReader.ReadUInt32();
    public long ReadInt64() => BaseReader.ReadInt64();
    public ulong ReadUInt64() => BaseReader.ReadUInt64();
    public float ReadSingle() => BaseReader.ReadSingle();
    public double ReadDouble() => BaseReader.ReadDouble();
    public bool ReadBoolean() => BaseReader.ReadBoolean();
    public byte[] ReadBytes(int length) => BaseReader.ReadBytes(length);

    /// <summary>按版本读取 FString（新版 MarshalledTextAsUTF8String 起为 UTF-8）。</summary>
    public string ReadFString()
    {
        var s = Header.Version >= FAssetRegistryVersionType.MarshalledTextAsUTF8String
            ? BaseReader.ReadUtf8String()
            : BaseReader.ReadFString();
        return s?.Value ?? string.Empty;
    }

    public void SkipFString()
    {
        var length = ReadInt32();
        if (length == int.MinValue) throw new InvalidDataException("Archive is corrupted");
        Position += length >= 0 ? length : (long)-length * 2;
    }

    public T[] ReadArray<T>(int length, Func<T> readElement)
    {
        if (length == 0) return Array.Empty<T>();
        var array = new T[length];
        for (var i = 0; i < length; i++)
        {
            array[i] = readElement();
        }
        return array;
    }

    public T[] ReadArray<T>(Func<T> readElement)
    {
        var length = ReadInt32();
        return ReadArray(length, readElement);
    }

    /// <summary>按 16 字节对齐（仅 MemoryMappedTagDataStore 之后的版本）。</summary>
    public void AlignPosInArchive()
    {
        if (Header.Version >= FAssetRegistryVersionType.MemoryMappedTagDataStore)
            Position = (Position + 15) & ~15L;
    }

    public abstract void SkipFName();
    public abstract FName ReadFName();
    public abstract void SkipTagsAndBundles();
    public abstract void SerializeTagsAndBundles(FAssetData assetData);
}
