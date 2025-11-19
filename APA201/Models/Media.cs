using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APA201.Models
{
    public abstract class Media
    {
        private string _title;
        private int _year;

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title boş ola bilmez.");
                _title = value;
            }
        }

        public int Year
        {
            get => _year;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Year menfi ola bilmez.");
                _year = value;
            }
        }

        public Media(string title, int year)
        {
            Title = title;
            Year = year;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Year: {Year}");
        }
    }
}
