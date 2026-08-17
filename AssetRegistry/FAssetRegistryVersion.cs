namespace UAssetRegistry;

/// <summary>
/// AssetRegistry 缓存序列化版本号（移植自 CUE4Parse 的 FAssetRegistryVersionType）。
/// 说明：NuGet 的 UAssetAPI.CustomVersions.FAssetRegistryVersion 仅到
/// AssetPackageDataHasExtension(17)，缺少 UE 后续新增版本，故在此补全；
/// 前 18 个值与 UAssetAPI 枚举一致。
/// </summary>
public enum FAssetRegistryVersionType
{
    PreVersioning = 0,                  // From before file versioning was implemented
    HardSoftDependencies,               // The first version of the runtime asset registry to include file versioning.
    AddAssetRegistryState,              // Added FAssetRegistryState and support for piecemeal serialization
    ChangedAssetData,                   // AssetData serialization format changed, versions before this are not readable
    RemovedMD5Hash,                     // Removed MD5 hash from package data
    AddedHardManage,                    // Added hard/soft manage references
    AddedCookedMD5Hash,                 // Added MD5 hash of cooked package to package data
    AddedDependencyFlags,               // Added UE::AssetRegistry::EDependencyProperty to each dependency
    FixedTags,                          // Major tag format change that replaces USE_COMPACT_ASSET_REGISTRY
    WorkspaceDomain,                    // Added Version information to AssetPackageData
    PackageImportedClasses,             // Added ImportedClasses to AssetPackageData
    PackageFileSummaryVersionChange,    // A new version number of UE5 was added to FPackageFileSummary
    ObjectResourceOptionalVersionChange,// Change to linker export/import resource serialization
    AddedChunkHashes,                   // Added FIoHash for each FIoChunkId in the package to the AssetPackageData.
    ClassPaths,                         // Classes are serialized as path names rather than short object names
    RemoveAssetPathFNames,              // Asset bundles are serialized as FTopLevelAssetPath instead of FSoftObjectPath
    AddedHeader,                        // Added header with bFilterEditorOnlyData flag
    AssetPackageDataHasExtension,       // Added Extension to AssetPackageData.
    AssetPackageDataHasPackageLocation, // Added PackageLocation to AssetPackageData.
    MarshalledTextAsUTF8String,         // Replaced 2 byte wide string with UTF8 String
    PackageSavedHash,                   // Replaced FAssetPackageData::PackageGuid with PackageSavedHash
    ExternalActorToWorldIsEditorOnly,   // FPackageDependencyData::LoadDependenciesFromPackageHeader changed its calculation
    ManageDependenciesCookRule,         // CookRule property added to EDependencyProperties for EDependencyCategory::Manage
    TagSetMapSupports64BitStringNum,    // 64-bit arrays for strings
    MemoryMappedTagDataStore,           // Tag data store is now memory mapped

    // -----<new versions can be added above this line>-------------------------------------------------
    VersionPlusOne,
    LatestVersion = VersionPlusOne - 1
}
