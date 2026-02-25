namespace WebApplication1.Services.Interface
{
    public interface IJwtService
    {
        string GenerateToken(string userId, string username, string role);
    }
}
