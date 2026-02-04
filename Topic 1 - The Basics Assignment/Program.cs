namespace Topic_1___The_Basics_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Part 1");
            string firstName = "Hannah";
            Console.WriteLine(firstName);
            string favMovie = "The Matrix";
            Console.WriteLine(favMovie);
            Console.WriteLine("hello, i am " + firstName.ToLower() + ", and my favourite movie is " + favMovie.ToLower());

            Console.WriteLine("hello, i am " + firstName.ToLower() + ", and my favourite movie is " + favMovie.ToUpper());
            Console.WriteLine(favMovie.Contains("The"));

            favMovie = favMovie.Replace("a", "@");
            favMovie = favMovie.Replace("e", "3");
            Console.WriteLine("hello, i am " + firstName.ToLower() + ", and my favourite movie is " + favMovie.ToUpper());
            Console.WriteLine();

            Console.WriteLine("Part 2");
            string favQuote = "and if you never bleed, you're never gonna grow";
            Console.WriteLine("My favourite quote from a Taylor Swift song is: " + favQuote);
            favQuote = favQuote.Replace("a", "");
            favQuote = favQuote.Replace("e", "");
            favQuote = favQuote.Replace("i", "");
            favQuote = favQuote.Replace("o", "");
            favQuote = favQuote.Replace("u", "");
            favQuote = favQuote.Replace("y", "");
            Console.WriteLine("Here it is with no vowels: " + favQuote);
            Console.WriteLine();

            Console.WriteLine("Part 3");
            Console.WriteLine("                ____||____");
            Console.WriteLine("               ///////////\\");
            Console.WriteLine("  __      __  ///////////  \\");
            Console.WriteLine("o'')}____/ /  |    _    |  |");
            Console.WriteLine(" `_/      )   |[] | | []|[]|");
            Console.WriteLine(" (_(_/-(_/    |   | |   |  |");
        }
    }
}
