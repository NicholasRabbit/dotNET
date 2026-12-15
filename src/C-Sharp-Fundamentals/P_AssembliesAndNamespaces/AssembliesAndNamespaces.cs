using System.IO;
using System.Net;

namespace P_AssembliesAndNamespaces;
// See my note of "Debug and Release".
public class AssembliesAndNamespaces
{
    static void Main(string[] args)
    {

        string text = "Borders shared with Canada could never be better.";
        // File is imported for "System.IO". 
        File.WriteAllText(@"D:\c-sharp-test\WriteText.txt", text);

        // WeClient is imported from "System.Net" which is different for that with in "System.IO".
        // The compiler will search for "WebClient" in this namespace. 
        WebClient client = new WebClient();
        string response = client.DownloadString("https://learn.microsoft.com/en-us/dotnet/standard/io/how-to-write-text-to-a-file");
        File.WriteAllText("D:\\c-sharp-test\\web-client-test.html", response);

        

    }
}
