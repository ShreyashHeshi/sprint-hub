using System.Net.Http.Json;
using System.Text.Json;

namespace Web.UI.Services
{
    public class ApiClient
    {
        private readonly HttpClient _http;
        public ApiClient(HttpClient http) => _http = http;

        public async Task<T?> GetAsync<T>(string url)
        {
            var res = await _http.GetAsync(url);
            if (!res.IsSuccessStatusCode) return default;
            return await res.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> PostAsync<T>(string url, object payload)
        {
            var res = await _http.PostAsJsonAsync(url, payload);
            if (!res.IsSuccessStatusCode) return default;
            return await res.Content.ReadFromJsonAsync<T>();
        }

        // Generic wrapper returning a value object
        public async Task<T?> PostAsync<T>(string url, object payload, JsonSerializerOptions? opts)
        {
            var res = await _http.PostAsJsonAsync(url, payload, opts);
            if (!res.IsSuccessStatusCode) return default;
            return await res.Content.ReadFromJsonAsync<T>(opts);
        }
    }
}
