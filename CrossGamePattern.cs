using System;
using System.Collections.Generic;

namespace StrixBotAI.Models
{
    /// <summary>
    /// 🔗 Padrão de correlação entre Crash e Double 
    /// O cérebro do pensamento cruzado do Strix Bot
    /// </summary>
    public class CrossGamePattern
    {
        public string PatternName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // 🚀 Condições no Crash
        public List<decimal> CrashTriggers { get; set; } = new();
        public int CrashSequenceLength { get; set; }
        public decimal CrashAverageMultiplier { get; set; }

        // 🎯 Condições no Double  
        public List<string> DoubleTriggers { get; set; } = new();
        public int DoubleSequenceLength { get; set; }
        public string LastDoubleColor { get; set; } = string.Empty;

        // 📊 Estatísticas do padrão
        public decimal SuccessRate { get; set; } // 0-100%
        public int TimesDetected { get; set; }
        public int TimesSuccessful { get; set; }
        public DateTime LastDetected { get; set; }

        // 🎯 Previsão baseada no padrão
        public string PredictedGame { get; set; } = string.Empty; // "crash" ou "double"
        public string PredictedAction { get; set; } = string.Empty;
        public decimal PredictedValue { get; set; }
        public string PredictedColor { get; set; } = string.Empty;
        public decimal Confidence { get; set; }

        // 🧠 Lógica de validação
        public bool IsActive => SuccessRate >= 60 && TimesDetected >= 5;
        public bool IsHighConfidence => Confidence >= 75;
        public bool IsRecentPattern => DateTime.Now - LastDetected <= TimeSpan.FromHours(1);

        public string StatusEmoji => (SuccessRate, IsActive) switch
        {
            ( >= 80, true) => "🔥",
            ( >= 70, true) => "✅",
            ( >= 60, true) => "🟡",
            (_, false) => "❌"
        };

        public string DisplayText => $"{StatusEmoji} {PatternName} | {SuccessRate:F1}% | {TimesSuccessful}/{TimesDetected}";

        public override string ToString() => DisplayText;
    }

    /// <summary>
    /// 💰 Configuração avançada de banca para operação inteligente
    /// </summary>
    public class BankConfig
    {
        // 💰 Configuração geral
        public decimal InitialBank { get; set; }
        public decimal CurrentBank { get; set; }
        public decimal StopWin { get; set; }
        public decimal StopLoss { get; set; }

        // 🎮 Configuração por jogo
        public BankMode Mode { get; set; } = BankMode.Intelligent;
        public decimal CrashBankPercentage { get; set; } = 50; // % da banca para crash
        public decimal DoubleBankPercentage { get; set; } = 50; // % da banca para double

        // 🎯 Configurações de apostas
        public decimal MaxBetPercentage { get; set; } = 5; // % máximo por aposta
        public decimal MinBetAmount { get; set; } = 1.0m;
        public decimal MaxBetAmount { get; set; } = 100.0m;

        // ⚙️ Configurações de operação
        public bool AllowCrash { get; set; } = true;
        public bool AllowDouble { get; set; } = true;
        public bool AllowSimultaneous { get; set; } = false; // Apostar nos 2 ao mesmo tempo
        public int DelayBetweenGames { get; set; } = 3; // segundos

        // 🎯 Configurações específicas do Crash
        public List<decimal> CrashTargetMultipliers { get; set; } = new() { 2.0m, 3.0m, 5.0m };
        public bool CrashAutoTarget { get; set; } = true; // IA escolhe multiplicador

        // 🎨 Configurações específicas do Double
        public List<string> DoubleAllowedColors { get; set; } = new() { "red", "black" };
        public bool DoubleIncludeWhite { get; set; } = false;
        public bool DoubleAutoColor { get; set; } = true; // IA escolhe cor

        // 📊 Estatísticas
        public int TotalBets { get; set; }
        public int WinBets { get; set; }
        public int LossBets { get; set; }
        public decimal TotalProfit => CurrentBank - InitialBank;
        public decimal WinRate => TotalBets > 0 ? (WinBets * 100.0m / TotalBets) : 0;

        // 🎯 Métodos de cálculo
        public decimal GetMaxBetAmount()
        {
            var maxByPercentage = CurrentBank * (MaxBetPercentage / 100);
            return Math.Min(Math.Max(maxByPercentage, MinBetAmount), MaxBetAmount);
        }

        public decimal GetCrashBankAmount()
        {
            return Mode switch
            {
                BankMode.Unified => CurrentBank,
                BankMode.Separated => CurrentBank * (CrashBankPercentage / 100),
                BankMode.Intelligent => CurrentBank, // IA decide dinamicamente
                _ => CurrentBank
            };
        }

        public decimal GetDoubleBankAmount()
        {
            return Mode switch
            {
                BankMode.Unified => CurrentBank,
                BankMode.Separated => CurrentBank * (DoubleBankPercentage / 100),
                BankMode.Intelligent => CurrentBank, // IA decide dinamicamente  
                _ => CurrentBank
            };
        }

        public bool CanOperate()
        {
            return CurrentBank > StopLoss &&
                   CurrentBank < StopWin &&
                   CurrentBank >= MinBetAmount;
        }

        public string GetStatus()
        {
            var profitPercent = InitialBank > 0 ? (TotalProfit / InitialBank) * 100 : 0;
            return $"💰 R$ {CurrentBank:F2} | 📈 {profitPercent:+0.0;-0.0}% | 🎯 {WinRate:F1}% ({WinBets}/{TotalBets})";
        }
    }

    /// <summary>
    /// 🎮 Modos de operação da banca
    /// </summary>
    public enum BankMode
    {
        /// <summary>Uma banca para ambos os jogos</summary>
        Unified,

        /// <summary>Banca separada por jogo (% fixa)</summary>
        Separated,

        /// <summary>IA decide dinamicamente onde alocar</summary>
        Intelligent
    }

    /// <summary>
    /// 🎯 Resultado de uma operação no jogo
    /// </summary>
    public class GameOperation
    {
        public string Game { get; set; } = string.Empty; // "crash" ou "double"
        public string Action { get; set; } = string.Empty; // "BET", "CASHOUT", "WAIT"
        public decimal BetAmount { get; set; }
        public decimal ResultMultiplier { get; set; }
        public string ResultColor { get; set; } = string.Empty;
        public bool Won { get; set; }
        public decimal Profit { get; set; } // Pode ser negativo (loss)
        public DateTime Timestamp { get; set; }
        public string Strategy { get; set; } = string.Empty;
        public decimal Confidence { get; set; }

        public string ResultEmoji => Won ? "✅" : "❌";
        public string GameEmoji => Game?.ToLower() switch
        {
            "crash" => "🚀",
            "double" => "🎯",
            _ => "🎮"
        };

        public string DisplayText => $"{ResultEmoji} {GameEmoji} {Game.ToUpper()}: R$ {BetAmount:F2} → {(Won ? "+" : "")}{Profit:F2} | {Strategy}";

        public override string ToString() => DisplayText;
    }
}