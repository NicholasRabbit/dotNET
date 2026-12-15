namespace I_While_Iteration;

public class WhileIterationTest
{
    static void Main(string[] args)
    {
        bool displayMenu = true;
        while (displayMenu)
        {
            displayMenu = MainMenu();
        }

    }


    // "while" iteration 
    public static bool MainMenu()
    {
        Console.WriteLine("Let's play.");
        Console.WriteLine("1) Print Numbers");
        Console.WriteLine("2) Guessing Game");
        Console.WriteLine("3) Exit");
        Console.Write("Choose an option: ");

        string result = Console.ReadLine();
        /*
         * Note that in C#, "==" compares contents of two strings, which is different with that in Java.
         */
        if ("1" == result)
        {
            // Clear the screen.
            Console.Clear();
            Console.Write("Please enter a number: ");
            int num = int.Parse(Console.ReadLine());
            int i = 0;
            while (i <= num)
            {
                Console.Write("{0}", i);
                Console.Write("-");
                i++;
            }
            Console.WriteLine();

        }
        // "do while"
        else if ("2".Equals(result))
        {
            Console.WriteLine("Guessing game");
            bool correct = false;
            int count = 0;
            do
            {
                Console.Write("Pick a number from 1 to 10: ");
                int i = int.Parse(Console.ReadLine());
                correct = i == 3;
                if (i == 3)
                    correct = true;
                else
                    Console.WriteLine("Wrong");

                count++;

            } while (!correct);

            Console.WriteLine("Correct! It took {0} guesses.", count);

        }
        else if ("3" == result)
        {
            return false;
        }
        else
        {
            Console.WriteLine("Invalid option");
        }

        return true;

    }

}
