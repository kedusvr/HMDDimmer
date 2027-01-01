namespace HMDDimmer
{
    public class PluginConfig
    {
        public static PluginConfig Instance { get; set; }
        public virtual bool Enabled { get; set; } = true;
        public virtual int Brightness { get; set; } = 60; // %
    }
}
