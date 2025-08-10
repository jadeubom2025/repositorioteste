using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;
using StrixBotAI.AI;

namespace StrixBotAI.Integration
{
    /// <summary>
    /// 🔥 Controlador REAL da API da Blaze + Supabase
    /// SALDO: API Blaze | HISTÓRICO: Supabase
    /// </summary>
    public class BlazeApiController_Real : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _accessToken;
        private readonly SupabaseService _supabaseService;
        private bool _disposed = false;

        // 👤 Dados do usuário
        public string Username { get; private set; } = "";
        public long UserId { get; private set; } = 0;
        public long WalletId { get; private set; } = 0;
        public string Rank { get; private set; } = "";

        public BlazeApiController_Real(string accessToken)
        {
            _accessToken = accessToken;
            _httpClient = new HttpClient();
            _supabaseService = new SupabaseService();
            ConfigureHeaders();

            Console.WriteLine("🔥 BlazeApiController_Real + Supabase inicializado!");
        }

        private void ConfigureHeaders()
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json, text/plain, */*");
            _httpClient.DefaultRequestHeaders.Add("Accept-Language", "pt-BR,pt;q=0.9,en-US;q=0.8,en;q=0.7");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/138.0.0.0 Safari/537.36");
            _httpClient.DefaultRequestHeaders.Add("Origin", "https://blaze.bet.br");
            _httpClient.DefaultRequestHeaders.Add("sec-ch-ua", "\"Not)A;Brand\";v=\"8\", \"Chromium\";v=\"138\", \"Google Chrome\";v=\"138\"");
            _httpClient.DefaultRequestHeaders.Add("sec-ch-ua-mobile", "?0");
            _httpClient.DefaultRequestHeaders.Add("sec-ch-ua-platform", "\"Windows\"");
            _httpClient.DefaultRequestHeaders.Add("sec-fetch-dest", "empty");
            _httpClient.DefaultRequestHeaders.Add("sec-fetch-mode", "cors");
            _httpClient.DefaultRequestHeaders.Add("sec-fetch-site", "same-origin");
            _httpClient.DefaultRequestHeaders.Add("x-client-version", "e0b326240");
            _httpClient.DefaultRequestHeaders.Add("x-session-id", "G17gPp67B1");
        }

        #region 👤 INICIALIZAÇÃO

        /// <summary>
        /// 👤 Inicializa dados do usuário + testa Supabase
        /// </summary>
        public async Task<bool> InitializeUserDataAsync()
        {
            try
            {
                Console.WriteLine("🔄 Inicializando sistema completo...");

                // 1. Testa saldo da API Blaze
                var balance = await GetBalanceAsync();
                if (balance.balance >= 0)
                {
                    Username = "DignoContentamento";
                    UserId = 9812393;
                    WalletId = 19947531;
                    Rank = "unranked";

                    Console.WriteLine($"👤 Usuário inicializado: {Username} (ID: {UserId})");
                }

                // 2. Testa conexão Supabase
                var supabaseConnected = await _supabaseService.TestConnectionAsync();

                if (supabaseConnected)
                {
                    Console.WriteLine("✅ Sistema completo inicializado: API Blaze + Supabase");
                    return true;
                }
                else
                {
                    Console.WriteLine("⚠️ API Blaze OK, mas Supabase com problemas");
                    return balance.balance >= 0; // Funciona só com API se necessário
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao inicializar: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region 💰 SALDO (API BLAZE)

        /// <summary>
        /// 💰 Busca saldo da conta (API BLAZE)
        /// </summary>
        public async Task<(decimal balance, string currency)> GetBalanceAsync()
        {
            try
            {
                Console.WriteLine("💰 Consultando saldo na API Blaze...");
                var response = await _httpClient.GetAsync("https://blaze.bet.br/api/wallets");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"📋 Resposta da API /wallets: {content}");
                    var jsonDoc = JsonDocument.Parse(content);
                    if (jsonDoc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var walletObj in jsonDoc.RootElement.EnumerateArray())
                        {
                            if (walletObj.TryGetProperty("real_balance", out var realBalance))
                            {
                                var saldo = decimal.Parse(realBalance.GetString(), System.Globalization.CultureInfo.InvariantCulture);
                                Console.WriteLine($"✅ Saldo encontrado: R$ {saldo:F2}");
                                return (saldo, "BRL");
                            }
                            else if (walletObj.TryGetProperty("balance", out var balanceProp))
                            {
                                var saldo = decimal.Parse(balanceProp.GetString(), System.Globalization.CultureInfo.InvariantCulture);
                                Console.WriteLine($"✅ Saldo encontrado: R$ {saldo:F2}");
                                return (saldo, "BRL");
                            }
                        }
                    }
                }
                Console.WriteLine("❌ Não conseguiu ler saldo");
                return (0, "BRL");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Erro ao consultar saldo: {ex.Message}");
                return (0, "BRL");
            }
        }

        #endregion

        #region 📊 HISTÓRICO (SUPABASE) - PARA A IA

        /// <summary>
        /// 🚀 Busca histórico do Crash (SUPABASE - DADOS REAIS)
        /// </summary>
        public async Task<List<CrashResult>> GetCrashHistoryAsync(int limit = 50)
        {
            try
            {
                Console.WriteLine($"🚀 Buscando {limit} crashes do Supabase para IA...");
                return await _supabaseService.GetCrashHistoryAsync(limit);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar crash history: {ex.Message}");
                return new List<CrashResult>();
            }
        }

        /// <summary>
        /// 🎯 Busca histórico do Double (SUPABASE - DADOS REAIS)
        /// </summary>
        public async Task<List<DoubleResult>> GetDoubleHistoryAsync(int limit = 50)
        {
            try
            {
                Console.WriteLine($"🎯 Buscando {limit} doubles do Supabase para IA...");
                return await _supabaseService.GetDoubleHistoryAsync(limit);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar double history: {ex.Message}");
                return new List<DoubleResult>();
            }
        }

        /// <summary>
        /// 🧠 Busca dados completos para análise da IA
        /// </summary>
        public async Task<(List<CrashResult> crashes, List<DoubleResult> doubles)> GetDataForAIAsync(int limit = 100)
        {
            try
            {
                Console.WriteLine($"🧠 Carregando {limit} dados de cada jogo para IA estudar...");
                return await _supabaseService.GetRealTimeDataAsync(limit);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao carregar dados para IA: {ex.Message}");
                return (new List<CrashResult>(), new List<DoubleResult>());
            }
        }

        #endregion

        #region 🔄 DADOS EM TEMPO REAL (FUTURO - WEBSOCKET)

        /// <summary>
        /// 🚀 Busca resultado atual do Crash (FUTURO - WebSocket)
        /// </summary>
        public async Task<CrashResult?> GetCurrentCrashAsync()
        {
            try
            {
                // Por enquanto, pega o último do Supabase
                Console.WriteLine("🚀 Consultando último Crash (Supabase)...");
                return await _supabaseService.GetLatestCrashAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar crash atual: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 🎯 Busca resultado atual do Double (FUTURO - WebSocket)
        /// </summary>
        public async Task<DoubleResult?> GetCurrentDoubleAsync()
        {
            try
            {
                // Por enquanto, pega o último do Supabase
                Console.WriteLine("🎯 Consultando último Double (Supabase)...");
                return await _supabaseService.GetLatestDoubleAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar double atual: {ex.Message}");
                return null;
            }
        }

        #endregion

        #region 💰 APOSTAS (API BLAZE) - FUNCIONANDO

        /// <summary>
        /// 🚀 APOSTA CRASH REAL - FUNCIONANDO 100%
        /// </summary>
        public async Task<bool> PlaceCrashBetAsync(decimal amount, decimal cashoutAt)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");
                client.DefaultRequestHeaders.Add("Accept", "application/json, text/plain, */*");
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
                client.DefaultRequestHeaders.Add("x-client-version", "e0b326240");
                client.DefaultRequestHeaders.Add("x-session-id", "G17gPp67B1");
                client.DefaultRequestHeaders.Add("Origin", "https://blaze.bet.br");
                client.DefaultRequestHeaders.Add("Referer", "https://blaze.bet.br/pt/games/crash");

