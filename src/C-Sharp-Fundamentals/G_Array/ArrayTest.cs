namespace G_Array;
public class ArrayTest
{
    static void Main(string[] args)
    {
        // The declaration of an array is as same as that in Java. 
        int[] array1 = { 1, 2, 3, 4, 5 };
        ShowIntArray(array1);

        int[] array2 = new int[5];
        array2[0] = 1;

        int[] array3 = new int[] { 24, 45, 56, };
        array3[0] = 36;
        foreach (int num in array3)
        {
            Console.WriteLine("array3 ==> " + num);
        }

        string[] names = { "Tom", "Jerry", "Jack", "Lily" };
        for (int i = 0; i < names.Length; i++)
        {
            Console.WriteLine("The name is " + names[i]);
        }

        // To characters
        string phaseOne = "Borders shared with Canada will never be better!";
        char[] charArray = phaseOne.ToCharArray();
        foreach (char c in charArray)
        {
            Console.WriteLine("char ==> {0}", c);
        }

        // Reverse a char array.
        char[] charArr2 = { 'T', 'o', 'm' };
        // Do note that the Array.Reverse() reverses the input array itself and 
        // there is return value.
        Array.Reverse(charArr2);
        for (int i = 0; i < charArr2.Length; i++)
        {
            Console.Write(charArr2[i]);
        }

        Console.WriteLine();


        // I write a function to reverse a char array.
        char[] charArr3 = { 'J', 'a', 'm', 'e', 's' };
        ReverseArray(charArr3);
        foreach (char c in charArr3)
        {
            Console.Write(c);
        }

    }

    private static void ShowIntArray(int[] array1)
    {
        foreach (int num in array1)
        {
            Console.WriteLine("array1 ==> {0}", num);
        }
    }

    private static void ReverseArray(char[] array)
    {
        if (array == null || array.Length == 0)
            return;
        int begin, end;
        begin = 0;
        end = array.Length - 1;
        for (; begin < end;)
        {
            char temp = array[begin];
            array[begin] = array[end];
            array[end] = temp;
            begin++;
            end--;
        }


    }
}
