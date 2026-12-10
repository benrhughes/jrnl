namespace jrnl;

public class Commands
{
    /// <summary>
    /// Create a journal entry for today
    /// </summary>
    public void Today()
    {
        var path = Utils.EnsureJournalFile(DateTime.Now);
        Utils.LaunchEditor(path);
    }

    /// <summary>
    /// Create a journal entry for yesterday
    /// </summary>
    public void Yesterday()
    {
        var path = Utils.EnsureJournalFile(DateTime.Now.AddDays(-1));
        Utils.LaunchEditor(path);
    }

    /// <summary>
    /// Create a journal entry for a specific date (use `jrnl for --date 2026-10-18`)
    /// </summary>
    /// <param name="date"></param>
    public void For(string date)
    {
        if (!DateTime.TryParse(date, out var parsedDate))
        {
            Utils.Err("Invalid date format. Try yyyy-MM-dd");
        }

        var path = Utils.EnsureJournalFile(parsedDate);
        Utils.LaunchEditor(path);
    }

    /// <summary>
    /// Show all the journal entries for the current date from previous years
    /// </summary>
    public void OnThisDay(DateTime? date = null)
    {
        date ??= DateTime.Now;
        var dateInfo = new DateInfo(date.Value);

        string[] files = [
            ..Directory.EnumerateFiles( Directory.GetCurrentDirectory(), $"*-{dateInfo.Month}-{dateInfo.Day}.md", SearchOption.AllDirectories)
            .Order()];

        if (files.Length == 0)
        {
            Utils.Log($"No previous entries for {dateInfo.Day}/{dateInfo.Month} were found");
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

        Utils.LaunchEditor(tmpFile);

        File.Delete(tmpFile);
    }

    /// <summary>
    /// Finds all journal files that do not have a date heading and adds it, based on the filename.
    /// </summary>
    public void AddMissingHeaders()
    {
        string[] files = [
            .. Directory.EnumerateFiles(Directory.GetCurrentDirectory(), $"????-??-??.md", SearchOption.AllDirectories)
            .Order()];

        foreach (var file in files)
        {
            Utils.Log($"Reading {file}");

            var dateString = Path.GetFileNameWithoutExtension(file);
            if (!DateTime.TryParse(dateString, out var date))
            {
                continue;
            }
            
            var dateInfo = new DateInfo(date);

            var contents = File.ReadAllLines(file);

            if (contents.All(x => !x.Contains(dateInfo.Header.Trim())))
            {
                Utils.Log($"Adding header to {file}");
                File.WriteAllLines(file, [dateInfo.Header, .. contents]);
            }
        }
    }

}