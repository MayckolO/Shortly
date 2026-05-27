using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shortly.Application.Interfaces;
using Shortly.Domain.Entities;

namespace Shortly.Pages;

public class IndexModel : PageModel
{
    private readonly IUserService _userService;
    private readonly ILinkService _linkService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(IUserService userService, ILinkService linkService, ILogger<IndexModel> logger)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _linkService = linkService ?? throw new ArgumentNullException(nameof(linkService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public List<User> Users { get; set; } = new();
    public List<Link> Links { get; set; } = new();

    [BindProperty] public string RegisterEmail { get; set; } = string.Empty;
    [BindProperty] public string RegisterPassword { get; set; } = string.Empty;
    [BindProperty] public string LoginEmail { get; set; } = string.Empty;
    [BindProperty] public string LoginPassword { get; set; } = string.Empty;
    [BindProperty] public long CurrentUserId { get; set; }
    [BindProperty] public string CurrentUserEmail { get; set; } = string.Empty;
    [BindProperty] public string NewLinkUrl { get; set; } = string.Empty;
    [BindProperty] public string CreateAsEmail { get; set; } = string.Empty;

    public string StatusMessage { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;

    public bool IsLoggedIn => CurrentUserId > 0;

    public async Task OnGet()
    {
        await LoadDataAsync();
    }

    public async Task<IActionResult> OnPostRegisterAsync()
    {
        try
        {
            var user = await _userService.Register(new User(RegisterEmail, RegisterPassword));
            CurrentUserId = user.Id;
            CurrentUserEmail = user.Email;
            StatusMessage = "Usuario registrado y conectado correctamente.";
            _logger.LogInformation("Usuario registrado: {Email}", user.Email);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            _logger.LogWarning(ex, "Error al registrar usuario.");
        }

        await LoadDataAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostLoginAsync()
    {
        try
        {
            var user = await _userService.Login(LoginEmail, LoginPassword);
            CurrentUserId = user.Id;
            CurrentUserEmail = user.Email;
            StatusMessage = "Sesión iniciada correctamente.";
            _logger.LogInformation("Usuario inició sesión: {Email}", user.Email);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            _logger.LogWarning(ex, "Error al iniciar sesión.");
        }

        await LoadDataAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        CurrentUserId = 0;
        CurrentUserEmail = string.Empty;
        StatusMessage = "Sesión cerrada.";
        await LoadDataAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCreateLinkAsync()
    {
        try
        {
            var userId = CurrentUserId;
            if (userId == 0)
            {
                if (string.IsNullOrWhiteSpace(CreateAsEmail))
                {
                    throw new InvalidOperationException("Debes indicar el correo del usuario creador si no has iniciado sesión.");
                }

                var user = await _userService.GetUserByEmail(CreateAsEmail.Trim());
                userId = (int)user.Id;
            }

            var link = await _linkService.CreateLink(NewLinkUrl, userId);
            StatusMessage = $"Enlace creado: /r/{link.ShortUrl}";
            _logger.LogInformation("Enlace creado por usuario {UserId}: {ShortUrl}", userId, link.ShortUrl);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            _logger.LogWarning(ex, "Error al crear enlace.");
        }

        await LoadDataAsync();
        return Page();
    }

    private async Task LoadDataAsync()
    {
        Users = await _userService.GetAllUsers();
        Links = await _linkService.GetAllLinks();
    }
}
