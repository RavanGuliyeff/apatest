using APA201.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace APA201.Models
{
    public class Movie: Media, IPlayable
    {

        public Genre Genre { get; set; }
        public bool Watched { get; set; }

        //hec olmasa ai in commentini silerdin 
        // ✅ Bu constructor əsas hissədir — burada errorun səbəbi budur 
        public Movie(string title, int year, Genre genre, bool watched = false)
            : base(title, year)
        {
            Genre = genre;
            Watched = watched;
        }

        // ✅ Boş constructor JSON üçün lazımdır (Deserialize zamanı)
        public Movie() : base("Unknown", 0) { }

        public void MarkAsWatched()
        {
            Watched = true;
        }

        public void MarkAsUnwatched()
        {
            Watched = false;
        }

        public void Play()
        {
            Console.WriteLine($"Playing {Title}...");
        }

        public void Stop()
        {
            Console.WriteLine($"{Title} stopped.");
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($" {Title} ({Year}) | Genre: {Genre} | Watched: {Watched}");
        }
    }
}
