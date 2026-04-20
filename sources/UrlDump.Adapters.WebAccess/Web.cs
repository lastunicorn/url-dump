using System.Net.Http;
using DustInTheWind.UrlDump.Ports.WebAccess;

namespace DustInTheWind.UrlDump.Adapters.WebAccess
{
    public class Web : IWeb
    {
        private static readonly HttpClient HttpClient = CreateHttpClient();

        public Task GetFile(string url, string destinationFilePath)
        {
            return DownloadFileAsync(url, destinationFilePath);
        }

        private static HttpClient CreateHttpClient()
        {
            HttpClientHandler handler = new()
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            return new HttpClient(handler, disposeHandler: true);
        }

        private static async Task DownloadFileAsync(string url, string destinationFilePath)
        {
            using HttpResponseMessage response = await HttpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            await using Stream contentStream = await response.Content.ReadAsStreamAsync()
                .ConfigureAwait(false);
            
            await using FileStream fileStream = File.Create(destinationFilePath);

            await contentStream.CopyToAsync(fileStream)
                .ConfigureAwait(false);
        }
    }
}