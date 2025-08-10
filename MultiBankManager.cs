using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using StrixBotAI.Models;

namespace StrixBotAI.Trading
{
    /// <summary>
    /// 💰 Gerenciador avançado de banca para operação multi-jogos
    /// Suporta banca unificada, separada e inteligente
    /// </summary>
    public class MultiBankManager
    {
        private BankConfig _config;
        private readonly List<GameOperation> _operations;
        private readonly object _lockObject = new object();

        // 💰 Bancas específicas (para modo separado)
        private decimal _crashBank;
        private decimal _doubleBank;

        // 📊 Estatísticas por jogo
        private BankStats _crashStats;
        private BankStats _doubleStats;
        private BankStats _totalStats;

        public MultiBankManager(BankConfig config)
        {
            _config = config;
            _operations = new List<GameOperation>();

            InitializeBanks();
            InitializeStats();
        }

        #region 🏦 BANK INITIALIZATION

        /// <summary>
        /// 🏗️ Inicializa as bancas baseado no modo configurado
        /// </summary>
        private void InitializeBanks()
        {
            switch (_config.Mode)
            {
                case BankMode.Unified:
                    _crashBank = _config.CurrentBank;
                    _doubleBank = _config.CurrentBank;
                    break;

                case BankMode.Separated:
                    _crashBank = _config.CurrentBank * (_config.CrashBankPercentage / 100);
                    _doubleBank = _config.CurrentBank * (_config.DoubleBankPercentage / 100);
                    break;

                case BankMode.Intelligent:
                    _crashBank = _config.CurrentBank;
                    _doubleBank = _config.CurrentBank;
                    break;
            }

            Console.WriteLine($"💰 Bancas inicializadas - Crash: R$ {_crashBank:F2}, Double: R$ {_doubleBank:F2}");
        }

        /// <summary>
        /// 📊 Inicializa estatísticas
        /// </summary>
        private void InitializeStats()
        {
            _crashStats = new BankStats("Crash");
            _doubleStats = new BankStats("Double");
            _totalStats = new BankStats("Total");
        }

        #endregion

        #region 💰 BANK OPERATIONS

        /// <summary>
        /// 🚀 Retorna gerenciador de banca do Crash
        /// </summary>
        public GameBankManager GetCrashBank()
        {
            return new GameBankManager("crash", _crashBank, _config, _crashStats);
        }

        /// <summary>
        /// 🎯 Retorna gerenciador de banca do Double
        /// </summary>
        public GameBankManager GetDoubleBank()
        {
            return new GameBankManager("double", _doubleBank, _config, _doubleStats);
        }

        /// <summary>
        /// 📊 Registra operação realizada
        /// </summary>
        public void RegisterOperation(GameOperation operation)
        {
            lock (_lockObject)
            {
                _operations.Add(operation);

                // Atualiza estatísticas
                if (operation.Game == "crash")
                {
                    _crashStats.RegisterOperation(operation);
                    UpdateCrashBank(operation);
                }
                else if (operation.Game == "double")
                {
                    _doubleStats.RegisterOperation(operation);
                    UpdateDoubleBank(operation);
                }

                _totalStats.RegisterOperation(operation);
                UpdateTotalBank();

                // Verifica stop win/loss
                CheckStopConditions();

                Console.WriteLine($"💰 Operação registrada: {operation.DisplayText}");
                Console.WriteLine($"📊 {GetStatus()}");
            }
        }

        /// <summary>
        /// 🚀 Atualiza banca do Crash
        /// </summary>
        private void UpdateCrashBank(GameOperation operation)
        {
            if (_config.Mode == BankMode.Unified)
            {
                _config.CurrentBank += operation.Profit;
                _crashBank = _config.CurrentBank;
                _doubleBank = _config.CurrentBank;
            }
            else
            {
                _crashBank += operation.Profit;
                _config.CurrentBank = _crashBank + _doubleBank;
            }
        }

        /// <summary>
        /// 🎯 Atualiza banca do Double
        /// </summary>
        private void UpdateDoubleBank(GameOperation operation)
        {
            if (_config.Mode == BankMode.Unified)
            {
                _config.CurrentBank += operation.Profit;
                _crashBank = _config.CurrentBank;
                _doubleBank = _config.CurrentBank;
            }
            else
            {
                _doubleBank += operation.Profit;
                _config.CurrentBank = _crashBank + _doubleBank;
            }
        }

        /// <summary>
        /// 📈 Atualiza banca total
        /// </summary>
        private void UpdateTotalBank()
        {
            if (_config.Mode != BankMode.Unified)
            {
                _config.CurrentBank = _crashBank + _doubleBank;
            }
        }

        #endregion

        #region 🧠 INTELLIGENT ALLOCATION

