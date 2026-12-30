using Microsoft.AspNetCore.Mvc;

namespace ProductReference.API.Interfaces;

public interface IHttpContentService<T>
{
    public Task<T> GetContentFromUrlAsync(string url);
    public Task<bool> PatchContentToUrlAsync(string url, T content);
}