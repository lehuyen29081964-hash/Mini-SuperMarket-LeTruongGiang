namespace MiniSupermarket.WinForms
{
    internal static class ApiClient
    {
        public static HttpClient Client { get; } = new()
        {
            BaseAddress = new Uri("https://localhost:7234/api/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var details = string.IsNullOrWhiteSpace(responseBody)
                ? response.ReasonPhrase
                : responseBody;

            throw new HttpRequestException(
                $"API trả về lỗi {(int)response.StatusCode} ({response.StatusCode}): {details}",
                null,
                response.StatusCode);
        }
    }
}
