namespace Task5
{
        class Program
        {
            static void Main(string[] args)
            {

                Console.Write("Enter a number N: ");
                int N = Convert.ToInt32(Console.ReadLine());
                int sum = 0;

                for (int i = 1; i <= N; i++)
                {
                    sum += i;
                }
                Console.WriteLine($"Sum from 1 to {N} is: {sum}");
                Console.WriteLine("\n");

            Console.WriteLine("Numbers from 1 to 20 (skip multiples of 4, stop at 15):");
            int num = 1;

                while (num <= 20)
                {
               
                    if (num == 15)
                    {
                        break; 
                    }

                    if (num % 4 == 0)
                    {
                        num++;
                        continue;
                    }

                    Console.Write(num + " ");
                    num++;
                }
                 Console.WriteLine("\n");

            int[] numbers = { 2, 5, 8, 10, 3, 7 };
                int arraySum = 0;

                foreach (int number in numbers)
                {
                    arraySum += number;
                }
            Console.WriteLine($"Array elements: {string.Join(", ",numbers)}");
            Console.WriteLine($"Sum of array elements: {arraySum}");
            }
        }
    }

