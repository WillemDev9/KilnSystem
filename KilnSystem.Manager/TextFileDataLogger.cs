using KilnSystem.Core.Interfaces;
using KilnSystem.Core.Models;
using KilnSystem.Core.Enums;
using System.IO;

namespace KilnSystem.Manager;

public class TextFileDataLogger : IDataLogger
{
    private Dictionary<string, string> textFileDictionary = new();
    public readonly string _path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestFiles");
    public TextFileDataLogger()
    {
        Directory.CreateDirectory(_path);
    }

    public void StartSession(string serialNumber)
    {
        string fileName = $"{serialNumber}_{DateTime.Now:yyyyMMdd}.txt";
        textFileDictionary.Add(serialNumber, fileName);

        string heading = $"{serialNumber} - {DateTime.Now:yyyy-MM-dd}"; 

        File.AppendAllText(Path.Combine(_path, fileName), heading + Environment.NewLine + Environment.NewLine);
    }
    public void EndSession(string serialNumber)
    {
        textFileDictionary.Remove(serialNumber);
    }

    public void Log(KilnDataPoint data)
    {
        if(textFileDictionary.TryGetValue(data.SerialNumber, out string? fileName))
        {
            string timeStamp = data.TimeStamp.ToString("HH:mm:ss");
            string phase = data.Phase.ToString();
            string temp = data.TemperatureInC.ToString("F2");

            string dataEntry = $"{timeStamp} {phase} {temp}";

            File.AppendAllText(Path.Combine(_path, fileName), dataEntry + Environment.NewLine);
        }
        else
        {
            Console.WriteLine("Text file does not exist");
        }

    }

}