using System.Collections;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>依赖关系节点。</summary>
public class FDependsNode
{
    private static readonly BitArray EmptyBitArray = new(0);

    private const int PackageFlagSetWidth = 5; // FPropertyCombinationPack3::StorageBitCount

    /// <summary>
    /// Manage flag 位宽。CUE4Parse 中随游戏版本变化（UE5.7 起为 3，其余为 1），
    /// AssetRegistry.bin 本身不含该信息，默认 1，可通过构造函数调整。
    /// </summary>
    private readonly int _manageFlagSetWidth;

    public FAssetIdentifier? Identifier;
    public int[] PackageDependencies = Array.Empty<int>();
    public int[] NameDependencies = Array.Empty<int>();
    public int[] ManageDependencies = Array.Empty<int>();
    public int[] Referencers = Array.Empty<int>();
    public BitArray PackageFlags = EmptyBitArray;
    public BitArray ManageFlags = EmptyBitArray;

    internal readonly int _index;

    public FDependsNode(int index, int manageFlagSetWidth = 1)
    {
        _index = index;
        _manageFlagSetWidth = manageFlagSetWidth;
    }

    public void SerializeLoad(FAssetRegistryArchive Ar)
    {
        Identifier = new FAssetIdentifier(Ar);
        PackageDependencies = Ar.ReadArray(Ar.ReadInt32);

        var numFlagWords = DivideAndRoundUp(PackageFlagSetWidth * PackageDependencies.Length, 32);
        PackageFlags = numFlagWords != 0 ? new BitArray(Ar.ReadArray(numFlagWords, Ar.ReadInt32)) : EmptyBitArray;

        NameDependencies = Ar.ReadArray(Ar.ReadInt32);
        ManageDependencies = Ar.ReadArray(Ar.ReadInt32);

        numFlagWords = DivideAndRoundUp(_manageFlagSetWidth * ManageDependencies.Length, 32);
        ManageFlags = numFlagWords != 0 ? new BitArray(Ar.ReadArray(numFlagWords, Ar.ReadInt32)) : EmptyBitArray;

        Referencers = Ar.ReadArray(Ar.ReadInt32);
    }

    public void SerializeLoad_BeforeFlags(FAssetRegistryArchive Ar)
    {
        Identifier = new FAssetIdentifier(Ar);

        var numHard = Ar.ReadInt32();
        var numSoft = Ar.ReadInt32();
        var numName = Ar.ReadInt32();
        var numSoftManage = Ar.ReadInt32();
        var numHardManage = Ar.Header.Version >= FAssetRegistryVersionType.AddedHardManage ? Ar.ReadInt32() : 0;
        var numReferencers = Ar.ReadInt32();

        PackageDependencies = Ar.ReadArray(numHard + numSoft, Ar.ReadInt32);
        NameDependencies = Ar.ReadArray(numName, Ar.ReadInt32);
        ManageDependencies = Ar.ReadArray(numSoftManage + numHardManage, Ar.ReadInt32);
        Referencers = Ar.ReadArray(numReferencers, Ar.ReadInt32);

        PackageFlags = EmptyBitArray;
        ManageFlags = EmptyBitArray;
    }

    private static int DivideAndRoundUp(int value, int divisor) => (value + divisor - 1) / divisor;
}
