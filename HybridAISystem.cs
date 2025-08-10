using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;
using StrixBotAI.Mathematics;
using StrixBotAI.AI; // For DataProcessor and PatternDatabase
using System.Text.Json;
using System.Text;
using System.Net.Http;

namespace StrixBotAI.AI
{
    /// <summary>
    /// 🧠 IA HÍBRIDA TURBINADA - Tempo Real + Análise Profunda
    /// Combina histórico (Supabase) + tempo real (WebSocket) + matemática avançada
    /// </summary>
    public class HybridAISystem : IDisposable
    {
        private readonly HybridDataService _hybridDataService;
        private readonly ProbabilityCalculator _probabilityCalculator;
        private readonly CreativeMathEngine _mathEngine;
        private readonly DataProcessor _dataProcessor;
        private readonly PatternDatabase _patternDatabase;
        private readonly SupabaseService _supabaseService = new SupabaseService();

        // 🎯 Configurações da IA
        private AutonomousConfig _config;
        private AutonomousStats _stats;

        // 📊 Cache de decisões para aprendizado
        private List<AIDecision> _decisionHistory = new();
        private Dictionary<string, PatternMemory> _learnedPatterns = new();

        // ⏰ Controle de timing e oportunidades
        private TradingOpportunity? _currentOpportunity;
        private bool _isWaitingForTiming = false;

        // 🎭 MODO DEMO
        public bool IsDemoMode { get; set; } = true;
        private decimal _demoBalance = 100.0m;
        private List<DemoOperation> _demoOperations = new();

        private Dictionary<string, decimal> _analyzerWeights = new();
        private List<string> _timeframes = new() { "1m", "5m", "15m", "1h", "1d" };

        // Adicione este campo para controlar se o bot está rodando
        public bool IsBotRunning { get; set; } = false;

        public HybridAISystem(AutonomousConfig config)
        {
            try
            {
                _config = config;
                _hybridDataService = new HybridDataService();
                _probabilityCalculator = new ProbabilityCalculator();
                _mathEngine = new CreativeMathEngine();
                _dataProcessor = new DataProcessor();
                _patternDatabase = new PatternDatabase();
                _stats = new AutonomousStats
                {
                    CurrentConfidence = 60,
                    IsLearningMode = true,
                    LastAnalysis = DateTime.Now
                };
                // 📡 Conecta eventos do sistema híbrido
                _hybridDataService.OnNewCrashResult += OnNewCrashResult;
                _hybridDataService.OnNewDoubleResult += OnNewDoubleResult;
                _hybridDataService.OnGameTimingUpdate += OnGameTimingUpdate;
                _hybridDataService.OnTradingOpportunity += OnTradingOpportunity;
                Console.WriteLine("🧠 IA Híbrida inicializada - Pronta para tempo real!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao inicializar HybridAISystem: {ex.Message}");
                throw;
            }
        }

        #region 🚀 INICIALIZAÇÃO

        /// <summary>
        /// 🔌 Inicializa sistema completo
        /// </summary>
        public async Task<bool> InitializeAsync()
        {
            try
            {
                Console.WriteLine("🧠 Inicializando IA Híbrida...");

                // Inicializa sistema híbrido
                var success = await _hybridDataService.InitializeAsync();
                if (!success)
                {
                    Console.WriteLine("❌ Falha ao inicializar sistema híbrido");
                    throw new Exception("Falha ao inicializar sistema híbrido");
                }

                // Carrega padrões aprendidos
                await LoadLearnedPatterns();

                Console.WriteLine("✅ IA Híbrida pronta - Analisando tempo real!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao inicializar IA: {ex.Message}");
                throw;
            }
        }

        #endregion

        #region 📡 EVENTOS TEMPO REAL

