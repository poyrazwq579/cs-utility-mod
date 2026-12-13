using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using CsUtilityMod.Features;

namespace CsUtilityMod;

[MinimumApiVersion(80)]
public sealed class CsUtilityModPlugin : BasePlugin, IPluginConfig<PluginConfig>
{
    public override string ModuleName => "CS Utility Mod";
    public override string ModuleVersion => "0.1.0";
    public override string ModuleAuthor => "poyrazwq579, kalkanozgur";
    public override string ModuleDescription => "Grenade practice, lineup library and practice server tools";

    public PluginConfig Config { get; set; } = new();

    internal PracticeTools Practice { get; private set; } = null!;
    internal GrenadeTracker Grenades { get; private set; } = null!;
    internal LineupLibrary Lineups { get; private set; } = null!;

    public void OnConfigParsed(PluginConfig config) => Config = config;

    public override void Load(bool hotReload)
    {
        Practice = new PracticeTools(this);
        Grenades = new GrenadeTracker(this);
        Lineups = new LineupLibrary(this);

        Practice.Register();
        Grenades.Register();
        Lineups.Register(hotReload);
    }
}
