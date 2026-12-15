namespace D_If_Statement;
public class IfStatement
{
    static void Main(string[] args)
    {
        // WriteLine prints a new line after output.
        Console.WriteLine("Nick's Big Giveaway");

        // Console.Write prints without a new line.
        Console.Write("Please select a door: ");

        string input = Console.ReadLine();

        string message = "";
        if (input == "1")
        {
            message = "You win a car.";
        }
        else if (input == "2")
        {
            message = "You win a dog.";
        } else if (input == "3")
        {
            message = "You win a donkey";
        }
        else
        {
            message = "Yon don't win anything";
        }

        Console.WriteLine(message);


    }
}
