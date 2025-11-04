using System;
using System.IO;

namespace AttendanceSystem
{
    public static class DatabaseHelper
    {
        public static string ConnectionString
        {
            get
            {
                // Путь к папке с исполняемым файлом
                string exePath = AppDomain.CurrentDomain.BaseDirectory;

                // Полный путь к базе данных в папке bin\Debug
                string dbPath = Path.Combine(exePath, "DB.accdb");

                return $"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={dbPath}";
            }
        }
    }
}