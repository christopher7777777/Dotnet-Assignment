namespace Tak2
{
    internal class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;

            string res = (username == null) ? "Username is not available" : username;
            Console.WriteLine(res);

            Console.WriteLine(username ?? "Username is not available");

            username ??= "christopher";
            Console.WriteLine($"Updated username: {username}");

        }

        static void Main(string[] args)
        {
            NullOperations no = new NullOperations();
            no.PerformNullChecks();
        }
    }
}



