using System.Net.Http.Headers;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public const string ApiBaseUrl = "http://localhost:5091/api/";

        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentUsername = string.Empty;
            CurrentRole = string.Empty;
        }

        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(ApiBaseUrl)
            };

            if (!string.IsNullOrWhiteSpace(JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", JwtToken);
            }

            return client;
        }
    }
}