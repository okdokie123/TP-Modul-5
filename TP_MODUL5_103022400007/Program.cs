using System;

namespace TP_Modul5_103022400007
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T nama)
        {
            Console.WriteLine($"Halo user {nama}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();
            string namaPanggilan = "Lan";
            halo.SapaUser<string>(namaPanggilan);
        }
    }
}