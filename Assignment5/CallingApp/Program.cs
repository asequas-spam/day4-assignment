using System;
using Lib.NumericFunctions;
using Lib.StringFunctions;
using Lib.DateFunctions;

namespace CallingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Numeric basic functions
            Console.WriteLine("Add: " + NumericExtensions.Add(10, 20, 30));
            Console.WriteLine("Subtract: " + NumericExtensions.Subtract(100, 20, 10));
            Console.WriteLine("Multiply: " + NumericExtensions.Multiply(2, 3, 4));

            float a = 10f;
            Console.WriteLine("Divide: " + a.Divide(2f));

            Console.WriteLine("Max: " + NumericExtensions.FindMax(3, 7, 1, 9));
            Console.WriteLine("Min: " + NumericExtensions.FindMin(3, 7, 1, 9));

            Console.WriteLine("12 Even? " + 12.IsEven());
            Console.WriteLine("11 Odd? " + 11.IsOdd());
            Console.WriteLine("17 Prime? " + 17.IsPrime());

            // Range extension methods
            Console.WriteLine("\nEvens 1 to 20:");
            1.DisplayEvens(20);

            Console.WriteLine("Odds 1 to 20:");
            1.DisplayOdds(20);

            Console.WriteLine("Primes 1 to 50:");
            1.DisplayPrimes(50);

            Console.WriteLine("\nTable of 5:");
            5.DisplayTable();

            Console.WriteLine("\nTables (1 to 10) from 3 to 5:");
            3.DisplayTables1To10(5);

            Console.WriteLine("\nTables (5 to 8) from 2 to 3:");
            2.DisplayTablesRange(3, 5, 8);

            Console.WriteLine("\nReverse of 12345: " + 12345.ReverseNumber());

            // String Functions
            string s = "  Hello   World 123 !!  ";
            Console.WriteLine("\nCharCount: " + s.CharCount());
            Console.WriteLine("RemoveExtraSpaces: '" + s.RemoveExtraSpaces() + "'");
            Console.WriteLine("WordCount: " + s.WordCount());

            var analysis = s.Analyze();
            Console.WriteLine($"Vowels={analysis.vowels}, Consonants={analysis.consonants}, Digits={analysis.digits}, Special={analysis.special}");

            Console.WriteLine("Upper: " + s.ToUpperCase());
            Console.WriteLine("Proper: " + "hello world from csharp".ToProperCase());
            Console.WriteLine("ReverseSentence: " + s.ReverseSentence());

            Console.WriteLine("Palindrome 'MADAM'? " + "MADAM".IsPalindrome());
            Console.WriteLine("Search 'world'? " + s.ContainsSubstring("world"));
            Console.WriteLine("Occurrences of 'l': " + s.CountOccurrences("l"));

            // Date Functions
            DateTime dob = new DateTime(2000, 1, 1);
            Console.WriteLine("\nAge: " + dob.AgeInYears());

            DateTime d1 = DateTime.Today;
            DateTime d2 = DateTime.Today.AddDays(10);
            Console.WriteLine("DaysBetween: " + d1.DaysBetween(d2));
            Console.WriteLine("Today Weekend? " + DateTime.Today.IsWeekend());
        }
    }
}
