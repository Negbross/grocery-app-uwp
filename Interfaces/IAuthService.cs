using grocery_app.Models.Entities;

namespace grocery_app.Interfaces
{
    public interface IAuthService
    {
        Task<User> LoginAsync(string username, string password);
        void Logout();
    }
}
