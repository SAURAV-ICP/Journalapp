namespace JournalApp.Models;

public class DailyEntry
{
    public DateTime Date { get; set; } = DateTime.Today;

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string PrimaryMood { get; set; } = string.Empty;

    public string? SecondaryMoodOne { get; set; }

    public string? SecondaryMoodTwo { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
