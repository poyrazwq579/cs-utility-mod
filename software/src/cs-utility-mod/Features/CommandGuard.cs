using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Commands;

namespace CsUtilityMod.Features;

internal static class CommandGuard
{
    /// <summary>Konsol (player == null) her zaman geçer; oyuncu için config izni kontrol edilir.</summary>
    public static bool Allowed(CsUtilityModPlugin plugin, CCSPlayerController? player, CommandInfo command)
    {
        if (player is null) return true;
        var perm = plugin.Config.RequiredPermission;
        if (string.IsNullOrWhiteSpace(perm) || AdminManager.PlayerHasPermissions(player, perm)) return true;
        command.ReplyToCommand($"[CSU] Bu komut için {perm} izni gerekiyor.");
        return false;
    }

    /// <summary>Oyun içindeki, canlı oyuncunun pawn'ını döndürür.</summary>
    public static CCSPlayerPawn? AlivePawn(CCSPlayerController? player)
    {
        if (player is null || !player.IsValid) return null;
        var pawn = player.PlayerPawn.Value;
        return pawn is { IsValid: true, LifeState: (byte)LifeState_t.LIFE_ALIVE } ? pawn : null;
    }
}
