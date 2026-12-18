using System.Net;
using System.Text;

namespace PsnClient.Tests.Helpers;

public sealed record RecordedHttpRequest(
    HttpMethod Method,
    Uri? RequestUri,
    Dictionary<string, IEnumerable<string>> Headers,
    string? Body);

public sealed class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly Queue<Func<HttpRequestMessage, HttpResponseMessage>> _responses = new();
    private readonly List<RecordedHttpRequest> _recordedRequests = [];

    public IReadOnlyList<RecordedHttpRequest> RecordedRequests => _recordedRequests;

    public void Enqueue(HttpResponseMessage response)
    {
        _responses.Enqueue(_ => response);
    }

    public void Enqueue(Func<HttpRequestMessage, HttpResponseMessage> factory)
    {
        _responses.Enqueue(factory);
    }

    public static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json)
    {
        return new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
    }

    public static HttpResponseMessage RedirectResponse(HttpStatusCode statusCode, string location)
    {
        var response = new HttpResponseMessage(statusCode);
        response.Headers.Location = new Uri(location, UriKind.RelativeOrAbsolute);
        return response;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var headers = request.Headers.ToDictionary(
            h => h.Key,
            h => h.Value,
            StringComparer.OrdinalIgnoreCase);

        string? body = null;
        if (request.Content is not null)
        {
            body = await request.Content.ReadAsStringAsync(cancellationToken);
        }

        _recordedRequests.Add(new RecordedHttpRequest(
            request.Method,
            request.RequestUri,
            headers,
            body));

        if (_responses.Count == 0)
        {
            throw new InvalidOperationException(
                $"No mocked response queued for {request.Method} {request.RequestUri}.");
        }

        var factory = _responses.Dequeue();
        return factory(request);
    }
}
