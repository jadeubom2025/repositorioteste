using StrixBotAI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.ComponentModel;
using System.Numerics;

namespace StrixBotAI.Models
{
    /// <summary>
    /// 📊 Estatísticas para dashboard da IA
    /// </summary>
    public class DashboardStats
    {
        public int TotalCrashes { get; set; }
        public int TotalDoubles { get; set; }
        public decimal AverageCrashMultiplier { get; set; }
        public decimal CrashWinRate { get; set; }
        public int RedCount { get; set; }
        public int BlackCount { get; set; }
        public int WhiteCount { get; set; }
        public decimal DoubleWinRate { get; set; }
        public string StatusText { get; set; } = string.Empty;

        // Propriedades esperadas
        public int CrashCount24h { get; set; }
        public int DoubleCount24h { get; set; }
        public decimal CrashAvgMultiplier { get; set; }
        public int DoubleWhiteCount { get; set; }
        public CrashResult? LastCrash { get; set; }
        public DoubleResult? LastDouble { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string DisplayText => $"📊 {CrashCount24h} crashes | {DoubleCount24h} doubles | Avg: {CrashAvgMultiplier:F2}x | White: {DoubleWhiteCount}";
    }

    /// <summary>
    /// 📊 Análise de padrões do Crash para IA
    /// </summary>
    public class CrashAnalysis
    {
        public string TrendStatus { get; set; } = string.Empty;
        public decimal LowPercentage { get; set; }
        public int MediumMultipliers { get; set; }
        public int HighMultipliers { get; set; }
        public string DisplayText { get; set; } = string.Empty;

        // Propriedades esperadas
        public int TotalCrashes { get; set; }
        public int LowMultipliers { get; set; }
        public decimal AverageMultiplier { get; set; }
        public decimal MaxMultiplier { get; set; }
        public decimal MinMultiplier { get; set; }
        public List<CrashResult> RecentCrashes { get; set; } = new();
        public DateTime AnalyzedAt { get; set; }

        public string Summary => $"🚀 {TotalCrashes} crashes | Avg: {AverageMultiplier:F2}x | Low: {LowPercentage:F1}%";
    }

    /// <summary>
    /// 📊 Análise de padrões do Double para IA
    /// </summary>
    public class DoubleAnalysis
    {
        public string ColorBalance { get; set; } = string.Empty;
        public string SuggestedColor { get; set; } = string.Empty;
        public string DisplayText { get; set; } = string.Empty;

        // Propriedades esperadas
        public int TotalRounds { get; set; }
        public int RedCount { get; set; }
        public int BlackCount { get; set; }
        public int WhiteCount { get; set; }
        public decimal RedPercentage { get; set; }
        public decimal BlackPercentage { get; set; }
        public decimal WhitePercentage { get; set; }
        public List<string> LastSequence { get; set; } = new();
        public List<DoubleResult> RecentDoubles { get; set; } = new();
        public DateTime AnalyzedAt { get; set; }

        public string Summary => $"🎯 R:{RedPercentage:F1}% B:{BlackPercentage:F1}% W:{WhitePercentage:F1}% | Sugestão: {SuggestedColor}";
    }

    /// <summary>
    /// 🧠 Configuração da IA Autônoma
    /// </summary>
    public class AutonomousConfig
    {
        public bool IsLearningEnabled { get; set; } = true;
        public bool IsMathematicalAnalysisEnabled { get; set; } = true;
        public bool IsCreativeAnalysisEnabled { get; set; } = true;
        public bool IsCrossGameAnalysisEnabled { get; set; } = true;
        public bool IsProbabilityAnalysisEnabled { get; set; } = true;

        public decimal MinimumConfidenceToOperate { get; set; } = 60m;
        public decimal MaxRiskPercentage { get; set; } = 10m;
        public int MaxDecisionHistorySize { get; set; } = 1000;

        public string PreferredGame { get; set; } = "auto"; // "crash", "double", "auto"
        public bool AllowSimultaneousOperations { get; set; } = false;
        public int AnalysisIntervalSeconds { get; set; } = 15;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public string DisplayText => $"🧠 IA: {(IsLearningEnabled ? "Aprendendo" : "Parado")} | Min: {MinimumConfidenceToOperate}% | Jogo: {PreferredGame.ToUpper()}";
    }

