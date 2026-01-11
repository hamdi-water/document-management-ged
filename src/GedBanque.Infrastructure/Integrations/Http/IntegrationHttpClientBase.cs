// ==================================================
// FILE: src/GedBanque.Infrastructure/Integrations/Http/IntegrationHttpClientBase.cs
// ==================================================
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Infrastructure.Options.Integrations;
using Microsoft.Extensions.Logging;

namespace GedBanque.Infrastructure.Integrations.Http;

public abstract class IntegrationHttpClientBase
{
    protected readonly HttpClient Http;
    protected readonly ILogger Logger;

    protected static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected IntegrationHttpClientBase(HttpClient http, ILogger logger)
    {
        Http = http;
        Logger = logger;
    }

    protected static void ApplyAuth(HttpRequestMessage req, IntegrationOptionsBase opt)
    {
        if (!string.IsNullOrWhiteSpace(opt.BearerToken))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opt.BearerToken);
            return;
        }

        if (!string.IsNullOrWhiteSpace(opt.ApiKeyHeaderName) && !string.IsNullOrWhiteSpace(opt.ApiKey))
            req.Headers.TryAddWithoutValidation(opt.ApiKeyHeaderName, opt.ApiKey);
    }

    protected static void Require(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Integration option '{name}' is required but empty.");
    }

    protected static string FormatPath(string template, params (string Key, string Value)[] values)
    {
        var p = template;
        foreach (var (k, v) in values)
            p = p.Replace("{" + k + "}", Uri.EscapeDataString(v ?? ""), StringComparison.OrdinalIgnoreCase);
        return p;
    }

    protected async Task<IntegrationResult<T>> SendJsonAsync<T>(Func<HttpRequestMessage> buildRequest, CancellationToken ct)
    {
        const int maxAttempts = 3;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            using var req = buildRequest();

            try
            {
                using var resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);

                if (resp.IsSuccessStatusCode)
                {
                    if (resp.Content is null)
                        return IntegrationResult<T>.Fail("EMPTY_BODY", "Response body is empty.", (int)resp.StatusCode);

                    await using var stream = await resp.Content.ReadAsStreamAsync(ct);
                    var value = await JsonSerializer.DeserializeAsync<T>(stream, Json, ct);

                    return value is null
                        ? IntegrationResult<T>.Fail("DESERIALIZE_NULL", "Failed to deserialize response.", (int)resp.StatusCode)
                        : IntegrationResult<T>.Ok(value);
                }

                var body = resp.Content is null ? null : await resp.Content.ReadAsStringAsync(ct);
                var details = Truncate(body, 4000);

                if (IsTransient(resp.StatusCode) && attempt < maxAttempts)
                {
                    await DelayBackoffAsync(attempt, ct);
                    continue;
                }

                return IntegrationResult<T>.Fail(
                    "HTTP_ERROR",
                    $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}",
                    (int)resp.StatusCode,
                    details);
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested && attempt < maxAttempts)
            {
                await DelayBackoffAsync(attempt, ct);
            }
            catch (HttpRequestException ex) when (attempt < maxAttempts)
            {
                Logger.LogWarning(ex, "Transient HTTP failure (attempt {Attempt}/{Max}).", attempt, maxAttempts);
                await DelayBackoffAsync(attempt, ct);
            }
        }

        return IntegrationResult<T>.Fail("RETRY_EXHAUSTED", "Max retry attempts exceeded.");
    }

    protected Task<IntegrationResult<TResponse>> PostJsonAsync<TRequest, TResponse>(
        Func<HttpRequestMessage> buildRequest,
        TRequest payload,
        CancellationToken ct)
    {
        return SendJsonAsync<TResponse>(() =>
        {
            var req = buildRequest();
            req.Content = new StringContent(JsonSerializer.Serialize(payload, Json), Encoding.UTF8, "application/json");
            return req;
        }, ct);
    }

    private static bool IsTransient(HttpStatusCode code)
        => code is HttpStatusCode.RequestTimeout
            or (HttpStatusCode)429
            or HttpStatusCode.BadGateway
            or HttpStatusCode.ServiceUnavailable
            or HttpStatusCode.GatewayTimeout;

    private static async Task DelayBackoffAsync(int attempt, CancellationToken ct)
    {
        var ms = (int)(200 * Math.Pow(2, attempt - 1));
        ms += Random.Shared.Next(0, 120);
        await Task.Delay(ms, ct);
    }

    private static string? Truncate(string? s, int max)
        => string.IsNullOrEmpty(s) ? s : (s.Length <= max ? s : s[..max] + "...");
}
