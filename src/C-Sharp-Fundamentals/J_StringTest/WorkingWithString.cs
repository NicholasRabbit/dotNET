using System.Globalization;
using System.Text;

namespace J_StringTest;

public class WorkingWithString
{
    static void Main(string[] args)
    {
        // 1. Escape character, \.
        string s1 = "This is a tree named \"Polar\".";
        Console.WriteLine(s1);

        // 2. \n
        string s2 = "Borders shared with Canada could never be better.\nDon't you think so?";
        Console.WriteLine(s2);

        // 3. It is as same as that in Java to print \.
        // Or use @ to indicate that the string should be interpreted as it is.
        string path = "C:\\Program Files";
        Console.WriteLine("3: Path ==> " + path);
        string path2 = @"C:\Program Files";
        Console.WriteLine("3: Path ==> " + path2);

        // 4. Replacement code or placeholder.
        string replacement = String.Format("{0} is my first name and {1} is my second name", "Tom", "Lee");
        Console.WriteLine(replacement);

        // 5. "C" formats it to currency.
        decimal amount = new decimal(123.45);
        string currency = String.Format("{0:C}", amount);
        Console.WriteLine(currency);
        // How to format the number to other currencies?
        var euro = new CultureInfo("de-DE");
        currency = String.Format(euro, "{0:C}", amount);
        Console.WriteLine(currency);
        var rmb = new CultureInfo("zh-CN");
        currency = String.Format(rmb, "{0:C}", amount);
        Console.WriteLine(currency);

        // 6.N formats a large number by adding commas, fullstops and decimals.
        //   1234567890 is formated to 1,234,567,890.00. 
        string largeNum = String.Format("{0:N}", 1234567890);
        Console.WriteLine("6. N ==> " + largeNum);

        // 7. P is used to show the equivalent percentage of a number.
        string percentage = String.Format("{0:P}", .23);
        Console.WriteLine("7. P ==> " + percentage);

        // 8. # is used to convert a number to a specific pattern.
        // For an instance, the following code formats a number to a telephone in US.
        // Do note that the number is aligned with the right. If it is longer than the 
        // #s, the rest number will be put int the (###) even though there are only three
        // of them.
        // On the other hand, if a number is shorter than the #s, there will be less than
        // three or no ones put in the (###). 
        string phone = String.Format("8. A phone number: {0:(###) ###-####}", 12345671231234);
        Console.WriteLine(phone);
        phone = String.Format("8. A phone number: {0:(###) ###-####}", 123);
        Console.WriteLine(phone);

        // 9. Substring. Note that it is as same as that in Java that the original string
        // is not modified. The new string is generated as the return value. 
        string border = " Borders shared with Canada could never be better. ";
        string subBorder = border.Substring(5);
        Console.WriteLine("9. Substring ==> " + subBorder);
        // 10. Trim doesn't modify the original string, either. 
        string trimedBorder = border.Trim();
        Console.WriteLine("10. Trim ==> |" + trimedBorder + "|");


        // 11. Immutable and mutable strings.
        // As same as in Java, three objects are created by the following code. 
        // They are a("Hello"), "!" and b("Hello!");
        // Once created, a string is immutable, namely it can not be alternated until it is not referenced collected by GC.
        string a = "Hello";
        string b = a + "!";

        // Mutable string.
        StringBuilder builder = new StringBuilder();
        builder.Append("Hello");
        builder.Append("!");

    }
}
