namespace Day3_Activity6_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Random number : ");
            int num =Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i < 1000; i++)
            {
                if (i % num == 0)
                {
                    Console.WriteLine($"{i} is a multuple of {num}");
                    break;
                }

            }
        }
    }
}
