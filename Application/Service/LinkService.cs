using Shortly.Application.Interfaces;
using Shortly.Domain.Entities;

namespace Shortly.Application.Service;

/// <summary>
/// Implements the ILinkService.
/// </summary>
public class LinkService : ILinkService
{

    /// <inheritdoc/>
    public Task<Link> CreateLink(string url, int userId)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public Task<Link> IncrementsClicks(long linkId)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public Task<Link> GetLink(string shortUrl)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public Task<List<Link>> GetAllLinks()
    {
        throw new NotImplementedException();
    }
}