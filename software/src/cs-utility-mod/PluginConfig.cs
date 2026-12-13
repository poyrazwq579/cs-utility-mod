using CounterStrikeSharp.API.Core;

namespace CsUtilityMod;

/// <summary>
/// configs/plugins/CsUtilityMod/CsUtilityMod.json olarak CSS tarafından otomatik oluşturulur.
/// </summary>
public sealed class PluginConfig : BasePluginConfig
{
    /// <summary>Komutlar için gereken CSS admin izni (ör. "@css/cheats"). Boş = herkes.</summary>
    public string RequiredPermission { get; set; } = "";

    /// <summary>Lineup menüsünde gösterilecek en fazla kayıt.</summary>
    public int MaxLineupsInMenu { get; set; } = 50;

    /// <summary>!prac ile sırayla çalıştırılan sunucu komutları.</summary>
    public List<string> PracticeOnCommands { get; set; } =
    [
        "sv_cheats 1",
        "mp_limitteams 0",
        "mp_autoteambalance 0",
        "mp_freezetime 0",
        "mp_roundtime 60",
        "mp_roundtime_defuse 60",
        "mp_buy_anywhere 1",
        "mp_buytime 9999",
        "mp_maxmoney 65535",
        "mp_startmoney 65535",
        "mp_afterroundmoney 65535",
        "mp_respawn_on_death_ct 1",
        "mp_respawn_on_death_t 1",
        "sv_infinite_ammo 1",
        "ammo_grenade_limit_total 5",
        "sv_grenade_trajectory_prac_pipreview 1",
        "sv_grenade_trajectory_prac_trailtime 4",
        "bot_quota 0",
        "mp_warmup_end",
        "mp_restartgame 1",
    ];

    /// <summary>!prac off ile çalıştırılan komutlar.</summary>
    public List<string> PracticeOffCommands { get; set; } =
    [
        "sv_infinite_ammo 0",
        "sv_grenade_trajectory_prac_pipreview 0",
        "mp_respawn_on_death_ct 0",
        "mp_respawn_on_death_t 0",
        "mp_buy_anywhere 0",
        "sv_cheats 0",
        "mp_restartgame 1",
    ];
}
