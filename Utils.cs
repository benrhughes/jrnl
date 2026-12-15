using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;

namespace jrnl;

public static class Utils
{
    public static string EnsureJournalFile(DateTime date)
    {
        DateInfo dateInfo = new(date);

        if (!File.Exists(dateInfo.FilePath))
        {
            Directory.CreateDirectory($"{dateInfo.Year}/{dateInfo.Month}");
            File.WriteAllLines(dateInfo.FilePath, [dateInfo.Header, Environment.NewLine]);
            Log($"Created new journal file: {dateInfo.FilePath}");
        }

        return dateInfo.FilePath;
    }

    public static void LaunchEditor(string filePath)
    {
        var editorPath = Environment.GetEnvironmentVariable("EDITOR");
        if (string.IsNullOrWhiteSpace(editorPath))
        {
            Fatal("Jrnl requires the EDITOR environment variable to be set to the path of the text editor you would like to use.");
        }

        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = editorPath,
            Arguments = filePath,
            UseShellExecute = false
        });

        process?.WaitForExit();
    }

    public static void Fatal(string msg)
    {
        Console.Error.WriteLine($"ERROR: {msg}");
        Environment.Exit(1);
    }

    public static void Log(string msg) => Console.WriteLine(msg);

    public static DateTime? ParseFileDate(string file)
    {
        return ParseDateFromFileName(file, "yyyy-MM-dd");
    }

    public static DateTime? ParseLegacyFileDate(string file)
    {
        return ParseDateFromFileName(file, "yyyyMMdd");
    }

    private static DateTime? ParseDateFromFileName(string file, string dateFormat)
    {
        var fileName = Path.GetFileNameWithoutExtension(file);
        var dateString = fileName[..Math.Min(dateFormat.Length, fileName.Length)];
        return DateTime.TryParseExact(
                    dateString,
                    dateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date) ? date : null;

    }
}