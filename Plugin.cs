using BepInEx;

namespace Fintan_Mod;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private static Plugin instance;

    private void Awake()
    {
        instance = this;
        Log("Loading modding template");

        new LoadPlayers.Properties().Init();
        new Body().Init();
    }

    public static void Log(object data)
    {
        instance.Logger.LogInfo(data);
    }
}
