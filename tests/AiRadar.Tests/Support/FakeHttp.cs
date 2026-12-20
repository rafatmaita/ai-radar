using System.Net;
using System.Text;

namespace AiRadar.Tests.Support;

/// <summary>Serves canned responses by URL suffix and records every requested URI.</summary>
public sealed class FakeHandler : HttpMessageHandler
{
    private readonly Dictionary<string, string> _bodies;
    public List<Uri> Requests { get; } = new();

    public FakeHandler(Dictionary<string, string> bodiesBySuffix) => _bodies = bodiesBySuffix;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        Requests.Add(request.RequestUri!);
        var match = _bodies.FirstOrDefault(kv => request.RequestUri!.AbsolutePath.EndsWith(kv.Key));
        return Task.FromResult(match.Key is null
            ? new HttpResponseMessage(HttpStatusCode.NotFound)
            : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(match.Value, Encoding.UTF8, "application/json")
            });
    }

    public static HttpClient Client(FakeHandler h) => new(h) { BaseAddress = new Uri("http://localhost/") };
}
