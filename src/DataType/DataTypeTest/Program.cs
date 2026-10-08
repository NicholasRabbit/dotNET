namespace DataTypeTest
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is your first name?");
            Console.Write("Type your fisrt name:");
            string firstName;
            firstName = Console.ReadLine();

            string lastName;
            Console.Write("Type your last name:");
            lastName = Console.ReadLine();
            Console.WriteLine("Hello " + firstName + " " + lastName);
            Console.ReadLine();
        }
    }
}
