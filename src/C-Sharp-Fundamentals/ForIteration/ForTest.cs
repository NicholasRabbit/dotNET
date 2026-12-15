namespace ForIteration;

public class ForTest
{
    static void Main(string[] args)
    {
        // for loop
        for (int i = 0; i < 10; i++)
        {
            if (i == 5)
            {
                Console.WriteLine("{0} is found.", i);
                break;
            }

        }

        // foreach 
        int[] arr = new int[5];
        arr[0] = 1;
        arr[1] = 2;
        arr[2] = 3;
        arr[3] = 4;
        arr[4] = 5;
        // The foreach in C# is different from that in Java.
        // It is "for (int num : arr)" in the latter. 
        // Note that the "i" is an element in the arr, not an index.
        foreach (int i in arr)
        {
            // A bug: at the last loop, "i" is 5, therefore, arr[5] is out of the bound.
            Console.WriteLine("foreach: {0}", arr[i]);    
            // 
            Console.WriteLine("i is {0}", i);
        }
        

    }

    
}
