using System;

class Song
{
    private string title;
    private string artist;
    private string genre;
    private int duration; // detik

    public Song(string title, string artist, string genre, int duration)
    {
        this.title = title;
        this.artist = artist;
        this.genre = genre;
        this.duration = duration;
    }

    public string Title { get => title; }
    public string Artist { get => artist; }
    public string Genre { get => genre; }
    public int Duration { get => duration; }

    public void DisplayInfo()
    {
        Console.WriteLine($"🎵 {title} - {artist} ({genre}, {duration} detik)");
    }
}

class Program
{
    static void Main()
    {
        Song song1 = new Song("Benefit of Lying", "Yot Club", "Indie", 180);
        Song song2 = new Song("The Adults Are Talking", "The Strokes", "Rock", 240);


        song1.DisplayInfo();
        song2.DisplayInfo();
    }
}
