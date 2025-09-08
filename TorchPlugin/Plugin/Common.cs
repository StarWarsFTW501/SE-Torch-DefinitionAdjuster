using System;
using System.IO;

namespace TorchPlugin
{
    public static class Common
    {
        public static ICommonPlugin Plugin { get; private set; }
        public static IPluginLogger Logger { get; private set; }
        public static IPluginConfig Config { get; private set; }

        public static string GameVersion;
        public static string DataDir;

        public static void SetPlugin(ICommonPlugin plugin, string gameVersion, string storageDir)
        {
            Plugin = plugin;
            Logger = plugin.Log;
            Config = plugin.Config;

            GameVersion = gameVersion;
            DataDir = Path.Combine(storageDir, "SeTorchInvestigator");
        }
    }
}