using System;
using System.Collections.Generic;
using System.Linq;
using StrixBotAI.Models;

namespace StrixBotAI.AI
{
    /// <summary>
    /// DataProcessor - Limpeza, normalização, extração de features, validação e janela deslizante
    /// </summary>
    public class DataProcessor
    {
        // Limpa e normaliza dados de Crash
        public List<CrashResult> CleanCrashData(List<CrashResult> rawCrashes)
        {
            return rawCrashes
                .Where(c => c.CrashPoint > 0 && c.CreatedAt > DateTime.MinValue)
                .Select(c =>
                {
                    // Normalização simples: CrashPoint entre 0 e 100
                    c.CrashPoint = Math.Min(100, Math.Max(0, c.CrashPoint));
                    c.Color = string.IsNullOrWhiteSpace(c.Color) ? "unknown" : c.Color.ToLower();
                    return c;
                })
                .ToList();
        }

        // Limpa e normaliza dados de Double
        public List<DoubleResult> CleanDoubleData(List<DoubleResult> rawDoubles)
        {
            return rawDoubles
                .Where(d => !string.IsNullOrEmpty(d.Color) && d.CreatedAt > DateTime.MinValue)
                .Select(d =>
                {
                    d.Color = d.Color.ToLower();
                    return d;
                })
                .ToList();
        }

        // Extrai features numéricas e categóricas de Crash
        public List<double> ExtractCrashFeatures(List<CrashResult> crashes)
        {
            return crashes.Select(c => (double)c.CrashPoint).ToList();
        }

        // Extrai features categóricas de Double
        public List<string> ExtractDoubleFeatures(List<DoubleResult> doubles)
        {
            return doubles.Select(d => d.Color).ToList();
        }

        // Validação e detecção de anomalias em Crash
        public bool ValidateCrashData(List<CrashResult> crashes)
        {
            return crashes.All(c => c.CrashPoint > 0 && c.CrashPoint < 100 && !string.IsNullOrWhiteSpace(c.Color));
        }

        // Validação e detecção de anomalias em Double
        public bool ValidateDoubleData(List<DoubleResult> doubles)
        {
            var validColors = new HashSet<string> { "red", "black", "white" };
            return doubles.All(d => validColors.Contains(d.Color));
        }

        // Janela deslizante para análise multi-temporal
        public (List<CrashResult> crashes, List<DoubleResult> doubles) SlidingWindow(List<CrashResult> crashes, List<DoubleResult> doubles, int windowSize)
        {
            return (
                crashes.TakeLast(windowSize).ToList(),
                doubles.TakeLast(windowSize).ToList()
            );
        }
    }
}
