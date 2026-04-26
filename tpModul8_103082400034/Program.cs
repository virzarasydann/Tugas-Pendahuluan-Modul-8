using System;

namespace tpModul8_103082400034
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            CovidConfig config = CovidConfig.LoadOrCreate();

            
            Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {config.satuan_suhu}: ");
            double suhu = double.Parse(Console.ReadLine());

           
            Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
            int hariDemam = int.Parse(Console.ReadLine());

            
            bool suhuValid = false;
            if (config.satuan_suhu == "celcius")
                suhuValid = (suhu >= 36.5 && suhu <= 37.5);
            else if (config.satuan_suhu == "fahrenheit")
                suhuValid = (suhu >= 97.7 && suhu <= 99.5);
            else
            {
                Console.WriteLine("Satuan tidak dikenal, gunakan default celcius.");
                suhuValid = (suhu >= 36.5 && suhu <= 37.5);
            }

           
            bool hariValid = (hariDemam < config.batas_hari_deman);

            
            if (suhuValid && hariValid)
                Console.WriteLine(config.pesan_diterima);
            else
                Console.WriteLine(config.pesan_ditolak);

         
            Console.WriteLine("\n--- Mengubah satuan ---");
            config.UbahSatuan();
            Console.WriteLine($"Satuan sekarang: {config.satuan_suhu}");
        }
    }
}