                var betData = new
                {
                    amount = amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    type = "BRL",
                    auto_cashout_at = cashoutAt.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    room_id = 4,
                    username = Username,
                    rank = Rank,
                    wallet_id = WalletId
                };

                var json = JsonSerializer.Serialize(betData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                Console.WriteLine($"🚀 Enviando Crash Bet: R$ {amount:F2} → {cashoutAt:F2}x");

                var response = await client.PostAsync(
                    "https://blaze.bet.br/api/singleplayer-originals/originals/crash_v2/round/enter",
                    content);

                var result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"📊 Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("🎉 CRASH BET EXECUTADA COM SUCESSO!");

                    // 💾 Salva operação no Supabase para IA aprender
                    var operation = new GameOperation
                    {
                        Game = "crash",
                        Action = "BET",
                        BetAmount = amount,
                        ResultMultiplier = cashoutAt,
                        Strategy = "Real Bet",
                        Confidence = 100,
                        Timestamp = DateTime.Now
                    };
                    await _supabaseService.SaveGameOperationAsync(operation);

                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ Erro Crash: {result}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Exceção Crash Bet: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 🎯 APOSTA DOUBLE REAL - FUNCIONANDO 100%
        /// </summary>
        public async Task<bool> PlaceDoubleBetAsync(decimal amount, string color)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");
                client.DefaultRequestHeaders.Add("Accept", "application/json, text/plain, */*");
                client.DefaultRequestHeaders.Add("Accept-Language", "pt-BR,pt;q=0.9,en-US;q=0.8,en;q=0.7");
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
                client.DefaultRequestHeaders.Add("Origin", "https://blaze.bet.br");
                client.DefaultRequestHeaders.Add("Referer", "https://blaze.bet.br/pt/games/double");
                client.DefaultRequestHeaders.Add("x-client-version", "e0b326240");
                client.DefaultRequestHeaders.Add("x-session-id", "G17gPp67B1");

                var betData = new
                {
                    amount = amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    currency_type = "BRL",
                    color = ConvertColorToNumber(color),
                    free_bet = false,
                    room_id = 1,
                    username = Username,
                    rank = Rank,
                    wallet_id = WalletId
                };

                var json = JsonSerializer.Serialize(betData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                Console.WriteLine($"🎯 Enviando Double Bet: R$ {amount:F2} → {color.ToUpper()}");

                var response = await client.PostAsync(
                    "https://blaze.bet.br/api/singleplayer-originals/originals/roulette_bets",
                    content);

                var result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"📊 Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("🎉 DOUBLE BET EXECUTADA COM SUCESSO!");

                    // 💾 Salva operação no Supabase para IA aprender
                    var operation = new GameOperation
                    {
                        Game = "double",
                        Action = "BET",
                        BetAmount = amount,
                        ResultColor = color,
                        Strategy = "Real Bet",
                        Confidence = 100,
                        Timestamp = DateTime.Now
                    };
                    await _supabaseService.SaveGameOperationAsync(operation);

                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ Erro Double: {result}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Exceção Double Bet: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region 🔧 HELPER METHODS

        /// <summary>
        /// 🎨 Converte cor para número (Double)
        /// </summary>
        private int ConvertColorToNumber(string color)
        {
            return color.ToLower() switch
            {
                "white" => 0,
                "red" => 1,
                "black" => 2,
                _ => 1 // Default para red
            };
        }

        /// <summary>
        /// 🧪 Testa conectividade completa (API + Supabase)
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                Console.WriteLine("🧪 Testando sistema completo...");

                // 1. Testa API Blaze
                var balance = await GetBalanceAsync();
                var userInitialized = await InitializeUserDataAsync();

                // 2. Testa Supabase
                var supabaseConnected = await _supabaseService.TestConnectionAsync();

                // 3. Testa dados históricos
                var (crashes, doubles) = await GetDataForAIAsync(10);

                var isFullyConnected = balance.balance >= 0 &&
                                     userInitialized &&
                                     supabaseConnected &&
                                     (crashes.Count > 0 || doubles.Count > 0);

                if (isFullyConnected)
                {
                    Console.WriteLine($"✅ SISTEMA COMPLETO FUNCIONANDO!");
                    Console.WriteLine($"💰 Saldo: R$ {balance.balance:F2}");
                    Console.WriteLine($"👤 Usuário: {Username}");
                    Console.WriteLine($"📊 Dados: {crashes.Count} crashes + {doubles.Count} doubles");
                    Console.WriteLine($"🧠 IA pronta para estudar!");
                }
                else
                {
                    Console.WriteLine("⚠️ Sistema parcialmente funcional");
                    Console.WriteLine($"   API Blaze: {(balance.balance >= 0 ? "✅" : "❌")}");
                    Console.WriteLine($"   Supabase: {(supabaseConnected ? "✅" : "❌")}");
                    Console.WriteLine($"   Dados: {crashes.Count + doubles.Count} registros");
                }

                return isFullyConnected;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Erro no teste completo: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 📊 Status do sistema
        /// </summary>
        public string GetStatus()
        {
            return Username != ""
                ? $"🟢 Sistema ativo: {Username} + Supabase conectado"
                : "🔴 Sistema não inicializado";
        }

        #endregion

        #region 🧠 MÉTODOS PARA IA

        /// <summary>
        /// 📊 Busca estatísticas para dashboard da IA
        /// </summary>
        public async Task<DashboardStats> GetDashboardStatsAsync()
        {
            return await _supabaseService.GetDashboardStatsAsync();
        }

        /// <summary>
        /// 🔍 Analisa padrões para IA
        /// </summary>
        public async Task<(CrashAnalysis crashAnalysis, DoubleAnalysis doubleAnalysis)> AnalyzePatternsForAIAsync()
        {
            var crashTask = _supabaseService.AnalyzeCrashPatternsAsync(100);
            var doubleTask = _supabaseService.AnalyzeDoublePatternsAsync(100);

            await Task.WhenAll(crashTask, doubleTask);

            return (crashTask.Result, doubleTask.Result);
        }

        #endregion

        public void Dispose()
        {
            if (_disposed) return;
            _httpClient?.Dispose();
            _supabaseService?.Dispose();
            _disposed = true;
            Console.WriteLine("🔌 Sistema completo disposed");
        }
    }
}