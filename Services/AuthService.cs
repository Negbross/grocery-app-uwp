using grocery_app.Interfaces;
using grocery_app.Models.Entities;
using System.Net.Http;

namespace grocery_app.Services
{
    public class AuthService : IAuthService
    {
        public HttpClient _httpClient;
        public AuthService(HttpClient httpClient) 
        {
            _httpClient = httpClient;
        }
        Task<User> IAuthService.LoginAsync(string username, string password)
        {
            
        }

        void IAuthService.Logout()
        {
            throw new NotImplementedException();
        }
    }
}
