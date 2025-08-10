using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;
using StrixBotAI.AI; // Para SmartPatternValidator

namespace StrixBotAI.Services
{
    /// <summary>
    /// 🔥 HÍBRIDO INTELIGENTE: Supabase + WebSocket + Validação de Padrões
    /// ✅ Filtra spam do WebSocket
    /// ✅ Valida padrões com histórico real
    /// ✅ Só gera oportunidades estatisticamente significantes
    /// </summary>
    public class HybridDataService : IDisposable
    {
        private readonly SupabaseService _supabaseService;
        private readonly StrixWebSocketService _webSocketService;
        private readonly SmartPatternValidator _smartValidator; // ⭐ NOVO

        // 📊 Cache inteligente (sem duplicatas)
        private List<CrashResult> _crashCache = new();
        private List<DoubleResult> _doubleCache = new();
        private DateTime _lastCacheUpdate = DateTime.MinValue;

        // 🎯 Eventos para a IA (agora só com padrões validados)
        public event EventHandler<CrashResult>? OnNewCrashResult;
        public event EventHandler<DoubleResult>? OnNewDoubleResult;
        public event EventHandler<GameTiming>? OnGameTimingUpdate;
        public event EventHandler<ValidatedOpportunity>? OnValidatedOpportunity; // ⭐ NOVO

        // ⏰ Controle de timing
        private bool _crashCanBet = false;
        private bool _doubleCanBet = false;

        public HybridDataService()
        {
            _supabaseService = new SupabaseService();
            _webSocketService = StrixWebSocketService.GetInstance();
            _smartValidator = new SmartPatternValidator(_supabaseService, this); // ⭐ NOVO

            // 📡 Conecta eventos do WebSocket
            _webSocketService.OnCrashResult += OnWebSocketCrashResult;
            _webSocketService.OnDoubleResult += OnWebSocketDoubleResult;
            _webSocketService.OnGameTiming += OnWebSocketGameTiming;

            // 🧠 Conecta eventos do validador inteligente
            _smartValidator.OnValidatedOpportunity += OnSmartValidatedOpportunity;
            _smartValidator.OnValidatedOpportunity += OnSmartValidatedOpportunityCompat; // Para compatibilidade

            Console.WriteLine("🔥 HybridDataService INTELIGENTE inicializado!");
        }

        #region 🚀 INICIALIZAÇÃO

