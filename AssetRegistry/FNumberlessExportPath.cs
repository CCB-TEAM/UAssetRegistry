namespace UAssetRegistry;

/// <summary>无编号导出路径（全部为 name 表索引）。</summary>
public class FNumberlessExportPath
{
    public readonly uint ClassPackage;
    public readonly uint ClassObject;
    public readonly uint Object;
    public readonly uint Package;
    public readonly string[] Names;

    public FNumberlessExportPath(FAssetRegistryArchive Ar)
    {
        if (Ar.Header.Version >= FAssetRegistryVersionType.ClassPaths)
        {
            ClassPackage = Ar.ReadUInt32();
            ClassObject = Ar.ReadUInt32();
        }
        else
        {
            ClassObject = Ar.ReadUInt32();
        }

        Object = Ar.ReadUInt32();
        Package = Ar.ReadUInt32();
        Names = Ar.NameTable;
    }

    public override string ToString()
        => FAssetRegistryExportPath.BuildString(Names[ClassObject], Names[Object], Names[Package]);
}
