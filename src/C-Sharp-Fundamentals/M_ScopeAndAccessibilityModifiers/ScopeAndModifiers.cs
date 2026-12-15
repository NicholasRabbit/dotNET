namespace M_ScopeAndAccessibilityModifiers;

public class ScopeAndModifiers
{

    private static int n = 0;

    static void Main(string[] args)
    {

        string s = "";
        for (int i = 0; i < 10; i++)
        {
            s += i;
            n += i;
        }

        // "i" is in the for loop, therefore, can not be accessed from outside.
        // Console.WriteLine(i);
        Console.WriteLine(s);

        Console.WriteLine("n is {0}", n );

        new ScopeAndModifiers().doSome();


    }

    private void doSome()
    {
        Console.WriteLine("An instance me");
        doOther();
    }

    static void doOther()
    {
        Console.WriteLine("do other");
    }

}




