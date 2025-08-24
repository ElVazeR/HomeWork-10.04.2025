using System;
using System.IO;  // Добавлена эта директива

namespace HM_
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите строку для обработки:");
            string input = Console.ReadLine();
            string filename = "output.txt";

            if (!FSWorker.InitializeFile(filename))
                return;

            ProcessCategory(filename, input, FilterInput.FilterDigits, "1(цифры)");
            ProcessCategory(filename, input, FilterInput.FilterPunctuation, "2(знаки препинания)");
            ProcessCategory(filename, input, FilterInput.FilterRussian, "3(русские символы)");
            ProcessCategory(filename, input, FilterInput.FilterLatin, "4(латинские символы)");

            Console.WriteLine("\nРезультат сохранён в output.txt");
            Console.WriteLine(File.ReadAllText(filename));  // Теперь File доступен
        }

        static void ProcessCategory(string filename, string input,
            FilterInput.StringFilter filter, string categoryName)
        {
            string filteredContent = filter(input);
            FSWorker.AppendCategory(filename, categoryName, filteredContent);
        }
    }
}