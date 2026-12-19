using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RssAgregaator
{
    // Üks uudis RSS-voost
    public class RssItem
    {
        public string Pealkiri { get; set; }
        public string Link { get; set; }
        public string Kirjeldus { get; set; }
        public string Avaldaja { get; set; }
        public DateTimeOffset Avaldatud { get; set; }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            // Väljaande nimi ja tema RSS-voo aadress
            Dictionary<string, string> vood = new Dictionary<string, string>
            {
                { "Postimees", "https://www.postimees.ee/rss" },
                { "Lääne Elu", "https://online.le.ee/feed/" },
                { "Äripäev", "https://feeds.feedburner.com/aripaev-rss" },
                { "ERR", "https://www.err.ee/rss" }
            };

            List<RssItem> uudised = new List<RssItem>();

            using (HttpClient client = new HttpClient())
            {
                foreach (KeyValuePair<string, string> voog in vood)
                {
                    string xml = await client.GetStringAsync(voog.Value);
                    XDocument doc = XDocument.Parse(xml);

                    foreach (XElement item in doc.Root.Element("channel").Elements("item"))
                    {
                        RssItem uudis = new RssItem
                        {
                            Pealkiri = item.Element("title").Value,
                            Link = item.Element("link").Value,
                            Kirjeldus = item.Element("description").Value,
                            Avaldaja = voog.Key,
                            Avaldatud = DateTimeOffset.Parse(item.Element("pubDate").Value)
                        };

                        uudised.Add(uudis);
                    }

                    Console.WriteLine(voog.Key + " loetud.");
                }
            }

            List<RssItem> viimased = uudised
                .OrderByDescending(u => u.Avaldatud)
                .Take(20)
                .ToList();

            string tee = "uudised.html";

            using (FileStream failivoog = new FileStream(tee, FileMode.Create))
            using (StreamWriter kirjutaja = new StreamWriter(failivoog))
            {
                kirjutaja.WriteLine("<html>");
                kirjutaja.WriteLine("<head><meta charset=\"utf-8\" /><title>Uudised</title></head>");
                kirjutaja.WriteLine("<body>");
                kirjutaja.WriteLine("<ul>");

                foreach (RssItem uudis in viimased)
                {
                    kirjutaja.WriteLine("    <li>");
                    kirjutaja.WriteLine("        <a href=\"" + uudis.Link + "\">" + uudis.Pealkiri + "</a><br />");
                    kirjutaja.WriteLine("        " + uudis.Avaldatud.ToString("dd.MM.yyyy HH:mm") + " | " + uudis.Avaldaja + "<br />");
                    kirjutaja.WriteLine("        " + uudis.Kirjeldus);
                    kirjutaja.WriteLine("    </li>");
                }

                kirjutaja.WriteLine("</ul>");
                kirjutaja.WriteLine("</body>");
                kirjutaja.WriteLine("</html>");
            }

            Console.WriteLine("Uudised salvestati faili " + tee);
        }
    }
}
