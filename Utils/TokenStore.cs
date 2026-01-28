namespace grocery_app.Utils
{
    public class TokenStore
    {
        public string? AccessToken { get; set; }
        public void SetToken(string token)
        {
            AccessToken = token;
        }

        public void ClearToken()
        {
            AccessToken = null;
        }

        public bool HasToken => !string.IsNullOrEmpty(AccessToken);
    }
}
