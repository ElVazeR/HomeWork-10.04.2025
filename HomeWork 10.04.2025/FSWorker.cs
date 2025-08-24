using System;
using System.IO;

namespace HM_
{
    public static class FSWorker
    {
        public static bool InitializeFile(string filename)
        {
            try
            {
                if (File.Exists(filename))
                    File.Delete(filename);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации файла: {ex.Message}");
                return false;
            }
        }

        public static bool AppendCategory(string filename, string categoryName, string content)
        {
            try
            {
                File.AppendAllText(filename, $"{categoryName}: {content}\n");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в файл: {ex.Message}");
                return false;
            }
        }
    }
}