using System;
using System.Text.Json.Serialization;

namespace StrixBotAI.Models
{
    /// <summary>
    /// 🚀 Modelo para resultados do CRASH da Blaze
    /// </summary>
    public class CrashResult
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("crash_point")]
        public decimal CrashPoint { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; } = string.Empty; // red, black, white

        // 🎨 Propriedades calculadas
        public string DisplayText => $"🚀 {CrashPoint:F2}x - {CreatedAt:HH:mm:ss}";

        public string ColorEmoji => Color?.ToLower() switch
        {
            "red" => "🔴",
            "black" => "⚫",
            "white" => "⚪",
            _ => "🔘"
        };

        public bool IsHighMultiplier => CrashPoint >= 10.0m;
        public bool IsLowMultiplier => CrashPoint < 2.0m;
        public bool IsMediumMultiplier => CrashPoint >= 2.0m && CrashPoint < 10.0m;

        public string RiskLevel => CrashPoint switch
        {
            >= 20.0m => "🟢 Muito Alto",
            >= 10.0m => "🟡 Alto",
            >= 5.0m => "🟠 Médio",
            >= 2.0m => "🔴 Baixo",
            _ => "⚫ Muito Baixo"
        };

        public override string ToString() => DisplayText;
    }
}