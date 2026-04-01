// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;

namespace Modul5_103022400115
{
    class SimpleDataBase<T>
    {

        private List<T> storedData;
        private List<DateTime> inputDates;
        
        public SimpleDataBase() { 
            storedData = new List<T>();
            inputDates = new List<DateTime>();
        }

        public void AddNewData(T data)
        {
            storedData.Add(data);
            DateTime now = DateTime.Now;
            inputDates.Add(now);
        }

        public void PrintAllData()
        {
            for (int i = 0; i < storedData.Count; i++)
            {
                Console.WriteLine($"Data {i+1} berisi: {storedData[i]}, yang disimpan pada waktu UTC: {inputDates[i]}");

            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SimpleDataBase<int> data = new SimpleDataBase<int>();
            data.AddNewData(10);
            data.AddNewData(30);
            data.AddNewData(22);

            data.PrintAllData();
        }
    }
}