namespace CsUtilityMod.Features;

public enum GrenadeKind { Unknown, Smoke, Flash, HighExplosive, Molotov, Incendiary, Decoy }

internal static class GrenadeKinds
{
    public static GrenadeKind FromProjectile(string designerName) => designerName switch
    {
        "smokegrenade_projectile" => GrenadeKind.Smoke,
        "flashbang_projectile" => GrenadeKind.Flash,
        "hegrenade_projectile" => GrenadeKind.HighExplosive,
        "molotov_projectile" => GrenadeKind.Molotov,
        "incgrenade_projectile" => GrenadeKind.Incendiary,
        "decoy_projectile" => GrenadeKind.Decoy,
        _ => GrenadeKind.Unknown,
    };
}
