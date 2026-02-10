namespace Remove_the_substring
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string of letters:");
            string work = Console.ReadLine();
            string old = "";

            while (work != old)
            {
                old = work;
                work = work.Replace("AB", "");
                work = work.Replace("CD", "");
            }

            Console.WriteLine(work.Length);
        }
    }
}
