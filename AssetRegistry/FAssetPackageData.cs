using UAssetAPI;
using UAssetAPI.UnrealTypes;
using UAssetAPI.Unversioned;

namespace UAssetRegistry;

/// <summary>资产包数据（包名、磁盘大小、GUID、custom versions 等）。</summary>
public class FAssetPackageData
{
    public readonly FName PackageName;
    public readonly FGuid? PackageGuid;
    public readonly FMD5Hash? CookedHash;
    public readonly FName[]? ImportedClasses;
    public readonly long DiskSize;
    public readonly FPackageFileVersion FileVersionUE = new(0, 0);
    public readonly int FileVersionLicenseeUE = -1;

    /// <summary>UAssetAPI 的 CustomVersion 列表（读取委托给 UnrealBinaryReader.ReadCustomVersionContainer）。</summary>
    public readonly List<CustomVersion>? CustomVersions;

    public readonly uint Flags;
    public readonly FSHAHash? PackageSavedHash;
    public readonly string? ExtensionText;

    public FAssetPackageData(FAssetRegistryArchive Ar)
    {
        PackageName = Ar.ReadFName();
        DiskSize = Ar.ReadInt64();

        if (Ar.Header.Version < FAssetRegistryVersionType.PackageSavedHash)
        {
            PackageGuid = FGuid.Read(Ar.BaseReader);
        }
        else
        {
            PackageSavedHash = FSHAHash.Read(Ar);
        }

        if (Ar.Header.Version >= FAssetRegistryVersionType.AddedCookedMD5Hash)
        {
            CookedHash = new FMD5Hash(Ar);
        }

        if (Ar.Header.Version >= FAssetRegistryVersionType.AddedChunkHashes)
        {
            // TMap<FIoChunkId, FIoHash> ChunkHashes;
            Ar.Position += Ar.ReadInt32() * (12 + 20) + 4;
        }

        if (Ar.Header.Version >= FAssetRegistryVersionType.WorkspaceDomain)
        {
            if (Ar.Header.Version >= FAssetRegistryVersionType.PackageFileSummaryVersionChange)
            {
                FileVersionUE = new FPackageFileVersion(Ar.ReadInt32(), Ar.ReadInt32());
            }
            else
            {
                FileVersionUE = FPackageFileVersion.CreateUE4Version(Ar.ReadInt32());
            }

            FileVersionLicenseeUE = Ar.ReadInt32();
            Flags = Ar.ReadUInt32();
            CustomVersions = Ar.BaseReader.ReadCustomVersionContainer(ECustomVersionSerializationFormat.Optimized);
        }

        if (Ar.Header.Version >= FAssetRegistryVersionType.PackageImportedClasses)
        {
            ImportedClasses = Ar.ReadArray(Ar.ReadFName);
        }

        if (Ar.Header.Version >= FAssetRegistryVersionType.AssetPackageDataHasExtension)
        {
            ExtensionText = Ar.ReadFString();
        }
    }
}
