using KilnSystem.Core.Interfaces;
using KilnSystem.Core.Models;
using KilnSystem.Core.Enums;
using System.IO;

namespace KilnSystem.Manager;

public class TextFileDataLogger : IDataLogger
{
    public readonly string _path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestFiles");
    public TextFileDataLogger()
    {
        Directory.CreateDirectory(_path);
    }
    public void Log(KilnDataPoint data)
    {
        string fileName = $"{data.SerialNumber}_{DateTime.Now:yyyyMMdd_HHmm}.txt";

        File.AppendAllText(Path.Combine(_path, fileName), data.ToString() + Environment.NewLine);
    }
}