        /// <summary>
        /// 🤖 Atualiza alocação inteligente baseada na IA
        /// </summary>
        public void UpdateIntelligentAllocation(Dictionary<string, decimal> allocation)
        {
            if (_config.Mode != BankMode.Intelligent) return;

            lock (_lockObject)
            {
                var totalBank = _config.CurrentBank;

                if (allocation.ContainsKey("crash"))
                {
                    var crashPercentage = allocation["crash"] / 100;
                    _crashBank = totalBank * crashPercentage;
                }

                if (allocation.ContainsKey("double"))
                {
                    var doublePercentage = allocation["double"] / 100;
                    _doubleBank = totalBank * doublePercentage;
                }

                Console.WriteLine($"🧠 Alocação inteligente atualizada - Crash: {allocation.GetValueOrDefault("crash", 50):F1}%, Double: {allocation.GetValueOrDefault("double", 50):F1}%");
            }
        }

        #endregion

        #region 🛡️ RISK MANAGEMENT

        /// <summary>
        /// ⚖️ Verifica se pode operar
        /// </summary>
        public bool CanOperate()
        {
            return _config.CanOperate() &&
                   (_crashBank >= _config.MinBetAmount || _doubleBank >= _config.MinBetAmount);
        }

        /// <summary>
        /// 🛑 Verifica condições de stop
        /// </summary>
        private void CheckStopConditions()
        {
            if (_config.CurrentBank <= _config.StopLoss)
            {
                Console.WriteLine($"🛑 STOP LOSS atingido! Banca atual: R$ {_config.CurrentBank:F2}");
                // Aqui você pode emitir evento para parar o bot
            }

            if (_config.CurrentBank >= _config.StopWin)
            {
                Console.WriteLine($"🎉 STOP WIN atingido! Lucro: R$ {_config.TotalProfit:F2}");
                // Aqui você pode emitir evento para parar o bot
            }
        }

        #endregion

        #region 📊 STATUS AND STATS

        /// <summary>
        /// 📈 Retorna status completo da banca
        /// </summary>
        public string GetStatus()
        {
            var profitPercent = _config.InitialBank > 0 ? (_config.TotalProfit / _config.InitialBank) * 100 : 0;
            return $"💰 R$ {_config.CurrentBank:F2} | 📈 {profitPercent:+0.0;-0.0}% | 🎯 {_config.WinRate:F1}% ({_config.WinBets}/{_config.TotalBets})";
        }

        /// <summary>
        /// 📊 Retorna estatísticas detalhadas
        /// </summary>
        public MultiBankStats GetDetailedStats()
        {
            return new MultiBankStats
            {
                TotalBank = _config.CurrentBank,
                CrashBank = _crashBank,
                DoubleBank = _doubleBank,
                TotalProfit = _config.TotalProfit,
                ProfitPercentage = _config.InitialBank > 0 ? (_config.TotalProfit / _config.InitialBank) * 100 : 0,
                TotalStats = _totalStats,
                CrashStats = _crashStats,
                DoubleStats = _doubleStats,
                Mode = _config.Mode,
                CanOperate = CanOperate(),
                RecentOperations = _operations.TakeLast(10).ToList()
            };
        }

        /// <summary>
        /// ⚙️ Atualiza configuração
        /// </summary>
        public void UpdateConfig(BankConfig newConfig)
        {
            _config = newConfig;
            InitializeBanks();
            Console.WriteLine("⚙️ Configuração da banca atualizada");
        }

        #endregion
    }

    /// <summary>
    /// 🎮 Gerenciador de banca específico por jogo
    /// </summary>
    public class GameBankManager
    {
        private readonly string _game;
        private readonly decimal _currentBank;
        private readonly BankConfig _config;
        private readonly BankStats _stats;

        public GameBankManager(string game, decimal currentBank, BankConfig config, BankStats stats)
        {
            _game = game;
            _currentBank = currentBank;
            _config = config;
            _stats = stats;
        }

        /// <summary>
        /// 💰 Retorna valor máximo de aposta para este jogo
        /// </summary>
        public decimal GetMaxBetAmount()
        {
            var maxByPercentage = _currentBank * (_config.MaxBetPercentage / 100);
            return Math.Min(Math.Max(maxByPercentage, _config.MinBetAmount), _config.MaxBetAmount);
        }

        /// <summary>
        /// ⚖️ Verifica se pode apostar valor específico
        /// </summary>
        public bool CanBet(decimal amount)
        {
            return amount >= _config.MinBetAmount &&
                   amount <= GetMaxBetAmount() &&
                   _currentBank >= amount;
        }

        /// <summary>
        /// 📊 Retorna estatísticas do jogo
        /// </summary>
        public BankStats GetStats() => _stats;

