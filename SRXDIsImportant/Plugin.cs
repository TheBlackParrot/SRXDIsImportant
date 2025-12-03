using System.Diagnostics;
using BepInEx;
using BepInEx.Logging;

namespace SRXDIsImportant;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private static ManualLogSource? _logger;

    private void Awake()
    {
        _logger = Logger;
        Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.AboveNormal;
        
        _logger.LogInfo("Plugin loaded");
    }
}