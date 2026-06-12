using shopsim.Models;
using Newtonsoft.Json;
using System.IO.Compression;
using System.Diagnostics;

namespace shopsim.Data 
{
    internal class SaveManager
    {
        public const string SaveDirectory = "./saves/";
        public const string DefaultSaveFile = "_autosave.dat";
        public static string DefaultSavePath = Path.Join(SaveDirectory, DefaultSaveFile);
        public static string LastSave = GetSaveGames().OrderByDescending(File.GetLastAccessTimeUtc).FirstOrDefault(DefaultSavePath);
        
        private static JsonSerializer _serializer = new();

        internal static string[] GetSaveGames(string dir = SaveDirectory)
        {
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                if (File.Exists(DefaultSaveFile))
                {
                    File.Move(DefaultSaveFile, DefaultSavePath);
                }
            }
            return Directory.GetFiles(SaveDirectory, "*.dat");
        }

        /// <summary>
        /// Save game to last loaded save file.
        /// </summary>
        internal static void Save()
        {
            SaveStateToFile(LastSave);
        }

        /// <summary>
        /// Save game to new file
        /// </summary>
        /// <param name="v">Save Name</param>
        internal static void SaveAs(string v)
        {
            LastSave = v;
            Save();
        }

        internal static void SaveStateToFile(string v)
        {
            using (var sw = new StreamWriter(v))
            using (var writer = new JsonTextWriter(sw))
            {
                _serializer.Serialize(writer, Game.State);
            }
        }

        internal static GameState? LoadStateFromFile(string v)
        {
            if (File.Exists(v))
            {
                using (var sr = new StreamReader(v))
                using (var reader = new JsonTextReader(sr))
                {
                    return _serializer.Deserialize<GameState>(reader);
                }
            }
            return null;
        }

        internal static string CreateSavesBackup()
        {
            if (!Directory.Exists(SaveDirectory))
                return "No Saves Directory";
            string outpath = @$".\{DateTime.Now:yyyyMMddHHmm}.zip";
            try
            {
                ZipFile.CreateFromDirectory(SaveDirectory, outpath);
                if(OperatingSystem.IsWindows())
                {
                    Process.Start("explorer", Directory.GetCurrentDirectory());
                }
                return $"Backed up to {outpath}";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}