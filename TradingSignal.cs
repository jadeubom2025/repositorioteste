using System;

namespace StrixBotAI.Models
{
    /// <summary>
    /// 📡 Sinal de trading gerado pelas estratégias do Strix Bot
    /// </summary>
    public class TradingSignal
    {
        public string Game { get; set; } = string.Empty; // "crash" ou "double"
        public string Action { get; set; } = string.Empty; // "BET", "CASHOUT", "WAIT", "SKIP"
        public decimal Value { get; set; } // Para crash: ponto de saída, Para double: valor da aposta
        public string Color { get; set; } = string.Empty; // Para double: "red", "black", "white"
        public decimal Confidence { get; set; } // 0-100%
        public string Strategy { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }

        // 🎨 Propriedades para exibição
        public string GameEmoji => Game?.ToLower() switch
        {
            "crash" => "🚀",
            "double" => "🎯",
            "system" => "🤖",
            _ => "🎮"
        };

        public string ActionEmoji => Action?.ToUpper() switch
        {
            "BET" => "💰",
            "CASHOUT" => "💸",
            "WAIT" => "⏳",
            "SKIP" => "⏭️",
            "START" => "▶️",
            "STOP" => "⏹️",
            _ => "❓"
        };

        public string ColorEmoji => Color?.ToLower() switch
        {
            "red" => "🔴",
            "black" => "⚫",
            "white" => "⚪",
            _ => ""
        };

        public string ConfidenceLevel => Confidence switch
        {
            >= 90 => "🔥 Muito Alta",
            >= 75 => "✅ Alta",
            >= 60 => "🟡 Média",
            >= 40 => "🟠 Baixa",
            _ => "❌ Muito Baixa"
        };

        public string ConfidenceColor => Confidence switch
        {
            >= 80 => "Green",
            >= 60 => "Orange",
            >= 40 => "Yellow",
            _ => "Red"
        };

        public string DisplayText => Game?.ToLower() switch
        {
            "crash" => $"{GameEmoji} CRASH: {ActionEmoji} {Action} R$ {Value:F2} | Cashout: {Color}x | {ConfidenceLevel} ({Confidence:F0}%)",
            "double" => $"{GameEmoji} DOUBLE: {ActionEmoji} {Action} {ColorEmoji} {Color?.ToUpper()} | R$ {Value:F2} | {ConfidenceLevel} ({Confidence:F0}%)",
            _ => $"{GameEmoji} {Action} | {Strategy}"
        };

        public string TimeFormatted => Timestamp.ToString("HH:mm:ss");

        public bool IsValidSignal => !string.IsNullOrEmpty(Game) &&
                                   !string.IsNullOrEmpty(Action) &&
                                   Confidence > 0;

        public bool IsHighConfidence => Confidence >= 70;
        public bool IsMediumConfidence => Confidence >= 50 && Confidence < 70;
        public bool IsLowConfidence => Confidence < 50;

        public override string ToString() => DisplayText;
    }
}