using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Utils;
using CsUtilityMod.Storage;

namespace CsUtilityMod.Features;

/// <summary>Bir oyuncunun son atışı: oyuncunun konumu/bakışı + bombanın başlangıç verisi.</summary>
public sealed record ThrowRecord(
    GrenadeKind Kind,
    Vec3 PlayerPosition,
    Vec3 PlayerAngles,
    Vec3 GrenadeOrigin,
    Vec3 GrenadeVelocity);

/// <summary>F1 — bomba pratik modu: atışı kaydet, atış noktasına geri dön.</summary>
internal sealed class GrenadeTracker(CsUtilityModPlugin plugin)
{
    private const int MaxSlots = 64;

    // Slot başına son atış; ön ayrılmış dizi, callback içinde koleksiyon büyümez.
    private readonly ThrowRecord?[] _lastThrow = new ThrowRecord?[MaxSlots];

    public ThrowRecord? LastThrow(CCSPlayerController player) =>
        player.Slot is >= 0 and < MaxSlots ? _lastThrow[player.Slot] : null;

    public void Register()
    {
        plugin.RegisterListener<Listeners.OnEntitySpawned>(OnEntitySpawned);
        plugin.AddCommand("css_back", "Son atış noktasına geri dön", OnBack);
        plugin.AddCommand("css_last", "Son atışın verisini yaz", OnLast);
    }

    private void OnEntitySpawned(CEntityInstance entity)
    {
        if (!plugin.Practice.Active) return;

        var kind = GrenadeKinds.FromProjectile(entity.DesignerName);
        if (kind == GrenadeKind.Unknown) return;

        var projectile = new CBaseCSGrenadeProjectile(entity.Handle);

        // Spawn anında konum/hız/thrower henüz yazılmamış olabilir; bir sonraki frame'de oku.
        Server.NextFrame(() =>
        {
            if (!projectile.IsValid) return;

            var pawn = projectile.Thrower.Value;
            var controller = pawn?.OriginalController.Value;
            if (pawn is null || controller is null || !controller.IsValid) return;
            if (controller.Slot is < 0 or >= MaxSlots) return;

            var origin = pawn.AbsOrigin;
            if (origin is null) return;

            _lastThrow[controller.Slot] = new ThrowRecord(
                kind,
                Vec3.From(origin),
                Vec3.From(pawn.EyeAngles),
                Vec3.From(projectile.InitialPosition),
                Vec3.From(projectile.InitialVelocity));
        });
    }

    private void OnBack(CCSPlayerController? player, CommandInfo command)
    {
        if (!CommandGuard.Allowed(plugin, player, command)) return;
        var pawn = CommandGuard.AlivePawn(player);
        if (pawn is null) return;

        var t = LastThrow(player!);
        if (t is null)
        {
            command.ReplyToCommand("[CSU] Kayıtlı atış yok. Önce bir bomba at.");
            return;
        }

        pawn.Teleport(t.PlayerPosition.ToVector(), t.PlayerAngles.ToQAngle(), new Vector(0, 0, 0));
        command.ReplyToCommand($"[CSU] {t.Kind} atış noktasına dönüldü.");
    }

    private void OnLast(CCSPlayerController? player, CommandInfo command)
    {
        if (player is null || !CommandGuard.Allowed(plugin, player, command)) return;
        var t = LastThrow(player);
        command.ReplyToCommand(t is null
            ? "[CSU] Kayıtlı atış yok."
            : $"[CSU] {t.Kind} | pos {t.PlayerPosition} | ang {t.PlayerAngles} | v0 {t.GrenadeVelocity}");
    }
}
