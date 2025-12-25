using Web.UI.DTOs;

namespace Web.UI.Services
{
    public class TaskClientService
    {
        private readonly HttpClient _http;

        public TaskClientService(HttpClient http)
        {
            _http = http;
        }

        public async Task<TaskDto?> GetTaskAsync(Guid id)
        {
            var resp = await _http.GetFromJsonAsync<ApiResponse<TaskDto>>($"api/task/{id}");
            return resp?.Data;
        }

        public async Task<bool> UpdateTaskAsync(Guid id, UpdateTaskDto dto)
        {
            var res = await _http.PutAsJsonAsync($"api/task/{id}", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> AddCommentAsync(Guid id, CreateCommentDto dto)
        {
            var res = await _http.PostAsJsonAsync($"api/task/{id}/comments", dto);
            return res.IsSuccessStatusCode;
        }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public object? Errors { get; set; }
    }
}
