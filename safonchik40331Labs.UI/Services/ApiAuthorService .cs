using System.Net.Http;
using System.Net.Http.Json;
using safonchik40331Labs.Domain.Entites;
using safonchik40331Labs.Domain.Models;

namespace safonchik40331Labs.UI.Services
{
    public class ApiAuthorService : IAuthorService
    {
        private readonly HttpClient httpClient;
        public ApiAuthorService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<ResponseData<List<Author>>> GetAuthorListAsync()
        {
            // Используем относительный путь, а не BaseAddress
            var result = await httpClient.GetAsync("api/authors");
            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<List<Author>>>();
            }
            return ResponseData<List<Author>>.Error("Ошибка чтения API");
        }
    }
}
