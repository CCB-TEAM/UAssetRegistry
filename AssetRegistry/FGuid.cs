using UAssetAPI;

namespace UAssetRegistry;

/// <summary>
/// 简化版 FGuid（4×uint，小端序序列化），仅用于 AssetRegistry 解析。
/// UAssetAPI 没有独立的 FGuid 类型（只有 GuidPropertyData），故按必要结构搬运。
/// </summary>
public readonly struct FGuid : IEquatable<FGuid>
{
    public const int Size = 16;

    public readonly uint A;
    public readonly uint B;
    public readonly uint C;
    public readonly uint D;

    public FGuid(uint a, uint b, uint c, uint d)
    {
        A = a;
        B = b;
        C = c;
        D = d;
    }

    public static FGuid Read(UnrealBinaryReader reader)
        => new(reader.ReadUInt32(), reader.ReadUInt32(), reader.ReadUInt32(), reader.ReadUInt32());

    public override string ToString() => $"{A:X8}{B:X8}{C:X8}{D:X8}";

    public bool Equals(FGuid other) => A == other.A && B == other.B && C == other.C && D == other.D;
    public override bool Equals(object? obj) => obj is FGuid g && Equals(g);
    public override int GetHashCode() => HashCode.Combine(A, B, C, D);
    public static bool operator ==(FGuid l, FGuid r) => l.Equals(r);
    public static bool operator !=(FGuid l, FGuid r) => !l.Equals(r);
}
