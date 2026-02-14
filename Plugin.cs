using Dalamud.Game.Command;
using Dalamud.Hooking;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace CleanerMap;

public sealed unsafe class Plugin : IDalamudPlugin
{
    public string Name => "CleanerMap";

    private const string CommandName = "/cleanermap";

    private readonly IDalamudPluginInterface pluginInterface;
    private readonly IGameInteropProvider gameInteropProvider;
    private readonly IPluginLog pluginLog;
    private readonly ICommandManager commandManager;

    private readonly Hook<AgentMap.Delegates.CreateMapMarkers>? createMapMarkersHook;
    private readonly Hook<AgentMap.Delegates.CreateMiniMapMarkers>? createMiniMapMarkersHook;

    private PluginConfiguration configuration;

    public Plugin(
        IDalamudPluginInterface pluginInterface,
        IGameInteropProvider gameInteropProvider,
        IPluginLog pluginLog,
        ICommandManager commandManager)
    {
        this.pluginInterface = pluginInterface;
        this.gameInteropProvider = gameInteropProvider;
        this.pluginLog = pluginLog;
        this.commandManager = commandManager;

        this.configuration = this.pluginInterface.GetPluginConfig() as PluginConfiguration ?? new PluginConfiguration();

        this.commandManager.AddHandler(CommandName, new CommandInfo(this.OnCommand)
        {
            HelpMessage = "Toggle sidequest map/minimap icon hiding. Usage: /cleanermap [on|off|toggle|status]"
        });

        this.createMapMarkersHook = this.gameInteropProvider.HookFromAddress<AgentMap.Delegates.CreateMapMarkers>(
            AgentMap.MemberFunctionPointers.CreateMapMarkers,
            this.CreateMapMarkersDetour);
        this.createMiniMapMarkersHook = this.gameInteropProvider.HookFromAddress<AgentMap.Delegates.CreateMiniMapMarkers>(
            AgentMap.MemberFunctionPointers.CreateMiniMapMarkers,
            this.CreateMiniMapMarkersDetour);

        this.createMapMarkersHook.Enable();
        this.createMiniMapMarkersHook.Enable();

        this.RefreshMarkers();

        this.pluginLog.Information("CleanerMap initialized. Sidequest hiding is {State}.", this.configuration.Enabled ? "ON" : "OFF");
    }

    public void Dispose()
    {
        this.commandManager.RemoveHandler(CommandName);
        this.createMapMarkersHook?.Dispose();
        this.createMiniMapMarkersHook?.Dispose();
    }

    private void CreateMapMarkersDetour(AgentMap* agentMap, bool reload)
    {
        this.createMapMarkersHook!.Original(agentMap, reload);

        try
        {
            MapMarkerFilter.Apply(agentMap, this.configuration.Enabled);
            agentMap->UpdateEventMapMarkers(&agentMap->EventMarkersPtrs);
        }
        catch (Exception ex)
        {
            this.pluginLog.Error(ex, "Failed to apply sidequest filter in CreateMapMarkers.");
        }

    }

    private void CreateMiniMapMarkersDetour(AgentMap* agentMap, bool reload)
    {
        this.createMiniMapMarkersHook!.Original(agentMap, reload);

        try
        {
            MapMarkerFilter.Apply(agentMap, this.configuration.Enabled);
            agentMap->UpdateEventMapMarkers(&agentMap->EventMarkersPtrs);
        }
        catch (Exception ex)
        {
            this.pluginLog.Error(ex, "Failed to apply sidequest filter in CreateMiniMapMarkers.");
        }

    }

    private void OnCommand(string command, string args)
    {
        var normalized = args.Trim().ToLowerInvariant();

        if (normalized is "" or "toggle")
        {
            this.configuration.Enabled = !this.configuration.Enabled;
        }
        else if (normalized == "status")
        {
            this.pluginLog.Information("CleanerMap sidequest hiding is {State}.", this.configuration.Enabled ? "ON" : "OFF");
            return;
        }
        else if (normalized == "on")
        {
            this.configuration.Enabled = true;
        }
        else if (normalized == "off")
        {
            this.configuration.Enabled = false;
        }
        else
        {
            this.pluginLog.Warning("Unknown argument '{Arg}'. Use: on, off, toggle, status.", normalized);
            return;
        }

        this.pluginInterface.SavePluginConfig(this.configuration);
        this.RefreshMarkers();
        this.pluginLog.Information("CleanerMap sidequest hiding is {State}.", this.configuration.Enabled ? "ON" : "OFF");
    }

    private void RefreshMarkers()
    {
        try
        {
            var agentMap = AgentMap.Instance();
            if (agentMap == null)
            {
                return;
            }

            agentMap->ResetMapMarkers();
            agentMap->ResetMiniMapMarkers();
            agentMap->CreateMapMarkers(false);
            agentMap->CreateMiniMapMarkers(false);
            MapMarkerFilter.Apply(agentMap, this.configuration.Enabled);
            agentMap->UpdateEventMapMarkers(&agentMap->EventMarkersPtrs);
        }
        catch (Exception ex)
        {
            this.pluginLog.Error(ex, "Failed to refresh map markers.");
        }
    }
}
