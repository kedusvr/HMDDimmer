using BeatSaberMarkupLanguage.GameplaySetup;
using BeatSaberMarkupLanguage.Util;
using IPA;
using IPA.Config.Stores;
using IPALogger = IPA.Logging.Logger;

namespace HMDDimmer
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        internal static IPALogger Log;
        private Dimmer dimmer;

        [Init]
        public Plugin(IPALogger logger, IPA.Config.Config config)
        {
            Log = logger;
            PluginConfig.Instance = config.Generated<PluginConfig>();
        }

        [OnStart]
        public void OnStart()
        {
            dimmer = new Dimmer();
            dimmer.Enable();
            MainMenuAwaiter.MainMenuInitializing += AddUI;
        }

        private void AddUI() =>
            GameplaySetup.Instance.AddTab("HMD Brightness", "HMDDimmer.Settings.bsml", new SettingsView());

        [OnExit]
        public void OnExit()
        {
            MainMenuAwaiter.MainMenuInitializing -= AddUI;
            dimmer?.Disable();
        }
    }
}
