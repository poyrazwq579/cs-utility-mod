using CsUtilityMod.Features;

namespace CsUtilityMod.Storage;

public sealed record Lineup(
    string Name,
    GrenadeKind Kind,
    Vec3 Position,
    Vec3 Angles,
    string Note,
    string CreatedBy,
    DateTimeOffset CreatedAt);
