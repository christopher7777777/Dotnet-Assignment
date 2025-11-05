namespace W2_Q2
{
    class Circle
    {
        public const double PI = 3.14;

        public static double CalculateArea(double radius)
        {
            return PI * radius * radius;
        }
        public static double CalculatePerimeter(double radius)
        {
            return 2 * PI * radius;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("PI value: " + Circle.PI);

            double radius = 5.0;
            double area = Circle.CalculateArea(radius);
            double perimeter = Circle.CalculatePerimeter(radius);

            Console.WriteLine($"Circle with radius {radius}:");
            Console.WriteLine($"Area: {area}");
            Console.WriteLine($"Perimeter: {perimeter}");
        }
    }
}
