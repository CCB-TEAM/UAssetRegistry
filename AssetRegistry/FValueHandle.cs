namespace UAssetRegistry;

/// <summary>把 FValueId 解析为实际字符串。</summary>
public static class FValueHandle
{
    public static string? GetString(FStore store, FValueId id)
    {
        return id.Type switch
        {
            EValueType.AnsiString => store.GetAnsiString(id.Index),
            EValueType.WideString => store.GetWideString(id.Index),
            EValueType.NumberlessName => store.NameTable[store.NumberlessNames[id.Index]],
            EValueType.Name => store.Names[id.Index].Value?.Value ?? string.Empty,
            EValueType.NumberlessExportPath => store.NumberlessExportPaths[id.Index].ToString(),
            EValueType.ExportPath => store.ExportPaths[id.Index].ToString(),
            EValueType.LocalizedText => store.Texts[id.Index],
            _ => string.Empty
        };
    }
}
