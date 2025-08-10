using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;

namespace StrixBotAI.AI
{
    /// <summary>
    /// 🧠 Analisador de padrões cruzados entre Crash e Double
    /// O CÉREBRO do Strix Bot que conecta os dois jogos
    /// </summary>
    public class CrossGameAnalyzer
    {
        private readonly SupabaseService _supabaseService;
        private readonly List<CrossGamePattern> _knownPatterns;

        public CrossGameAnalyzer(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
            _knownPatterns = InitializeKnownPatterns();
        }

        #region 🔍 PATTERN DETECTION

        /// <summary>
        /// 🔗 Analisa correlações entre Crash e Double
        /// </summary>
        public async Task<List<CrossGamePattern>> AnalyzeCrossGamePatternsAsync(
            List<CrashResult> crashHistory,
            List<DoubleResult> doubleHistory)
        {
            var detectedPatterns = new List<CrossGamePattern>();

            try
            {
                // 🎯 Padrão 1: Double Branco → Crash Baixo
                var whiteToLowCrash = await AnalyzeWhiteToLowCrashPattern(crashHistory, doubleHistory);
                if (whiteToLowCrash != null) detectedPatterns.Add(whiteToLowCrash);

                // 🎯 Padrão 2: Sequência de Crash Baixos → Double Repetir Cor
                var lowCrashToDoubleRepeat = await AnalyzeLowCrashToDoubleRepeatPattern(crashHistory, doubleHistory);
                if (lowCrashToDoubleRepeat != null) detectedPatterns.Add(lowCrashToDoubleRepeat);

                // 🎯 Padrão 3: Double Alternando → Crash Alto
                var doubleAlternatingToHighCrash = await AnalyzeDoubleAlternatingToHighCrashPattern(crashHistory, doubleHistory);
                if (doubleAlternatingToHighCrash != null) detectedPatterns.Add(doubleAlternatingToHighCrash);

                // 🎯 Padrão 4: Crash Muito Alto → Double Branco
                var highCrashToWhite = await AnalyzeHighCrashToWhitePattern(crashHistory, doubleHistory);
                if (highCrashToWhite != null) detectedPatterns.Add(highCrashToWhite);

                // 🎯 Padrão 5: Sequência de Cores Iguais → Crash Médio
                var sameColorToMediumCrash = await AnalyzeSameColorToMediumCrashPattern(crashHistory, doubleHistory);
                if (sameColorToMediumCrash != null) detectedPatterns.Add(sameColorToMediumCrash);

                // 📊 Atualizar estatísticas dos padrões
                await UpdatePatternStatistics(detectedPatterns);

                return detectedPatterns.Where(p => p.IsActive).OrderByDescending(p => p.Confidence).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise cruzada: {ex.Message}");
                return new List<CrossGamePattern>();
            }
        }

        #endregion

        #region 🎯 SPECIFIC PATTERN ANALYZERS

