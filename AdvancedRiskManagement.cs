using System;
using System.Collections.Generic;
using System.Linq;
using StrixBotAI.Models;

namespace StrixBotAI.Trading
{
    public class AdvancedRiskManagement
    {
        private readonly List<GameOperation> _operationHistory = new();
        private readonly Dictionary<string, RiskPattern> _riskPatterns = new();
        public RiskConfig Config { get; set; }
        public RiskStats CurrentStats { get; private set; }
        public AdvancedRiskManagement(RiskConfig config)
        {
            Config = config;
            CurrentStats = new RiskStats();
            // Corrigido: método privado para inicializar padrões
            this.InitializeRiskPatterns();
        }
        private void InitializeRiskPatterns()
        {
            // Padrões de risco por jogo
            _riskPatterns["crash"] = new RiskPattern
            {
                Game = "crash",
                DangerousPatterns = new[] { "5+ consecutive losses", "80%+ loss rate" },
                SafePatterns = new[] { "70%+ win rate", "consistent profits" }
            };
            _riskPatterns["double"] = new RiskPattern
            {
                Game = "double",
                DangerousPatterns = new[] { "white sequence losses", "opposite color persistence" },
                SafePatterns = new[] { "color balance", "white timing" }
            };
        }
        // ...restante do código...
    }
    public class RiskConfig
    {
        public decimal StopLoss { get; set; } = 80.0m;
        public decimal StopWin { get; set; } = 150.0m;
        public bool StopOnWin { get; set; } = true;
        public bool UseProgressiveStopLoss { get; set; } = true;
        public bool UseProgressiveStopWin { get; set; } = true;
        public decimal MaxLossPercentage { get; set; } = 20.0m;
        public decimal MinWinPercentage { get; set; } = 50.0m;
        public decimal MinBetAmount { get; set; } = 1.0m;
        public decimal MaxBetAmount { get; set; } = 100.0m;
        public decimal MaxBetPercentage { get; set; } = 5.0m;
        public decimal MinConfidenceVeryLowRisk { get; set; } = 60.0m;
        public decimal MinConfidenceLowRisk { get; set; } = 65.0m;
        public decimal MinConfidenceMediumRisk { get; set; } = 70.0m;
        public decimal MinConfidenceHighRisk { get; set; } = 80.0m;
        public decimal MinConfidenceVeryHighRisk { get; set; } = 90.0m;
        public int MaxConsecutiveLosses { get; set; } = 5;
        public int SequenceAnalysisLength { get; set; } = 20;
        public int MaxHistorySize { get; set; } = 1000;
    }
    public class RiskAnalysis
    {
        // ...existing code...
    }
    public class StopDecision
    {
        // ...existing code...
    }
    public class RiskStats
    {
        // ...existing code...
    }
    public class RiskPattern
    {
        public string Game { get; set; } = "";
        public string[] DangerousPatterns { get; set; } = Array.Empty<string>();
        public string[] SafePatterns { get; set; } = Array.Empty<string>();
    }
    public enum RiskLevel
    {
        VERY_LOW = 1,
        LOW = 2,
        MEDIUM = 3,
        HIGH = 4,
        VERY_HIGH = 5,
        CRITICAL = 6
    }
    public enum StopType
    {
        Continue,
        StopLoss,
        StopWin,
        PercentageLoss,
        PercentageWin
    }
}
