using UAssetAPI;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>
/// 基于 AssetRegistry 内嵌 FName 表的 INameMap 实现。
/// AssetRegistry.bin 的 name 表独立于 .uasset 的 name map，
/// 通过实现 UAssetAPI.INameMap，使 UAssetAPI 的 FName 可以直接使用该表。
/// </summary>
public class RegistryNameMap : INameMap
{
    private readonly List<FString> _names = new();

    public IReadOnlyList<FString> GetNameMapIndexList() => _names;

    public void ClearNameIndexList() => _names.Clear();

    public void SetNameReference(int index, FString value)
    {
        while (_names.Count <= index) _names.Add(new FString(string.Empty));
        _names[index] = value;
    }

    public FString GetNameReference(int index)
        => index >= 0 && index < _names.Count ? _names[index]! : null!;

    public bool ContainsNameReference(FString search) => _names.Contains(search);

    public int SearchNameReference(FString search) => _names.IndexOf(search);

    public int AddNameReference(FString name, bool forceAddDuplicates = false, bool skipFixes = false)
    {
        var index = _names.IndexOf(name);
        if (index >= 0 && !forceAddDuplicates) return index;
        _names.Add(name);
        return _names.Count - 1;
    }

    /// <summary>AssetRegistry 的 name 表是只读的，允许创建 dummy FName，避免污染索引。</summary>
    public bool CanCreateDummies() => true;

    /// <summary>用从 AssetRegistry 读取的 name 表整体填充。</summary>
    public void SetNames(IEnumerable<string> names)
    {
        _names.Clear();
        foreach (var name in names)
        {
            _names.Add(new FString(name));
        }
    }
}
