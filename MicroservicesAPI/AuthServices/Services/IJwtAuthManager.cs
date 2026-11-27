

namespace AuthServices.Services
{
    public interface IJwtAuthManager
    {
        string GenerateToken(Users user);
    }
}
