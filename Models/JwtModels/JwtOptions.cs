namespace Models.JwtModels
{
    public class JwtOptions
    {
        public string? Issuer { get; set; }
        public List<string>? Audiences { get; set; }
        public string? SecretKey { get; set; }
        public int TokenLifetimeInHours { get; set; }
        public int RefreshTokenLifetimeInDays { get; set; }
    }
}
