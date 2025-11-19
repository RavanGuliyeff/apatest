using APA201.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APA201.Services
{
    public class MovieManager
    {
        private readonly string _filePath;

        public MovieManager()
        {
            // Burada JSON faylının tam yolunu veririk:
            _filePath = Path.Combine("C:\\Users\\Ravan Guliyev\\Desktop\\APA201_Tasks\\Qedir\\Mini-Layihe\\APA201\\APA201\\Data\\", "movie.json"); //json fayli birden cox movie saxlayir ona gore de adi cemde olmalidir


            // Əgər qovluq və fayl yoxdursa, onları yaradacağıq:
            var dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]"); // boş JSON array
            }
        }

        private List<Movie> LoadMovies()
        {
            var json = File.ReadAllText(_filePath);
            var movies = JsonConvert.DeserializeObject<List<Movie>>(json);
            return movies ?? new List<Movie>();
        }

        private void SaveMovies(List<Movie> movies)
        {
            var json = JsonConvert.SerializeObject(movies, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }

        public void AddMovie(Movie movie)
        {
            var movies = LoadMovies();
            movies.Add(movie);
            SaveMovies(movies);
            Console.WriteLine($"Film elave edildi: {movie.Title}");
        }

        public void ShowAllMovies()
        {
            var movies = LoadMovies();
            if (movies.Count == 0)
            {
                Console.WriteLine("Helelik film yoxdur.");
                return;
            }

            Console.WriteLine("\nBütün filmler:");
            foreach (var movie in movies)
            {
                movie.DisplayInfo();
            }
        }

        public void RemoveMovie(string title)
        {
            var movies = LoadMovies();
            var movieToRemove = movies.FirstOrDefault(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (movieToRemove != null)
            {
                movies.Remove(movieToRemove);
                SaveMovies(movies);
                Console.WriteLine($"Film silindi: {title}");
            }
            else
            {
                Console.WriteLine("Film tapilmadi.");
            }
        }

        public void MarkAsWatched(string title)
        {
            var movies = LoadMovies();
            var movie = movies.FirstOrDefault(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (movie != null)
            {
                movie.MarkAsWatched();
                SaveMovies(movies);
                Console.WriteLine($"Film izlenilib kimi işarelendi: {title}");
            }
            else
            {
                Console.WriteLine("Film tapilmadi.");
            }
        }

        public void MarkAsUnwatched(string title)
        {
            var movies = LoadMovies();
            var movie = movies.FirstOrDefault(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (movie != null)
            {
                movie.MarkAsUnwatched();
                SaveMovies(movies);
                Console.WriteLine($"Film izlenilmeyib kimi işarelendi: {title}");
            }
            else
            {
                Console.WriteLine("Film tapilmadi.");
            }
        }
    }
}
