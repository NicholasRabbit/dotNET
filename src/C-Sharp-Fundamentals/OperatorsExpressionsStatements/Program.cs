namespace OperatorsExpressionsStatements;



public class Program
{
    static void Main(string[] args)
    {
        int x, y;
        x = 10;
        y = 20;

        int max1 = Max1(x, y);
        Console.WriteLine("The maximum number of {0} and {1} is {2}", x, y, max1);

        x = 3;
        y = -1;

        int max2 = Max(x, y);
        Console.WriteLine("The maximum number of {0} and {1} is {2}", x, y, max2);

    }


    /*
     * 1. Conditional control transfer.
     */
    private static int Max1(int x, int y)
    {
        if (x > y)
            return x;
        return y;
    }

    /*
     * 2. Conditional data transfer.
     */
    private static int Max(int x, int y)
    {
        return x > y ? x : y;
    }

}
