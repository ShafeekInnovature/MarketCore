namespace MarketCore.Application.DTOs.Auth;

public class AuthResultDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public bool Success { get; set; }
    public IEnumerable<string> Errors { get; set; } = new List<string>();
}
