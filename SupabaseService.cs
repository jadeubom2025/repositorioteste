using StrixBotAI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StrixBotAI.Services
{
    /// <summary>
    /// 🔌 Serviço de conexão com Supabase - VERSÃO FUNCIONANDO
    /// Lê dados históricos REAIS para a IA estudar e aprender
    /// </summary>
    public class SupabaseService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://qbwkjlhdnwtjukahvflq.supabase.co/rest/v1/";
        private readonly string _apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InFid2tqbGhkbnd0anVrYWh2ZmxxIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTQzNDEwMDQsImV4cCI6MjA2OTkxNzAwNH0.QMF5nEU22xbHOm5AYekuOZD5RJbF3WcIPEy1q5SoWJw";
        private readonly JsonSerializerOptions _jsonOptions;

        public SupabaseService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("apikey", _apiKey);
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                PropertyNameCaseInsensitive = true
            };

            Console.WriteLine("🔌 SupabaseService inicializado - Pronto para ler histórico!");
        }

        #region 🧪 TESTE DE CONEXÃO

        /// <summary>
        /// 🧪 Testa conexão com Supabase
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                Console.WriteLine("🧪 Testando conexão com Supabase...");

                // Testa com uma query simples
                var response = await _httpClient.GetAsync($"{_baseUrl}crash_history?select=count&limit=1");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"✅ Supabase conectado! Resposta: {content}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ Erro na conexão: {response.StatusCode}");
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"📋 Erro: {errorContent}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Exceção ao testar Supabase: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region 🚀 CRASH DATA METHODS - FUNCIONANDO

        /// <summary>
        /// 🚀 Busca histórico REAL do Crash (últimos 7 dias)
        /// </summary>
        public async Task<List<CrashResult>> GetCrashHistoryAsync(int limit = 100)
        {
            try
            {
                Console.WriteLine($"🚀 Buscando {limit} resultados de Crash do Supabase...");

                var response = await _httpClient.GetStringAsync(
                    $"{_baseUrl}crash_history?select=*&order=created_at.desc&limit={limit}");

                Console.WriteLine($"📥 Resposta Crash recebida: {response.Length} caracteres");

                var results = JsonSerializer.Deserialize<List<CrashResult>>(response, _jsonOptions);

                if (results != null && results.Count > 0)
                {
                    Console.WriteLine($"✅ {results.Count} crashes carregados do Supabase");
                    Console.WriteLine($"🎯 Último crash: {results[0].CrashPoint:F2}x às {results[0].CreatedAt:HH:mm:ss}");
                    Console.WriteLine($"📊 Faixa de multiplicadores: {results.Min(c => c.CrashPoint):F2}x - {results.Max(c => c.CrashPoint):F2}x");

                    return results;
                }
                else
                {
                    Console.WriteLine("⚠️ Nenhum crash encontrado no Supabase");
                    return new List<CrashResult>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar crash history: {ex.Message}");
                Console.WriteLine($"📋 Stack: {ex.StackTrace}");
                return new List<CrashResult>();
            }
        }

        /// <summary>
        /// 🚀 Busca último resultado do Crash
        /// </summary>
        public async Task<CrashResult?> GetLatestCrashAsync()
        {
            try
            {
                Console.WriteLine("🔍 Buscando último crash...");

                var response = await _httpClient.GetStringAsync(
                    $"{_baseUrl}crash_history?select=*&order=created_at.desc&limit=1");

                var results = JsonSerializer.Deserialize<List<CrashResult>>(response, _jsonOptions);

                if (results?.Count > 0)
                {
                    var latest = results[0];
                    Console.WriteLine($"🎯 Último crash: {latest.CrashPoint:F2}x às {latest.CreatedAt:HH:mm:ss}");
                    return latest;
                }

                Console.WriteLine("⚠️ Nenhum crash encontrado");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar último crash: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 🚀 Busca crashes por período específico
        /// </summary>
        public async Task<List<CrashResult>> GetCrashHistoryByPeriodAsync(DateTime from, DateTime to)
        {
            try
            {
                var fromStr = from.ToString("yyyy-MM-ddTHH:mm:ss");
                var toStr = to.ToString("yyyy-MM-ddTHH:mm:ss");

                Console.WriteLine($"📅 Buscando crashes de {fromStr} até {toStr}");

                var response = await _httpClient.GetStringAsync(
                    $"{_baseUrl}crash_history?select=*&created_at=gte.{fromStr}&created_at=lte.{toStr}&order=created_at.desc");

                var results = JsonSerializer.Deserialize<List<CrashResult>>(response, _jsonOptions);

                if (results != null)
                {
                    Console.WriteLine($"📊 {results.Count} crashes encontrados no período");
                    return results;
                }

                return new List<CrashResult>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar crash por período: {ex.Message}");
                return new List<CrashResult>();
            }
        }

        #endregion

        #region 🎯 DOUBLE DATA METHODS - FUNCIONANDO

        /// <summary>
        /// 🎯 Busca histórico REAL do Double (últimos 7 dias)
        /// </summary>
        public async Task<List<DoubleResult>> GetDoubleHistoryAsync(int limit = 100)
        {
            try
            {
                Console.WriteLine($"🎯 Buscando {limit} resultados de Double do Supabase...");

                var response = await _httpClient.GetStringAsync(
                    $"{_baseUrl}double_history?select=*&order=created_at.desc&limit={limit}");

                Console.WriteLine($"📥 Resposta Double recebida: {response.Length} caracteres");

                var results = JsonSerializer.Deserialize<List<DoubleResult>>(response, _jsonOptions);

                if (results != null && results.Count > 0)
                {
                    Console.WriteLine($"✅ {results.Count} doubles carregados do Supabase");

                    var redCount = results.Count(d => d.IsRed);
                    var blackCount = results.Count(d => d.IsBlack);
                    var whiteCount = results.Count(d => d.IsWhite);

                    Console.WriteLine($"🎯 Último double: {results[0].Roll} {results[0].ColorEmoji} às {results[0].CreatedAt:HH:mm:ss}");
                    Console.WriteLine($"📊 Distribuição: 🔴{redCount} ⚫{blackCount} ⚪{whiteCount}");

                    return results;
                }
                else
                {
                    Console.WriteLine("⚠️ Nenhum double encontrado no Supabase");
                    return new List<DoubleResult>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar double history: {ex.Message}");
                Console.WriteLine($"📋 Stack: {ex.StackTrace}");
                return new List<DoubleResult>();
            }
        }

        /// <summary>
        /// 🎯 Busca último resultado do Double
        /// </summary>
        public async Task<DoubleResult?> GetLatestDoubleAsync()
        {
            try
            {
                Console.WriteLine("🔍 Buscando último double...");

                var response = await _httpClient.GetStringAsync(
                    $"{_baseUrl}double_history?select=*&order=created_at.desc&limit=1");

                var results = JsonSerializer.Deserialize<List<DoubleResult>>(response, _jsonOptions);

                if (results?.Count > 0)
                {
                    var latest = results[0];
                    Console.WriteLine($"🎯 Último double: {latest.Roll} {latest.ColorEmoji} às {latest.CreatedAt:HH:mm:ss}");
                    return latest;
                }

                Console.WriteLine("⚠️ Nenhum double encontrado");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar último double: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 🎯 Busca doubles por período específico
        /// </summary>
        public async Task<List<DoubleResult>> GetDoubleHistoryByPeriodAsync(DateTime from, DateTime to)
        {
            try
            {
                var fromStr = from.ToString("yyyy-MM-ddTHH:mm:ss");
                var toStr = to.ToString("yyyy-MM-ddTHH:mm:ss");

                Console.WriteLine($"📅 Buscando doubles de {fromStr} até {toStr}");

                var response = await _httpClient.GetStringAsync(
                    $"{_baseUrl}double_history?select=*&created_at=gte.{fromStr}&created_at=lte.{toStr}&order=created_at.desc");

                var results = JsonSerializer.Deserialize<List<DoubleResult>>(response, _jsonOptions);

                if (results != null)
                {
                    Console.WriteLine($"📊 {results.Count} doubles encontrados no período");
                    return results;
                }

                return new List<DoubleResult>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar double por período: {ex.Message}");
                return new List<DoubleResult>();
            }
        }

        #endregion

        #region 🔄 DADOS PARA IA - PRINCIPAIS MÉTODOS

        /// <summary>
        /// 🧠 Busca dados completos para análise da IA
        /// </summary>
        public async Task<(List<CrashResult> crashes, List<DoubleResult> doubles)> GetRealTimeDataAsync(int limit = 50)
        {
            try
            {
                Console.WriteLine($"🧠 IA solicitando {limit} dados de cada jogo...");

                var crashTask = GetCrashHistoryAsync(limit);
                var doubleTask = GetDoubleHistoryAsync(limit);

                await Task.WhenAll(crashTask, doubleTask);

                var crashes = crashTask.Result;
                var doubles = doubleTask.Result;

                Console.WriteLine($"📊 IA recebeu: {crashes.Count} crashes + {doubles.Count} doubles");

                return (crashes, doubles);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar dados para IA: {ex.Message}");
                return (new List<CrashResult>(), new List<DoubleResult>());
            }
        }

        /// <summary>
        /// 📊 Análise rápida para dashboard IA
        /// </summary>
        public async Task<DashboardStats> GetDashboardStatsAsync()
        {
            try
            {
                Console.WriteLine("📊 Gerando estatísticas para dashboard...");

                var today = DateTime.Today;
                var crashToday = await GetCrashHistoryByPeriodAsync(today, DateTime.Now);
                var doubleToday = await GetDoubleHistoryByPeriodAsync(today, DateTime.Now);

                var stats = new DashboardStats
                {
                    CrashCount24h = crashToday.Count,
                    DoubleCount24h = doubleToday.Count,
                    CrashAvgMultiplier = crashToday.Count > 0 ? crashToday.Average(c => c.CrashPoint) : 0,
                    DoubleWhiteCount = doubleToday.Count(d => d.IsWhite),
                    LastCrash = await GetLatestCrashAsync(),
                    LastDouble = await GetLatestDoubleAsync(),
                    UpdatedAt = DateTime.Now
                };

                Console.WriteLine($"📈 Stats: {stats.StatusText}");
                return stats;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao gerar stats: {ex.Message}");
                return new DashboardStats();
            }
        }

        #endregion

        #region 🧪 ANÁLISE INTELIGENTE PARA IA

        /// <summary>
        /// 🔍 Analisa padrões do Crash para IA
        /// </summary>
        public async Task<CrashAnalysis> AnalyzeCrashPatternsAsync(int limit = 100)
        {
            try
            {
                Console.WriteLine($"🔍 Analisando padrões de {limit} crashes...");

                var crashes = await GetCrashHistoryAsync(limit);

                if (crashes.Count == 0)
                {
                    Console.WriteLine("⚠️ Sem dados para análise de crash");
                    return new CrashAnalysis();
                }

                var lowCrashes = crashes.Count(c => c.CrashPoint < 2.0m);
                var mediumCrashes = crashes.Count(c => c.CrashPoint >= 2.0m && c.CrashPoint < 10.0m);
                var highCrashes = crashes.Count(c => c.CrashPoint >= 10.0m);

                var analysis = new CrashAnalysis
                {
                    TotalCrashes = crashes.Count,
                    LowMultipliers = lowCrashes,
                    MediumMultipliers = mediumCrashes,
                    HighMultipliers = highCrashes,
                    AverageMultiplier = crashes.Average(c => c.CrashPoint),
                    MaxMultiplier = crashes.Max(c => c.CrashPoint),
                    MinMultiplier = crashes.Min(c => c.CrashPoint),
                    LowPercentage = (lowCrashes * 100.0m) / crashes.Count,
                    RecentCrashes = crashes.Take(10).ToList(),
                    AnalyzedAt = DateTime.Now
                };

                Console.WriteLine($"📊 Análise Crash: {analysis.TrendStatus}");
                Console.WriteLine($"📈 Baixos: {analysis.LowPercentage:F1}% | Médios: {mediumCrashes} | Altos: {highCrashes}");

                return analysis;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise de crash: {ex.Message}");
                return new CrashAnalysis();
            }
        }

        /// <summary>
        /// 🔍 Analisa padrões do Double para IA
        /// </summary>
        public async Task<DoubleAnalysis> AnalyzeDoublePatternsAsync(int limit = 100)
        {
            try
            {
                Console.WriteLine($"🔍 Analisando padrões de {limit} doubles...");

                var doubles = await GetDoubleHistoryAsync(limit);

                if (doubles.Count == 0)
                {
                    Console.WriteLine("⚠️ Sem dados para análise de double");
                    return new DoubleAnalysis();
                }

                var redCount = doubles.Count(d => d.IsRed);
                var blackCount = doubles.Count(d => d.IsBlack);
                var whiteCount = doubles.Count(d => d.IsWhite);

                var analysis = new DoubleAnalysis
                {
                    TotalRounds = doubles.Count,
                    RedCount = redCount,
                    BlackCount = blackCount,
                    WhiteCount = whiteCount,
                    RedPercentage = (redCount * 100.0m) / doubles.Count,
                    BlackPercentage = (blackCount * 100.0m) / doubles.Count,
                    WhitePercentage = (whiteCount * 100.0m) / doubles.Count,
                    LastSequence = doubles.Take(10).Select(d => d.Color).ToList(),
                    RecentDoubles = doubles.Take(10).ToList(),
                    AnalyzedAt = DateTime.Now
                };

                Console.WriteLine($"📊 Análise Double: {analysis.ColorBalance}");
                Console.WriteLine($"🎨 Red: {analysis.RedPercentage:F1}% | Black: {analysis.BlackPercentage:F1}% | White: {analysis.WhitePercentage:F1}%");
                Console.WriteLine($"💡 Sugestão: {analysis.SuggestedColor}");

                return analysis;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise de double: {ex.Message}");
                return new DoubleAnalysis();
            }
        }

        #endregion

        #region 💾 SALVAR DADOS IA

        /// <summary>
        /// 💾 Salva decisão da IA no histórico
        /// </summary>
        public async Task<bool> SaveGameOperationAsync(GameOperation operation)
        {
            try
            {
                var data = new
                {
                    game = operation.Game,
                    action = operation.Action,
                    bet_amount = operation.BetAmount,
                    result_multiplier = operation.ResultMultiplier,
                    result_color = operation.ResultColor,
                    won = operation.Won,
                    profit = operation.Profit,
                    strategy = operation.Strategy,
                    confidence = operation.Confidence,
                    created_at = operation.Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                };

                var json = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}game_operations", content);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"💾 Operação salva: {operation.DisplayText}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ Erro ao salvar operação: {await response.Content.ReadAsStringAsync()}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao salvar operação: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 🔗 Salva padrão descoberto pela IA
        /// </summary>
        public async Task<bool> SaveCrossGamePatternAsync(CrossGamePattern pattern)
        {
            try
            {
                var data = new
                {
                    pattern_name = pattern.PatternName,
                    description = pattern.Description,
                    success_rate = pattern.SuccessRate,
                    times_detected = pattern.TimesDetected,
                    times_successful = pattern.TimesSuccessful,
                    predicted_game = pattern.PredictedGame,
                    predicted_action = pattern.PredictedAction,
                    predicted_value = pattern.PredictedValue,
                    confidence = pattern.Confidence,
                    created_at = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                };

                var json = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}cross_game_patterns", content);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"🧠 Padrão IA salvo: {pattern.PatternName}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ Erro ao salvar padrão: {await response.Content.ReadAsStringAsync()}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao salvar padrão: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 💾 Salva padrão matemático detectado pela IA
        /// </summary>
        public async Task<bool> SaveMathematicalPatternAsync(MathematicalPattern pattern)
        {
            try
            {
                var data = new
                {
                    pattern_name = pattern.PatternName,
                    description = pattern.Description,
                    predicted_game = pattern.PredictedGame,
                    confidence = pattern.Confidence,
                    is_valid = pattern.IsValid,
                    detected_at = pattern.DetectedAt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                    last_seen = pattern.LastSeen.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                    times_detected = pattern.TimesDetected,
                    successful_predictions = pattern.SuccessfulPredictions,
                    success_rate = pattern.SuccessRate,
                    parameters = JsonSerializer.Serialize(pattern.Parameters, _jsonOptions),
                    trigger_conditions = JsonSerializer.Serialize(pattern.TriggerConditions, _jsonOptions),
                    historical_values = JsonSerializer.Serialize(pattern.HistoricalValues, _jsonOptions),
                    version = pattern.Version,
                    features = JsonSerializer.Serialize(pattern.Features, _jsonOptions)
                };
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_baseUrl + "mathematical_patterns", content);
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"💾 Padrão matemático salvo: {pattern.PatternName}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ Erro ao salvar padrão matemático: {await response.Content.ReadAsStringAsync()}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao salvar padrão matemático: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 💾 Salva decisão/autonomia da IA
        /// </summary>
        public async Task<bool> SaveAIDecisionAsync(AIDecision decision)
        {
            try
            {
                var data = new
                {
                    game = decision.Game,
                    action = decision.Action,
                    confidence = decision.Confidence,
                    reasoning = decision.Reasoning,
                    target_multiplier = decision.TargetMultiplier,
                    color = decision.Color,
                    decision_time = decision.DecisionTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                    opportunity_type = decision.OpportunityType,
                    result = decision.Result,
                    profit = decision.Profit,
                    should_execute = decision.ShouldExecute,
                    bet_amount = decision.BetAmount
                };
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_baseUrl + "ai_decisions", content);
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"💾 Decisão IA salva: {decision.DisplayText}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ Erro ao salvar decisão IA: {await response.Content.ReadAsStringAsync()}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao salvar decisão IA: {ex.Message}");
                return false;
            }
        }

        #endregion

        public void Dispose()
        {
            _httpClient?.Dispose();
            Console.WriteLine("🔌 SupabaseService disposed");
        }
    }
}