        /// <summary>
        /// 🚀 Novo resultado de Crash - Análise instantânea
        /// </summary>
        private void OnNewCrashResult(object? sender, CrashResult crashResult)
        {
            try
            {
                Console.WriteLine($"🧠 IA analisando novo crash: {crashResult.CrashPoint:F2}x");

                // Análise matemática criativa instantânea
                _ = PerformInstantCrashAnalysis(crashResult);

                // Aprende com o resultado se estava esperando
                if (_isWaitingForTiming && _currentOpportunity?.Game == "crash")
                {
                    LearnFromResult(_currentOpportunity, crashResult);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise de crash: {ex.Message}");
            }
        }

        /// <summary>
        /// 🎯 Novo resultado de Double - Análise instantânea
        /// </summary>
        private void OnNewDoubleResult(object? sender, DoubleResult doubleResult)
        {
            try
            {
                Console.WriteLine($"🧠 IA analisando novo double: {doubleResult.Color} ({doubleResult.Roll})");

                // Análise de padrões instantânea
                _ = PerformInstantDoubleAnalysis(doubleResult);

                // Aprende com o resultado se estava esperando
                if (_isWaitingForTiming && _currentOpportunity?.Game == "double")
                {
                    LearnFromResult(_currentOpportunity, doubleResult);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise de double: {ex.Message}");
            }
        }

        /// <summary>
        /// ⏰ Atualização de timing - Momento de decidir!
        /// </summary>
        private void OnGameTimingUpdate(object? sender, GameTiming timing)
        {
            try
            {
                if (timing.CanBet && _currentOpportunity?.Game == timing.Game)
                {
                    Console.WriteLine($"⏰ TIMING PERFEITO: {timing.Game.ToUpper()} aberto!");

                    // Executa decisão instantânea
                    _ = ExecuteInstantDecision(timing);
                }
                else if (!timing.CanBet)
                {
                    Console.WriteLine($"🔒 {timing.Game.ToUpper()} fechado - aguardando próxima rodada");
                    _isWaitingForTiming = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no timing: {ex.Message}");
            }
        }

        /// <summary>
        /// 🎯 Nova oportunidade detectada
        /// </summary>
        private void OnTradingOpportunity(object? sender, TradingOpportunity opportunity)
        {
            try
            {
                Console.WriteLine($"🎯 OPORTUNIDADE: {opportunity.DisplayText}");

                if (opportunity.IsHighConfidence)
                {
                    _currentOpportunity = opportunity;
                    _isWaitingForTiming = true;

                    Console.WriteLine($"⏳ Aguardando timing para executar {opportunity.Game.ToUpper()}...");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na oportunidade: {ex.Message}");
            }
        }

        #endregion

        #region 🧮 ANÁLISES INSTANTÂNEAS

        /// <summary>
        /// 🚀 Análise matemática instantânea do Crash
        /// </summary>
        private async Task PerformInstantCrashAnalysis(CrashResult crashResult)
        {
            try
            {
                // 1. Cálculo criativo baseado no resultado
                var creativeResult = await _mathEngine.ApplyCreativeCalculation(
                    crashResult.CrashPoint, DateTime.Now, "crash");

                if (creativeResult.IsHighConfidence)
                {
                    Console.WriteLine($"🎨 Matemática criativa: {creativeResult.DisplayText}");

                    // Cria oportunidade baseada na matemática
                    var opportunity = new TradingOpportunity
                    {
                        Game = "crash",
                        Type = "CREATIVE_MATH",
                        Confidence = creativeResult.Confidence,
                        Reasoning = creativeResult.Reasoning,
                        RecommendedTarget = creativeResult.TargetMultiplier,
                        DetectedAt = DateTime.Now
                    };

                    // Se timing estiver aberto, considera para próxima rodada
                    if (_hybridDataService.CanBetNow("crash"))
                    {
                        _currentOpportunity = opportunity;
                        Console.WriteLine("🎯 Oportunidade matemática detectada - próxima rodada!");
                      }
                }

                // 2. Atualiza padrões aprendidos
                UpdateCrashPatterns(crashResult);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise instantânea crash: {ex.Message}");
            }
        }

        /// <summary>
        /// 🎯 Análise de padrões instantânea do Double
        /// </summary>
        private async Task PerformInstantDoubleAnalysis(DoubleResult doubleResult)
        {
            try
            {
                // 1. Análise de sequências em tempo real
                var cachedData = _hybridDataService.GetCachedData(20);
                var recentDoubles = cachedData.doubles.Take(15).ToList();

                // Detecta padrões de repetição
                var sameColorSequence = 1;
                for (int i = 1; i < recentDoubles.Count; i++)
                {
                    if (recentDoubles[i].Color == doubleResult.Color)
                        sameColorSequence++;
                    else
                        break;
                }

                // 2. Verifica se é momento de mudança
                if (sameColorSequence >= 4)
                {
                    var oppositeColor = doubleResult.Color == "red" ? "black" : "red";
                    var confidence = 65 + (sameColorSequence * 8);

                    var opportunity = new TradingOpportunity
                    {
                        Game = "double",
                        Type = "SEQUENCE_BREAK",
                        Color = oppositeColor,
                        Confidence = Math.Min(confidence, 95),
                        Reasoning = $"Sequência de {sameColorSequence} {doubleResult.Color}s - mudança provável",
                        DetectedAt = DateTime.Now
                    };

                    if (_hybridDataService.CanBetNow("double"))
                    {
                        _currentOpportunity = opportunity;
                        Console.WriteLine($"🎯 Quebra de sequência detectada - apostar {oppositeColor.ToUpper()}!");
                      }
                }

                // 3. Verifica white atrasado
                var whiteCount = recentDoubles.Count(d => d.Color == "white");
                if (whiteCount == 0 && recentDoubles.Count >= 12)
                {
                    var opportunity = new TradingOpportunity
                    {
                        Game = "double",
                        Type = "WHITE_OVERDUE",
                        Color = "white",
                        Confidence = 85 + Math.Min((recentDoubles.Count - 12) * 3, 10),
                        Reasoning = $"White não apareceu nas últimas {recentDoubles.Count} rodadas",
                        DetectedAt = DateTime.Now
                    };

                    if (_hybridDataService.CanBetNow("double"))
                    {
                        _currentOpportunity = opportunity;
                        Console.WriteLine("⚪ WHITE ATRASADO - oportunidade de alto valor!");
                    }
                }

                // 4. Atualiza padrões aprendidos
                UpdateDoublePatterns(doubleResult);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise instantânea double: {ex.Message}");
            }
        }

        #endregion

        #region ⚡ EXECUÇÃO INSTANTÂNEA

        /// <summary>
        /// ⚡ Executa decisão no momento exato que timing abre
        /// </summary>
        private async Task ExecuteInstantDecision(GameTiming timing)
        {
            try
            {
                if (_currentOpportunity == null) return;

                // Só executa operação demo se o bot estiver rodando
                if (IsDemoMode && !IsBotRunning)
                {
                    Console.WriteLine("[HybridAISystem] Ignorando operação demo porque o bot não está rodando.");
                    return;
                }

                Console.WriteLine($"⚡ EXECUTANDO: {_currentOpportunity.DisplayText}");

                var decision = new AIDecision
                {
                    Game = _currentOpportunity.Game,
                    Action = "BET",
                    Confidence = _currentOpportunity.Confidence,
                    Reasoning = _currentOpportunity.Reasoning,
                    TargetMultiplier = _currentOpportunity.RecommendedTarget,
                    Color = _currentOpportunity.Color,
                    DecisionTime = DateTime.Now,
                    OpportunityType = _currentOpportunity.Type
                };

                if (IsDemoMode)
                {
                    await ExecuteDemoOperation(decision);
                }
                else
                {
                    await ExecuteRealOperation(decision);
                }

                // Adiciona ao histórico para aprendizado
                _decisionHistory.Add(decision);
                _stats.TotalDecisions++;

                // Limpa oportunidade atual
                _currentOpportunity = null;
                _isWaitingForTiming = false;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na execução: {ex.Message}");
            }
        }

        /// <summary>
        /// 🎭 Executa operação em modo DEMO
        /// </summary>
        private async Task ExecuteDemoOperation(AIDecision decision)
        {
            try
            {
                var betAmount = CalculateBetAmount(decision.Confidence);

                // Simula resultado baseado na próxima rodada real
                await Task.Delay(1000); // Aguarda um pouco para simular

                var cachedData = _hybridDataService.GetCachedData(1);
                bool won = false;
                decimal profit = 0;

                if (decision.Game == "crash" && cachedData.crashes.Count > 0)
                {
                    var nextCrash = cachedData.crashes.First();
                    won = nextCrash.CrashPoint >= decision.TargetMultiplier;
                    profit = won ? betAmount * (decision.TargetMultiplier - 1) : -betAmount;
                }
                else if (decision.Game == "double" && cachedData.doubles.Count > 0)
                {
                    var nextDouble = cachedData.doubles.First();
                    won = nextDouble.Color == decision.Color;

                    var multiplier = decision.Color == "white" ? 14.0m : 2.0m;
                    profit = won ? betAmount * (multiplier - 1) : -betAmount;
                }

                // Atualiza saldo demo
                _demoBalance += profit;

                // Registra operação demo
                var demoOp = new DemoOperation
                {
                    Decision = decision,
                    BetAmount = betAmount,
                    Won = won,
                    Profit = profit,
                    NewBalance = _demoBalance,
                    ExecutedAt = DateTime.Now
                };

                _demoOperations.Add(demoOp);

                // Aprende com resultado
                if (won) _stats.SuccessfulDecisions++;
                decision.Result = won ? "WIN" : "LOSS";
                decision.Profit = profit;

                Console.WriteLine($"🎭 DEMO: {decision.Game.ToUpper()} → {(won ? "GANHOU" : "PERDEU")} R$ {profit:F2} | Saldo: R$ {_demoBalance:F2}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na operação demo: {ex.Message}");
            }
        }

        /// <summary>
        /// 💰 Executa operação REAL (integração com BlazeApiController)
        /// </summary>
        private async Task ExecuteRealOperation(AIDecision decision)
        {
            try
            {
                Console.WriteLine($"💰 OPERAÇÃO REAL: {decision.DisplayText}");

                // TODO: Integrar com BlazeApiController_Real para apostas reais
                // var success = await _blazeApiController.PlaceBetAsync(decision);

                Console.WriteLine("⚠️ Operação real ainda não implementada - use modo DEMO");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na operação real: {ex.Message}");
            }
        }

        #endregion

        #region 🧠 APRENDIZADO E PADRÕES

        /// <summary>
        /// 🧠 Aprende com resultado de uma oportunidade
        /// </summary>
        private void LearnFromResult(TradingOpportunity opportunity, object result)
        {
            try
            {
                bool wasCorrect = false;

                if (opportunity.Game == "crash" && result is CrashResult crashResult)
                {
                    wasCorrect = crashResult.CrashPoint >= opportunity.RecommendedTarget;
                }
                else if (opportunity.Game == "double" && result is DoubleResult doubleResult)
                {
                    wasCorrect = doubleResult.Color == opportunity.Color;
                }

                // Atualiza padrão na memória
                var patternKey = $"{opportunity.Game}_{opportunity.Type}";
                if (!_learnedPatterns.ContainsKey(patternKey))
                {
                    _learnedPatterns[patternKey] = new PatternMemory
                    {
                        PatternType = opportunity.Type,
                        Game = opportunity.Game
                    };
                }

                var pattern = _learnedPatterns[patternKey];
                pattern.TotalOccurrences++;
                if (wasCorrect) pattern.SuccessfulPredictions++;
                pattern.SuccessRate = (pattern.SuccessfulPredictions * 100.0m) / pattern.TotalOccurrences;
                pattern.LastSeen = DateTime.Now;

                Console.WriteLine($"🧠 APRENDIZADO: {patternKey} → {(wasCorrect ? "CORRETO" : "INCORRETO")} | Taxa: {pattern.SuccessRate:F1}%");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no aprendizado: {ex.Message}");
            }
        }

        /// <summary>
        /// 🚀 Atualiza padrões de Crash
        /// </summary>
        private void UpdateCrashPatterns(CrashResult crashResult)
        {
            // Implementar lógica de atualização de padrões de crash
        }

        /// <summary>
        /// 🎯 Atualiza padrões de Double
        /// </summary>
        private void UpdateDoublePatterns(DoubleResult doubleResult)
        {
            // Implementar lógica de atualização de padrões de double
        }

        /// <summary>
        /// 💾 Carrega padrões aprendidos
        /// </summary>
        private async Task LoadLearnedPatterns()
        {
            try
            {
                // TODO: Carregar padrões salvos do Supabase
                Console.WriteLine("💾 Padrões carregados");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao carregar padrões: {ex.Message}");
            }
        }

        #endregion

        #region 💰 CÁLCULOS FINANCEIROS

        /// <summary>
        /// 💰 Calcula valor da aposta baseado na confiança
        /// </summary>
        private decimal CalculateBetAmount(decimal confidence)
        {
            // Base: 2-5% do saldo atual
            var basePercent = 0.02m + (confidence / 100 * 0.03m); // 2% + até 3% baseado na confiança
            var amount = _demoBalance * basePercent;

            // Limites
            amount = Math.Max(amount, 1.0m); // Mínimo R$ 1
            amount = Math.Min(amount, _demoBalance * 0.1m); // Máximo 10% do saldo

            return Math.Round(amount, 2);
        }

        #endregion

        #region 📊 STATUS E ESTATÍSTICAS

        /// <summary>
        /// 📊 Retorna estatísticas da IA
        /// </summary>
        public HybridAIStats GetStats()
        {
            var recentDecisions = _decisionHistory.TakeLast(50).ToList();
            var realTimeStats = _hybridDataService.GetRealTimeStats();

            return new HybridAIStats
            {
                TotalDecisions = _stats.TotalDecisions,
                SuccessfulDecisions = _stats.SuccessfulDecisions,
                SuccessRate = _stats.TotalDecisions > 0 ? (_stats.SuccessfulDecisions * 100.0m / _stats.TotalDecisions) : 0,
                LearnedPatterns = _learnedPatterns.Count,
                CurrentOpportunity = _currentOpportunity,
                IsWaitingForTiming = _isWaitingForTiming,
                DemoBalance = _demoBalance,
                DemoOperations = _demoOperations.Count,
                RealTimeStats = realTimeStats,
                SystemStatus = _hybridDataService.GetStatus(),
                IsDemoMode = IsDemoMode
            };
        }

        /// <summary>
        /// 🎯 Alterna modo Demo/Real
        /// </summary>
        public void ToggleDemoMode()
        {
            IsDemoMode = !IsDemoMode;
            Console.WriteLine($"🎭 Modo alterado para: {(IsDemoMode ? "DEMO" : "REAL")}");

        }

        #endregion

        // Add public method for MainWindow integration
        public async Task<AIDecision> MakeAutonomousDecisionAsync(List<CrashResult> crashes, List<DoubleResult> doubles, BankConfig config)
        {
            // Dummy implementation for compilation, replace with real logic
            return new AIDecision
            {
                Game = "crash",
                Action = "WAIT",
                Confidence = 50,
                Reasoning = "Aguardando...",
                TargetMultiplier = 2.0m,
                ShouldExecute = false
            };
        }

        public async Task<(bool Won, decimal Profit)> SimulateResult(AIDecision decision, List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            // Dummy implementation for compilation, replace with real logic
            return (false, 0m);
        }

        public void LearnFromResult(AIDecision decision, bool wasSuccessful)
        {
            // Dummy implementation for compilation, replace with real learning logic
        }

        // --- LEARNING PIPELINE ---
        public async Task RunLearningPipelineAsync()
        {
            // 1. Load massive historical data
            var (crashes, doubles) = await _hybridDataService.GetCompleteHistoryForAIAsync(50000);
            var cleanCrashes = _dataProcessor.CleanCrashData(crashes);
            var cleanDoubles = _dataProcessor.CleanDoubleData(doubles);

            // 2. Feature extraction
            var crashFeatures = _dataProcessor.ExtractCrashFeatures(cleanCrashes);
            var doubleFeatures = _dataProcessor.ExtractDoubleFeatures(cleanDoubles);

            // 3. Multi-timeframe learning
            foreach (var tf in _timeframes)
            {
                var windowSize = tf switch {
                    "1m" => 60,
                    "5m" => 300,
                    "15m" => 900,
                    "1h" => 3600,
                    "1d" => 86400,
                    _ => 100
                };
                var (windowCrashes, windowDoubles) = _dataProcessor.SlidingWindow(cleanCrashes, cleanDoubles, windowSize);
                // TODO: Train models on windowCrashes/windowDoubles
            }

            // 4. Pattern detection and memory
            foreach (var pattern in DetectPatterns(cleanCrashes, cleanDoubles))
            {
                _patternDatabase.AddPattern(pattern);
            }
            _patternDatabase.ExpireOldPatterns(TimeSpan.FromDays(30));

            // 5. Adaptive weighting
            UpdateAnalyzerWeights();

            // 6. Ensemble decision
            var ensembleDecision = MakeEnsembleDecision(crashFeatures, doubleFeatures);

            // 7. Feedback and validation
            ValidatePatternsAgainstHistory(_patternDatabase.GetAllPatterns(), cleanCrashes, cleanDoubles);
        }

        private List<MathematicalPattern> DetectPatterns(List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            // Exemplo: Detecta padrão e preenche Features
            var patterns = new List<MathematicalPattern>();
            if (crashes.Count > 50)
            {
                var avg = crashes.Average(c => c.CrashPoint);
                var lowCount = crashes.Count(c => c.CrashPoint < 2.0m);
                var highCount = crashes.Count(c => c.CrashPoint > 10.0m);
                var features = new Dictionary<string, decimal> {
                    ["avg"] = avg,
                    ["lowCount"] = lowCount,
                    ["highCount"] = highCount
                };
                patterns.Add(new MathematicalPattern {
                    PatternName = "CrashLowHighSequence",
                    Description = "Sequência de crashes baixos seguida de altos",
                    PredictedGame = "crash",
                    Confidence = 75,
                    IsValid = true,
                    DetectedAt = DateTime.Now,
                    LastSeen = DateTime.Now,
                    TimesDetected = 1,
                    SuccessfulPredictions = 0,
                    SuccessRate = 0,
                    Parameters = features,
                    Features = features,
                    TriggerConditions = new List<string> { "lowCount > 30", "highCount > 5" },
                    HistoricalValues = crashes.ConvertAll(c => c.CrashPoint)
                });
            }
            if (doubles.Count > 50)
            {
                var redCount = doubles.Count(d => d.Color == "red");
                var blackCount = doubles.Count(d => d.Color == "black");
                var whiteCount = doubles.Count(d => d.Color == "white");
                var features = new Dictionary<string, decimal> {
                    ["redCount"] = redCount,
                    ["blackCount"] = blackCount,
                    ["whiteCount"] = whiteCount
                };
                patterns.Add(new MathematicalPattern {
                    PatternName = "DoubleColorImbalance",
                    Description = "Desequilíbrio de cores no Double",
                    PredictedGame = "double",
                    Confidence = 70,
                    IsValid = true,
                    DetectedAt = DateTime.Now,
                    LastSeen = DateTime.Now,
                    TimesDetected = 1,
                    SuccessfulPredictions = 0,
                    SuccessRate = 0,
                    Parameters = features,
                    Features = features,
                    TriggerConditions = new List<string> { "redCount > 20", "blackCount > 20", "whiteCount < 5" },
                    HistoricalValues = doubles.ConvertAll(d => (decimal)d.Roll)
                });
            }
            return patterns;
        }

        private void UpdateAnalyzerWeights()
        {
            // TODO: Implementar ajuste dinâmico de pesos baseado em performance
            foreach (var analyzer in new[] { "math", "probability", "creative", "crossgame" })
            {
                _analyzerWeights[analyzer] = 1.0m;
            }
        }

        private AIDecision MakeEnsembleDecision(List<double> crashFeatures, List<string> doubleFeatures)
        {
            // 1. Coleta resultados dos analisadores
            var mathResult = _probabilityCalculator.CalculateCrashProbabilities(crashFeatures.Select(x => new CrashResult { CrashPoint = (decimal)x }).ToList());
            var doubleResult = _probabilityCalculator.CalculateDoubleProbabilities(doubleFeatures.Select(x => new DoubleResult { Color = x }).ToList());
            var pattern = _patternDatabase.GetReliablePatterns().OrderByDescending(p => p.Confidence).FirstOrDefault();

            // 2. Calcula pesos adaptativos
            var mathWeight = _analyzerWeights.GetValueOrDefault("math", 1.0m);
            var probWeight = _analyzerWeights.GetValueOrDefault("probability", 1.0m);
            var patternWeight = _analyzerWeights.GetValueOrDefault("pattern", 1.0m);

            // 3. Combina resultados
            decimal finalConfidence = 0;
            string reasoning = "";
            string game = "crash";
            string color = "";
            decimal target = 2.0m;
            string action = "WAIT";

            // Crash decision
            if (mathResult.OverallConfidence > 60 && mathWeight > 0)
            {
                finalConfidence += mathResult.OverallConfidence * mathWeight;
                reasoning += $"Matemática: {mathResult.DisplayText}\n";
                target = mathResult.RecommendedTarget;
                action = mathResult.RecommendedAction.ToUpper();
                game = "crash";
            }
            // Double decision
            if (doubleResult.OverallConfidence > 60 && probWeight > 0)
            {
                finalConfidence += doubleResult.OverallConfidence * probWeight;
                reasoning += $"Probabilidade: {doubleResult.DisplayText}\n";
                color = doubleResult.RecommendedColor;
                action = doubleResult.RecommendedAction.ToUpper();
                game = "double";
            }
            // Pattern decision
            if (pattern != null && pattern.Confidence > 60 && patternWeight > 0)
            {
                finalConfidence += pattern.Confidence * patternWeight;
                reasoning += $"Padrão: {pattern.DisplayText}\n";
                if (pattern.PredictedGame == "double") color = pattern.Parameters.GetValueOrDefault("color", 0) > 0 ? "red" : "black";
                if (pattern.PredictedGame == "crash") target = pattern.Parameters.GetValueOrDefault("avg", 2.0m);
                game = pattern.PredictedGame;
                action = "BET";
            }
            // Normaliza confiança
            var totalWeight = mathWeight + probWeight + patternWeight;
            finalConfidence = totalWeight > 0 ? finalConfidence / totalWeight : 50;
            if (finalConfidence < _config.MinimumConfidenceToOperate) action = "WAIT";

            // 4. Explicabilidade
            reasoning = $"[Ensemble]\n{reasoning}";

            return new AIDecision
            {
                Game = game,
                Action = action,
                Confidence = Math.Round(finalConfidence, 1),
                Reasoning = reasoning,
                TargetMultiplier = target,
                Color = color,
                ShouldExecute = action == "BET"
            };
        }

        private void ValidatePatternsAgainstHistory(List<MathematicalPattern> patterns, List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            // Validação walk-forward dos padrões
            foreach (var pattern in patterns)
            {
                int totalPredictions = 0;
                int correctPredictions = 0;
                if (pattern.PredictedGame == "crash")
                {
                    foreach (var crash in crashes)
                    {
                        // Exemplo: validação simples
                        if (pattern.Parameters.TryGetValue("avg", out var avg) && crash.CrashPoint >= avg)
                        {
                            correctPredictions++;
                        }
                        totalPredictions++;
                    }
                }
                else if (pattern.PredictedGame == "double")
                {
                    foreach (var dbl in doubles)
                    {
                        if (pattern.Parameters.TryGetValue("redCount", out var redCount) && dbl.Color == "red" && redCount > 20)
                        {
                            correctPredictions++;
                        }
                        totalPredictions++;
                    }
                }
                pattern.SuccessRate = totalPredictions > 0 ? (correctPredictions * 100.0m / totalPredictions) : 0;
                pattern.TimesDetected = totalPredictions;
                pattern.SuccessfulPredictions = correctPredictions;
                pattern.LastSeen = DateTime.Now;
            }
            // Expira padrões ruins
            patterns.RemoveAll(p => p.SuccessRate < 30 && p.TimesDetected > 20);
        }

        // Feedback loop após cada decisão
        public void RegisterDecisionFeedback(AIDecision decision, bool wasSuccessful)
        {
            // Atualiza histórico
            _decisionHistory.Add(decision);
            if (wasSuccessful) _stats.SuccessfulDecisions++;
            _stats.TotalDecisions++;

            // Atualiza padrões
            var pattern = _patternDatabase.GetSimilarPatterns(new MathematicalPattern { PatternName = decision.OpportunityType, PredictedGame = decision.Game }).FirstOrDefault();
            if (pattern != null)
            {
                pattern.RegisterPrediction(wasSuccessful);
                _patternDatabase.SavePatterns();
            }

            // Ajusta pesos dos algoritmos
            UpdateAnalyzerWeights();
        }

        public async Task UpdateOnlineLearningAsync()
        {
            // 1. Monitorar concept drift
            var patterns = _patternDatabase.GetAllPatterns();
            bool driftDetected = false;
            foreach (var pattern in patterns)
            {
                // Se taxa de sucesso cair abaixo de 40% em padrões confiáveis
                if (pattern.IsReliable && pattern.SuccessRate < 40)
                {
                    driftDetected = true;
                    Console.WriteLine($"⚠️ Concept drift detectado no padrão: {pattern.PatternName}");
                }
            }
            // 2. Se drift detectado, dispara re-treinamento
            if (driftDetected)
            {
                Console.WriteLine("🔄 Re-treinando pipeline de aprendizado devido a concept drift...");
                await RunLearningPipelineAsync();
                Console.WriteLine("✅ Pipeline re-treinado!");
            }
            else
            {
                Console.WriteLine("🧠 Nenhum concept drift detectado. IA continua adaptando.");
            }
            // 3. Ajusta pesos dos algoritmos conforme performance
            UpdateAnalyzerWeights();
        }

        public void Dispose()
        {
            _hybridDataService?.Dispose();
            Console.WriteLine("🧠 IA Híbrida disposed");
        }

        // --- Integração Avançada com Interface e Relatórios ---
        /// <summary>
        /// 📊 Retorna histórico completo de decisões da IA
        /// </summary>
        public List<AIDecision> GetDecisionHistory(int maxCount = 100)
        {
            return _decisionHistory.TakeLast(maxCount).ToList();
        }

        /// <summary>
        /// 🧠 Retorna padrões matemáticos ativos e confiáveis
        /// </summary>
        public List<MathematicalPattern> GetActivePatterns(bool onlyReliable = true)
        {
            if (onlyReliable)
                return _patternDatabase.GetReliablePatterns();
            return _patternDatabase.GetAllPatterns();
        }

        /// <summary>
        /// 🚨 Retorna eventos recentes de concept drift e re-treinamento
        /// </summary>
        public List<string> GetRecentEvents(int maxCount = 20)
        {
            var events = new List<string>();
            foreach (var pattern in _patternDatabase.GetAllPatterns())
            {
                if (pattern.IsReliable && pattern.SuccessRate < 40)
                    events.Add($"Concept drift detectado: {pattern.PatternName} | Taxa: {pattern.SuccessRate:F1}%");
            }
            return events.TakeLast(maxCount).ToList();
        }

        /// <summary>
        /// 📈 Gera relatório resumido da performance da IA
        /// </summary>
        public string GeneratePerformanceReport()
        {
            var stats = GetStats();
            var patterns = GetActivePatterns();
            return $"Decisões: {stats.TotalDecisions}\nSucesso: {stats.SuccessRate:F1}%\nPadrões confiáveis: {patterns.Count}\nSaldo Demo: R$ {stats.DemoBalance:F2}";
        }

        /// <summary>
        /// 📊 Retorna métricas de uso de recursos do sistema
        /// </summary>
        public (long MemoryUsageMB, double CpuUsagePercent) GetResourceUsage()
        {
            long memoryUsage = GC.GetTotalMemory(false) / (1024 * 1024);
            double cpuUsage = 0;
            // Simples: pode ser aprimorado com PerformanceCounter em Windows
            // Aqui retorna 0 por padrão para compatibilidade cross-platform
            return (memoryUsage, cpuUsage);
        }

        /// <summary>
        /// 💾 Salva padrões matemáticos detectados pela IA no Supabase
        /// </summary>
        public async Task<bool> SaveMathematicalPatternAsync(MathematicalPattern pattern)
        {
            return await _supabaseService.SaveMathematicalPatternAsync(pattern);
        }

        /// <summary>
        /// 💾 Salva decisão/autonomia da IA no Supabase
        /// </summary>
        public async Task<bool> SaveAIDecisionAsync(AIDecision decision)
        {
            // Converte para o modelo de StrixBotAI.Models.AIDecision
            var modelDecision = new StrixBotAI.Models.AIDecision
            {
                Game = decision.Game,
                Action = decision.Action,
                Confidence = decision.Confidence,
                Reasoning = decision.Reasoning,
                TargetMultiplier = decision.TargetMultiplier,
                Color = decision.Color,
                DecisionTime = decision.DecisionTime,
                OpportunityType = decision.OpportunityType,
                Result = decision.Result,
                Profit = decision.Profit,
                ShouldExecute = decision.ShouldExecute,
                BetAmount = decision.BetAmount
            };
            return await _supabaseService.SaveAIDecisionAsync(modelDecision);
        }

    }

    #region 📊 MODELOS DE APOIO

    /// <summary>
    /// 🧠 Decisão da IA
    /// </summary>
    public class AIDecision
    {
        public string Game { get; set; } = "";
        public string Action { get; set; } = "";
        public decimal Confidence { get; set; }
        public string Reasoning { get; set; } = "";
        public decimal TargetMultiplier { get; set; }
        public string Color { get; set; } = "";
        public DateTime DecisionTime { get; set; }
        public string OpportunityType { get; set; } = "";
        public string Result { get; set; } = "PENDING";
        public decimal Profit { get; set; }
        public bool ShouldExecute { get; set; } = false; // For UI logic
        public decimal BetAmount { get; set; } = 0m; // For UI logic
        public string DisplayText => $"🧠 {Game.ToUpper()}: {Action} {Color} | {TargetMultiplier:F1}x | {Confidence:F0}%";
    }

    /// <summary>
    /// 🎭 Operação demo
    /// </summary>
    public class DemoOperation
    {
        public AIDecision Decision { get; set; } = new();
        public decimal BetAmount { get; set; }
        public bool Won { get; set; }
        public decimal Profit { get; set; }
        public decimal NewBalance { get; set; }
        public DateTime ExecutedAt { get; set; }

        public string DisplayText => $"🎭 {Decision.Game.ToUpper()}: R$ {BetAmount:F2} → {(Won ? "+" : "")}{Profit:F2} | Saldo: R$ {NewBalance:F2}";
    }

    /// <summary>
    /// 🧠 Memória de padrões aprendidos
    /// </summary>
    public class PatternMemory
    {
        public string PatternType { get; set; } = "";
        public string Game { get; set; } = "";
        public int TotalOccurrences { get; set; }
        public int SuccessfulPredictions { get; set; }
        public decimal SuccessRate { get; set; }
        public DateTime FirstSeen { get; set; } = DateTime.Now;
        public DateTime LastSeen { get; set; } = DateTime.Now;

        public bool IsReliable => TotalOccurrences >= 10 && SuccessRate >= 60;
        public string StatusText => $"📊 {PatternType}: {SuccessRate:F1}% ({SuccessfulPredictions}/{TotalOccurrences})";
    }

    /// <summary>
    /// 📊 Estatísticas completas da IA Híbrida
    /// </summary>
    public class HybridAIStats
    {
        public int TotalDecisions { get; set; }
        public int SuccessfulDecisions { get; set; }
        public decimal SuccessRate { get; set; }
        public int LearnedPatterns { get; set; }
        public TradingOpportunity? CurrentOpportunity { get; set; }
        public bool IsWaitingForTiming { get; set; }
        public decimal DemoBalance { get; set; }
        public int DemoOperations { get; set; }
        public RealTimeStats? RealTimeStats { get; set; }
        public string SystemStatus { get; set; } = "";
        public bool IsDemoMode { get; set; }
        public decimal CurrentConfidence => SuccessRate; // For UI compatibility
        public string DisplayText => IsDemoMode
            ? $"🎭 DEMO: R$ {DemoBalance:F2} | {SuccessRate:F1}% | {LearnedPatterns} padrões | {(IsWaitingForTiming ? "⏳ Aguardando" : "📊 Analisando")}"
            : $"💰 REAL: {SuccessRate:F1}% | {LearnedPatterns} padrões | {(IsWaitingForTiming ? "⏳ Aguardando" : "📊 Analisando")}";
    }

  }
    #endregion  