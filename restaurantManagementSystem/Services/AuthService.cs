using System.Threading.Tasks;
using restaurantManagementSystem.Models;

namespace restaurantManagementSystem.Services
{
    public class AuthService : IAuthService
    {
        public Task<AuthResult> ValidateAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return Task.FromResult(new AuthResult(false, null, "Username and password are required."));

            if (username == "admin" && password == "1234")
            {
                var user = new SystemUser
                {
                    Username = "admin",
                    DisplayName = "System Administrator",
                    Role = "Admin"
                };
                return Task.FromResult(new AuthResult(true, user, null));
            }

            return Task.FromResult(new AuthResult(false, null, "Invalid username or password."));
        }
    }
}
