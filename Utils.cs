using System.Diagnostics;

namespace jrnl;

public static class Utils
{
    public static string EnsureJournalFile(DateTime date)
    {
        var dateInfo = new DateInfo(date);

        Directory.CreateDirectory($"{dateInfo.Year}/{dateInfo.Month}");

        var filePath = $"{dateInfo.Year}/{dateInfo.Month}/{dateInfo.Year}-{dateInfo.Month}-{dateInfo.Day}.md";

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, dateInfo.Header);
            Log($"Created new journal file: {filePath}");
        }

        return filePath;
    }

    public static void LaunchEditor(string filePath)
    {
        var editorPath = Environment.GetEnvironmentVariable("EDITOR");
        if (string.IsNullOrWhiteSpace(editorPath))
        {
            Err("Jrnl requires the EDITOR environment variable to be set to the path of the text editor you would like to use");
        }

        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = editorPath,
            Arguments = filePath,
            UseShellExecute = false
        });

        process?.WaitForExit();
    }

    public static void Err(string msg)
    {
        Log($"!!ERROR!! : {msg}");
        Environment.Exit(1);
    }

    public static void Log(string msg) => Console.WriteLine(msg);
}