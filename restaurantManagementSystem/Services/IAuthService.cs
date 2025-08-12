using System.Threading.Tasks;
using restaurantManagementSystem.Models;

namespace restaurantManagementSystem.Services
{
    public record AuthResult(bool Success, SystemUser? User, string? ErrorMessage);

    public interface IAuthService
    {
        Task<AuthResult> ValidateAsync(string username, string password);
    }
}