    /// <summary>
    /// 🎯 Padrão matemático detectado pela IA
    /// </summary>
    public class MathematicalPattern
    {
        public string PatternName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PredictedGame { get; set; } = string.Empty; // "crash" ou "double"
        public decimal Confidence { get; set; }
        public bool IsValid { get; set; } = true;
        public DateTime DetectedAt { get; set; } = DateTime.Now;
        public DateTime LastSeen { get; set; } = DateTime.Now;
        public int TimesDetected { get; set; }
        public int SuccessfulPredictions { get; set; }
        public decimal SuccessRate { get; set; }

        // Parâmetros do padrão
        public Dictionary<string, decimal> Parameters { get; set; } = new();
        public List<string> TriggerConditions { get; set; } = new();
        public List<decimal> HistoricalValues { get; set; } = new();

        // NOVAS PROPRIEDADES PARA PIPELINE
        public int Version { get; set; } = 1;
        public Dictionary<string, decimal> Features { get; set; } = new();

        // Propriedades calculadas
        public bool IsReliable => IsValid && SuccessRate >= 60 && TimesDetected >= 5;
        public bool IsRecent => DateTime.Now - LastSeen <= TimeSpan.FromHours(1);
        public string RiskLevel => Confidence switch
        {
            >= 85 => "🟢 Baixo",
            >= 70 => "🟡 Médio",
            >= 55 => "🟠 Alto",
            _ => "🔴 Muito Alto"
        };

        public string DisplayText => $"🧮 {PatternName}: {Confidence:F1}% | {SuccessRate:F1}% sucesso | {TimesDetected}x detectado";

        public void RegisterPrediction(bool wasSuccessful)
        {
            TimesDetected++;
            if (wasSuccessful) SuccessfulPredictions++;
            SuccessRate = TimesDetected > 0 ? (SuccessfulPredictions * 100.0m / TimesDetected) : 0;
            LastSeen = DateTime.Now;
        }

        public override string ToString() => DisplayText;
    }

    /// <summary>
    /// 🎨 Distribuição de cores do Double
    /// </summary>
    public class ColorDistribution
    {
        public int RedCount { get; set; }
        public int BlackCount { get; set; }
        public int WhiteCount { get; set; }
        public int TotalRounds { get; set; }
        public decimal RedPercentage { get; set; }
        public decimal BlackPercentage { get; set; }
        public decimal WhitePercentage { get; set; }

        public string MostFrequentColor => GetMostFrequentColor();
        public string LeastFrequentColor => GetLeastFrequentColor();
        public decimal ColorImbalance => Math.Abs(RedPercentage - BlackPercentage);
        public bool IsWhiteOverdue => WhiteCount == 0 && TotalRounds >= 15;

        private string GetMostFrequentColor()
        {
            if (RedCount >= BlackCount && RedCount >= WhiteCount) return "red";
            if (BlackCount >= WhiteCount) return "black";
            return "white";
        }

        private string GetLeastFrequentColor()
        {
            if (RedCount <= BlackCount && RedCount <= WhiteCount) return "red";
            if (BlackCount <= WhiteCount) return "black";
            return "white";
        }

        public string GetRecommendation()
        {
            if (IsWhiteOverdue) return "white";
            if (ColorImbalance >= 20) return RedPercentage > BlackPercentage ? "black" : "red";
            return "balanced";
        }

        public string DisplayText => $"🎨 R:{RedPercentage:F1}% B:{BlackPercentage:F1}% W:{WhitePercentage:F1}% | Rec: {GetRecommendation().ToUpper()}";
    }

    /// <summary>
    /// 📊 Estatísticas da IA Autônoma
    /// </summary>
    public class AutonomousStats
    {
        public int TotalDecisions { get; set; }
        public int SuccessfulDecisions { get; set; }
        public decimal CurrentConfidence { get; set; }
        public int LearnedPatterns { get; set; }
        public bool IsLearningMode { get; set; }
        public DateTime LastAnalysis { get; set; }
        public string MarketState { get; set; } = string.Empty;

