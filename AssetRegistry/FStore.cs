using System.Runtime.CompilerServices;
using System.Text;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>
/// 新版 tag 数据存储（magic + 多个去重数组）。
/// 移植自 CUE4Parse 的 FStore，读取委托给 FAssetRegistryReader（底层为 UAssetAPI 读取器）。
/// </summary>
public class FStore
{
    private const uint OldBeginMagic = 0x12345678u;
    private const uint BeginMagic = 0x12345679u;
    private const uint EndMagic = 0x87654321u;

    public readonly FNumberedPair[] Pairs;
    public readonly FNumberlessPair[] NumberlessPairs;
    public readonly uint[] AnsiStringOffsets;
    public readonly byte[] AnsiStrings;
    public readonly uint[] WideStringOffsets;
    public readonly byte[] WideStrings;
    public readonly uint[] NumberlessNames;
    public readonly FName[] Names;
    public readonly FNumberlessExportPath[] NumberlessExportPaths;
    public readonly FAssetRegistryExportPath[] ExportPaths;
    public readonly string[] Texts = Array.Empty<string>();

    public readonly string[] NameTable;

    /// <summary>FName 表（供 UAssetAPI.FName 使用）。</summary>
    public readonly RegistryNameMap NameMap;

    public FStore(FAssetRegistryReader Ar)
    {
        NameTable = Ar.NameTable;
        NameMap = Ar.NameMap;
        Ar.AlignPosInArchive();

        var magic = Ar.ReadUInt32();
        var order = GetLoadOrder(magic);
        var nums = Ar.ReadArray(11, Ar.ReadInt32);

        if (order == ELoadOrder.TextFirst)
        {
            Ar.Position += 4;
            Ar.AlignPosInArchive();
            Texts = Ar.ReadArray(nums[4], Ar.ReadFString);
        }

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        NumberlessNames = Ar.ReadArray(nums[0], Ar.ReadUInt32);

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        Names = Ar.ReadArray(nums[1], Ar.ReadFName);

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        NumberlessExportPaths = Ar.ReadArray(nums[2], () => new FNumberlessExportPath(Ar));

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        ExportPaths = Ar.ReadArray(nums[3], () => new FAssetRegistryExportPath(Ar));

        if (order == ELoadOrder.Member)
        {
            Texts = Ar.ReadArray(nums[4], Ar.ReadFString);
        }

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        AnsiStringOffsets = Ar.ReadArray(nums[5], Ar.ReadUInt32);

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        WideStringOffsets = Ar.ReadArray(nums[6], Ar.ReadUInt32);

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        AnsiStrings = Ar.ReadBytes(nums[7]);

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        WideStrings = Ar.ReadBytes(nums[8] * 2);

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        NumberlessPairs = Ar.ReadArray(nums[9], () => new FNumberlessPair(Ar));

        if (order == ELoadOrder.TextFirst) Ar.AlignPosInArchive();
        Pairs = Ar.ReadArray(nums[10], () => new FNumberedPair(Ar));

        if (Ar.ReadUInt32() != EndMagic)
            throw new InvalidDataException("Invalid FStore EndMagic");
    }

    public string GetAnsiString(int index)
    {
        var offset = AnsiStringOffsets[index];
        var length = 0;
        while (AnsiStrings[offset + length] != 0) ++length;
        return Encoding.UTF8.GetString(AnsiStrings, (int)offset, length);
    }

    public string GetWideString(int index)
    {
        var offset = WideStringOffsets[index];
        var length = 0;
        while (WideStrings[offset + length] != 0 && WideStrings[offset + length + 1] != 0) length += 2;
        return Encoding.Unicode.GetString(WideStrings, (int)offset, length);
    }

    private static ELoadOrder GetLoadOrder(uint magic)
    {
        return magic switch
        {
            OldBeginMagic => ELoadOrder.Member,
            BeginMagic => ELoadOrder.TextFirst,
            _ => throw new InvalidDataException("Asset registry has bad magic number")
        };
    }
}

/// <summary>构造完整 map 句柄（高 1 bit 标记无编号 key）。</summary>
public static class FPartialMapHandle
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FMapHandle MakeFullHandle(FStore store, ulong mapSize)
    {
        return new FMapHandle(mapSize >> 63 > 0u, store, (ushort)(mapSize >> 32), (uint)mapSize);
    }
}

public class FMapHandle
{
    public readonly bool bHasNumberlessKeys;
    public readonly FStore Store;
    public readonly ushort Num;
    public readonly uint PairBegin;

    public FMapHandle(bool hasNumberlessKeys, FStore store, ushort num, uint pairBegin)
    {
        bHasNumberlessKeys = hasNumberlessKeys;
        Store = store;
        Num = num;
        PairBegin = pairBegin;
    }

    public IEnumerable<FNumberedPair> GetEnumerable()
    {
        if (bHasNumberlessKeys)
        {
            foreach (var pair in GetNumberlessView())
            {
                yield return new FNumberedPair(FName.DefineDummy(Store.NameMap, Store.NameTable[pair.Key]), pair.Value);
            }
        }
        else
        {
            foreach (var pair in GetNumberView())
            {
                yield return pair;
            }
        }
    }

    private IEnumerable<FNumberedPair> GetNumberView()
    {
        return new ArraySegment<FNumberedPair>(Store.Pairs, (int)PairBegin, Num);
    }

    private IEnumerable<FNumberlessPair> GetNumberlessView()
    {
        return new ArraySegment<FNumberlessPair>(Store.NumberlessPairs, (int)PairBegin, Num);
    }
}