        /// <summary>
        /// 💰 Retorna banca atual
        /// </summary>
        public decimal GetCurrentBank() => _currentBank;
    }

    /// <summary>
    /// 📊 Estatísticas de uma banca específica
    /// </summary>
    public class BankStats
    {
        public string Game { get; }
        public int TotalBets { get; private set; }
        public int WinBets { get; private set; }
        public int LossBets { get; private set; }
        public decimal TotalProfit { get; private set; }
        public decimal BiggestWin { get; private set; }
        public decimal BiggestLoss { get; private set; }
        public DateTime LastOperation { get; private set; }

        public decimal WinRate => TotalBets > 0 ? (WinBets * 100.0m / TotalBets) : 0;
        public decimal AvgProfit => TotalBets > 0 ? TotalProfit / TotalBets : 0;

        public BankStats(string game)
        {
            Game = game;
        }

        public void RegisterOperation(GameOperation operation)
        {
            TotalBets++;
            LastOperation = operation.Timestamp;
            TotalProfit += operation.Profit;

            if (operation.Won)
            {
                WinBets++;
                if (operation.Profit > BiggestWin)
                    BiggestWin = operation.Profit;
            }
            else
            {
                LossBets++;
                if (operation.Profit < BiggestLoss)
                    BiggestLoss = operation.Profit;
            }
        }

        public string GetSummary() => $"{Game}: {WinRate:F1}% ({WinBets}/{TotalBets}) | R$ {TotalProfit:+0.00;-0.00}";
    }

    /// <summary>
    /// 📊 Estatísticas completas da banca múltipla
    /// </summary>
    public class MultiBankStats
    {
        public decimal TotalBank { get; set; }
        public decimal CrashBank { get; set; }
        public decimal DoubleBank { get; set; }
        public decimal TotalProfit { get; set; }
        public decimal ProfitPercentage { get; set; }
        public BankStats TotalStats { get; set; } = new("Total");
        public BankStats CrashStats { get; set; } = new("Crash");
        public BankStats DoubleStats { get; set; } = new("Double");
        public BankMode Mode { get; set; }
        public bool CanOperate { get; set; }
        public List<GameOperation> RecentOperations { get; set; } = new();

        public string GetSummary() => $"💰 R$ {TotalBank:F2} | {TotalStats.GetSummary()} | 🚀 {CrashStats.GetSummary()} | 🎯 {DoubleStats.GetSummary()}";
    }

    /// <summary>
    /// ⏱️ Gerenciador de delays inteligentes entre operações
    /// </summary>
    public class DelayManager : IDisposable
    {
        private readonly List<CancellationTokenSource> _activeCancellations;
        private readonly object _lockObject = new object();
        private bool _disposed = false;

        public DelayManager()
        {
            _activeCancellations = new List<CancellationTokenSource>();
        }

        /// <summary>
        /// ⏳ Aplica delay inteligente
        /// </summary>
        public async Task WaitAsync(int seconds)
        {
            if (seconds <= 0) return;

            var cts = new CancellationTokenSource();

            lock (_lockObject)
            {
                _activeCancellations.Add(cts);
            }

            try
            {
                Console.WriteLine($"⏳ Aguardando {seconds}s antes da próxima operação...");
                await Task.Delay(TimeSpan.FromSeconds(seconds), cts.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("⏹️ Delay cancelado");
            }
            finally
            {
                lock (_lockObject)
                {
                    _activeCancellations.Remove(cts);
                }
                cts.Dispose();
            }
        }

        /// <summary>
        /// ⏹️ Cancela todos os delays ativos
        /// </summary>
        public void CancelAllDelays()
        {
            lock (_lockObject)
            {
                foreach (var cts in _activeCancellations)
                {
                    cts.Cancel();
                }
                _activeCancellations.Clear();
            }

            Console.WriteLine("⏹️ Todos os delays cancelados");
        }

        /// <summary>
        /// 🧮 Calcula delay baseado na confiança e risco
        /// </summary>
        public int CalculateIntelligentDelay(decimal confidence, bool isHighRisk, int baseDelay = 3)
        {
            // Reduz delay para alta confiança
            var confidenceMultiplier = confidence >= 90 ? 0.5m :
                                     confidence >= 80 ? 0.7m :
                                     confidence >= 70 ? 0.9m : 1.0m;

            // Aumenta delay para alto risco
            var riskMultiplier = isHighRisk ? 1.5m : 1.0m;

            var calculatedDelay = (int)(baseDelay * confidenceMultiplier * riskMultiplier);
            return Math.Max(1, Math.Min(calculatedDelay, 10)); // Entre 1 e 10 segundos
        }

        public void Dispose()
        {
            if (_disposed) return;

            CancelAllDelays();
            _disposed = true;
        }
    }
}