        /// <summary>
        /// 🔌 Inicializa sistema híbrido completo com validação inteligente
        /// </summary>
        public async Task<bool> InitializeAsync()
        {
            try
            {
                Console.WriteLine("🔄 Inicializando sistema híbrido INTELIGENTE...");

                // 1. Testa Supabase
                var supabaseOk = await _supabaseService.TestConnectionAsync();
                if (!supabaseOk)
                {
                    Console.WriteLine("⚠️ Supabase com problemas, continuando só com WebSocket");
                }

                // 2. Conecta WebSocket
                var webSocketOk = await _webSocketService.ConnectAsync();
                if (!webSocketOk)
                {
                    Console.WriteLine("❌ Falha no WebSocket - sistema híbrido comprometido");
                    return false;
                }

                // 3. ⭐ INICIALIZA VALIDADOR INTELIGENTE
                await _smartValidator.InitializeAsync();

                // 4. Carrega cache inicial do Supabase
                await LoadInitialCache();

                // 5. Inicia captura em tempo real
                _webSocketService.StartCapture();

                Console.WriteLine("✅ Sistema híbrido INTELIGENTE inicializado com sucesso!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao inicializar híbrido: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 📥 Carrega cache inicial do Supabase
        /// </summary>
        private async Task LoadInitialCache()
        {
            try
            {
                Console.WriteLine("📥 Carregando cache inicial do Supabase...");

                var (crashes, doubles) = await _supabaseService.GetRealTimeDataAsync(200);

                _crashCache = crashes.OrderByDescending(c => c.CreatedAt).ToList();
                _doubleCache = doubles.OrderByDescending(d => d.CreatedAt).ToList();
                _lastCacheUpdate = DateTime.Now;

                Console.WriteLine($"📊 Cache carregado: {crashes.Count} crashes + {doubles.Count} doubles");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao carregar cache: {ex.Message}");
            }
        }

        #endregion

        #region 📡 EVENTOS WEBSOCKET - COM FILTRO INTELIGENTE

        /// <summary>
        /// 🚀 Novo resultado de Crash via WebSocket - AGORA COM FILTRO
        /// </summary>
        private async void OnWebSocketCrashResult(object? sender, CrashResult crashResult)
        {
            try
            {
                // ⭐ PROCESSA COM VALIDADOR INTELIGENTE (filtra spam automaticamente)
                await _smartValidator.ProcessCrashResult(crashResult);

                // Só adiciona ao cache se for resultado único válido
                if (IsUniqueCrashResult(crashResult))
                {
                    _crashCache.Insert(0, crashResult);

                    // Limita cache (últimos 500)
                    if (_crashCache.Count > 500)
                    {
                        _crashCache = _crashCache.Take(500).ToList();
                    }

                    // Notifica IA apenas com resultados únicos
                    OnNewCrashResult?.Invoke(this, crashResult);

                    Console.WriteLine($"🚀 CRASH ÚNICO: {crashResult.CrashPoint:F2}x adicionado ao cache");
                }
                else
                {
                    Console.WriteLine($"🔒 Crash spam filtrado: {crashResult.CrashPoint:F2}x");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao processar crash: {ex.Message}");
            }
        }

        /// <summary>
        /// 🎯 Novo resultado de Double via WebSocket - AGORA COM FILTRO
        /// </summary>
        private async void OnWebSocketDoubleResult(object? sender, DoubleResult doubleResult)
        {
            try
            {
                // ⭐ PROCESSA COM VALIDADOR INTELIGENTE (filtra spam automaticamente)
                await _smartValidator.ProcessDoubleResult(doubleResult);

                // Só adiciona ao cache se for resultado único válido
                if (IsUniqueDoubleResult(doubleResult))
                {
                    _doubleCache.Insert(0, doubleResult);

                    // Limita cache (últimos 500)
                    if (_doubleCache.Count > 500)
                    {
                        _doubleCache = _doubleCache.Take(500).ToList();
                    }

                    // Notifica IA apenas com resultados únicos
                    OnNewDoubleResult?.Invoke(this, doubleResult);

                    Console.WriteLine($"🎯 DOUBLE ÚNICO: {doubleResult.Color} ({doubleResult.Roll}) adicionado ao cache");
                }
                else
                {
                    Console.WriteLine($"🔒 Double spam filtrado: {doubleResult.Color} ({doubleResult.Roll})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao processar double: {ex.Message}");
            }
        }

        /// <summary>
        /// ⏰ Atualização de timing - sem mudanças
        /// </summary>
        private void OnWebSocketGameTiming(object? sender, GameTiming timing)
        {
            try
            {
                // Atualiza controle de timing
                if (timing.Game == "crash")
                {
                    _crashCanBet = timing.CanBet;
                }
                else if (timing.Game == "double")
                {
                    _doubleCanBet = timing.CanBet;
                }

                // Notifica IA sobre timing
                OnGameTimingUpdate?.Invoke(this, timing);

                Console.WriteLine($"⏰ TIMING: {timing.DisplayText}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao processar timing: {ex.Message}");
            }
        }

        /// <summary>
        /// 🧠 Oportunidade validada pelo sistema inteligente
        /// </summary>
        private void OnSmartValidatedOpportunity(object? sender, ValidatedOpportunity validatedOpportunity)
        {
            try
            {
                Console.WriteLine($"✅ OPORTUNIDADE VALIDADA: {validatedOpportunity.DisplayText}");
                Console.WriteLine($"📊 Validação: {validatedOpportunity.ValidationData.DisplayText}");

                // Notifica IA com oportunidade VALIDADA
                OnValidatedOpportunity?.Invoke(this, validatedOpportunity);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na oportunidade validada: {ex.Message}");
            }
        }

        #endregion

        #region 🔍 FILTROS DE UNICIDADE

        /// <summary>
        /// 🚀 Verifica se é um crash único (não spam)
        /// </summary>
        private bool IsUniqueCrashResult(CrashResult crashResult)
        {
            // Verifica se já existe resultado muito similar no cache recente
            var recentCrashes = _crashCache.Take(5).ToList();

            foreach (var recent in recentCrashes)
            {
                // Se multiplicador igual e tempo muito próximo = spam
                if (Math.Abs(recent.CrashPoint - crashResult.CrashPoint) < 0.01m &&
                    Math.Abs((recent.CreatedAt - crashResult.CreatedAt).TotalSeconds) < 5)
                {
                    return false; // É spam
                }
            }

            return true; // É único
        }

        /// <summary>
        /// 🎯 Verifica se é um double único (não spam)
        /// </summary>
        private bool IsUniqueDoubleResult(DoubleResult doubleResult)
        {
            // Verifica se já existe resultado muito similar no cache recente
            var recentDoubles = _doubleCache.Take(5).ToList();

            foreach (var recent in recentDoubles)
            {
                // Se roll igual e tempo muito próximo = spam
                if (recent.Roll == doubleResult.Roll &&
                    recent.Color == doubleResult.Color &&
                    Math.Abs((recent.CreatedAt - doubleResult.CreatedAt).TotalSeconds) < 5)
                {
                    return false; // É spam
                }
            }

            return true; // É único
        }

        #endregion

        #region 📊 MÉTODOS PÚBLICOS PARA IA

        /// <summary>
        /// 📈 Retorna histórico completo para IA (Supabase + Cache filtrado)
        /// </summary>
        public async Task<(List<CrashResult> crashes, List<DoubleResult> doubles)> GetCompleteHistoryForAIAsync(int limit = 500)
        {
            try
            {
                // 1. Pega dados mais antigos do Supabase
                var (supabaseCrashes, supabaseDoubles) = await _supabaseService.GetRealTimeDataAsync(limit - _crashCache.Count);

                // 2. Combina com cache filtrado (sem spam)
                var allCrashes = _crashCache.Concat(supabaseCrashes)
                    .GroupBy(c => new { c.Id, c.CreatedAt.Date, c.CreatedAt.Hour, c.CreatedAt.Minute })
                    .Select(g => g.First()) // Remove duplicatas por ID + tempo
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(limit)
                    .ToList();

                var allDoubles = _doubleCache.Concat(supabaseDoubles)
                    .GroupBy(d => new { d.Id, d.CreatedAt.Date, d.CreatedAt.Hour, d.CreatedAt.Minute })
                    .Select(g => g.First()) // Remove duplicatas por ID + tempo
                    .OrderByDescending(d => d.CreatedAt)
                    .Take(limit)
                    .ToList();

                Console.WriteLine($"📊 Histórico FILTRADO: {allCrashes.Count} crashes + {allDoubles.Count} doubles");
                return (allCrashes, allDoubles);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao buscar histórico completo: {ex.Message}");
                // Retorna cache filtrado se Supabase falhar
                return (_crashCache.Take(limit).ToList(), _doubleCache.Take(limit).ToList());
            }
        }

        /// <summary>
        /// ⏰ Verifica se pode apostar agora
        /// </summary>
        public bool CanBetNow(string game)
        {
            return game.ToLower() switch
            {
                "crash" => _crashCanBet,
                "double" => _doubleCanBet,
                _ => false
            };
        }

        /// <summary>
        /// 📊 Retorna dados filtrados do cache (mais rápido)
        /// </summary>
        public (List<CrashResult> crashes, List<DoubleResult> doubles) GetCachedData(int limit = 100)
        {
            return (_crashCache.Take(limit).ToList(), _doubleCache.Take(limit).ToList());
        }

        /// <summary>
        /// 📈 Retorna estatísticas em tempo real FILTRADAS
        /// </summary>
        public RealTimeStats GetRealTimeStats()
        {
            var recentCrashes = _crashCache.Take(50).ToList();
            var recentDoubles = _doubleCache.Take(50).ToList();

            return new RealTimeStats
            {
                CrashCount = recentCrashes.Count,
                DoubleCount = recentDoubles.Count,
                CrashAverage = recentCrashes.Count > 0 ? recentCrashes.Average(c => c.CrashPoint) : 0,
                CrashLowCount = recentCrashes.Count(c => c.CrashPoint < 2.0m),
                DoubleRedCount = recentDoubles.Count(d => d.Color == "red"),
                DoubleBlackCount = recentDoubles.Count(d => d.Color == "black"),
                DoubleWhiteCount = recentDoubles.Count(d => d.Color == "white"),
                LastCrash = recentCrashes.FirstOrDefault(),
                LastDouble = recentDoubles.FirstOrDefault(),
                CrashCanBet = _crashCanBet,
                DoubleCanBet = _doubleCanBet,
                UpdatedAt = DateTime.Now
            };
        }

        /// <summary>
        /// 📊 Retorna estatísticas do validador inteligente
        /// </summary>
        public SmartValidatorStats GetValidatorStats()
        {
            return _smartValidator.GetStats();
        }

        /// <summary>
        /// 🎯 Força atualização do cache via Supabase
        /// </summary>
        public async Task RefreshCacheAsync()
        {
            if (DateTime.Now - _lastCacheUpdate > TimeSpan.FromMinutes(5))
            {
                await LoadInitialCache();
            }
        }

        #endregion

        #region 🔧 CONTROLE

        /// <summary>
        /// ▶️ Inicia sistema híbrido
        /// </summary>
        public async Task StartAsync()
        {
            await InitializeAsync();
        }

        /// <summary>
        /// ⏹️ Para sistema híbrido
        /// </summary>
        public async Task StopAsync()
        {
            _webSocketService.StopCapture();
            await _webSocketService.DisconnectAsync();
            Console.WriteLine("⏹️ Sistema híbrido parado");
        }

        /// <summary>
        /// 📊 Status do sistema híbrido INTELIGENTE
        /// </summary>
        public string GetStatus()
        {
            var validatorStats = _smartValidator.GetStats();
            var (crashTiming, doubleTiming) = _webSocketService.GetCurrentTiming();

            return $"🧠 HÍBRIDO INTELIGENTE: Cache: {_crashCache.Count}C + {_doubleCache.Count}D | " +
                   $"Únicos: {validatorStats.UniqueCrashResults}C + {validatorStats.UniqueDoubleResults}D | " +
                   $"Padrões: {validatorStats.ValidatedPatterns} | " +
                   $"Crash: {(crashTiming.CanBet ? "🟢 ABERTO" : "🔴 FECHADO")} | " +
                   $"Double: {(doubleTiming.CanBet ? "🟢 ABERTO" : "🔴 FECHADO")}";
        }

        #endregion

        #region 📋 COMPATIBILIDADE COM CÓDIGO EXISTENTE

        /// <summary>
        /// 🔄 Mantém compatibilidade com TradingOpportunity (conversão automática)
        /// </summary>
        public event EventHandler<TradingOpportunity>? OnTradingOpportunity;

        /// <summary>
        /// 🔄 Converte ValidatedOpportunity para TradingOpportunity (compatibilidade)
        /// </summary>
        private void OnSmartValidatedOpportunityCompat(object? sender, ValidatedOpportunity validatedOpportunity)
        {
            try
            {
                // Converte para o formato antigo para compatibilidade
                var tradingOpportunity = new TradingOpportunity
                {
                    Game = validatedOpportunity.Game,
                    Type = validatedOpportunity.Type,
                    Color = validatedOpportunity.Color,
                    Confidence = validatedOpportunity.Confidence,
                    Reasoning = $"✅ VALIDADO: {validatedOpportunity.Reasoning}",
                    RecommendedTarget = validatedOpportunity.RecommendedTarget,
                    DetectedAt = validatedOpportunity.DetectedAt
                };

                // Dispara evento de compatibilidade
                OnTradingOpportunity?.Invoke(this, tradingOpportunity);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na conversão de compatibilidade: {ex.Message}");
            }
        }

        #endregion

        public void Dispose()
        {
            _webSocketService?.Dispose();
            _supabaseService?.Dispose();
            _smartValidator?.Dispose();
            Console.WriteLine("🗑️ HybridDataService INTELIGENTE disposed");
        }
    }

    #region 📊 EXTENSIONS PARA SUPORTE

    /// <summary>
    /// 🎯 Extensões para suporte ao SmartPatternValidator
    /// </summary>
    public static class HybridDataServiceExtensions
    {
        /// <summary>
        /// 📊 Converte ValidatedOpportunity para TradingOpportunity
        /// </summary>
        public static TradingOpportunity ToTradingOpportunity(this ValidatedOpportunity validated)
        {
            return new TradingOpportunity
            {
                Game = validated.Game,
                Type = $"VALIDATED_{validated.Type}",
                Color = validated.Color,
                Confidence = validated.Confidence,
                Reasoning = $"✅ {validated.Reasoning} (Validado: {validated.ValidationData.SuccessRate:F1}%)",
                RecommendedTarget = validated.RecommendedTarget,
                DetectedAt = validated.DetectedAt
            };
        }

        /// <summary>
        /// 🔍 Verifica se uma oportunidade é de alta qualidade
        /// </summary>
        public static bool IsHighQuality(this ValidatedOpportunity validated)
        {
            return validated.IsHighConfidence &&
                   validated.ValidationData.IsStatisticallySignificant &&
                   validated.ValidationData.TotalOccurrences >= 50;
        }
    }

    #endregion
}