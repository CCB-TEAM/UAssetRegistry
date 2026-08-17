namespace UAssetRegistry;

/// <summary>
/// 简化版 FSoftObjectPath（仅保留 AssetRegistry 解析所需路径信息）。
/// UAssetAPI 的 FSoftObjectPath 是属性数据类型，不适合这里直接复用。
/// </summary>
public class FSoftObjectPath
{
    public readonly string AssetPathName;
    public readonly string SubPathString;

    public FSoftObjectPath(string assetPathName, string subPathString)
    {
        AssetPathName = assetPathName;
        SubPathString = subPathString;
    }

    public override string ToString() => string.IsNullOrEmpty(SubPathString)
        ? AssetPathName
        : $"{AssetPathName}:{SubPathString}";
}
