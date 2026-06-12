using Newtonsoft.Json;

namespace shopsim.Data
{
    internal class Config
    {
        public const string ConfigPath = "settings.conf";
        public static Dictionary<string, string> FactorySettings = new()
        {
            {LAST_SAVE, SaveManager.DefaultSavePath },
        };

        private const string LAST_SAVE = "last_save";
        private Dictionary<string, string> settings;
        private JsonSerializer serializer = new();

        private static Config instance = new();

        private Config()
        {
            if (File.Exists(ConfigPath))
            {
                LoadConfig();
            }
            else
            {
                settings = FactorySettings;
                WriteConfig();
            }
        }

        public static string GetLastSaveFile()
        {
            return instance.settings.GetValueOrDefault(LAST_SAVE, FactorySettings[LAST_SAVE]);
        }

        public static void SetLastSaveFile(string path)
        {
            instance.settings[LAST_SAVE] = path;
            instance.WriteConfig();
        }

        private void WriteConfig()
        {
            using (var sw = new StreamWriter(ConfigPath))
            using (var writer = new JsonTextWriter(sw))
            {
                serializer.Serialize(writer, settings);
            }
        }

        private void LoadConfig()
        {
            using (var sr = new StreamReader(ConfigPath))
            using (var reader = new JsonTextReader(sr))
            {
                settings = serializer.Deserialize<Dictionary<string, string>>(reader) ?? FactorySettings;
            }
        }
    }

}
