using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;
using StrixBotAI.AI;

namespace StrixBotAI.Trading
{
    /// <summary>
    /// 🎮 Coordenador principal de operações do Strix Bot
    /// Gerencia operação simultânea entre Crash e Double com IA
    /// </summary>
    public class OperationCoordinator : IDisposable
    {
        private readonly SupabaseService _supabaseService;
        private readonly CrossGameAnalyzer _crossGameAnalyzer;
        private readonly MultiBankManager _bankManager;
        private readonly DelayManager _delayManager;

        private readonly Timer _analysisTimer;
        private readonly Timer _dataUpdateTimer;

        private bool _isRunning = false;
        private bool _disposed = false;

        // 📊 Cache de dados
        private List<CrashResult> _crashHistory = new();
        private List<DoubleResult> _doubleHistory = new();
        private List<TradingSignal> _activeSignals = new();
        private List<GameOperation> _recentOperations = new();

        // ⚙️ Configurações
        public BankConfig BankConfig { get; private set; }
        public bool IsRunning => _isRunning;

        // 📡 Eventos
        public event EventHandler<TradingSignal>? SignalGenerated;
        public event EventHandler<GameOperation>? OperationExecuted;
        public event EventHandler<IntelligentDecision>? DecisionMade;
        public event EventHandler<string>? StatusChanged;

        public OperationCoordinator(
            SupabaseService supabaseService,
            BankConfig bankConfig)
        {
            _supabaseService = supabaseService;
            _crossGameAnalyzer = new CrossGameAnalyzer(_supabaseService);
            _bankManager = new MultiBankManager(bankConfig);
            _delayManager = new DelayManager();

            BankConfig = bankConfig;

            // 🕐 Timers para análise automática
            _analysisTimer = new Timer(PerformIntelligentAnalysis, null, Timeout.Infinite, Timeout.Infinite);
            _dataUpdateTimer = new Timer(UpdateDataCache, null, Timeout.Infinite, Timeout.Infinite);

            Console.WriteLine("🦉 OperationCoordinator inicializado!");
        }

        #region 🎮 MAIN CONTROL METHODS

        /// <summary>
        /// ▶️ Inicia operação inteligente do Strix Bot
        /// </summary>
        public async Task StartAsync()
        {
            if (_isRunning) return;

            try
            {
                _isRunning = true;
                OnStatusChanged("🟢 Strix Bot iniciado - Carregando dados...");

                // 📊 Carrega dados iniciais
                await LoadInitialData();

                // 🕐 Inicia timers
                _dataUpdateTimer.Change(TimeSpan.Zero, TimeSpan.FromSeconds(10)); // Atualiza dados a cada 10s
                _analysisTimer.Change(TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(15)); // Análise a cada 15s

                OnStatusChanged("✅ Strix Bot operando - IA ativa!");
                Console.WriteLine("🚀 Strix Bot AI iniciado com sucesso!");
            }
            catch (Exception ex)
            {
                OnStatusChanged($"❌ Erro ao iniciar: {ex.Message}");
                Console.WriteLine($"❌ Erro ao iniciar OperationCoordinator: {ex.Message}");
                await StopAsync();
            }
        }

        /// <summary>
        /// ⏹️ Para operação do Strix Bot
        /// </summary>
        public async Task StopAsync()
        {
            if (!_isRunning) return;

            try
            {
                _isRunning = false;

                // Para timers
                _analysisTimer.Change(Timeout.Infinite, Timeout.Infinite);
                _dataUpdateTimer.Change(Timeout.Infinite, Timeout.Infinite);

                // Cancela operações pendentes
                _delayManager.CancelAllDelays();

                OnStatusChanged("🔴 Strix Bot parado");
                Console.WriteLine("⏹️ Strix Bot AI parado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao parar: {ex.Message}");
            }
        }

        #endregion

        #region 📊 DATA MANAGEMENT

        /// <summary>
        /// 📥 Carrega dados iniciais
        /// </summary>
        private async Task LoadInitialData()
        {
            try
            {
                var (crashes, doubles) = await _supabaseService.GetRealTimeDataAsync(100);
                _crashHistory = crashes;
                _doubleHistory = doubles;

                Console.WriteLine($"📊 Dados carregados: {crashes.Count} crashes, {doubles.Count} doubles");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao carregar dados: {ex.Message}");
            }
        }

