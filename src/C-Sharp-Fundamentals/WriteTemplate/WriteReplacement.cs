namespace E_Formatted_Output_Statement;
public class WriteReplacement
{
    static void Main(string[] args)
    {
        /*
         * Formatted output statement in C#. 
         * The placeholder {0} is to be replaced by "message".
         * Do note that the indices start at 0.
         */ 
        string name_1 = "Tom";
        string name_2 = "Jerry";
        Console.Write("Hello {0}!\n", name_1);
        Console.Write("Hello {0} and {1}!\n", name_1, name_2);
    }
}
