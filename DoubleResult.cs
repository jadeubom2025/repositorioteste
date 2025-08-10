using System;
using System.Text.Json.Serialization;

namespace StrixBotAI.Models
{
    /// <summary>
    /// 🎯 Modelo para resultados do DOUBLE da Blaze
    /// </summary>
    public class DoubleResult
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("roll")]
        public int Roll { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; } = string.Empty; // red, black, white

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        // 🎨 Propriedades calculadas
        public string DisplayText => $"🎯 {Roll} ({ColorEmoji}) - {CreatedAt:HH:mm:ss}";

        public string ColorEmoji => Color?.ToLower() switch
        {
            "red" => "🔴",
            "black" => "⚫",
            "white" => "⚪",
            _ => "🔘"
        };

        public bool IsRed => Color?.ToLower() == "red";
        public bool IsBlack => Color?.ToLower() == "black";
        public bool IsWhite => Color?.ToLower() == "white";

        public decimal Multiplier => Color?.ToLower() switch
        {
            "white" => 14.0m, // White paga 14x
            "red" => 2.0m,    // Red paga 2x
            "black" => 2.0m,  // Black paga 2x
            _ => 1.0m
        };

        public string RiskCategory => Color?.ToLower() switch
        {
            "white" => "🤍 Alto Risco - Alto Retorno",
            "red" => "🔴 Baixo Risco - Baixo Retorno",
            "black" => "⚫ Baixo Risco - Baixo Retorno",
            _ => "🔘 Desconhecido"
        };

        public override string ToString() => DisplayText;
    }
}