        // Propriedades adicionais para compatibilidade
        public int DemoOperations { get; set; }
        public string SystemStatus { get; set; } = "Ativo";
        public RealTimeStats? RealTimeStats { get; set; }

        public decimal SuccessRate => TotalDecisions > 0 ? (SuccessfulDecisions * 100.0m / TotalDecisions) : 0;
        public string PerformanceLevel => SuccessRate switch
        {
            >= 80 => "🔥 Excelente",
            >= 70 => "✅ Muito Bom",
            >= 60 => "🟢 Bom",
            >= 50 => "🟡 Regular",
            _ => "🔴 Precisa Melhorar"
        };

        public string StatusText => $"🧠 IA: {PerformanceLevel} | {SuccessRate:F1}% | {TotalDecisions} decisões | {LearnedPatterns} padrões";
        public string DisplayText => StatusText;

        public TradingOpportunity? CurrentOpportunity { get; set; }
    }

    /// <summary>
    /// 🎯 Estratégia aprendida pela IA
    /// </summary>
    public class LearnedStrategy
    {
        public string Game { get; set; } = string.Empty;
        public string StrategyName { get; set; } = string.Empty;
        public int TotalDecisions { get; set; }
        public int SuccessfulDecisions { get; set; }
        public decimal SuccessRate { get; set; }
        public decimal AverageConfidence { get; set; }
        public decimal TotalProfit { get; set; }
        public DateTime FirstUsed { get; set; }
        public DateTime LastUsed { get; set; }

        public bool IsEffective => SuccessRate >= 65 && TotalDecisions >= 10;
        public string PerformanceRating => SuccessRate switch
        {
            >= 85 => "🌟 Excepcional",
            >= 75 => "🔥 Excelente",
            >= 65 => "✅ Boa",
            >= 55 => "🟡 Regular",
            _ => "❌ Ruim"
        };

        public string DisplayText => $"{Game.ToUpper()}: {StrategyName} | {PerformanceRating} | {SuccessRate:F1}% | R$ {TotalProfit:+0.00;-0.00}";
    }

    /// <summary>
    /// 🚀 Probabilidades específicas do Crash
    /// </summary>
    public class CrashProbabilities
    {
        public decimal LowMultiplierProbability { get; set; } // < 2x
        public decimal MediumMultiplierProbability { get; set; } // 2x - 10x
        public decimal HighMultiplierProbability { get; set; } // > 10x
        public decimal NextMultiplierPrediction { get; set; }
        public decimal PredictionConfidence { get; set; }
        public string RecommendedAction { get; set; } = string.Empty; // "bet", "wait"
        public decimal RecommendedTarget { get; set; }
        public decimal OverallConfidence { get; set; }
        public bool HighConfidencePrediction => PredictionConfidence >= 75;

        public string TrendAnalysis => NextMultiplierPrediction switch
        {
            >= 10 => "📈 Alto esperado",
            >= 3 => "🔹 Médio esperado",
            >= 1.5m => "🔸 Baixo-médio esperado",
            _ => "📉 Muito baixo esperado"
        };

        public string DisplayText => $"🚀 Próximo: {NextMultiplierPrediction:F2}x | {TrendAnalysis} | Confiança: {PredictionConfidence:F0}%";
    }

    /// <summary>
    /// 🎯 Probabilidades específicas do Double
    /// </summary>
    public class DoubleProbabilities
    {
        public decimal RedProbability { get; set; }
        public decimal BlackProbability { get; set; }
        public decimal WhiteProbability { get; set; }
        public string RecommendedColor { get; set; } = string.Empty;
        public decimal RecommendedColorConfidence { get; set; }
        public decimal OverallConfidence { get; set; }
        public string RecommendedAction { get; set; } = string.Empty; // "bet", "wait"
        public bool HighConfidencePrediction => RecommendedColorConfidence >= 75;

