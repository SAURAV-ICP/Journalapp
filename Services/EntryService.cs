using JournalApp.Models;

namespace JournalApp.Services;

public class EntryService
{
    private DailyEntry? _todayEntry;

    public DailyEntry? GetToday()
    {
        if (_todayEntry == null || _todayEntry.Date != DateTime.Today)
            return null;

        return _todayEntry;
    }

    public void Save(DailyEntry entry)
    {
        entry.Date = DateTime.Today;
        entry.UpdatedAt = DateTime.Now;

        if (_todayEntry == null)
        {
            entry.CreatedAt = DateTime.Now;
        }
        else
        {
            entry.CreatedAt = _todayEntry.CreatedAt;
        }

        _todayEntry = entry;
    }

    public void Delete()
    {
        _todayEntry = null;
    }
}
