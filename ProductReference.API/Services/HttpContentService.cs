using System.Text;
using System.Text.Json;
using ProductReference.API.Interfaces;

namespace ProductReference.API.Services;

public class HttpContentService<T> : IHttpContentService<T>
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<HttpContentService<T>> _logger;

    public HttpContentService(IHttpClientFactory httpClientFactory, ILogger<HttpContentService<T>> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<T> GetContentFromUrlAsync(string url)
    {
        using var client = _httpClientFactory.CreateClient();

        T viewModel;
        try
        {
            var content = await client.GetStringAsync(url);

            viewModel = JsonSerializer.Deserialize<T>(content) ?? throw new InvalidOperationException("Failed to deserialise remote content.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve remote content.");
            throw new InvalidOperationException("Failed to retrieve remote content.");
        }
        
        return viewModel;
    }

    public async Task<bool> PutContentToUrlAsync(string url, T content)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("x-ms-blob-type", "BlockBlob");
        client.DefaultRequestHeaders.Add("x-ms-version", "2026-10-06");

        try
        {
            var serialisedObject = JsonSerializer.Serialize<T>(content);
            var newContent = new StringContent(serialisedObject, Encoding.UTF8, "text/plain");

            using var response = await client.PutAsync(url, newContent);
            response.EnsureSuccessStatusCode();

            return true;
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Failed to put remote content.");
            return false;
        }
    }
}