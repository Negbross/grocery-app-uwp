using grocery_app.Models.Domains;
using System.Text.Json.Serialization;

namespace grocery_app.Models.Response
{
    public class LoginResponse
    {
        [JsonPropertyName("token")]
        public required string Token { get; set; }
        [JsonPropertyName("user")]
        public required UserDomain UserDomain { get; set; }
    }

    public class UserDTO
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }
        [JsonPropertyName("full_name")]
        public required string Name { get; set; }
        [JsonPropertyName("username")]
        public required string Username { get; set; }
        [JsonPropertyName("email")]
        public string? Email { get; set; }
        [JsonPropertyName("roles")]
        public List<string>? Roles { get; set; }
    }
}
