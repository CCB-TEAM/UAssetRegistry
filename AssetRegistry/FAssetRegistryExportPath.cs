using System.Text;
using UAssetAPI.UnrealTypes;

namespace UAssetRegistry;

/// <summary>导出路径（Class'Package.Object'）。</summary>
public class FAssetRegistryExportPath
{
    public readonly FName Class;
    public readonly FName Object;
    public readonly FName Package;

    public FAssetRegistryExportPath(FAssetRegistryArchive Ar)
    {
        Class = Ar.Header.Version >= FAssetRegistryVersionType.ClassPaths ? new FTopLevelAssetPath(Ar).AssetName : Ar.ReadFName();
        Object = Ar.ReadFName();
        Package = Ar.ReadFName();
    }

    public FAssetRegistryExportPath(string classs, string objectt, string package, RegistryNameMap map)
    {
        Class = FName.DefineDummy(map, classs);
        Object = FName.DefineDummy(map, objectt);
        Package = FName.DefineDummy(map, package);
    }

    public override string ToString() => BuildString(Class, Object, Package);

    public static string BuildString(FName classs, FName objectt, FName package)
        => BuildString(classs.ToString(), objectt.ToString(), package.ToString());

    public static string BuildString(string classs, string objectt, string package)
    {
        var hasClass = !string.IsNullOrEmpty(classs) && classs != "None";
        var hasObject = !string.IsNullOrEmpty(objectt) && objectt != "None";

        var sb = new StringBuilder();
        if (hasClass) sb.Append(classs).Append('\'');
        sb.Append(package);
        if (hasObject) sb.Append('.').Append(objectt);
        if (hasClass) sb.Append('\'');
        return sb.ToString();
    }
}
