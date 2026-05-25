namespace Day3_Activity8_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <=5; i++)

            {
                for (int x = 1; x <=i; x++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }
    }
}
