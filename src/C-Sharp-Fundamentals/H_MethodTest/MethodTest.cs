using System.Runtime.InteropServices.JavaScript;

namespace H_MethodTest;

public class MethodTest
{
    static void Main(string[] args)
    {
        Console.Write("Please input your first name: ");
        string givenName = Console.ReadLine();

        char[] givenNameChars = givenName.ToCharArray();
        ReverseChars(givenNameChars);

        Console.WriteLine(String.Concat(givenNameChars));

        Console.WriteLine("Now is ==> " + MethodTest.Now);

    }

    private static void ReverseChars(char[] arr)
    {
        int begin, end;
        for (begin = 0, end = arr.Length - 1; begin < end; begin++, end--)
        {
            char temp = arr[begin];
            arr[begin] = arr[end];
            arr[end] = temp;

        }
    }

    public static String Now()
    {
        return DateTime.Now.ToLongDateString();
    }
}
