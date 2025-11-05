namespace W2_Q4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] favoriteNumbers = { 7, 3, 9, 1, 5 };

            Console.WriteLine("Original array:");
            PrintArray(favoriteNumbers);

            Array.Sort(favoriteNumbers);
            Console.WriteLine("\nAfter sorting:");
            PrintArray(favoriteNumbers);

            Array.Reverse(favoriteNumbers);
            Console.WriteLine("\nAfter reversing:");
            PrintArray(favoriteNumbers);

            int numberToFind = 7;
            int position = Array.IndexOf(favoriteNumbers, numberToFind);
            Console.WriteLine($"\nPosition of number {numberToFind}: {position}");
        }
        static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"Element [{i}]: {arr[i]}");
            }
        }
    }
}

