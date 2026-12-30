using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using PsnClient.Exceptions;

namespace PsnClient.Internal;

internal static class PsnHttpHelper
{
    public static string ValidateAccountId(string accountId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);
        return accountId.Trim();
    }

    public static Task<T> SendAuthenticatedGetAsync<T>(
        HttpClient httpClient,
        string url,
        string accessToken,
        string? acceptLanguage,
        CancellationToken cancellationToken)
    {
        return SendAuthenticatedAsync<T>(
            httpClient,
            HttpMethod.Get,
            url,
            accessToken,
            jsonBody: null,
            acceptLanguage,
            cancellationToken);
    }

    public static Task<T> SendAuthenticatedPostJsonAsync<T>(
        HttpClient httpClient,
        string url,
        string accessToken,
        object payload,
        string? acceptLanguage,
        CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(payload, PsnJsonOptions.Default);
        return SendAuthenticatedAsync<T>(
            httpClient,
            HttpMethod.Post,
            url,
            accessToken,
            json,
            acceptLanguage,
            cancellationToken);
    }

    private static async Task<T> SendAuthenticatedAsync<T>(
        HttpClient httpClient,
        HttpMethod method,
        string url,
        string accessToken,
        string? jsonBody,
        string? acceptLanguage,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        using var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Trim());
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(acceptLanguage))
        {
            request.Headers.AcceptLanguage.ParseAdd(acceptLanguage);
        }

        if (jsonBody is not null)
        {
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
        }

        using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessOrThrowAsync(response, isAuthEndpoint: false, cancellationToken).ConfigureAwait(false);

        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var payload = await JsonSerializer.DeserializeAsync<T>(stream, PsnJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);

        if (payload is null)
        {
            throw new PsnApiException(
                $"PSN API returned an empty or null JSON payload for '{url}'.",
                response.StatusCode);
        }

        return payload;
    }

    public static async Task EnsureSuccessOrThrowAsync(
        HttpResponseMessage response,
        bool isAuthEndpoint,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var (errorMessage, errorCode) = TryExtractErrorDetails(body);

        var message = string.IsNullOrWhiteSpace(errorMessage)
            ? $"PSN API request failed with HTTP {(int)response.StatusCode} ({response.StatusCode})."
            : $"PSN API request failed with HTTP {(int)response.StatusCode} ({response.StatusCode}): {errorMessage}";

        if (response.StatusCode == HttpStatusCode.Unauthorized ||
            (isAuthEndpoint && response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Forbidden))
        {
            throw new PsnAuthenticationException(message, response.StatusCode, body, errorCode);
        }

        throw new PsnApiException(message, response.StatusCode, body, errorCode);
    }

    public static async Task<IReadOnlyList<TItem>> FetchAllPagesAsync<TPage, TItem>(
        int pageSize,
        Func<int, int, Task<TPage>> fetchPage,
        Func<TPage, IReadOnlyList<TItem>> getItems,
        Func<TPage, int?> getNextOffset,
        CancellationToken cancellationToken)
    {
        var allItems = new List<TItem>();
        var offset = 0;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var page = await fetchPage(pageSize, offset).ConfigureAwait(false);
            var items = getItems(page);
            if (items.Count == 0)
            {
                break;
            }

            allItems.AddRange(items);

            var nextOffset = getNextOffset(page);
            if (!nextOffset.HasValue || nextOffset.Value <= offset)
            {
                break;
            }

            offset = nextOffset.Value;
        }

        return allItems;
    }

    private static (string? Message, string? Code) TryExtractErrorDetails(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return (null, null);
        }

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return (null, null);
            }

            if (root.TryGetProperty("error", out var errorProp))
            {
                if (errorProp.ValueKind == JsonValueKind.Object)
                {
                    var code = TryGetScalarAsString(errorProp, "code");
                    var msg = TryGetScalarAsString(errorProp, "message");
                    return (msg, code);
                }

                if (errorProp.ValueKind == JsonValueKind.String)
                {
                    var code = errorProp.GetString();
                    var description = TryGetScalarAsString(root, "error_description");
                    return (description ?? code, code);
                }
            }

            var topMessage = TryGetScalarAsString(root, "message") ?? TryGetScalarAsString(root, "error_description");
            var topCode = TryGetScalarAsString(root, "errorCode") ?? TryGetScalarAsString(root, "code");
            return (topMessage, topCode);
        }
        catch (JsonException)
        {
            return (null, null);
        }
    }

    private static string? TryGetScalarAsString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var prop))
        {
            return null;
        }

        return prop.ValueKind switch
        {
            JsonValueKind.String => prop.GetString(),
            JsonValueKind.Number => prop.GetRawText(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            _ => null
        };
    }
}
