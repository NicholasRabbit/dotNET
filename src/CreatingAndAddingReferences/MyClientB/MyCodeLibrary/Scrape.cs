using System.Net;

namespace MyCodeLibrary
{
    public class Scrape
    {

        public string ScrapePage(string url)
        {
            return GetWebPage(url);
        }


        public string ScrapeWebPage(string url, string path)
        {
            string reply = GetWebPage(url);
            File.WriteAllText(url, reply);
            return reply;
        }

        private string GetWebPage(string url)
        {
            WebClient client = new WebClient();
            return client.DownloadString(url);
        }


    }



}