        public string ColorTrend => RecommendedColor switch
        {
            "white" => "⚪ White (alto risco/retorno)",
            "red" => "🔴 Red (seguro)",
            "black" => "⚫ Black (seguro)",
            _ => "⚖️ Equilibrado"
        };

        public string DisplayText => $"🎯 Recomendado: {ColorTrend} | Confiança: {RecommendedColorConfidence:F0}%";
    }

    /// <summary>
    /// 🎯 Oportunidade de trading detectada (CORRIGIDA)
    /// </summary>
    public class TradingOpportunity
    {
        public string Game { get; set; } = "";
        public string Type { get; set; } = "";
        public string Color { get; set; } = "";
        public decimal Confidence { get; set; }
        public string Reasoning { get; set; } = "";
        public decimal RecommendedTarget { get; set; }
        public DateTime DetectedAt { get; set; }

        public bool IsHighConfidence => Confidence >= 75;
        public string DisplayText => $"🎯 {Game.ToUpper()}: {Type} | {Confidence:F0}% | {Reasoning}";

        public override string ToString() => DisplayText;
    }

    /// <summary>
    /// 📊 Estatísticas em tempo real (CORRIGIDA)
    /// </summary>
    public class RealTimeStats
    {
        public int CrashCount { get; set; }
        public int DoubleCount { get; set; }
        public decimal CrashAverage { get; set; }
        public int CrashLowCount { get; set; }
        public int DoubleRedCount { get; set; }
        public int DoubleBlackCount { get; set; }
        public int DoubleWhiteCount { get; set; }
        public CrashResult? LastCrash { get; set; }
        public DoubleResult? LastDouble { get; set; }
        public bool CrashCanBet { get; set; }
        public bool DoubleCanBet { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string DisplayText => $"📊 Crash: {CrashAverage:F2}x avg ({CrashLowCount} baixos) | " +
                                   $"Double: R{DoubleRedCount} B{DoubleBlackCount} W{DoubleWhiteCount} | " +
                                   $"{(CrashCanBet ? "🟢C" : "🔴C")} {(DoubleCanBet ? "🟢D" : "🔴D")}";

        public override string ToString() => DisplayText;
    }

    // 1. UltimateMathAnalysis
    public class UltimateMathAnalysis
    {
        [JsonPropertyName("startTime")]
        public DateTime StartTime { get; set; }
        [JsonPropertyName("endTime")]
        public DateTime EndTime { get; set; }
        [JsonPropertyName("inputDataSize")]
        public int InputDataSize { get; set; }
        [JsonPropertyName("statisticalAnalysis")]
        public StatisticalAnalysisResult? StatisticalAnalysis { get; set; }
        [JsonPropertyName("fourierAnalysis")]
        public FourierAnalysisResult? FourierAnalysis { get; set; }
        [JsonPropertyName("waveletAnalysis")]
        public WaveletAnalysisResult? WaveletAnalysis { get; set; }
        [JsonPropertyName("neuralNetworkPrediction")]
        public NeuralNetworkResult? NeuralNetworkPrediction { get; set; }
        [JsonPropertyName("geneticOptimization")]
        public GeneticOptimizationResult? GeneticOptimization { get; set; }
        [JsonPropertyName("chaosAnalysis")]
        public ChaosAnalysisResult? ChaosAnalysis { get; set; }
        [JsonPropertyName("quantumPatterns")]
        public QuantumAnalysisResult? QuantumPatterns { get; set; }
        [JsonPropertyName("overallConfidence")]
        public decimal OverallConfidence { get; set; }
        [JsonPropertyName("hasError")]
        public bool HasError { get; set; }
        [JsonPropertyName("errorMessage")]
        public string ErrorMessage { get; set; } = string.Empty;

        public override string ToString() => $"UltimateMathAnalysis: {OverallConfidence:F1}% confidence, Error: {HasError}, DataSize: {InputDataSize}";
    }

