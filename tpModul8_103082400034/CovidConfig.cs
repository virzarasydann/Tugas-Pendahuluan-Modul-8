using System.IO;
using System.Text.Json;

namespace tpModul8_103082400034
{
    public class CovidConfig
    {
        public string satuan_suhu { get; set; }
        public int batas_hari_deman { get; set; }
        public string pesan_ditolak { get; set; }
        public string pesan_diterima { get; set; }

        private const string ConfigFile = "covid_config.json";

        
        public CovidConfig() { }

        
        public static CovidConfig LoadOrCreate()
        {
            if (!File.Exists(ConfigFile))
            {
               
                var defaultConfig = new CovidConfig
                {
                    satuan_suhu = "celcius",
                    batas_hari_deman = 14,
                    pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                    pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini"
                };
                defaultConfig.SaveToFile();
                return defaultConfig;
            }
            else
            {
                string json = File.ReadAllText(ConfigFile);
               
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var config = JsonSerializer.Deserialize<CovidConfig>(json, options);
                if (config == null)
                {
                    
                    return LoadOrCreate(); 
                 
                }
                return config;
            }
        }

        public void SaveToFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(ConfigFile, json);
        }

        public void UbahSatuan()
        {
            if (satuan_suhu?.ToLower() == "celcius")
                satuan_suhu = "fahrenheit";
            else
                satuan_suhu = "celcius";
            SaveToFile();
        }
    }
}