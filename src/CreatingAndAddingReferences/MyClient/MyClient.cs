using MyCodeLibrary;

namespace MyClient;


public class MyClient
{
    static void Main(string[] args)
    {
        Scrape scrape = new Scrape();
        String reply = scrape.ScrapePage("https://learn.microsoft.com");
        Console.WriteLine(reply);
    }
}
