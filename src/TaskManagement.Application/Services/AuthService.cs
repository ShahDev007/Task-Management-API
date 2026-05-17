using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(IUserRepository userRepository, IJwtService jwtService, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<TokenResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await _userRepository.ExistsAsync(dto.Email))
            throw new InvalidOperationException("A user with this email already exists.");

        var allowedRoles = new[] { "User", "Admin" };
        var role = allowedRoles.Contains(dto.Role) ? dto.Role : "User";

        var user = new AppUser
        {
            Username = dto.Username,
            Email = dto.Email.ToLowerInvariant(),
            PasswordHash = _passwordHasher.Hash(dto.Password),
            Role = role
        };

        var created = await _userRepository.CreateAsync(user);
        var token = _jwtService.GenerateToken(created);

        return BuildResponse(created, token);
    }

    public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email.ToLowerInvariant())
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!_passwordHasher.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var token = _jwtService.GenerateToken(user);
        return BuildResponse(user, token);
    }

    private static TokenResponseDto BuildResponse(AppUser user, string token) => new()
    {
        Token = token,
        Username = user.Username,
        Email = user.Email,
        Role = user.Role,
        ExpiresAt = DateTime.UtcNow.AddHours(24)
    };
}
