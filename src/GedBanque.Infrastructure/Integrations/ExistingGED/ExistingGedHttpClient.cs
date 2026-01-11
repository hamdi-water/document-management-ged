
using System.Net.Http.Headers;
using System.Text.Json;
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Application.Abstractions.Integrations.ExistingGED;
using GedBanque.Application.Features.Integrations.Dtos;
using GedBanque.Infrastructure.Integrations.Http;
using GedBanque.Infrastructure.Options.Integrations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GedBanque.Infrastructure.Integrations.ExistingGED;

public sealed class ExistingGedHttpClient : IntegrationHttpClientBase, IExistingGedClient
{
    private readonly ExistingGedOptions _opt;

    public ExistingGedHttpClient(HttpClient http, IOptions<ExistingGedOptions> opt, ILogger<ExistingGedHttpClient> logger)
        : base(http, logger)
    {
        _opt = opt.Value;

        Require(_opt.BaseUrl, nameof(_opt.BaseUrl));
        Require(_opt.GetMetadataPath, nameof(_opt.GetMetadataPath));
        Require(_opt.UploadDocumentPath, nameof(_opt.UploadDocumentPath));
    }

    public Task<IntegrationResult<ExistingGedDocumentMetadataDto>> GetDocumentMetadataAsync(string externalId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(externalId))
            return Task.FromResult(IntegrationResult<ExistingGedDocumentMetadataDto>.Fail("VALIDATION", "externalId is required."));

        return SendJsonAsync<ExistingGedDocumentMetadataDto>(() =>
        {
            var path = FormatPath(_opt.GetMetadataPath, ("externalId", externalId.Trim()));
            var req = new HttpRequestMessage(HttpMethod.Get, path);
            ApplyAuth(req, _opt);
            return req;
        }, ct);
    }

    public async Task<IntegrationResult<ExistingGedUploadResultDto>> UploadDocumentAsync(ExistingGedUploadRequestDto request, CancellationToken ct)
    {
        if (request is null)
            return IntegrationResult<ExistingGedUploadResultDto>.Fail("VALIDATION", "request is required.");

        if (request.Content is null || request.Content.Length == 0)
            return IntegrationResult<ExistingGedUploadResultDto>.Fail("VALIDATION", "Content is required.");

        // Upload multipart (metadata + file)
        return await SendJsonAsync<ExistingGedUploadResultDto>(() =>
        {
            var req = new HttpRequestMessage(HttpMethod.Post, _opt.UploadDocumentPath);
            ApplyAuth(req, _opt);

            var form = new MultipartFormDataContent();

            // metadata json (simple)
            var meta = new
            {
                request.Title,
                request.Type,
                request.ExtraJson
            };
            form.Add(new StringContent(JsonSerializer.Serialize(meta, Json), System.Text.Encoding.UTF8, "application/json"), "metadata");

            var file = new ByteArrayContent(request.Content);
            file.Headers.ContentType = new MediaTypeHeaderValue(request.MimeType);
            form.Add(file, "file", request.FileName);

            req.Content = form;
            return req;
        }, ct);
    }
}
