namespace W2_Q5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            DateTime birthDate = new DateTime(2000, 5, 15);

            DateTime currentDate = DateTime.Now;

            TimeSpan ageTimeSpan = currentDate - birthDate;
            int ageInYears = (int)(ageTimeSpan.Days / 365.25);

            DateTime birthDatePlus10 = birthDate.AddDays(10);

            Console.WriteLine($"My birthdate: {birthDate.ToShortDateString()}");
            Console.WriteLine($"Current date: {currentDate.ToShortDateString()}");
            Console.WriteLine($"My age: {ageInYears} years");
            Console.WriteLine($"Birthdate + 10 days: {birthDatePlus10.ToShortDateString()}");
        }
    }
}
