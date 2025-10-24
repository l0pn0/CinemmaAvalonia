using CinemmaAvalonia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace CinemmaAvalonia.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5290") // 👈 базовый адрес один для всего проекта
            };
        }

        public async Task<HttpResponseMessage> LoginAsync(LoginDto login)
        {
            return await _httpClient.PostAsJsonAsync("/api/Users/login", login);
        }
    }
}
