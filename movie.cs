using System;

public class Movie
{
    public string Title;
    public string Genre;
    public bool IsWatched;

    public Movie(string title, string genre)
    {
        Title = title;
        Genre = genre;
        IsWatched = false;
    }

    public void MarkAsWatched()
    {
        IsWatched = true;
    }

    public void ShowInfo()
    {
        string status = IsWatched ? "[✅ Watched]" : "[❌ Not watched]";
        Console.WriteLine($"🎬 {Title} — {Genre} {status}");
    }
}