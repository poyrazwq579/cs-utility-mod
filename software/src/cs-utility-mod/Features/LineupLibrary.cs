using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Menu;
using CounterStrikeSharp.API.Modules.Utils;
using CsUtilityMod.Storage;

namespace CsUtilityMod.Features;

/// <summary>F2 — harita bazlı lineup kütüphanesi.</summary>
internal sealed class LineupLibrary(CsUtilityModPlugin plugin)
{
    private LineupStore _store = null!;

    public void Register(bool hotReload)
    {
        _store = new LineupStore(Path.Combine(plugin.ModuleDirectory, "lineups"));

        plugin.RegisterListener<Listeners.OnMapStart>(map => _store.LoadAsync(map));
        if (hotReload) _store.LoadAsync(Server.MapName);

        plugin.AddCommand("css_lsave", "Lineup kaydet: !lsave <ad> [not]", OnSave);
        plugin.AddCommand("css_lineups", "Lineup menüsü", OnMenu);
        plugin.AddCommand("css_ldel", "Lineup sil: !ldel <ad>", OnDelete);
    }

    private void OnSave(CCSPlayerController? player, CommandInfo command)
    {
        if (!CommandGuard.Allowed(plugin, player, command)) return;
        var pawn = CommandGuard.AlivePawn(player);
        if (pawn?.AbsOrigin is null) return;

        if (command.ArgCount < 2)
        {
            command.ReplyToCommand("[CSU] Kullanım: !lsave <ad> [not]");
            return;
        }

        var name = command.GetArg(1);
        var note = command.ArgCount > 2 ? command.ArgString[name.Length..].Trim() : "";
        var kind = plugin.Grenades.LastThrow(player!)?.Kind ?? GrenadeKind.Unknown;

        var lineup = new Lineup(
            name, kind,
            Vec3.From(pawn.AbsOrigin), Vec3.From(pawn.EyeAngles),
            note, player!.PlayerName, DateTimeOffset.UtcNow);

        _store.Upsert(lineup);
        command.ReplyToCommand($"[CSU] '{name}' kaydedildi ({kind}, {Server.MapName}).");
    }

    private void OnMenu(CCSPlayerController? player, CommandInfo command)
    {
        if (player is null || !CommandGuard.Allowed(plugin, player, command)) return;

        var lineups = _store.Current;
        if (lineups.Count == 0)
        {
            command.ReplyToCommand($"[CSU] {Server.MapName} için kayıtlı lineup yok.");
            return;
        }

        var menu = new ChatMenu($"Lineup — {Server.MapName}");
        foreach (var l in lineups.Take(plugin.Config.MaxLineupsInMenu))
        {
            var captured = l;
            menu.AddMenuOption($"{l.Name} [{l.Kind}]", (p, _) => Teleport(p, captured));
        }
        MenuManager.OpenChatMenu(player, menu);
    }

    private void OnDelete(CCSPlayerController? player, CommandInfo command)
    {
        if (!CommandGuard.Allowed(plugin, player, command)) return;
        if (command.ArgCount < 2)
        {
            command.ReplyToCommand("[CSU] Kullanım: !ldel <ad>");
            return;
        }
        var name = command.GetArg(1);
        command.ReplyToCommand(_store.Remove(name) ? $"[CSU] '{name}' silindi." : $"[CSU] '{name}' bulunamadı.");
    }

    private static void Teleport(CCSPlayerController player, Lineup lineup)
    {
        var pawn = CommandGuard.AlivePawn(player);
        if (pawn is null) return;
        pawn.Teleport(lineup.Position.ToVector(), lineup.Angles.ToQAngle(), new Vector(0, 0, 0));
        if (lineup.Note.Length > 0) player.PrintToChat($"[CSU] {lineup.Name}: {lineup.Note}");
    }
}