        /// <summary>
        /// 🔄 Atualiza cache de dados (Timer callback)
        /// </summary>
        private void UpdateDataCache(object? state)
        {
            if (!_isRunning) return;
            _ = UpdateDataCacheAsync();
        }
        private async Task UpdateDataCacheAsync()
        {
            try
            {
                var (newCrashes, newDoubles) = await _supabaseService.GetRealTimeDataAsync(50);

                // Atualiza apenas se há dados novos
                if (newCrashes.Count > 0 && (
                    _crashHistory.Count == 0 ||
                    newCrashes[0].Id != _crashHistory[0].Id))
                {
                    _crashHistory = newCrashes.Concat(_crashHistory).Take(200).ToList();
                    Console.WriteLine($"🚀 Novo crash: {newCrashes[0].DisplayText}");
                }

                if (newDoubles.Count > 0 && (
                    _doubleHistory.Count == 0 ||
                    newDoubles[0].Id != _doubleHistory[0].Id))
                {
                    _doubleHistory = newDoubles.Concat(_doubleHistory).Take(200).ToList();
                    Console.WriteLine($"🎯 Novo double: {newDoubles[0].DisplayText}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao atualizar dados: {ex.Message}");
            }
        }

        /// <summary>
        /// 🤖 Executa análise inteligente completa (Timer callback)
        /// </summary>
        private void PerformIntelligentAnalysis(object? state)
        {
            if (!_isRunning || _crashHistory.Count == 0 || _doubleHistory.Count == 0) return;
            _ = PerformIntelligentAnalysisAsync();
        }
        private async Task PerformIntelligentAnalysisAsync()
        {
            try
            {
                // 🧠 Análise inteligente cruzada
                var decision = await _crossGameAnalyzer.MakeIntelligentDecisionAsync(
                    _crashHistory, _doubleHistory, BankConfig);

                OnDecisionMade(decision);

                // 🎯 Executa decisão se for confiável
                if (decision.ShouldExecute && _bankManager.CanOperate())
                {
                    await ExecuteIntelligentDecision(decision);
                }
                else if (decision.Action == "WAIT")
                {
                    // Gera sinal de espera
                    var waitSignal = new TradingSignal
                    {
                        Game = "system",
                        Action = "WAIT",
                        Confidence = decision.Confidence,
                        Strategy = "Intelligent Analysis",
                        Timestamp = DateTime.Now
                    };

                    OnSignalGenerated(waitSignal);
                }

                // 📊 Atualiza alocação de banca se modo inteligente
                if (BankConfig.Mode == BankMode.Intelligent)
                {
                    _bankManager.UpdateIntelligentAllocation(decision.BankAllocation);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise inteligente: {ex.Message}");
            }
        }

        /// <summary>
        /// ⚡ Executa decisão inteligente
        /// </summary>
        private async Task ExecuteIntelligentDecision(IntelligentDecision decision)
        {
            try
            {
                // 🎯 Calcula valor da aposta baseado na banca
                var gameBank = decision.RecommendedGame == "crash"
                    ? _bankManager.GetCrashBank()
                    : _bankManager.GetDoubleBank();

                var betAmount = Math.Min(
                    decision.Value,
                    gameBank.GetMaxBetAmount());

                if (betAmount < BankConfig.MinBetAmount)
                {
                    Console.WriteLine($"⚠️ Valor muito baixo para apostar: R$ {betAmount:F2}");
                    return;
                }

                // ⏱️ Aplica delay se necessário
                if (decision.DelaySeconds > 0)
                {
                    await _delayManager.WaitAsync(decision.DelaySeconds);
                }

                // 🎮 Cria operação
                var operation = new GameOperation
                {
                    Game = decision.RecommendedGame,
                    Action = decision.Action,
                    BetAmount = betAmount,
                    ResultColor = decision.Color,
                    Strategy = decision.PatternUsed,
                    Confidence = decision.Confidence,
                    Timestamp = DateTime.Now
                };

                // 📡 Gera sinal
                var signal = new TradingSignal
                {
                    Game = decision.RecommendedGame,
                    Action = decision.Action,
                    Value = betAmount,
                    Color = decision.Color,
                    Confidence = decision.Confidence,
                    Strategy = decision.PatternUsed,
                    Timestamp = DateTime.Now
                };

                OnSignalGenerated(signal);

                // 🎲 Simula execução da aposta (aqui você integraria com API da Blaze)
                var success = await SimulateGameExecution(operation);

                // 📊 Registra resultado
                _bankManager.RegisterOperation(operation);
                _recentOperations.Add(operation);

                // 💾 Salva no banco
                await _supabaseService.SaveGameOperationAsync(operation);

                OnOperationExecuted(operation);

                Console.WriteLine($"🎮 Operação executada: {operation.DisplayText}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao executar decisão: {ex.Message}");
            }
        }

        #endregion

        #region 🎲 GAME SIMULATION

        /// <summary>
        /// 🎲 Simula execução da operação (substituir por integração real)
        /// </summary>
        private async Task<bool> SimulateGameExecution(GameOperation operation)
        {
            try
            {
                // ⏱️ Simula delay da operação
                await Task.Delay(1000);

                if (operation.Game == "crash")
                {
                    return await SimulateCrashOperation(operation);
                }
                else if (operation.Game == "double")
                {
                    return await SimulateDoubleOperation(operation);
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na simulação: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 🚀 Simula operação no Crash
        /// </summary>
        private async Task<bool> SimulateCrashOperation(GameOperation operation)
        {
            // Usa último resultado real do crash para simular
            var latestCrash = _crashHistory.FirstOrDefault();
            if (latestCrash == null) return false;

            operation.ResultMultiplier = latestCrash.CrashPoint;

            // Simula cashout no valor target
            var targetMultiplier = operation.Strategy.Contains("High") ? 3.5m :
                                 operation.Strategy.Contains("Low") ? 1.3m : 2.0m;

            operation.Won = latestCrash.CrashPoint >= targetMultiplier;
            operation.Profit = operation.Won
                ? operation.BetAmount * (targetMultiplier - 1)
                : -operation.BetAmount;

            return operation.Won;
        }

        /// <summary>
        /// 🎯 Simula operação no Double
        /// </summary>
        private async Task<bool> SimulateDoubleOperation(GameOperation operation)
        {
            // Usa último resultado real do double para simular
            var latestDouble = _doubleHistory.FirstOrDefault();
            if (latestDouble == null) return false;

            operation.ResultColor = latestDouble.Color;
            operation.ResultMultiplier = latestDouble.Multiplier;

            // Verifica se acertou a cor
            operation.Won = latestDouble.Color.Equals(operation.ResultColor, StringComparison.OrdinalIgnoreCase);
            operation.Profit = operation.Won
                ? operation.BetAmount * (operation.ResultMultiplier - 1)
                : -operation.BetAmount;

            return operation.Won;
        }

        #endregion

        #region 📊 PUBLIC METHODS

        /// <summary>
        /// 📈 Retorna estatísticas atuais
        /// </summary>
        public StrixBotStats GetCurrentStats()
        {
            return new StrixBotStats
            {
                IsRunning = _isRunning,
                BankStatus = _bankManager.GetStatus(),
                ActiveSignals = _activeSignals.Count,
                TotalOperations = _recentOperations.Count,
                CrashDataCount = _crashHistory.Count,
                DoubleDataCount = _doubleHistory.Count,
                KnownPatterns = _crossGameAnalyzer.GetKnownPatterns().Count,
                LastUpdate = DateTime.Now
            };
        }

        /// <summary>
        /// 📊 Retorna operações recentes
        /// </summary>
        public List<GameOperation> GetRecentOperations(int limit = 20)
        {
            return _recentOperations
                .OrderByDescending(o => o.Timestamp)
                .Take(limit)
                .ToList();
        }

        /// <summary>
        /// 🔗 Retorna padrões ativos
        /// </summary>
        public List<CrossGamePattern> GetActivePatterns()
        {
            return _crossGameAnalyzer.GetKnownPatterns()
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.Confidence)
                .ToList();
        }

        /// <summary>
        /// ⚙️ Atualiza configuração da banca
        /// </summary>
        public void UpdateBankConfig(BankConfig newConfig)
        {
            BankConfig = newConfig;
            _bankManager.UpdateConfig(newConfig);
            Console.WriteLine("⚙️ Configuração da banca atualizada");
        }

        #endregion

        #region 📡 EVENT HANDLERS

        private void OnSignalGenerated(TradingSignal signal)
        {
            _activeSignals.Add(signal);

            // Mantém apenas últimos 50 sinais
            if (_activeSignals.Count > 50)
            {
                _activeSignals = _activeSignals.TakeLast(50).ToList();
            }

            SignalGenerated?.Invoke(this, signal);
        }

        private void OnOperationExecuted(GameOperation operation)
        {
            OperationExecuted?.Invoke(this, operation);
        }

        private void OnDecisionMade(IntelligentDecision decision)
        {
            DecisionMade?.Invoke(this, decision);
        }

        private void OnStatusChanged(string status)
        {
            StatusChanged?.Invoke(this, status);
        }

        #endregion

        #region 🗑️ DISPOSE

        public void Dispose()
        {
            if (_disposed) return;

            // Não aguarde StopAsync, apenas chame e ignore o resultado
            _ = StopAsync();

            _analysisTimer?.Dispose();
            _dataUpdateTimer?.Dispose();
            _delayManager?.Dispose();

            _disposed = true;
            Console.WriteLine("🗑️ OperationCoordinator disposed");
        }

        #endregion
    }

    #region 📊 STATS MODEL

    /// <summary>
    /// 📊 Estatísticas do Strix Bot
    /// </summary>
    public class StrixBotStats
    {
        public bool IsRunning { get; set; }
        public string BankStatus { get; set; } = string.Empty;
        public int ActiveSignals { get; set; }
        public int TotalOperations { get; set; }
        public int CrashDataCount { get; set; }
        public int DoubleDataCount { get; set; }
        public int KnownPatterns { get; set; }
        public DateTime LastUpdate { get; set; }

        public string DisplayText => $"🦉 Strix Bot | {(IsRunning ? "🟢 Ativo" : "🔴 Parado")} | {BankStatus} | 📊 {ActiveSignals} sinais | 🎮 {TotalOperations} ops | 🧠 {KnownPatterns} padrões";

        public override string ToString() => DisplayText;
    }

    #endregion
}