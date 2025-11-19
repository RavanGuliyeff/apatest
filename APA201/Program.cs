
using APA201.Models;
using APA201.Services;

namespace APA201
{
    class Program
    {
        public static void Main(string[] args)
        {
            MovieManager movieManager = new MovieManager();

            while (true)
            {
                Console.WriteLine("\n1 - Film elave et");
                Console.WriteLine("2 - Bütün filmleri goster");
                Console.WriteLine("3 - Film sil");
                Console.WriteLine("4 - Film izlenilib kimi işarele");
                Console.WriteLine("5 - Film izlenilmeyib kimi işarele");
                Console.WriteLine("6 - Çixiş");
                Console.Write("Seçiminizi edin: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Filmin adini daxil edin: ");
                        string title = Console.ReadLine();

                        Console.Write("Filmin ilini daxil edin: ");
                        bool yearParsed = int.TryParse(Console.ReadLine(), out int year);
                        if (!yearParsed || year < 0)
                        {
                            Console.WriteLine("Zehmet olmasa duzgun il daxil edin.");
                            break;
                        }

                        Console.WriteLine("Filmin janrene daxil edin (Action, Comedy, Drama, Horror, SciFi, Romance, Documentary):");
                        string genreInput = Console.ReadLine();

                        bool genreParsed = Enum.TryParse<Genre>(genreInput, true, out Genre genre);
                        if (!genreParsed)
                        {
                            Console.WriteLine("Zehmet olmasa duzgun janr daxil edin.");
                            break;
                        }

                        var newMovie = new Movie( title, year, genre);
                        movieManager.AddMovie(newMovie);
                        break;

                    case "2":
                        movieManager.ShowAllMovies();
                        break;

                    case "3":
                        Console.Write("Silinecek filmin adini daxil edin: ");
                        string removeTitle = Console.ReadLine();
                        movieManager.RemoveMovie(removeTitle);
                        break;

                    case "4":
                        Console.Write("İzlenilib kimi işarelenecek filmin adini daxil edin: ");
                        string watchedTitle = Console.ReadLine();
                        movieManager.MarkAsWatched(watchedTitle);
                        break;

                    case "5":
                        Console.Write("İzlenilmeyib kimi işarelenecek filmin adini daxil edin: ");
                        string unwatchedTitle = Console.ReadLine();
                        movieManager.MarkAsUnwatched(unwatchedTitle);
                        break;

                    case "6":
                        return;

                    default:
                        Console.WriteLine("Yanliş seçim etdiniz, yenidən cehd edin.");
                        break;
                }
            }
        }
    }   
}




//readlinelar ucun yoxlanis da yazilmalidir amma taskda yoxdu

//yo yo aradabir ozun de yazmisan











































































//cox maraqlidi niye bu qeder bosluq var