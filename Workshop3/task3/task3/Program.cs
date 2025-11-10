namespace task3
{
        class Program
        {
            static void Main(string[] args)
            {
                Console.Write("Please enter your age: ");
                int age = Convert.ToInt32(Console.ReadLine());

            if (age < 13)
                Console.WriteLine("Child");
            else if (age <= 19)
                Console.WriteLine("Teenager");
            else if (age > 20)
                    Console.WriteLine("Adult");
            }
        }
    }
