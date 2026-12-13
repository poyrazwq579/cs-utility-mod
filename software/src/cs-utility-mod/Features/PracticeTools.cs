using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;

namespace CsUtilityMod.Features;

/// <summary>F3 — antrenman sunucu araçları.</summary>
internal sealed class PracticeTools(CsUtilityModPlugin plugin)
{
    public bool Active { get; private set; }

    public void Register()
    {
        plugin.AddCommand("css_prac", "Pratik modu: !prac [on|off]", OnPrac);
        plugin.AddCommand("css_noclip", "noclip aç/kapat (pratik modunda)", OnNoclip);
        plugin.AddCommand("css_bot", "Bot ekle: !bot [t|ct]", OnBot);
        plugin.AddCommand("css_botplace", "Nişan alınan noktaya bot koy", OnBotPlace);
        plugin.AddCommand("css_kickbots", "Tüm botları at", OnKickBots);
    }

    private void OnPrac(CCSPlayerController? player, CommandInfo command)
    {
        if (!CommandGuard.Allowed(plugin, player, command)) return;

        var arg = command.ArgCount > 1 ? command.GetArg(1).ToLowerInvariant() : "";
        var enable = arg switch { "on" => true, "off" => false, _ => !Active };

        var list = enable ? plugin.Config.PracticeOnCommands : plugin.Config.PracticeOffCommands;
        foreach (var cmd in list) Server.ExecuteCommand(cmd);

        Active = enable;
        Server.PrintToChatAll($"[CSU] Pratik modu {(enable ? "AÇIK" : "KAPALI")}");
    }

    private void OnNoclip(CCSPlayerController? player, CommandInfo command)
    {
        if (!RequirePractice(player, command)) return;
        if (CommandGuard.AlivePawn(player) is null) return;
        // sv_cheats 1 iken motorun kendi noclip komutu; schema yazımına gerek yok.
        player!.ExecuteClientCommandFromServer("noclip");
    }

    private void OnBot(CCSPlayerController? player, CommandInfo command)
    {
        if (!RequirePractice(player, command)) return;
        var team = command.ArgCount > 1 ? command.GetArg(1).ToLowerInvariant() : "t";
        Server.ExecuteCommand(team == "ct" ? "bot_add_ct" : "bot_add_t");
    }

    private void OnBotPlace(CCSPlayerController? player, CommandInfo command)
    {
        if (!RequirePractice(player, command)) return;
        if (CommandGuard.AlivePawn(player) is null) return;
        player!.ExecuteClientCommandFromServer("bot_place");
    }

    private void OnKickBots(CCSPlayerController? player, CommandInfo command)
    {
        if (!RequirePractice(player, command)) return;
        Server.ExecuteCommand("bot_kick");
    }

    private bool RequirePractice(CCSPlayerController? player, CommandInfo command)
    {
        if (!CommandGuard.Allowed(plugin, player, command)) return false;
        if (Active) return true;
        command.ReplyToCommand("[CSU] Önce !prac ile pratik modunu aç.");
        return false;
    }
}
