using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using StrixBotAI.Models;

namespace StrixBotAI.Services
{
    /// <summary>
    /// Serviço de integração direta com a API Blaze
    /// </summary>
    public class BlazeApiService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private string _accessToken;
        private DateTime _lastRequestTime = DateTime.MinValue;
        private readonly TimeSpan _rateLimit = TimeSpan.FromSeconds(2);
        private readonly JsonSerializerOptions _jsonOptions;

        public BlazeApiService(string accessToken)
        {
            _accessToken = accessToken;
            _httpClient = new HttpClient();
            ConfigureHeaders();
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        private void ConfigureHeaders()
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Accept: application/json Origin: https://blaze.bet.br Referer: https://blaze.bet.br/");
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Add("Origin", "https://blaze.bet.br");
            _httpClient.DefaultRequestHeaders.Add("Referer", "https://blaze.bet.br/");
        }

        private async Task<HttpResponseMessage> SendRequestAsync(Func<Task<HttpResponseMessage>> requestFunc, int retryCount = 3)
        {
            for (int i = 0; i < retryCount; i++)
            {
                // Rate limiting
                var wait = _rateLimit - (DateTime.Now - _lastRequestTime);
                if (wait > TimeSpan.Zero)
                    await Task.Delay(wait);
                _lastRequestTime = DateTime.Now;
                try
                {
                    var response = await requestFunc();
                    if (response.IsSuccessStatusCode)
                        return response;
                    if ((int)response.StatusCode >= 500)
                        continue; // Retry on server error
                    return response;
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"[BlazeApiService] Erro de rede: {ex.Message}");
                    await Task.Delay(1000);
                }
            }
            throw new Exception("Falha ao comunicar com a API Blaze após múltiplas tentativas.");
        }

        public async Task<UserBalance> GetBalanceAsync()
        {
            var response = await SendRequestAsync(() => _httpClient.GetAsync("https://blaze.bet.br/api/user/balance"));
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erro ao obter saldo: {content}");
            return JsonSerializer.Deserialize<UserBalance>(content, _jsonOptions) ?? new UserBalance();
        }

        public async Task<List<CrashResult>> GetCrashHistoryAsync(int limit = 100)
        {
            var response = await SendRequestAsync(() => _httpClient.GetAsync($"https://blaze.bet.br/api/crash/history?limit={limit}"));
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erro ao obter histórico Crash: {content}");
            return JsonSerializer.Deserialize<List<CrashResult>>(content, _jsonOptions) ?? new List<CrashResult>();
        }

        public async Task<List<DoubleResult>> GetDoubleHistoryAsync(int limit = 100)
        {
            var response = await SendRequestAsync(() => _httpClient.GetAsync($"https://blaze.bet.br/api/double/history?limit={limit}"));
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erro ao obter histórico Double: {content}");
            return JsonSerializer.Deserialize<List<DoubleResult>>(content, _jsonOptions) ?? new List<DoubleResult>();
        }

        public async Task<CrashResult?> GetCurrentCrashAsync()
        {
            var response = await SendRequestAsync(() => _httpClient.GetAsync("https://blaze.bet.br/api/crash/current"));
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erro ao obter Crash atual: {content}");
            return JsonSerializer.Deserialize<CrashResult>(content, _jsonOptions);
        }

        public async Task<DoubleResult?> GetCurrentDoubleAsync()
        {
            var response = await SendRequestAsync(() => _httpClient.GetAsync("https://blaze.bet.br/api/double/current"));
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erro ao obter Double atual: {content}");
            return JsonSerializer.Deserialize<DoubleResult>(content, _jsonOptions);
        }

        public async Task<bool> PlaceCrashBetAsync(decimal value, decimal cashout)
        {
            var data = new { amount = value, auto_cashout = cashout };
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await SendRequestAsync(() => _httpClient.PostAsync("https://blaze.bet.br/api/crash/bet", content));
            var respContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Erro ao apostar Crash: {respContent}");
                return false;
            }
            return true;
        }

        public async Task<bool> PlaceDoubleBetAsync(decimal value, string color)
        {
            var data = new { amount = value, color = color };
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await SendRequestAsync(() => _httpClient.PostAsync("https://blaze.bet.br/api/double/bet", content));
            var respContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Erro ao apostar Double: {respContent}");
                return false;
            }
            return true;
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    /// <summary>
    /// Modelo para saldo do usuário
    /// </summary>
    public class UserBalance
    {
        public decimal balance { get; set; }
    }
}
