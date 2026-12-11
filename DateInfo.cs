namespace jrnl;

public class DateInfo(DateTime date)
{
    public string Year => $"{date:yyyy}";
    public string Day => $"{date:dd}";
    public string Month => $"{date:MM}";
    public string DayName => $"{date:dddd}";
    public string MonthName => $"{date:MMMM}";
    public string DirectoryPath => $"{Year}/{Month}";
    public string FilePath => $"{DirectoryPath}/{Year}-{Month}-{Day}.md";
    public string Header => $"# {DayName}, {Day} {MonthName} {Year}";
}