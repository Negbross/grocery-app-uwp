using grocery_app.Models.Entities;
using grocery_app.Models.Response;

namespace grocery_app.Models.Domains
{
    public class UserDomain
    {
        public static User ToDomain(UserDTO userData) => new()
        {
            Id = userData.Id,
            Name = userData.Name,
            Username = userData.Username,
            Email = userData.Email ?? string.Empty,
        };
    }
}
