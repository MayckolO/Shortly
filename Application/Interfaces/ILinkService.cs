using Shortly.Domain.Entities;

namespace Shortly.Application.Interfaces;

/// <summary>
/// Defines the contract for link related operations.
/// </summary>
public interface ILinkService
{
    /// <summary>
    /// Creates a link.
    /// </summary>
    Task<Link> CreateLink(string url, long userId);

    /// <summary>
    /// Increments the clicks count for a Link.
    /// </summary>
    Task<Link> IncrementsClicks(long linkId);

    /// <summary>
    /// retrieve a Link from this shortUrl.
    /// </summary>
    Task<Link> GetLink(string shortUrl);

    /// <summary>
    /// Retrieve all the Links.
    /// </summary>
    /// <returns></returns>
    Task<List<Link>> GetAllLinks();
}