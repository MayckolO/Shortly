using Shortly.Domain.Entities;

namespace Shortly.Application.Interfaces;

/// <summary>
/// Defines the contract for user related operations.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Registers a new user in the system.
    /// The method will check if the email es already registered.
    /// The method will hash the password before storing it in the database.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    Task<User> Register(User? user);

    /// <summary>
    /// Retrieve a List of all the Users registered in the database.
    /// </summary>
    /// <returns></returns>
    Task<List<User>> GetAllUsers();

    /// <summary>
    /// Retrieve a User from backend with that email and password.
    /// </summary>
    Task<User> Login(string email, string password);

    /// <summary>
    /// Retrieve a User by his Email.
    /// </summary>
    Task<User> GetUserByEmail(string email);
}