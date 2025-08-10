using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;
using StrixBotAI.AI;

namespace StrixBotAI.AI
{
    /// <summary>
    /// LearningPipeline - Orquestra o ciclo de aprendizado contínuo da IA
    /// </summary>
    public class LearningPipeline
    {
        private readonly HybridDataService _dataService;
        private readonly DataProcessor _dataProcessor;
        private readonly PatternDatabase _patternDatabase;

        public LearningPipeline(HybridDataService dataService, PatternDatabase patternDatabase)
        {
            _dataService = dataService;
            _dataProcessor = new DataProcessor();
            _patternDatabase = patternDatabase;
        }

        /// <summary>
        /// Executa o ciclo principal de aprendizado: histórico + tempo real
        /// </summary>
        public async Task RunLearningCycleAsync(int historyLimit = 50000, int windowSize = 500)
        {
            // 1. Carrega dados históricos do Supabase + cache
            var (rawCrashes, rawDoubles) = await _dataService.GetCompleteHistoryForAIAsync(historyLimit);

            // 2. Limpa e normaliza dados
            var cleanCrashes = _dataProcessor.CleanCrashData(rawCrashes);
            var cleanDoubles = _dataProcessor.CleanDoubleData(rawDoubles);

            // 3. Valida dados
            if (!_dataProcessor.ValidateCrashData(cleanCrashes) || !_dataProcessor.ValidateDoubleData(cleanDoubles))
            {
                Console.WriteLine("? Dados inválidos detectados no pipeline de aprendizado!");
                return;
            }

            // 4. Extrai features
            var crashFeatures = _dataProcessor.ExtractCrashFeatures(cleanCrashes);
            var doubleFeatures = _dataProcessor.ExtractDoubleFeatures(cleanDoubles);

            // 5. Aplica janela deslizante para análise multi-temporal
            var (windowCrashes, windowDoubles) = _dataProcessor.SlidingWindow(cleanCrashes, cleanDoubles, windowSize);

            // 6. Detecta padrões matemáticos (exemplo simplificado)
            var crashPattern = DetectCrashPattern(windowCrashes);
            var doublePattern = DetectDoublePattern(windowDoubles);

            // 7. Armazena padrões detectados
            if (crashPattern != null) _patternDatabase.AddOrUpdatePattern(crashPattern);
            if (doublePattern != null) _patternDatabase.AddOrUpdatePattern(doublePattern);

            // 8. Persiste padrões
            _patternDatabase.SavePatterns();

            Console.WriteLine($"? Pipeline de aprendizado executado: {windowCrashes.Count} crashes, {windowDoubles.Count} doubles, padrões salvos: {_patternDatabase.GetAllPatterns().Count}");
        }

        // Exemplo de detecção de padrão matemático para Crash
        private MathematicalPattern DetectCrashPattern(List<CrashResult> crashes)
        {
            if (crashes.Count < 50) return null;
            var avg = crashes.Average(c => c.CrashPoint);
            var lowCount = crashes.Count(c => c.CrashPoint < 2.0m);
            var highCount = crashes.Count(c => c.CrashPoint > 10.0m);
            var features = new Dictionary<string, decimal> {
                ["avg"] = avg,
                ["lowCount"] = lowCount,
                ["highCount"] = highCount
            };
            if (lowCount > 30 && highCount > 5)
            {
                return new MathematicalPattern
                {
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
                };
            }
            return null;
        }

        // Exemplo de detecção de padrão matemático para Double
        private MathematicalPattern DetectDoublePattern(List<DoubleResult> doubles)
        {
            if (doubles.Count < 50) return null;
            var redCount = doubles.Count(d => d.Color == "red");
            var blackCount = doubles.Count(d => d.Color == "black");
            var whiteCount = doubles.Count(d => d.Color == "white");
            var features = new Dictionary<string, decimal> {
                ["redCount"] = redCount,
                ["blackCount"] = blackCount,
                ["whiteCount"] = whiteCount
            };
            if (redCount > 20 && blackCount > 20 && whiteCount < 5)
            {
                return new MathematicalPattern
                {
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
                };
            }
            return null;
        }
    }
}
