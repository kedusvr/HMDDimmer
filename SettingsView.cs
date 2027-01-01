using BeatSaberMarkupLanguage.Attributes;

namespace HMDDimmer
{
    public class SettingsView
    {
        [UIValue("enabled")]
        public bool Enabled
        {
            get => PluginConfig.Instance.Enabled;
            set => PluginConfig.Instance.Enabled = value;
        }

        [UIValue("brightness")]
        public int Brightness
        {
            get => PluginConfig.Instance.Brightness;
            set => PluginConfig.Instance.Brightness = value;
        }
    }
}