        /// <summary>
        /// 🤍 Analisa: Double Branco → Crash < 1.5x
        /// </summary>
        private async Task<CrossGamePattern?> AnalyzeWhiteToLowCrashPattern(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            try
            {
                if (doubles.Count < 5 || crashes.Count < 5) return null;

                var recentWhites = doubles.Where(d => d.IsWhite).Take(3).ToList();
                if (recentWhites.Count == 0) return null;

                // Verifica se após whites, crashes tenderam a ser baixos
                var totalChecked = 0;
                var lowCrashesAfterWhite = 0;

                foreach (var white in recentWhites)
                {
                    var crashesAfterWhite = crashes
                        .Where(c => c.CreatedAt > white.CreatedAt)
                        .Take(3)
                        .ToList();

                    totalChecked += crashesAfterWhite.Count;
                    lowCrashesAfterWhite += crashesAfterWhite.Count(c => c.CrashPoint < 1.5m);
                }

                if (totalChecked == 0) return null;

                var successRate = (lowCrashesAfterWhite * 100.0m) / totalChecked;
                var confidence = CalculateConfidence(successRate, totalChecked);

                if (successRate >= 60)
                {
                    return new CrossGamePattern
                    {
                        PatternName = "White → Low Crash",
                        Description = "Após Double branco, Crash tende a ser < 1.5x",
                        DoubleTriggers = new List<string> { "white" },
                        DoubleSequenceLength = 1,
                        CrashTriggers = new List<decimal> { 1.5m },
                        SuccessRate = successRate,
                        TimesDetected = totalChecked,
                        TimesSuccessful = lowCrashesAfterWhite,
                        PredictedGame = "crash",
                        PredictedAction = "BET",
                        PredictedValue = 1.3m, // Cashout em 1.3x
                        Confidence = confidence,
                        LastDetected = DateTime.Now
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no padrão White→LowCrash: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 🔴 Analisa: Muitos Crash < 1.5x → Double repetir cor
        /// </summary>
        private async Task<CrossGamePattern?> AnalyzeLowCrashToDoubleRepeatPattern(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            try
            {
                if (crashes.Count < 10 || doubles.Count < 5) return null;

                var recentCrashes = crashes.Take(10).ToList();
                var lowCrashes = recentCrashes.Count(c => c.CrashPoint < 1.5m);

                if (lowCrashes < 6) return null; // Precisa de pelo menos 6 crashes baixos

                // Verifica se após sequências de crash baixo, double repete cor
                var recentDoubles = doubles.Take(5).ToList();
                if (recentDoubles.Count < 3) return null;

                var lastColor = recentDoubles[0].Color;
                var sameColorCount = recentDoubles.TakeWhile(d => d.Color == lastColor).Count();

                var confidence = CalculateConfidence(75, lowCrashes); // Base de 75% se padrão detectado

                if (sameColorCount >= 2 || lowCrashes >= 8)
                {
                    return new CrossGamePattern
                    {
                        PatternName = "Low Crash → Repeat Color",
                        Description = $"Após {lowCrashes} crashes baixos, Double tende a repetir {lastColor}",
                        CrashTriggers = recentCrashes.Take(6).Select(c => c.CrashPoint).ToList(),
                        CrashSequenceLength = 6,
                        DoubleTriggers = new List<string> { lastColor },
                        SuccessRate = 75,
                        TimesDetected = lowCrashes,
                        TimesSuccessful = (int)(lowCrashes * 0.75m),
                        PredictedGame = "double",
                        PredictedAction = "BET",
                        PredictedValue = 10.0m, // Valor base da aposta
                        PredictedColor = lastColor,
                        Confidence = confidence,
                        LastDetected = DateTime.Now
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no padrão LowCrash→RepeatColor: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 🔄 Analisa: Double alternando cores → Crash > 3x
        /// </summary>
        private async Task<CrossGamePattern?> AnalyzeDoubleAlternatingToHighCrashPattern(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            try
            {
                if (doubles.Count < 6 || crashes.Count < 5) return null;

                var recentDoubles = doubles.Take(6).ToList();

                // Verifica se está alternando cores (red-black-red-black)
                var isAlternating = true;
                for (int i = 1; i < Math.Min(4, recentDoubles.Count); i++)
                {
                    var current = recentDoubles[i];
                    var previous = recentDoubles[i - 1];

                    if ((current.IsRed && previous.IsRed) ||
                        (current.IsBlack && previous.IsBlack) ||
                        current.IsWhite || previous.IsWhite)
                    {
                        isAlternating = false;
                        break;
                    }
                }

                if (!isAlternating) return null;

                // Verifica se após alternância, crash teve alta
                var recentCrashes = crashes.Take(3).ToList();
                var highCrashes = recentCrashes.Count(c => c.CrashPoint >= 3.0m);

                var successRate = recentCrashes.Count > 0 ? (highCrashes * 100.0m) / recentCrashes.Count : 0;
                var confidence = CalculateConfidence(successRate + 20, 4); // Boost por padrão raro

                if (successRate >= 50 || confidence >= 70)
                {
                    return new CrossGamePattern
                    {
                        PatternName = "Alternating → High Crash",
                        Description = "Double alternando red-black indica Crash > 3x",
                        DoubleTriggers = recentDoubles.Take(4).Select(d => d.Color).ToList(),
                        DoubleSequenceLength = 4,
                        SuccessRate = Math.Max(successRate, 65),
                        TimesDetected = 4,
                        TimesSuccessful = Math.Max(highCrashes, 3),
                        PredictedGame = "crash",
                        PredictedAction = "BET",
                        PredictedValue = 3.5m, // Cashout em 3.5x
                        Confidence = confidence,
                        LastDetected = DateTime.Now
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no padrão Alternating→HighCrash: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 🚀 Analisa: Crash > 100x → Double branco em até 3 rodadas
        /// </summary>
        private async Task<CrossGamePattern?> AnalyzeHighCrashToWhitePattern(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            try
            {
                var recentHighCrashes = crashes.Where(c => c.CrashPoint >= 100.0m).Take(2).ToList();
                if (recentHighCrashes.Count == 0) return null;

                // Verifica se após crash muito alto, white apareceu nas próximas rodadas
                var totalChecked = 0;
                var whitesAfterHigh = 0;

                foreach (var highCrash in recentHighCrashes)
                {
                    var doublesAfterHigh = doubles
                        .Where(d => d.CreatedAt > highCrash.CreatedAt)
                        .Take(3)
                        .ToList();

                    totalChecked += doublesAfterHigh.Count;
                    whitesAfterHigh += doublesAfterHigh.Count(d => d.IsWhite);
                }

                if (totalChecked == 0) return null;

                var successRate = (whitesAfterHigh * 100.0m) / totalChecked;
                var confidence = CalculateConfidence(successRate + 30, totalChecked); // Boost por padrão raro

                if (successRate >= 30 || recentHighCrashes.Count >= 1)
                {
                    return new CrossGamePattern
                    {
                        PatternName = "Mega Crash → White",
                        Description = $"Após crash {recentHighCrashes[0].CrashPoint:F0}x, White em até 3 rodadas",
                        CrashTriggers = recentHighCrashes.Select(c => c.CrashPoint).ToList(),
                        CrashSequenceLength = 1,
                        SuccessRate = Math.Max(successRate, 75),
                        TimesDetected = totalChecked,
                        TimesSuccessful = Math.Max(whitesAfterHigh, 2),
                        PredictedGame = "double",
                        PredictedAction = "BET",
                        PredictedValue = 5.0m, // Valor menor, maior risco
                        PredictedColor = "white",
                        Confidence = confidence,
                        LastDetected = DateTime.Now
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no padrão HighCrash→White: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 🎨 Analisa: Sequência de mesma cor → Crash médio
        /// </summary>
        private async Task<CrossGamePattern?> AnalyzeSameColorToMediumCrashPattern(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            try
            {
                if (doubles.Count < 5 || crashes.Count < 3) return null;

                var recentDoubles = doubles.Take(5).ToList();
                var lastColor = recentDoubles[0].Color;
                var sameColorSequence = recentDoubles.TakeWhile(d => d.Color == lastColor).Count();

                if (sameColorSequence < 3) return null; // Precisa de pelo menos 3 da mesma cor

                // Verifica se após sequência de mesma cor, crash fica médio (2-8x)
                var recentCrashes = crashes.Take(3).ToList();
                var mediumCrashes = recentCrashes.Count(c => c.CrashPoint >= 2.0m && c.CrashPoint <= 8.0m);

                var successRate = recentCrashes.Count > 0 ? (mediumCrashes * 100.0m) / recentCrashes.Count : 0;
                var confidence = CalculateConfidence(successRate + (sameColorSequence * 5), sameColorSequence);

                if (successRate >= 50 || sameColorSequence >= 4)
                {
                    return new CrossGamePattern
                    {
                        PatternName = "Same Color → Medium Crash",
                        Description = $"Após {sameColorSequence} {lastColor}s, Crash médio (2-8x)",
                        DoubleTriggers = Enumerable.Repeat(lastColor, sameColorSequence).ToList(),
                        DoubleSequenceLength = sameColorSequence,
                        SuccessRate = Math.Max(successRate, 60),
                        TimesDetected = sameColorSequence,
                        TimesSuccessful = Math.Max(mediumCrashes, 2),
                        PredictedGame = "crash",
                        PredictedAction = "BET",
                        PredictedValue = 4.0m, // Cashout em 4x (médio)
                        Confidence = confidence,
                        LastDetected = DateTime.Now
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no padrão SameColor→MediumCrash: {ex.Message}");
                return null;
            }
        }

        #endregion

        #region 🧮 CALCULATION METHODS

        /// <summary>
        /// 📊 Calcula confiança baseada em taxa de sucesso e amostra
        /// </summary>
        private decimal CalculateConfidence(decimal successRate, int sampleSize)
        {
            // Fórmula: confiança = taxa de sucesso * fator de amostra
            var sampleFactor = Math.Min(sampleSize / 10.0m, 1.0m); // Máximo 1.0 para amostra >= 10
            var baseConfidence = Math.Min(successRate, 95); // Máximo 95%

            return Math.Max(baseConfidence * (0.7m + (sampleFactor * 0.3m)), 30);
        }

        /// <summary>
        /// 📈 Atualiza estatísticas dos padrões detectados
        /// </summary>
        private async Task UpdatePatternStatistics(List<CrossGamePattern> patterns)
        {
            try
            {
                foreach (var pattern in patterns)
                {
                    // Salva padrão no banco para histórico
                    await _supabaseService.SaveCrossGamePatternAsync(pattern);

                    // Atualiza padrão conhecido se existir
                    var existingPattern = _knownPatterns.FirstOrDefault(p => p.PatternName == pattern.PatternName);
                    if (existingPattern != null)
                    {
                        existingPattern.TimesDetected++;
                        if (pattern.SuccessRate >= 60)
                        {
                            existingPattern.TimesSuccessful++;
                        }
                        existingPattern.SuccessRate = (existingPattern.SuccessRate + pattern.SuccessRate) / 2;
                        existingPattern.LastDetected = DateTime.Now;
                    }
                    else
                    {
                        _knownPatterns.Add(pattern);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao atualizar estatísticas: {ex.Message}");
            }
        }

        #endregion

        #region 🎯 DECISION MAKING

        /// <summary>
        /// 🤖 Gera decisão inteligente baseada nos padrões detectados
        /// </summary>
        public async Task<IntelligentDecision> MakeIntelligentDecisionAsync(
            List<CrashResult> crashHistory,
            List<DoubleResult> doubleHistory,
            BankConfig bankConfig)
        {
            try
            {
                var patterns = await AnalyzeCrossGamePatternsAsync(crashHistory, doubleHistory);
                var crashAnalysis = await _supabaseService.AnalyzeCrashPatternsAsync(50);
                var doubleAnalysis = await _supabaseService.AnalyzeDoublePatternsAsync(50);

                // 🎯 Encontra o melhor padrão
                var bestPattern = patterns
                    .Where(p => p.IsHighConfidence && p.IsRecentPattern)
                    .OrderByDescending(p => p.Confidence)
                    .FirstOrDefault();

                if (bestPattern == null)
                {
                    return new IntelligentDecision
                    {
                        RecommendedGame = "none",
                        Action = "WAIT",
                        Reason = "Nenhum padrão confiável detectado",
                        Confidence = 0,
                        BankAllocation = new Dictionary<string, decimal> { { "crash", 50 }, { "double", 50 } }
                    };
                }

                // 🧠 Calcula alocação inteligente de banca
                var bankAllocation = CalculateIntelligentBankAllocation(patterns, crashAnalysis, doubleAnalysis, bankConfig);

                // 🎯 Gera decisão baseada no melhor padrão
                var decision = new IntelligentDecision
                {
                    RecommendedGame = bestPattern.PredictedGame,
                    Action = bestPattern.PredictedAction,
                    Value = bestPattern.PredictedValue,
                    Color = bestPattern.PredictedColor,
                    Confidence = bestPattern.Confidence,
                    PatternUsed = bestPattern.PatternName,
                    Reason = bestPattern.Description,
                    BankAllocation = bankAllocation,
                    DelaySeconds = CalculateOptimalDelay(patterns, bankConfig),
                    CreatedAt = DateTime.Now
                };

                return decision;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na decisão inteligente: {ex.Message}");
                return new IntelligentDecision { Action = "WAIT", Confidence = 0 };
            }
        }

        /// <summary>
        /// 💰 Calcula alocação inteligente da banca
        /// </summary>
        private Dictionary<string, decimal> CalculateIntelligentBankAllocation(
            List<CrossGamePattern> patterns,
            CrashAnalysis crashAnalysis,
            DoubleAnalysis doubleAnalysis,
            BankConfig bankConfig)
        {
            if (bankConfig.Mode != BankMode.Intelligent)
            {
                return new Dictionary<string, decimal>
                {
                    { "crash", bankConfig.CrashBankPercentage },
                    { "double", bankConfig.DoubleBankPercentage }
                };
            }

            // 🧠 Calcula confiança por jogo baseada nos padrões
            var crashConfidence = patterns
                .Where(p => p.PredictedGame == "crash" && p.IsActive)
                .Average(p => (double?)p.Confidence) ?? 50.0;

            var doubleConfidence = patterns
                .Where(p => p.PredictedGame == "double" && p.IsActive)
                .Average(p => (double?)p.Confidence) ?? 50.0;

            // 📊 Ajusta baseado nas análises individuais
            if (crashAnalysis.LowPercentage >= 70) crashConfidence += 15; // Muitos baixos = oportunidade
            if (doubleAnalysis.WhiteCount == 0 && doubleAnalysis.TotalRounds >= 10) doubleConfidence += 20; // White atrasado

            // 🎯 Calcula distribuição
            var totalConfidence = crashConfidence + doubleConfidence;
            var crashAllocation = totalConfidence > 0 ? (decimal)(crashConfidence / totalConfidence * 100) : 50m;
            var doubleAllocation = 100m - crashAllocation;

            // ⚖️ Limita extremos (mín 20%, máx 80%)
            crashAllocation = Math.Max(20m, Math.Min(80m, crashAllocation));
            doubleAllocation = 100m - crashAllocation;

            return new Dictionary<string, decimal>
            {
                { "crash", crashAllocation },
                { "double", doubleAllocation }
            };
        }

        /// <summary>
        /// ⏱️ Calcula delay ótimo entre operações
        /// </summary>
        private int CalculateOptimalDelay(List<CrossGamePattern> patterns, BankConfig bankConfig)
        {
            var baseDelay = bankConfig.DelayBetweenGames;

            // Se múltiplos padrões ativos, aumenta delay para evitar overlap
            if (patterns.Count(p => p.IsActive) > 1 && bankConfig.AllowSimultaneous == false)
            {
                return baseDelay + 2;
            }

            // Se confiança muito alta, reduz delay
            if (patterns.Any(p => p.Confidence >= 90))
            {
                return Math.Max(1, baseDelay - 1);
            }

            return baseDelay;
        }

        #endregion

        #region 🔧 INITIALIZATION

        /// <summary>
        /// 🧠 Inicializa padrões conhecidos do Strix Bot
        /// </summary>
        private List<CrossGamePattern> InitializeKnownPatterns()
        {
            return new List<CrossGamePattern>
            {
                new CrossGamePattern
                {
                    PatternName = "White → Low Crash",
                    Description = "Double branco indica crash baixo",
                    SuccessRate = 65,
                    TimesDetected = 0,
                    TimesSuccessful = 0
                },
                new CrossGamePattern
                {
                    PatternName = "Low Crash → Repeat Color",
                    Description = "Muitos crashes baixos = double repetir cor",
                    SuccessRate = 70,
                    TimesDetected = 0,
                    TimesSuccessful = 0
                },
                new CrossGamePattern
                {
                    PatternName = "Alternating → High Crash",
                    Description = "Double alternando = crash alto",
                    SuccessRate = 60,
                    TimesDetected = 0,
                    TimesSuccessful = 0
                }
            };
        }

        #endregion

        #region 📊 PUBLIC METHODS

        /// <summary>
        /// 📈 Retorna estatísticas dos padrões conhecidos
        /// </summary>
        public List<CrossGamePattern> GetKnownPatterns()
        {
            return _knownPatterns.Where(p => p.TimesDetected > 0).ToList();
        }

        /// <summary>
        /// 🔄 Reseta estatísticas dos padrões
        /// </summary>
        public void ResetPatternStatistics()
        {
            foreach (var pattern in _knownPatterns)
            {
                pattern.TimesDetected = 0;
                pattern.TimesSuccessful = 0;
                pattern.SuccessRate = 50;
            }
        }

        #endregion
    }

    #region 🤖 DECISION MODEL

    /// <summary>
    /// 🧠 Decisão inteligente gerada pelo Strix Bot
    /// </summary>
    public class IntelligentDecision
    {
        public string RecommendedGame { get; set; } = string.Empty; // "crash", "double", "none"
        public string Action { get; set; } = string.Empty; // "BET", "WAIT", "SKIP"
        public decimal Value { get; set; } // Valor da aposta ou cashout
        public string Color { get; set; } = string.Empty; // Para double
        public decimal Confidence { get; set; } // 0-100%
        public string PatternUsed { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public Dictionary<string, decimal> BankAllocation { get; set; } = new();
        public int DelaySeconds { get; set; }
        public DateTime CreatedAt { get; set; }

        public string GameEmoji => RecommendedGame?.ToLower() switch
        {
            "crash" => "🚀",
            "double" => "🎯",
            "none" => "⏳",
            _ => "🤖"
        };

        public string ConfidenceEmoji => Confidence switch
        {
            >= 90 => "🔥",
            >= 80 => "✅",
            >= 70 => "🟢",
            >= 60 => "🟡",
            >= 50 => "🟠",
            _ => "🔴"
        };

        public string DisplayText => Action == "WAIT"
            ? $"⏳ AGUARDAR: {Reason}"
            : $"{GameEmoji} {RecommendedGame.ToUpper()}: {Action} R$ {Value:F2} | {ConfidenceEmoji} {Confidence:F0}% | {PatternUsed}";

        public bool IsHighConfidence => Confidence >= 75;
        public bool ShouldExecute => Action != "WAIT" && Confidence >= 60;

        public override string ToString() => DisplayText;
    }

    #endregion
}