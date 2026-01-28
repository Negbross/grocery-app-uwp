using System.Net.Http;
using System.Net.Http.Headers;

namespace grocery_app.Utils
{
    internal class AuthHeaderHandler: DelegatingHandler
    {
        private readonly TokenStore _tokenStore;
        public AuthHeaderHandler(TokenStore tokenStore)
        {
            _tokenStore = tokenStore;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var _token = _tokenStore.AccessToken;
            if (!string.IsNullOrEmpty(_token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            }
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
