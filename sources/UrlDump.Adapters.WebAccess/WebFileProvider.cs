using System.Net;
using DustInTheWind.UrlDump.Ports.WebAccess;

namespace DustInTheWind.UrlDump.WebAccess
{
    public class WebFileProvider : IWebFileProvider
    {
        public void GetFile(string url, string destinationFilePath)
        {
            //ServicePointManager.CheckCertificateRevocationList = false;

            ServicePointManager.ServerCertificateValidationCallback += (o, c, ch, er) => true;

            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using WebClient webClient = new();
            
            ////webClient.Headers.Add("User-Agent: Other");
            ////webClient.Headers.Add("user-agent", " Mozilla/5.0 (Windows NT 6.1; WOW64; rv:25.0) Gecko/20100101 Firefox/25.0");
            //webClient.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
            //webClient.Headers.Add("Accept-Encoding", "gzip, deflate, br");
            //webClient.Headers.Add("Accept-Language", "en-US,en;q=0.5");
            //webClient.Headers.Add("Cache-Control", "no-cache");
            ////webClient.Headers.Add("Connection", "keep-alive");
            //webClient.Headers.Add("Host", "benzi-desenate.ro");
            //webClient.Headers.Add("Pragma", "no-cache");
            //webClient.Headers.Add("Referer", "https://benzi-desenate.ro/pages/mickey/mickeyMagazine.html");
            //webClient.Headers.Add("Sec-Fetch-Dest", "document");
            //webClient.Headers.Add("Sec-Fetch-Mode", "navigate");
            //webClient.Headers.Add("Sec-Fetch-Site", "same-origin");
            //webClient.Headers.Add("Upgrade-Insecure-Requests", "1");
            //webClient.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:104.0) Gecko/20100101 Firefox/104.0");

            webClient.DownloadFile(url, destinationFilePath);
        }
    }
}