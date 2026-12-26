using System.Net;
using System.Net.Http;

namespace DemoDeck.Tests.Services
{
    public class TestHttpHandler : HttpMessageHandler
    {
        public Dictionary<string, byte[]> Responses { get; } = new Dictionary<string, byte[]>();

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string url = request.RequestUri?.ToString() ?? string.Empty;
            if (Responses.TryGetValue(url, out byte[]? content) == false)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            }
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(content) });
        }
    }
}
