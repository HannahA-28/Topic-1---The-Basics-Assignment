namespace Topic_1___The_Basics_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string firstName = "Hannah";
            Console.WriteLine(firstName);
            string favMovie = "The Matrix";
            Console.WriteLine(favMovie);
            //Console.WriteLine("hello, i am " + firstName.ToLower() + ", and my favourite movie is " + favMovie.ToLower());

            Console.WriteLine("hello, i am " + firstName.ToLower() + ", and my favourite movie is " + favMovie.ToUpper());
            Console.WriteLine(favMovie.Contains("The"));

            favMovie = favMovie.Replace("A", "@");
            Console.WriteLine("hello, i am " + firstName.ToLower() + ", and my favourite movie is " + favMovie.ToUpper());

        }
    }
}
