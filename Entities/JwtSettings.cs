namespace Authentication.JwtBearer.Entities
{
    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;
        public int ExpirationInHours { get; set; } = 1;
    }
}