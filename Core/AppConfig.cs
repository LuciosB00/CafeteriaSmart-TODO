namespace CafeteriaSmart.Core
{
    public sealed class AppConfig
    {
        private static readonly Lazy<AppConfig> _inst = new(() => new AppConfig());
        public static AppConfig Instance => _inst.Value;

        private AppConfig() { }

        public bool HappyHour { get; set; }
        public decimal DescuentoGlobal { get; set; } // 0..1
    }
}
