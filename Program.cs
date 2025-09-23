using System;
using System.Collections.Generic;

// Base Class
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

    // Virtual → bisa dioverride
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"🎵 {title} - {artist} ({genre}, {duration} detik)");
    }
}

// Child Class → Inheritance dari Song
class LocalSong : Song
{
    private string filePath;

    public LocalSong(string title, string artist, string genre, int duration, string filePath)
        : base(title, artist, genre, duration) // panggil constructor parent
    {
        this.filePath = filePath;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo(); // tetap tampilkan info dasar
        Console.WriteLine($"   📂 File Path: {filePath}");
    }
}

// Child Class → Inheritance dari Song
class OnlineSong : Song
{
    private string url;

    public OnlineSong(string title, string artist, string genre, int duration, string url)
        : base(title, artist, genre, duration)
    {
        this.url = url;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"   🌐 URL: {url}");
    }
}

// Playlist (Composition)
class Playlist
{
    private string name;
    private List<Song> songs;

    public Playlist(string name)
    {
        this.name = name;
        this.songs = new List<Song>();
    }

    public string Name { get => name; }

    // Overloading
    public void AddSong(Song song)
    {
        songs.Add(song);
        Console.WriteLine($"✅ Lagu \"{song.Title}\" ditambahkan ke playlist {name}.");
    }

    public void AddSong(string title, string artist, string genre, int duration)
    {
        Song newSong = new Song(title, artist, genre, duration);
        songs.Add(newSong);
        Console.WriteLine($"✅ Lagu \"{newSong.Title}\" ditambahkan ke playlist {name}.");
    }

    public void RemoveSong(string title)
    {
        Song songToRemove = songs.Find(s => s.Title == title);
        if (songToRemove != null)
        {
            songs.Remove(songToRemove);
            Console.WriteLine($"❌ Lagu \"{title}\" dihapus dari playlist {name}.");
        }
        else
        {
            Console.WriteLine($"⚠️ Lagu \"{title}\" tidak ditemukan di playlist {name}.");
        }
    }

    public void DisplaySongs()
    {
        Console.WriteLine($"\n📀 Playlist: {name}");
        if (songs.Count == 0)
        {
            Console.WriteLine("(kosong)");
        }
        else
        {
            foreach (var song in songs)
            {
                song.DisplayInfo(); // Polymorphism in action
            }
        }
    }
}

class Program
{
    static void Main()
    {
        // Object Song biasa
        Song song1 = new Song("Benefit of Lying", "Yot Club", "Indie", 180);
        Song song2 = new Song("The Adults Are Talking", "The Strokes", "Rock", 240);

        // Object LocalSong & OnlineSong (Inheritance + Overriding)
        LocalSong local = new LocalSong("Duniawi", "Rumahsakit", "Indie", 300, "C:/Music/Duniawi.mp3");
        OnlineSong online = new OnlineSong("Euphoria", "Late Night Drive Home", "Indie", 200, "https://spotify.com/euphoria");

        // Bikin Playlist
        Playlist myPlaylist = new Playlist("Indie Vibes");

        // Tambah lagu (Overloading + Object)
        myPlaylist.AddSong(song1);
        myPlaylist.AddSong(song2);
        myPlaylist.AddSong(local);
        myPlaylist.AddSong(online);

        // Tampilkan semua lagu (Polymorphism jalan di sini)
        myPlaylist.DisplaySongs();

        // Hapus lagu
        myPlaylist.RemoveSong("Euphoria");
        myPlaylist.DisplaySongs();
    }
}
