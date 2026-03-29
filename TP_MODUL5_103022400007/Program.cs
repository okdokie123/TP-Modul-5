using System;

namespace TP_Modul5_103022400007
{
    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah: {data}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string nim = "103022400007";
            DataGeneric<string> dataNIM = new DataGeneric<string>(nim);
            dataNIM.PrintData();
        }
    }
}