using MyCodeLibrary;

namespace MyClient;
/*
 * Reference in the same solution.
 *
 */
public class MyClient
{
    static void Main(string[] args)
    {
        Scrape scrape = new Scrape();
        string reply = scrape.ScrapePage("https://learn.microsoft.com");
        Console.WriteLine(reply);

    }
}
