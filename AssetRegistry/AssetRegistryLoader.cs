using UAssetAPI;

namespace UAssetRegistry;

/// <summary>AssetRegistry.bin 的加载 / 回写统一入口（基于 UAssetAPI 的读取器与写入器）。</summary>
public static class AssetRegistryLoader
{
    // ---- 加载 ----

    /// <summary>从字节数组加载完整的 AssetRegistry 状态（资产 + 依赖 + 包数据）。</summary>
    public static FAssetRegistryState LoadFromBytes(byte[] data)
    {
        using var ms = new MemoryStream(data, writable: false);
        return LoadFromStream(ms);
    }

    /// <summary>从文件加载完整的 AssetRegistry 状态。</summary>
    public static FAssetRegistryState LoadFromFile(string path)
        => LoadFromBytes(File.ReadAllBytes(path));

    /// <summary>从流加载完整的 AssetRegistry 状态。</summary>
    public static FAssetRegistryState LoadFromStream(Stream stream)
    {
        var reader = new UnrealBinaryReader(stream);
        return new FAssetRegistryState(reader);
    }

    /// <summary>从字节数组加载部分状态（仅资产核心字段：包名/资产名/资产类，速度更快）。</summary>
    public static FPartialAssetRegistryState LoadPartialFromBytes(byte[] data)
    {
        using var ms = new MemoryStream(data, writable: false);
        return new FPartialAssetRegistryState(new UnrealBinaryReader(ms));
    }

    /// <summary>从文件加载部分状态（仅资产核心字段）。</summary>
    public static FPartialAssetRegistryState LoadPartialFromFile(string path)
    {
        using var ms = new MemoryStream(File.ReadAllBytes(path), writable: false);
        return new FPartialAssetRegistryState(new UnrealBinaryReader(ms));
    }

    // ---- 回写 ----

    /// <summary>语义级回写：把状态序列化为 AssetRegistry.bin 字节。</summary>
    public static byte[] SaveToBytes(FAssetRegistryState state)
    {
        using var ms = new MemoryStream();
        SaveToStream(state, ms);
        return ms.ToArray();
    }

    /// <summary>语义级回写：把状态写入流。</summary>
    public static void SaveToStream(FAssetRegistryState state, Stream stream)
    {
        var writer = new FAssetRegistryWriter(stream, state);
        writer.Write();
    }

    /// <summary>语义级回写：把状态写入文件。</summary>
    public static void SaveToFile(FAssetRegistryState state, string path)
    {
        using var fs = File.Create(path);
        SaveToStream(state, fs);
    }
}