    // 2. MathEngineConfig
    public class MathEngineConfig
    {
        [JsonPropertyName("engineName")]
        public string EngineName { get; set; } = string.Empty;
        [JsonPropertyName("strategies")]
        public List<MathematicalStrategy> Strategies { get; set; } = new();
        [JsonPropertyName("parameters")]
        public Dictionary<string, object> Parameters { get; set; } = new();
        [JsonPropertyName("isEnabled")]
        public bool IsEnabled { get; set; } = true;
        [JsonPropertyName("lastUpdated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;
        public override string ToString() => $"MathEngineConfig: {EngineName}, Enabled: {IsEnabled}, Strategies: {Strategies.Count}";
    }

    // 3. CachedMathResult
    public class CachedMathResult
    {
        [JsonPropertyName("key")]
        public string Key { get; set; } = string.Empty;
        [JsonPropertyName("result")]
        public object? Result { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [JsonPropertyName("expiresAt")]
        public DateTime? ExpiresAt { get; set; }
        [JsonPropertyName("isValid")]
        public bool IsValid => !ExpiresAt.HasValue || ExpiresAt > DateTime.Now;
        public override string ToString() => $"CachedMathResult: {Key}, Valid: {IsValid}";
    }

    // 4. PredictionAccuracy
    public class PredictionAccuracy : INotifyPropertyChanged
    {
        [JsonPropertyName("totalPredictions")]
        public int TotalPredictions { get; set; }
        [JsonPropertyName("correctPredictions")]
        public int CorrectPredictions { get; set; }
        [JsonPropertyName("accuracy")]
        public decimal Accuracy => TotalPredictions > 0 ? (CorrectPredictions * 100.0m / TotalPredictions) : 0;
        [JsonPropertyName("lastUpdated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public event PropertyChangedEventHandler? PropertyChanged;

        public override string ToString() => $"PredictionAccuracy: {Accuracy:F1}% ({CorrectPredictions}/{TotalPredictions})";
    }

    // 5. MathematicalStrategy
    public class MathematicalStrategy
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
        [JsonPropertyName("parameters")]
        public Dictionary<string, object> Parameters { get; set; } = new();
        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; } = true;
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public override string ToString() => $"MathematicalStrategy: {Name}, Active: {IsActive}";
    }

    // 6. MachineLearningModel
    public class MachineLearningModel
    {
        [JsonPropertyName("modelName")]
        public string ModelName { get; set; } = string.Empty;
        [JsonPropertyName("modelType")]
        public string ModelType { get; set; } = string.Empty;
        [JsonPropertyName("parameters")]
        public Dictionary<string, object> Parameters { get; set; } = new();
        [JsonPropertyName("isTrained")]
        public bool IsTrained { get; set; }
        [JsonPropertyName("accuracy")]
        public decimal Accuracy { get; set; }
        [JsonPropertyName("lastTrained")]
        public DateTime LastTrained { get; set; }
        public override string ToString() => $"MLModel: {ModelName} ({ModelType}), Trained: {IsTrained}, Acc: {Accuracy:F1}%";
    }

    // 7. QuantumAnalysisResult
    public class QuantumAnalysisResult
    {
        [JsonPropertyName("quantumState")]
        public List<Complex> QuantumState { get; set; } = new();
        [JsonPropertyName("entanglement")]
        public decimal Entanglement { get; set; }
        [JsonPropertyName("eigenValues")]
        public List<decimal> EigenValues { get; set; } = new();
        [JsonPropertyName("quantumEntropy")]
        public decimal QuantumEntropy { get; set; }
        [JsonPropertyName("hasQuantumAdvantage")]
        public bool HasQuantumAdvantage { get; set; }
        [JsonPropertyName("qubitsUsed")]
        public int QubitsUsed { get; set; }
        [JsonPropertyName("quantumAlgorithm")]
        public string QuantumAlgorithm { get; set; } = string.Empty;
        [JsonPropertyName("circuitDepth")]
        public decimal CircuitDepth { get; set; }
        [JsonPropertyName("noiseLevel")]
        public decimal NoiseLevel { get; set; }
        public override string ToString() => $"QuantumAnalysis: {QuantumAlgorithm}, Qubits: {QubitsUsed}, Entanglement: {Entanglement:F2}";
    }

    // 8. FourierAnalysisResult
    public class FourierAnalysisResult
    {
        [JsonPropertyName("frequencyDomain")]
        public List<Complex> FrequencyDomain { get; set; } = new();
        [JsonPropertyName("powerSpectrum")]
        public List<decimal> PowerSpectrum { get; set; } = new();
        [JsonPropertyName("dominantFrequencies")]
        public List<decimal> DominantFrequencies { get; set; } = new();
        [JsonPropertyName("fundamentalFrequency")]
        public decimal FundamentalFrequency { get; set; }
        [JsonPropertyName("spectralEntropy")]
        public decimal SpectralEntropy { get; set; }
        [JsonPropertyName("hasPeriodicPattern")]
        public bool HasPeriodicPattern { get; set; }
        [JsonPropertyName("periodLength")]
        public int PeriodLength { get; set; }
        [JsonPropertyName("noiseLevel")]
        public decimal NoiseLevel { get; set; }
        public override string ToString() => $"FourierAnalysis: FundamentalFreq: {FundamentalFrequency:F2}, Entropy: {SpectralEntropy:F2}";
    }

    // 9. WaveletAnalysisResult
    public class WaveletAnalysisResult
    {
        [JsonPropertyName("waveletCoefficients")]
        public List<List<decimal>> WaveletCoefficients { get; set; } = new();
        [JsonPropertyName("trendComponent")]
        public List<decimal> TrendComponent { get; set; } = new();
        [JsonPropertyName("detailComponents")]
        public List<List<decimal>> DetailComponents { get; set; } = new();
        [JsonPropertyName("energyDistribution")]
        public List<decimal> EnergyDistribution { get; set; } = new();
        [JsonPropertyName("waveletType")]
        public string WaveletType { get; set; } = string.Empty;
        [JsonPropertyName("decompositionLevels")]
        public int DecompositionLevels { get; set; }
        [JsonPropertyName("hasMultiScalePattern")]
        public bool HasMultiScalePattern { get; set; }
        [JsonPropertyName("significantScales")]
        public List<int> SignificantScales { get; set; } = new();
        public override string ToString() => $"WaveletAnalysis: {WaveletType}, Levels: {DecompositionLevels}, MultiScale: {HasMultiScalePattern}";
    }

    // 10. NeuralNetworkResult
    public class NeuralNetworkResult
    {
        [JsonPropertyName("predictions")]
        public List<decimal> Predictions { get; set; } = new();
        [JsonPropertyName("probabilities")]
        public List<decimal> Probabilities { get; set; } = new();
        [JsonPropertyName("confidence")]
        public decimal Confidence { get; set; }
        [JsonPropertyName("networkArchitecture")]
        public string NetworkArchitecture { get; set; } = string.Empty;
        [JsonPropertyName("epochs")]
        public int Epochs { get; set; }
        [JsonPropertyName("trainingAccuracy")]
        public decimal TrainingAccuracy { get; set; }
        [JsonPropertyName("validationAccuracy")]
        public decimal ValidationAccuracy { get; set; }
        [JsonPropertyName("loss")]
        public decimal Loss { get; set; }
        [JsonPropertyName("lossHistory")]
        public List<decimal> LossHistory { get; set; } = new();
        [JsonPropertyName("hasConverged")]
        public bool HasConverged { get; set; }
        public override string ToString() => $"NeuralNetwork: {NetworkArchitecture}, Acc: {TrainingAccuracy:F1}%/{ValidationAccuracy:F1}%";
    }

    // 11. GeneticOptimizationResult
    public class GeneticOptimizationResult
    {
        [JsonPropertyName("bestChromosome")]
        public List<decimal> BestChromosome { get; set; } = new();
        [JsonPropertyName("bestFitness")]
        public decimal BestFitness { get; set; }
        [JsonPropertyName("generations")]
        public int Generations { get; set; }
        [JsonPropertyName("populationSize")]
        public int PopulationSize { get; set; }
        [JsonPropertyName("mutationRate")]
        public decimal MutationRate { get; set; }
        [JsonPropertyName("crossoverRate")]
        public decimal CrossoverRate { get; set; }
        [JsonPropertyName("fitnessHistory")]
        public List<decimal> FitnessHistory { get; set; } = new();
        [JsonPropertyName("hasConverged")]
        public bool HasConverged { get; set; }
        [JsonPropertyName("optimizationTime")]
        public TimeSpan OptimizationTime { get; set; }
        public override string ToString() => $"GeneticOptimization: BestFitness: {BestFitness:F2}, Generations: {Generations}, Converged: {HasConverged}";
    }

    // 12. ChaosAnalysisResult
    public class ChaosAnalysisResult
    {
        [JsonPropertyName("lyapunovExponent")]
        public decimal LyapunovExponent { get; set; }
        [JsonPropertyName("fractalDimension")]
        public decimal FractalDimension { get; set; }
        [JsonPropertyName("hurstExponent")]
        public decimal HurstExponent { get; set; }
        [JsonPropertyName("isChaotic")]
        public bool IsChaotic { get; set; }
        [JsonPropertyName("predictabilityHorizon")]
        public decimal PredictabilityHorizon { get; set; }
        [JsonPropertyName("attractorPoints")]
        public List<decimal> AttractorPoints { get; set; } = new();
        [JsonPropertyName("recurrenceRate")]
        public decimal RecurrenceRate { get; set; }
        [JsonPropertyName("embeddingDimension")]
        public int EmbeddingDimension { get; set; }
        public override string ToString() => $"ChaosAnalysis: Lyapunov: {LyapunovExponent:F2}, FractalDim: {FractalDimension:F2}, Chaotic: {IsChaotic}";
    }

    // 13. StatisticalAnalysisResult
    public class StatisticalAnalysisResult
    {
        [JsonPropertyName("mean")]
        public decimal Mean { get; set; }
        [JsonPropertyName("median")]
        public decimal Median { get; set; }
        [JsonPropertyName("standardDeviation")]
        public decimal StandardDeviation { get; set; }
        [JsonPropertyName("variance")]
        public decimal Variance { get; set; }
        [JsonPropertyName("skewness")]
        public decimal Skewness { get; set; }
        [JsonPropertyName("kurtosis")]
        public decimal Kurtosis { get; set; }
        [JsonPropertyName("minimum")]
        public decimal Minimum { get; set; }
        [JsonPropertyName("maximum")]
        public decimal Maximum { get; set; }
        [JsonPropertyName("sampleSize")]
        public int SampleSize { get; set; }
        [JsonPropertyName("confidenceInterval95Lower")]
        public decimal ConfidenceInterval95Lower { get; set; }
        [JsonPropertyName("confidenceInterval95Upper")]
        public decimal ConfidenceInterval95Upper { get; set; }
        [JsonPropertyName("isNormalDistribution")]
        public bool IsNormalDistribution { get; set; }
        [JsonPropertyName("distributionType")]
        public string DistributionType { get; set; } = string.Empty;
        [JsonPropertyName("outliers")]
        public List<decimal> Outliers { get; set; } = new();
        public override string ToString() => $"StatisticalAnalysis: Mean: {Mean:F2}, StdDev: {StandardDeviation:F2}, Dist: {DistributionType}";
    }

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
}

namespace StrixBotAI.Mathematics
{
    /// <summary>
    /// 📊 Calculadora de probabilidades avançadas
    /// </summary>
    public class ProbabilityCalculator
    {
        /// <summary>
        /// 🚀 Calcula probabilidades do Crash
        /// </summary>
        public CrashProbabilities CalculateCrashProbabilities(List<CrashResult> history)
        {
            if (history.Count < 10)
                return new CrashProbabilities { OverallConfidence = 30 };

            var recent = history.Take(50).ToList();
            var lowCount = recent.Count(c => c.CrashPoint < 2.0m);
            var mediumCount = recent.Count(c => c.CrashPoint >= 2.0m && c.CrashPoint < 10.0m);
            var highCount = recent.Count(c => c.CrashPoint >= 10.0m);

            var total = recent.Count;

            var lowProb = (decimal)lowCount / total * 100;
            var mediumProb = (decimal)mediumCount / total * 100;
            var highProb = (decimal)highCount / total * 100;

            // Previsão baseada em tendência
            var avgMultiplier = recent.Average(c => c.CrashPoint);
            var recentAvg = recent.Take(10).Average(c => c.CrashPoint);

            var prediction = recentAvg < 2.0m ? avgMultiplier * 1.3m : avgMultiplier * 0.9m;
            var confidence = lowProb >= 60 ? 80 : 60;

            return new CrashProbabilities
            {
                LowMultiplierProbability = lowProb,
                MediumMultiplierProbability = mediumProb,
                HighMultiplierProbability = highProb,
                NextMultiplierPrediction = Math.Max(1.0m, Math.Min(prediction, 20.0m)),
                PredictionConfidence = confidence,
                RecommendedAction = confidence >= 70 ? "bet" : "wait",
                RecommendedTarget = Math.Max(1.5m, prediction * 0.8m),
                OverallConfidence = confidence
            };
        }

        /// <summary>
        /// 🎯 Calcula probabilidades do Double
        /// </summary>
        public DoubleProbabilities CalculateDoubleProbabilities(List<DoubleResult> history)
        {
            if (history.Count < 10)
                return new DoubleProbabilities { OverallConfidence = 30 };

            var recent = history.Take(30).ToList();
            var redCount = recent.Count(d => d.IsRed);
            var blackCount = recent.Count(d => d.IsBlack);
            var whiteCount = recent.Count(d => d.IsWhite);
            var total = recent.Count;

            var redProb = (decimal)redCount / total * 100;
            var blackProb = (decimal)blackCount / total * 100;
            var whiteProb = (decimal)whiteCount / total * 100;

            // Lógica de recomendação
            string recommendedColor;
            decimal confidence;

            if (whiteCount == 0 && total >= 15)
            {
                recommendedColor = "white";
                confidence = 85;
            }
            else if (Math.Abs(redProb - blackProb) >= 20)
            {
                recommendedColor = redProb < blackProb ? "red" : "black";
                confidence = 70 + Math.Abs(redProb - blackProb);
            }
            else
            {
                recommendedColor = "balanced";
                confidence = 45;
            }

            return new DoubleProbabilities
            {
                RedProbability = redProb,
                BlackProbability = blackProb,
                WhiteProbability = whiteProb,
                RecommendedColor = recommendedColor,
                RecommendedColorConfidence = Math.Min(confidence, 95),
                RecommendedAction = confidence >= 60 ? "bet" : "wait",
                OverallConfidence = confidence
            };
        }

        /// <summary>
        /// 🎲 Prediz próximo multiplicador do Crash
        /// </summary>
        public decimal PredictNextCrashMultiplier(List<CrashResult> history)
        {
            if (history.Count < 5) return 2.0m;

            var recent = history.Take(10).Select(c => c.CrashPoint).ToList();
            var avg = recent.Average();
            var lowCount = recent.Count(m => m < 2.0m);

            // Se muitos baixos recentes, prevê um médio/alto
            if (lowCount >= 6)
                return Math.Max(2.5m, avg * 1.5m);

            // Senão, usa média ponderada
            return Math.Max(1.2m, Math.Min(avg, 10.0m));
        }

        /// <summary>
        /// 🎨 Prediz próxima cor do Double
        /// </summary>
        public string PredictNextDoubleColor(List<DoubleResult> history)
        {
            if (history.Count < 5) return "red";

            var recent = history.Take(15).ToList();
            var lastColor = recent[0].Color;
            var sameColorCount = recent.TakeWhile(d => d.Color == lastColor).Count();

            // Se muitas da mesma cor, prevê mudança
            if (sameColorCount >= 4)
            {
                return lastColor == "red" ? "black" : "red";
            }

            // Se white não saiu em muito tempo
            var whiteCount = recent.Count(d => d.IsWhite);
            if (whiteCount == 0 && recent.Count >= 10)
            {
                return "white";
            }

            // Padrão equilibrado
            var redCount = recent.Count(d => d.IsRed);
            var blackCount = recent.Count(d => d.IsBlack);

            return redCount > blackCount ? "black" : "red";
        }
    }
}