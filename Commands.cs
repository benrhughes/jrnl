namespace jrnl;

using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Threading.Tasks.Dataflow;
using static jrnl.Utils;

public class Commands
{
    /// <summary>
    /// Create a journal entry for today
    /// </summary>
    public void Today()
    {
        LaunchEditor(EnsureJournalFile(DateTime.Now));
    }

    /// <summary>
    /// Create a journal entry for yesterday
    /// </summary>
    public void Yesterday()
    {
        LaunchEditor(EnsureJournalFile(DateTime.Now.AddDays(-1)));
    }

    /// <summary>
    /// Create a journal entry for a specific date (use `jrnl for --date 2026-10-18`)
    /// </summary>
    /// <param name="date"></param>
    public void For(string date)
    {
        if (!DateTime.TryParse(date, out var parsedDate))
        {
            Err("Invalid date format. Try yyyy-MM-dd");
        }

        LaunchEditor(EnsureJournalFile(parsedDate));
    }

    /// <summary>
    /// Show all the journal entries for the current date from previous years
    /// </summary>
    public void OnThisDay(DateTime? date = null)
    {
        date ??= DateTime.Now;
        DateInfo dateInfo = new(date.Value);

        string[] files = [
            ..Directory.EnumerateFiles( Directory.GetCurrentDirectory(), $"*-{dateInfo.Month}-{dateInfo.Day}.md", SearchOption.AllDirectories)
            .Where(x => !Path.GetFileNameWithoutExtension(x).Equals($"{dateInfo.Year}-{dateInfo.Month}-{dateInfo.Day}")) // exclude today's entry
            .Order()];

        if (files.Length == 0)
        {
            Log($"No previous entries for {dateInfo.Day}/{dateInfo.Month} were found");
            Environment.Exit(0);
        }

        var tmpFile = $"{Path.GetTempFileName()}.md";

        using (var outputStream = File.Create(tmpFile))
        {
            foreach (var file in files)
            {
                using var inputStream = File.OpenRead(file);
                inputStream.CopyTo(outputStream);

                outputStream.Write("\n\n"u8);
            }
        }

        LaunchEditor(tmpFile);

        File.Delete(tmpFile);
    }

    /// <summary>
    /// Finds all journal files that do not have a date heading and adds it, based on the filename.
    /// </summary>
    public void FixHeaders()
    {
        string[] files = [
            .. Directory.EnumerateFiles(Directory.GetCurrentDirectory(), $"????-??-??.md", SearchOption.AllDirectories)
            .Order()];

        foreach (var file in files)
        {
            var date = ParseFileDate(file);
            if(date is null)
            {
                continue;
            }

            DateInfo dateInfo = new(date.Value);

            var contents = File.ReadAllLines(file).ToList();

            while(contents.FirstOrDefault()?.Length == 0
                || contents.FirstOrDefault()?.StartsWith("# ") == true)
            {
                contents.RemoveAt(0);
            }

            if (contents.Count() == 0)
            {
                continue;
            }

            if (contents.FirstOrDefault() != dateInfo.Header)
            {
                Log($"Adding header to {file}");
                string[] output = [dateInfo.Header, string.Empty, .. contents];
                File.WriteAllLines(file, output);
            }
        }
    }

    /// <summary>
    /// Copies files to a new directory, structuring and naming them based on the date parsed from their filename.
    /// </summary>
    public void FixFileNames(string? outputDir = null)
    {
        outputDir ??= "fixed-names";

        string[] modernFiles = [
            .. Directory.EnumerateFiles(Directory.GetCurrentDirectory(), $"????-??-??.md", SearchOption.AllDirectories)];

        foreach(var file in modernFiles)
        {
            DateInfo dateInfo = new(ParseFileDate(file)!.Value);
            Directory.CreateDirectory($"{outputDir}/{dateInfo.DirectoryPath}");
            File.Copy(file, $"{outputDir}/{dateInfo.FilePath}");
        }

        string[] legacyFiles = [
            .. Directory.EnumerateFiles(Directory.GetCurrentDirectory(), $"????????.md", SearchOption.AllDirectories),
            .. Directory.EnumerateFiles(Directory.GetCurrentDirectory(), $"????????-*.md", SearchOption.AllDirectories)
        ];

        var legacyFilesByDate = legacyFiles.Select(x => (Date: ParseLegacyFileDate(x), File: x))
            .ToLookup(x => x.Date);

        foreach (var grp in legacyFilesByDate)
        {
            if(grp.Key is null)
            {
                Log($"{grp.First().File} could not be parsed to a date");
                continue;
            }

            DateInfo dateInfo = new(grp.Key.Value);

            Directory.CreateDirectory($"{outputDir}/{dateInfo.DirectoryPath}");
            var outputPath = $"{outputDir}/{dateInfo.FilePath}";

            if (grp.Count() == 1)
            {
                File.Copy(grp.First().File, outputPath);
            }
            else
            {
                string content = string.Empty;
                foreach (var part in grp)
                {
                    content += File.ReadAllText(part.File) + Environment.NewLine;
                }

                File.WriteAllText(outputPath, content);
                Log($"Combined multiple files into {Path.GetFileName(outputPath)}");
            }
        }

        Log($"Files copied with the correct name and directory structure to {outputDir}");
    }
}