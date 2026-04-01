// See https://aka.ms/new-console-template for more information

using System;

namespace Modul5_103022400115
{
    class PemrosesData
    {
        public T DapatkanNilaiTerbesar<T>(T nilai1, T nilai2, T nilai3)
        {
            dynamic temp1 = (dynamic)nilai1;
            dynamic temp2 = (dynamic)nilai2;
            dynamic temp3 = (dynamic)nilai3;

            dynamic nilaiTerbesar = temp1;

            if (temp2 > nilaiTerbesar)
            {
                nilaiTerbesar = temp2;
            }
            if (temp3 > nilaiTerbesar)
            {
                nilaiTerbesar = temp3;
            }

            return nilaiTerbesar;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            PemrosesData data = new PemrosesData();
            double terbesar = data.DapatkanNilaiTerbesar(10.0, 30.0, 22.0);

            Console.WriteLine(terbesar);
        }
    }
}