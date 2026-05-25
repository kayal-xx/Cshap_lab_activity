namespace Day_03_activity_05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int choice;

            do
            {
                Console.WriteLine("1. Say hellow!!");
                Console.WriteLine("2. Say good bye ");
                Console.WriteLine("3. exit ");

                Console.WriteLine("Enter your choice ?");
                choice =Convert.ToInt32 (Console.ReadLine());


                switch (choice)
                {
                    case 1:
                        {
                            Console.WriteLine("Hellow");
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine("Good Bye");
                            break;
                        }
                    case 3:
                        {
                            Console.WriteLine("Exit");
                            break;
                        }
                        default: Console.WriteLine(" Invalid choice");
                }

            }
            while (choice != 3);
        }
    }
}
