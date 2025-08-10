using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace StrixBotAI.Integration
{
    /// <summary>
    /// ?? Investigador da API da Blaze
    /// Testa todos os endpoints possíveis para descobrir o que funciona
    /// </summary>
    public class BlazeApiInvestigator
    {
        private readonly HttpClient _httpClient;
        private string _accessToken = "";
        
        public BlazeApiInvestigator()
        {
            _httpClient = new HttpClient();
            ConfigureHeaders();
        }
        
        /// <summary>
        /// ?? Configura headers como um navegador real
        /// </summary>
        private void ConfigureHeaders()
        {
            _httpClient.DefaultRequestHeaders.Clear();
            
            // Headers essenciais
            _httpClient.DefaultRequestHeaders.Add("User-Agent", 
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json, text/plain, */*");
            _httpClient.DefaultRequestHeaders.Add("Accept-Language", "pt-BR,pt;q=0.9,en;q=0.8");
            _httpClient.DefaultRequestHeaders.Add("Origin", "https://blaze.bet.br");
            _httpClient.DefaultRequestHeaders.Add("Referer", "https://blaze.bet.br/");
            _httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "empty");
            _httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "cors");
            _httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-origin");
        }
        
        /// <summary>
        /// ?? Define o token de acesso
        /// </summary>
        public void SetAccessToken(string token)
        {
            _accessToken = token;
            
            // Remove Authorization anterior
            _httpClient.DefaultRequestHeaders.Remove("Authorization");
            
            // Adiciona novo token
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
            
            Console.WriteLine($"?? Token configurado: {token.Substring(0, 20)}...");
        }
        
        /// <summary>
        /// ?? Testa um endpoint específico
        /// </summary>
        public async Task<(bool Success, string Response, int StatusCode)> TestEndpoint(string endpoint)
        {
            try
            {
                Console.WriteLine($"?? Testando: {endpoint}");
                
                var response = await _httpClient.GetAsync(endpoint);
                var content = await response.Content.ReadAsStringAsync();
                var statusCode = (int)response.StatusCode;
                
                Console.WriteLine($"?? Status: {statusCode} {response.StatusCode}");
                
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"? Sucesso! Tamanho: {content.Length} chars");
                    
                    // Tenta fazer parse do JSON para verificar estrutura
                    try
                    {
                        var json = JsonDocument.Parse(content);
                        Console.WriteLine($"?? JSON válido com {json.RootElement.EnumerateObject().Count()} propriedades");
                    }
                    catch
                    {
                        Console.WriteLine($"?? Resposta não é JSON válido");
                    }
                }
                else
                {
                    Console.WriteLine($"? Falhou: {content}");
                }
                
                return (response.IsSuccessStatusCode, content, statusCode);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"?? Exceção: {ex.Message}");
                return (false, ex.Message, 0);
            }
        }
        
        /// <summary>
        /// ?? Testa todos os endpoints importantes
        /// </summary>
        public async Task<Dictionary<string, bool>> TestAllEndpoints()
        {
            var results = new Dictionary<string, bool>();
            
            var endpoints = new Dictionary<string, string>
            {
                // Autenticação e usuário
                ["Auth/Me"] = "https://blaze.bet.br/api/auth/me",
                ["User/Profile"] = "https://blaze.bet.br/api/user/profile",
                ["User/Balance"] = "https://blaze.bet.br/api/user/balance",
                ["User/Wallet"] = "https://blaze.bet.br/api/user/wallet",
                
                // Crash
                ["Crash/History"] = "https://blaze.bet.br/api/crash/history",
                ["Crash/Current"] = "https://blaze.bet.br/api/crash/current",
                ["Crash/Recent"] = "https://blaze.bet.br/api/crash/recent",
                
                // Double
                ["Double/History"] = "https://blaze.bet.br/api/double/history",
                ["Double/Current"] = "https://blaze.bet.br/api/double/current", 
                ["Double/Recent"] = "https://blaze.bet.br/api/double/recent",
                
                // Apostas
                ["Bets/History"] = "https://blaze.bet.br/api/bets/history",
                ["Bets/Active"] = "https://blaze.bet.br/api/bets/active",
                
                // Outros possíveis
                ["Games/Crash"] = "https://blaze.bet.br/api/games/crash",
                ["Games/Double"] = "https://blaze.bet.br/api/games/double",
                ["Socket/Info"] = "https://blaze.bet.br/api/socket/info"
            };
            
            Console.WriteLine($"?? Testando {endpoints.Count} endpoints...\n");
            
            foreach (var endpoint in endpoints)
            {
                var (success, response, statusCode) = await TestEndpoint(endpoint.Value);
                results[endpoint.Key] = success;
                
                // Se funcionou, mostra parte da resposta
                if (success && !string.IsNullOrEmpty(response))
                {
                    var preview = response.Length > 200 ? response.Substring(0, 200) + "..." : response;
                    Console.WriteLine($"?? Preview: {preview}");
                }
                
                Console.WriteLine("?".PadRight(50, '?'));
                
                // Delay entre requests para não sobrecarregar
                await Task.Delay(1000);
            }
            
            return results;
        }
        
        /// <summary>
        /// ?? Limpa recursos
        /// </summary>
        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
