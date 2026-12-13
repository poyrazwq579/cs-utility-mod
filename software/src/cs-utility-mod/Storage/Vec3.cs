using CounterStrikeSharp.API.Modules.Utils;

namespace CsUtilityMod.Storage;

/// <summary>
/// Yönetilen, serileştirilebilir vektör. CSS Vector/QAngle native belleğe işaret eder;
/// frame dışında saklanmamalı, bu yüzden kopyalanır.
/// </summary>
public readonly record struct Vec3(float X, float Y, float Z)
{
    public static Vec3 From(Vector v) => new(v.X, v.Y, v.Z);
    public static Vec3 From(QAngle a) => new(a.X, a.Y, a.Z);

    public Vector ToVector() => new(X, Y, Z);
    public QAngle ToQAngle() => new(X, Y, Z);

    public override string ToString() => $"{X:F1} {Y:F1} {Z:F1}";
}
