using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MarketCore.Application.DTOs.Auth;
using MarketCore.Application.Interfaces;
using MarketCore.Core.Constants;
using MarketCore.Core.Entities;
using MarketCore.Infrastructure.Data;
using MarketCore.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace MarketCore.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly MarketCoreDbContext _context;
    private readonly TokenValidationParameters _tokenValidationParameters;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        MarketCoreDbContext context,
        TokenValidationParameters tokenValidationParameters)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _context = context;
        _tokenValidationParameters = tokenValidationParameters;
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterDto request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return new AuthResultDto { Success = false, Errors = new[] { "Email already in use" } };
        }

        var newUser = new ApplicationUser { Email = request.Email, UserName = request.Username };
        var isCreated = await _userManager.CreateAsync(newUser, request.Password);

        if (!isCreated.Succeeded)
        {
            return new AuthResultDto { Success = false, Errors = isCreated.Errors.Select(x => x.Description) };
        }

        // Assign default role if needed, e.g. User
        // if (!await _roleManager.RoleExistsAsync(Roles.User))
        //     await _roleManager.CreateAsync(new IdentityRole(Roles.User));
        // await _userManager.AddToRoleAsync(newUser, Roles.User);

        return await GenerateJwtTokenAsync(newUser);
    }

    public async Task<AuthResultDto> LoginAsync(LoginDto request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser == null)
        {
            return new AuthResultDto { Success = false, Errors = new[] { "Invalid payload" } };
        }

        var isCorrect = await _userManager.CheckPasswordAsync(existingUser, request.Password);
        if (!isCorrect)
        {
            return new AuthResultDto { Success = false, Errors = new[] { "Invalid payload" } };
        }

        return await GenerateJwtTokenAsync(existingUser);
    }

    public async Task<AuthResultDto> RefreshTokenAsync(RefreshTokenDto request)
    {
        var jwtTokenHandler = new JwtSecurityTokenHandler();

        try
        {
            // Disable expiry validation for reading token details
            var tokenValidationParametersClone = _tokenValidationParameters.Clone();
            tokenValidationParametersClone.ValidateLifetime = false;

            var tokenInVerification = jwtTokenHandler.ValidateToken(request.Token, tokenValidationParametersClone, out var validatedToken);

            if (validatedToken is JwtSecurityToken jwtSecurityToken)
            {
                var result = jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase);
                if (!result) return new AuthResultDto { Success = false, Errors = new[] { "Invalid tokens" } };
            }

            var utcExpiryDate = long.Parse(tokenInVerification.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Exp)!.Value);
            var expiryDate = DateTimeOffset.FromUnixTimeSeconds(utcExpiryDate).UtcDateTime;

            if (expiryDate > DateTime.UtcNow)
            {
                return new AuthResultDto { Success = false, Errors = new[] { "Token hasn't expired yet" } };
            }

            var jti = tokenInVerification.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti)!.Value;

            var storedToken = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == request.RefreshToken);

            if (storedToken == null) return new AuthResultDto { Success = false, Errors = new[] { "Invalid token" } };
            if (storedToken.Used) return new AuthResultDto { Success = false, Errors = new[] { "Token has been used" } };
            if (storedToken.Invalidated) return new AuthResultDto { Success = false, Errors = new[] { "Token has been invalidated" } };
            if (storedToken.JwtId != jti) return new AuthResultDto { Success = false, Errors = new[] { "Token doesn't match" } };
            if (storedToken.ExpiryDate < DateTime.UtcNow) return new AuthResultDto { Success = false, Errors = new[] { "Token has expired" } };

            storedToken.Used = true;
            _context.RefreshTokens.Update(storedToken);
            await _context.SaveChangesAsync();

            var user = await _userManager.FindByIdAsync(storedToken.UserId);
            return await GenerateJwtTokenAsync(user!);
        }
        catch (Exception ex)
        {
            return new AuthResultDto { Success = false, Errors = new[] { "Server error" } };
        }
    }

    private async Task<AuthResultDto> GenerateJwtTokenAsync(ApplicationUser user)
    {
        var jwtTokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration.GetSection("Jwt:Key").Value!);
        
        var claims = new List<Claim>
        {
            new Claim("Id", user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Sub, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var userRoles = await _userManager.GetRolesAsync(user);
        foreach (var role in userRoles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(int.Parse(_configuration.GetSection("Jwt:ExpireMinutes").Value!)),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = _configuration.GetSection("Jwt:Issuer").Value,
            Audience = _configuration.GetSection("Jwt:Audience").Value
        };

        var token = jwtTokenHandler.CreateToken(tokenDescriptor);
        var jwtToken = jwtTokenHandler.WriteToken(token);

        var refreshToken = new RefreshToken
        {
            JwtId = token.Id,
            Used = false,
            Invalidated = false,
            UserId = user.Id,
            CreationDate = DateTime.UtcNow,
            ExpiryDate = DateTime.UtcNow.AddMonths(1),
            Token = GenerateRandomString(25)
        };

        await _context.RefreshTokens.AddAsync(refreshToken);
        await _context.SaveChangesAsync();

        return new AuthResultDto
        {
            AccessToken = jwtToken,
            RefreshToken = refreshToken.Token,
            Success = true
        };
    }

    private string GenerateRandomString(int length)
    {
        var random = new byte[length];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(random);
            return Convert.ToBase64String(random);
        }
    }
}
