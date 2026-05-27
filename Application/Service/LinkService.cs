using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Shortly.Application.Interfaces;
using Shortly.Domain.Entities;
using Shortly.Infrastructure.Persistence;

namespace Shortly.Application.Services;

/// <summary>
/// Implements the ILinkService.
/// </summary>
public sealed class LinkService : ILinkService
{
    private readonly AppDbContext _context;
    private readonly ILogger<LinkService> _logger;

    public LinkService(AppDbContext context, ILogger<LinkService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Link> CreateLink(string url, long userId)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            _logger.LogError("Link creation failed: URL is required.");
            throw new ArgumentException("URL is required.", nameof(url));
        }

        var user = await _context.Users.FindAsync(userId);
        if (user is null)
        {
            _logger.LogError("Link creation failed: User with id {UserId} not found.", userId);
            throw new InvalidOperationException($"User with id {userId} not found.");
        }

        var normalizedUrl = url.Trim();
        if (!normalizedUrl.Contains("://"))
        {
            normalizedUrl = $"https://{normalizedUrl}";
        }

        var shortUrl = await GenerateUniqueShortUrlAsync();
        var link = new Link(normalizedUrl, shortUrl, user.Id);
        _context.Links.Add(link);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created new link {ShortUrl} for user {UserId}.", link.ShortUrl, user.Id);
        return link;
    }

    public async Task<Link> IncrementsClicks(long linkId)
    {
        var link = await _context.Links.FindAsync(linkId);
        if (link is null)
        {
            _logger.LogError("Click increment failed: Link with id {LinkId} not found.", linkId);
            throw new InvalidOperationException($"Link with id {linkId} not found.");
        }

        link.IncrementClicks();
        await _context.SaveChangesAsync();
        return link;
    }

    public async Task<Link> GetLink(string shortUrl)
    {
        var link = await _context.Links.Include(l => l.User).AsNoTracking()
            .FirstOrDefaultAsync(l => l.ShortUrl == shortUrl);

        if (link is null)
        {
            _logger.LogError("Link not found for shortUrl {ShortUrl}.", shortUrl);
            throw new InvalidOperationException($"No link found for '{shortUrl}'.");
        }

        return link;
    }

    public async Task<List<Link>> GetAllLinks()
    {
        _logger.LogDebug("Retrieving all links from the backend.");
        var links = await _context.Links.Include(l => l.User).AsNoTracking().ToListAsync();
        _logger.LogDebug("Retrieved {Count} links.", links.Count);
        return links;
    }

    private async Task<string> GenerateUniqueShortUrlAsync()
    {
        var shortUrl = GenerateShortUrl();
        while (await _context.Links.AsNoTracking().AnyAsync(l => l.ShortUrl == shortUrl))
        {
            shortUrl = GenerateShortUrl();
        }

        return shortUrl;
    }

    private static string GenerateShortUrl()
    {
        const string alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var bytes = RandomNumberGenerator.GetBytes(8);
        var chars = new char[8];
        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = alphabet[bytes[i] % alphabet.Length];
        }

        return new string(chars);
    }
}
