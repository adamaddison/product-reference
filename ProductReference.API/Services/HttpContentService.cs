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

    public Task<T> GetContentFromUrlAsync(string url)
    {
        using var client = _httpClientFactory.CreateClient();

        throw new NotImplementedException();
    }

    public Task<bool> PatchContentToUrlAsync(string url, T content)
    {
        using var client = _httpClientFactory.CreateClient();

        throw new NotImplementedException();
    }
}