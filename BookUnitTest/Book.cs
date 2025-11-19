using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookUnitTest
{
    public class Book
    {
        private string _name;
        private int _year;

        public string Name {
            get { return _name; }
            set 
            {
                if (String.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name må ikke være Null eller empty");
                
                if(value.Length < 2)
                    throw new ArgumentOutOfRangeException("Name skal være minst 2 karakter lang");
                
                _name = value; 
            } 
        }


        public int Year
        {
            get { return _year; }
            set 
            {
                if (value < 1100 || value > 2025)
                    throw new ArgumentOutOfRangeException("Year skal være mellem 1100 og 2025");

                _year = value;
            }
        }

        public Book(string name, int year)
        {
            Name = name;
            Year = year;
        }
    }
}
