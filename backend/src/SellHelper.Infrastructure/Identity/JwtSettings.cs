namespace SellHelper.Infrastructure.Identity;

public class JwtSettings
{
    public string Issuer { get; set; } = "SellHelper";
    public string Audience { get; set; } = "SellHelperApp";
    public string SigningKey { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60 * 24 * 7;
}
