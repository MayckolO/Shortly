using Microsoft.EntityFrameworkCore;
using Shortly.Application.Interfaces;
using Shortly.Infrastructure.Persistence;
using Shortly.Domain.Entities;

namespace Shortly.Application.Services;

/// <summary>
/// The IUserService implemetation.
/// </summary>
public sealed  class UserService : IUserService
{
    /// <summary>
    /// The database context.
    /// </summary>
    private readonly AppDbContext _context;

    /// <summary>
    /// The logger.
    /// </summary>
    private readonly ILogger<UserService> _logger;

    /// <summary>
    /// The constructor.
    /// </summary>
    public UserService(AppDbContext context, ILogger<UserService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// <see cref="IUserService"/>
    /// </summary>
    public async Task<User> Register(User? user)
    {
        // validation
        if (user == null)
        {
            _logger.LogError("Registration failed: User object is null");
            throw new ArgumentNullException(nameof(user));
        }

        // TODO: add email validation

        _logger.LogDebug("Arrempting to register User with email: {Email}", user.Email);

        // Check if the email exist
        var existUser = await _context.Users.AsNoTracking().AnyAsync(u => u.Email == user.Email);

        if (existUser)
        {
            _logger.LogError("Registration failed: Email {Email} already in use", user.Email);
            throw new InvalidOperationException("Email is already registered");
        }

        // warning: always hash the password of User!
        user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

        // Add the user into the system.
        _context.Users.Add(user);

        // Sync the database
        await _context.SaveChangesAsync();

        return user;
    }


    /// <inheritdoc/>
    public async Task<List<User>> GetAllUsers()
    {
        _logger.LogDebug("Retrieving all users from the backend");
        var users = await _context.Users.AsNoTracking().ToListAsync();

        _logger.LogDebug("Retrieved {Count} users from the database", users.Count);
        return users;
    }

    /// <inheritdoc/>
    public async Task<User> Login(string email, string password)
    {
        _logger.LogDebug("Attempting to log in user with email: {Email}", email);

        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

        if (user is null)
        {
            _logger.LogWarning("Login failed: No user found with email {Email}", email);
            // TODO: Change the InvalidOperationException to one part of the Domain.
            throw new InvalidOperationException($"No User found with email '{email}',");
        }

        // The user is not null!
        if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
        {
            _logger.LogWarning("Login failed: Invalid password for User with email {Email}", email);
            throw new UnauthorizedAccessException("Invalid password");
        }

        // all ok
        // TODO: (WARNING) The user has his password and we don't want that!
        _logger.LogDebug("User logged in successfully with email: {Email}", user.Email);
        return user;
    }

    /// <inheritdoc/>
    public async Task<User> GetUserByEmail(string email)
    {
        _logger.LogDebug("Retrieve User from email: {Email}", email);
        // retrieve the User from db
        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

        // the user is null!
        if(user is null)
        {
            _logger.LogWarning("User not found with email {Email}", email);
            throw new InvalidOperationException($"No User found with email '{email}',");
        }

        // all ok.
        _logger.LogDebug("User retrieved successfully with email: {Email}", user.Email);
        return user;
    }
}