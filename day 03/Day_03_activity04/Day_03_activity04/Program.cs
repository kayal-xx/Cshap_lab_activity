namespace Day_03_activity04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a positive number ?");
            int num = Convert.ToInt32(Console.ReadLine());

            int total = 0;


            for (int i = 1; i < num; i++)
            {
                total = total + i;
            }
            Console.WriteLine($"the sum of 1to {num} is {total}");
        }
    }
}
