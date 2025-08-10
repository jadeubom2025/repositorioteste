using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;

namespace StrixBotAI.AI
{
    /// <summary>
    /// 🧠 Sistema Inteligente de Validação de Padrões
    /// ✅ Evita spam do WebSocket
    /// ✅ Valida padrões com histórico real
    /// ✅ Só gera sinais com alta probabilidade
    /// </summary>
    public class SmartPatternValidator : IDisposable
    {
        private readonly SupabaseService _supabaseService;
        private readonly HybridDataService _hybridDataService;

        // 📊 Cache de resultados únicos (sem spam)
        private List<CrashResult> _uniqueCrashResults = new();
        private List<DoubleResult> _uniqueDoubleResults = new();

        // 🎯 Histórico para validação de padrões
        private List<CrashResult> _historicalCrashes = new();
        private List<DoubleResult> _historicalDoubles = new();

        // 🔒 Controle de duplicatas
        private HashSet<string> _processedCrashIds = new();
        private HashSet<string> _processedDoubleIds = new();

        // ⏰ Último resultado processado
        private DateTime _lastCrashTime = DateTime.MinValue;
        private DateTime _lastDoubleTime = DateTime.MinValue;

        // 📈 Cache de padrões validados
        private Dictionary<string, PatternValidationResult> _validatedPatterns = new();

        public event EventHandler<ValidatedOpportunity>? OnValidatedOpportunity;

        public SmartPatternValidator(SupabaseService supabaseService, HybridDataService hybridDataService)
        {
            _supabaseService = supabaseService;
            _hybridDataService = hybridDataService;
        }

        /// <summary>
        /// 🚀 Inicializa o sistema carregando histórico para validação
        /// </summary>
        public async Task InitializeAsync()
        {
            try
            {
                Console.WriteLine("🧠 Carregando histórico para validação de padrões...");

                // Carrega últimos 5000 resultados para análise estatística
                _historicalCrashes = await _supabaseService.GetCrashHistoryAsync(5000);
                _historicalDoubles = await _supabaseService.GetDoubleHistoryAsync(5000);

                Console.WriteLine($"📊 Histórico carregado: {_historicalCrashes.Count} crashes + {_historicalDoubles.Count} doubles");

                // Pré-calcula padrões comuns
                await PreCalculateCommonPatterns();

                Console.WriteLine("✅ SmartPatternValidator inicializado!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao inicializar SmartPatternValidator: {ex.Message}");
            }
        }

        /// <summary>
        /// 🚀 Processa novo resultado de Crash (filtra spam)
        /// </summary>
        public async Task ProcessCrashResult(CrashResult crashResult)
        {
            try
            {
                // 🔒 FILTRO 1: Evita processamento de IDs já vistos
                string crashId = $"{crashResult.Id}_{crashResult.CreatedAt:yyyyMMddHHmmss}";
                if (_processedCrashIds.Contains(crashId))
                {
                    return; // Já processado, ignora
                }

                // 🔒 FILTRO 2: Evita resultados muito próximos no tempo (spam)
                if (Math.Abs((crashResult.CreatedAt - _lastCrashTime).TotalSeconds) < 3)
                {
                    return; // Muito próximo do último, provavelmente spam
                }

                // ✅ RESULTADO VÁLIDO - Adiciona aos únicos
                _processedCrashIds.Add(crashId);
                _lastCrashTime = crashResult.CreatedAt;
                _uniqueCrashResults.Insert(0, crashResult);

                // Limita cache de únicos
                if (_uniqueCrashResults.Count > 100)
                    _uniqueCrashResults = _uniqueCrashResults.Take(100).ToList();

                Console.WriteLine($"🚀 CRASH ÚNICO processado: {crashResult.CrashPoint:F2}x às {crashResult.CreatedAt:HH:mm:ss}");

                // 🧠 Analisa padrões nos resultados únicos
                await AnalyzeCrashPatterns();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao processar crash: {ex.Message}");
            }
        }

        /// <summary>
        /// 🎯 Processa novo resultado de Double (filtra spam)
        /// </summary>
        public async Task ProcessDoubleResult(DoubleResult doubleResult)
        {
            try
            {
                // 🔒 FILTRO 1: Evita processamento de IDs já vistos
                string doubleId = $"{doubleResult.Id}_{doubleResult.CreatedAt:yyyyMMddHHmmss}";
                if (_processedDoubleIds.Contains(doubleId))
                {
                    return; // Já processado, ignora
                }

                // 🔒 FILTRO 2: Evita resultados muito próximos no tempo (spam)
                if (Math.Abs((doubleResult.CreatedAt - _lastDoubleTime).TotalSeconds) < 3)
                {
                    return; // Muito próximo do último, provavelmente spam
                }

                // ✅ RESULTADO VÁLIDO - Adiciona aos únicos
                _processedDoubleIds.Add(doubleId);
                _lastDoubleTime = doubleResult.CreatedAt;
                _uniqueDoubleResults.Insert(0, doubleResult);

                // Limita cache de únicos
                if (_uniqueDoubleResults.Count > 100)
                    _uniqueDoubleResults = _uniqueDoubleResults.Take(100).ToList();

                Console.WriteLine($"🎯 DOUBLE ÚNICO processado: {doubleResult.Roll} {doubleResult.ColorEmoji} às {doubleResult.CreatedAt:HH:mm:ss}");

                // 🧠 Analisa padrões nos resultados únicos
                await AnalyzeDoublePatterns();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao processar double: {ex.Message}");
            }
        }

        /// <summary>
        /// 🧠 Analisa padrões de Crash e valida com histórico
        /// </summary>
        private async Task AnalyzeCrashPatterns()
        {
            try
            {
                if (_uniqueCrashResults.Count < 10) return;

                var recent = _uniqueCrashResults.Take(10).ToList();

                // 📊 PADRÃO 1: Sequência de crashes baixos
                var lowCrashes = recent.Count(c => c.CrashPoint < 2.0m);
                if (lowCrashes >= 6)
                {
                    string patternKey = $"crash_low_sequence_{lowCrashes}";
                    var validation = await ValidatePatternWithHistory(patternKey, "crash", lowCrashes);

                    if (validation.IsStatisticallySignificant)
                    {
                        var opportunity = new ValidatedOpportunity
                        {
                            Game = "crash",
                            Type = "HIGH_EXPECTED_AFTER_LOWS",
                            Confidence = validation.SuccessRate,
                            Reasoning = $"Sequência de {lowCrashes} crashes baixos validada com {validation.SuccessRate:F1}% de acerto histórico",
                            RecommendedTarget = validation.AverageTarget,
                            ValidationData = validation
                        };

                        OnValidatedOpportunity?.Invoke(this, opportunity);
                        Console.WriteLine($"🎯 OPORTUNIDADE VALIDADA: {opportunity.DisplayText}");
                    }
                }

                // 📊 PADRÃO 2: Alternância de multiplicadores
                var hasAlternatingPattern = CheckAlternatingPattern(recent);
                if (hasAlternatingPattern.IsDetected)
                {
                    string patternKey = $"crash_alternating_{hasAlternatingPattern.PatternLength}";
                    var validation = await ValidatePatternWithHistory(patternKey, "crash", hasAlternatingPattern.PatternLength);

                    if (validation.IsStatisticallySignificant)
                    {
                        var opportunity = new ValidatedOpportunity
                        {
                            Game = "crash",
                            Type = "ALTERNATING_PATTERN",
                            Confidence = validation.SuccessRate,
                            Reasoning = $"Padrão alternado detectado e validado com {validation.SuccessRate:F1}% de acerto",
                            RecommendedTarget = validation.AverageTarget,
                            ValidationData = validation
                        };

                        OnValidatedOpportunity?.Invoke(this, opportunity);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise de crash: {ex.Message}");
            }
        }

        /// <summary>
        /// 🧠 Analisa padrões de Double e valida com histórico
        /// </summary>
        private async Task AnalyzeDoublePatterns()
        {
            try
            {
                if (_uniqueDoubleResults.Count < 10) return;

                var recent = _uniqueDoubleResults.Take(15).ToList();

                // 📊 PADRÃO 1: Sequência da mesma cor
                var lastColor = recent[0].Color;
                var sameColorSequence = recent.TakeWhile(d => d.Color == lastColor).Count();

                if (sameColorSequence >= 5)
                {
                    string patternKey = $"double_same_color_{sameColorSequence}_{lastColor}";
                    var validation = await ValidatePatternWithHistory(patternKey, "double", sameColorSequence);

                    if (validation.IsStatisticallySignificant)
                    {
                        var oppositeColor = lastColor == "red" ? "black" :
                                          lastColor == "black" ? "red" : "balanced";

                        var opportunity = new ValidatedOpportunity
                        {
                            Game = "double",
                            Type = "COLOR_CHANGE_VALIDATED",
                            Color = oppositeColor,
                            Confidence = validation.SuccessRate,
                            Reasoning = $"Sequência de {sameColorSequence} {lastColor}s validada - mudança esperada com {validation.SuccessRate:F1}% de acerto",
                            ValidationData = validation
                        };

                        OnValidatedOpportunity?.Invoke(this, opportunity);
                        Console.WriteLine($"🎯 MUDANÇA DE COR VALIDADA: {opportunity.DisplayText}");
                    }
                }

                // 📊 PADRÃO 2: White atrasado
                var whiteCount = recent.Count(d => d.Color == "white");
                if (whiteCount == 0 && recent.Count >= 12)
                {
                    string patternKey = $"double_white_overdue_{recent.Count}";
                    var validation = await ValidatePatternWithHistory(patternKey, "double", recent.Count);

                    if (validation.IsStatisticallySignificant)
                    {
                        var opportunity = new ValidatedOpportunity
                        {
                            Game = "double",
                            Type = "WHITE_OVERDUE_VALIDATED",
                            Color = "white",
                            Confidence = validation.SuccessRate,
                            Reasoning = $"White atrasado por {recent.Count} rodadas - validado com {validation.SuccessRate:F1}% de acerto",
                            ValidationData = validation
                        };

                        OnValidatedOpportunity?.Invoke(this, opportunity);
                        Console.WriteLine($"⚪ WHITE ATRASADO VALIDADO: {opportunity.DisplayText}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise de double: {ex.Message}");
            }
        }

        /// <summary>
        /// 📊 Valida padrão com histórico real do Supabase
        /// </summary>
        private async Task<PatternValidationResult> ValidatePatternWithHistory(string patternKey, string game, int patternValue)
        {
            try
            {
                // Verifica cache primeiro
                if (_validatedPatterns.ContainsKey(patternKey))
                {
                    var cached = _validatedPatterns[patternKey];
                    if (DateTime.Now - cached.CachedAt < TimeSpan.FromHours(1))
                    {
                        return cached; // Usa cache se não expirou
                    }
                }

                var validation = new PatternValidationResult
                {
                    PatternKey = patternKey,
                    Game = game,
                    PatternValue = patternValue
                };

                if (game == "crash")
                {
                    validation = await ValidateCrashPattern(patternKey, patternValue);
                }
                else if (game == "double")
                {
                    validation = await ValidateDoublePattern(patternKey, patternValue);
                }

                // Salva no cache
                _validatedPatterns[patternKey] = validation;

                return validation;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na validação de padrão: {ex.Message}");
                return new PatternValidationResult { PatternKey = patternKey };
            }
        }

        /// <summary>
        /// 🚀 Valida padrão específico do Crash
        /// </summary>
        private async Task<PatternValidationResult> ValidateCrashPattern(string patternKey, int patternValue)
        {
            var validation = new PatternValidationResult
            {
                PatternKey = patternKey,
                Game = "crash",
                PatternValue = patternValue,
                CachedAt = DateTime.Now
            };

            if (patternKey.Contains("low_sequence"))
            {
                // Analisa: após X crashes baixos, qual a probabilidade do próximo ser alto?
                var lowSequences = FindLowSequences(_historicalCrashes, patternValue);
                validation.TotalOccurrences = lowSequences.Count;

                foreach (var sequence in lowSequences)
                {
                    // Verifica se o próximo crash após a sequência foi alto (>= 2.5x)
                    var nextCrash = _historicalCrashes
                        .Where(c => c.CreatedAt > sequence.EndTime)
                        .OrderBy(c => c.CreatedAt)
                        .FirstOrDefault();

                    if (nextCrash != null)
                    {
                        if (nextCrash.CrashPoint >= 2.5m)
                        {
                            validation.SuccessfulPredictions++;
                            validation.Targets.Add(nextCrash.CrashPoint);
                        }
                    }
                }

                validation.AverageTarget = validation.Targets.Count > 0 ?
                    validation.Targets.Average() : 2.5m;
            }

            validation.CalculateMetrics();
            return validation;
        }

        /// <summary>
        /// 🎯 Valida padrão específico do Double
        /// </summary>
        private async Task<PatternValidationResult> ValidateDoublePattern(string patternKey, int patternValue)
        {
            var validation = new PatternValidationResult
            {
                PatternKey = patternKey,
                Game = "double",
                PatternValue = patternValue,
                CachedAt = DateTime.Now
            };

            if (patternKey.Contains("same_color"))
            {
                // Analisa: após X da mesma cor, qual a probabilidade de mudança?
                var color = patternKey.Contains("red") ? "red" : "black";
                var sameColorSequences = FindSameColorSequences(_historicalDoubles, color, patternValue);
                validation.TotalOccurrences = sameColorSequences.Count;

                foreach (var sequence in sameColorSequences)
                {
                    var nextDouble = _historicalDoubles
                        .Where(d => d.CreatedAt > sequence.EndTime)
                        .OrderBy(d => d.CreatedAt)
                        .FirstOrDefault();

                    if (nextDouble != null && nextDouble.Color != color)
                    {
                        validation.SuccessfulPredictions++;
                    }
                }
            }
            else if (patternKey.Contains("white_overdue"))
            {
                // Analisa: após X rodadas sem white, qual a probabilidade de white sair?
                var overdueSequences = FindWhiteOverdueSequences(_historicalDoubles, patternValue);
                validation.TotalOccurrences = overdueSequences.Count;

                foreach (var sequence in overdueSequences)
                {
                    var nextWhite = _historicalDoubles
                        .Where(d => d.CreatedAt > sequence.EndTime && d.Color == "white")
                        .OrderBy(d => d.CreatedAt)
                        .FirstOrDefault();

                    if (nextWhite != null)
                    {
                        // Conta quantas rodadas até o white sair
                        var roundsUntilWhite = _historicalDoubles
                            .Where(d => d.CreatedAt > sequence.EndTime && d.CreatedAt <= nextWhite.CreatedAt)
                            .Count();

                        if (roundsUntilWhite <= 5) // White saiu em até 5 rodadas
                        {
                            validation.SuccessfulPredictions++;
                        }
                    }
                }
            }

            validation.CalculateMetrics();
            return validation;
        }

        /// <summary>
        /// 🔍 Encontra sequências de crashes baixos no histórico
        /// </summary>
        private List<PatternSequence> FindLowSequences(List<CrashResult> crashes, int minLength)
        {
            var sequences = new List<PatternSequence>();
            var currentSequence = new List<CrashResult>();

            foreach (var crash in crashes.OrderBy(c => c.CreatedAt))
            {
                if (crash.CrashPoint < 2.0m)
                {
                    currentSequence.Add(crash);
                }
                else
                {
                    if (currentSequence.Count >= minLength)
                    {
                        sequences.Add(new PatternSequence
                        {
                            StartTime = currentSequence.First().CreatedAt,
                            EndTime = currentSequence.Last().CreatedAt,
                            Length = currentSequence.Count
                        });
                    }
                    currentSequence.Clear();
                }
            }

            return sequences;
        }

        /// <summary>
        /// 🎨 Encontra sequências da mesma cor no histórico
        /// </summary>
        private List<PatternSequence> FindSameColorSequences(List<DoubleResult> doubles, string color, int minLength)
        {
            var sequences = new List<PatternSequence>();
            var currentSequence = new List<DoubleResult>();

            foreach (var doubleResult in doubles.OrderBy(d => d.CreatedAt))
            {
                if (doubleResult.Color == color)
                {
                    currentSequence.Add(doubleResult);
                }
                else
                {
                    if (currentSequence.Count >= minLength)
                    {
                        sequences.Add(new PatternSequence
                        {
                            StartTime = currentSequence.First().CreatedAt,
                            EndTime = currentSequence.Last().CreatedAt,
                            Length = currentSequence.Count
                        });
                    }
                    currentSequence.Clear();
                }
            }

            return sequences;
        }

        /// <summary>
        /// ⚪ Encontra sequências sem white no histórico
        /// </summary>
        private List<PatternSequence> FindWhiteOverdueSequences(List<DoubleResult> doubles, int minLength)
        {
            var sequences = new List<PatternSequence>();
            var orderedDoubles = doubles.OrderBy(d => d.CreatedAt).ToList();

            for (int i = 0; i < orderedDoubles.Count - minLength; i++)
            {
                var sequence = orderedDoubles.Skip(i).Take(minLength).ToList();
                if (sequence.All(d => d.Color != "white"))
                {
                    sequences.Add(new PatternSequence
                    {
                        StartTime = sequence.First().CreatedAt,
                        EndTime = sequence.Last().CreatedAt,
                        Length = sequence.Count
                    });
                }
            }

            return sequences;
        }

        /// <summary>
        /// 🔄 Verifica padrão alternado
        /// </summary>
        private (bool IsDetected, int PatternLength) CheckAlternatingPattern(List<CrashResult> crashes)
        {
            if (crashes.Count < 6) return (false, 0);

            var pattern = crashes.Take(6).ToList();
            bool isAlternating = true;

            for (int i = 1; i < pattern.Count; i++)
            {
                bool currentIsLow = pattern[i].CrashPoint < 2.0m;
                bool previousIsLow = pattern[i - 1].CrashPoint < 2.0m;

                if (currentIsLow == previousIsLow)
                {
                    isAlternating = false;
                    break;
                }
            }

            return (isAlternating, isAlternating ? pattern.Count : 0);
        }

        /// <summary>
        /// 📊 Pré-calcula padrões comuns para otimização
        /// </summary>
        private async Task PreCalculateCommonPatterns()
        {
            Console.WriteLine("📊 Pré-calculando padrões comuns...");

            // Padrões de crash
            for (int i = 4; i <= 8; i++)
            {
                await ValidatePatternWithHistory($"crash_low_sequence_{i}", "crash", i);
            }

            // Padrões de double
            var colors = new[] { "red", "black" };
            foreach (var color in colors)
            {
                for (int i = 4; i <= 7; i++)
                {
                    await ValidatePatternWithHistory($"double_same_color_{i}_{color}", "double", i);
                }
            }

            // White overdue
            for (int i = 10; i <= 20; i += 2)
            {
                await ValidatePatternWithHistory($"double_white_overdue_{i}", "double", i);
            }

            Console.WriteLine($"✅ {_validatedPatterns.Count} padrões pré-calculados!");
        }

        /// <summary>
        /// 📈 Retorna estatísticas do validador
        /// </summary>
        /// <summary>
        /// 📈 Retorna estatísticas do validador
        /// </summary>
        public SmartValidatorStats GetStats()
        {
            return new SmartValidatorStats
            {
                UniqueCrashResults = _uniqueCrashResults.Count,
                UniqueDoubleResults = _uniqueDoubleResults.Count,
                ValidatedPatterns = _validatedPatterns.Count,
                HistoricalCrashes = _historicalCrashes.Count,
                HistoricalDoubles = _historicalDoubles.Count,
                ProcessedCrashIds = _processedCrashIds.Count,
                ProcessedDoubleIds = _processedDoubleIds.Count,
                LastUpdate = DateTime.Now
            };
        }

        public void Dispose()
        {
            try
            {
                _processedCrashIds?.Clear();
                _processedDoubleIds?.Clear();
                _validatedPatterns?.Clear();
                _uniqueCrashResults?.Clear();
                _uniqueDoubleResults?.Clear();
                _historicalCrashes?.Clear();
                _historicalDoubles?.Clear();

                Console.WriteLine("🗑️ SmartPatternValidator disposed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao fazer dispose do SmartPatternValidator: {ex.Message}");
            }
        }
    }

    #region 📊 MODELS DE APOIO

    /// <summary>
    /// 🎯 Oportunidade validada com histórico
    /// </summary>
    public class ValidatedOpportunity
    {
        public string Game { get; set; } = "";
        public string Type { get; set; } = "";
        public string Color { get; set; } = "";
        public decimal Confidence { get; set; }
        public string Reasoning { get; set; } = "";
        public decimal RecommendedTarget { get; set; }
        public PatternValidationResult ValidationData { get; set; } = new();
        public DateTime DetectedAt { get; set; } = DateTime.Now;

        public bool IsHighConfidence => Confidence >= 70 && ValidationData.IsStatisticallySignificant;
        public string DisplayText => $"✅ {Game.ToUpper()}: {Type} | {Confidence:F1}% | {Reasoning}";
    }

    /// <summary>
    /// 📊 Resultado da validação de padrão
    /// </summary>
    public class PatternValidationResult
    {
        public string PatternKey { get; set; } = "";
        public string Game { get; set; } = "";
        public int PatternValue { get; set; }
        public int TotalOccurrences { get; set; }
        public int SuccessfulPredictions { get; set; }
        public decimal SuccessRate { get; set; }
        public List<decimal> Targets { get; set; } = new();
        public decimal AverageTarget { get; set; }
        public DateTime CachedAt { get; set; }

        public bool IsStatisticallySignificant =>
            TotalOccurrences >= 20 && SuccessRate >= 60;

        public void CalculateMetrics()
        {
            SuccessRate = TotalOccurrences > 0 ?
                (SuccessfulPredictions * 100.0m / TotalOccurrences) : 0;
        }

        public string DisplayText =>
            $"📊 {PatternKey}: {SuccessRate:F1}% ({SuccessfulPredictions}/{TotalOccurrences}) | Significante: {IsStatisticallySignificant}";
    }

    /// <summary>
    /// 📝 Sequência de padrão encontrada
    /// </summary>
    public class PatternSequence
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Length { get; set; }
    }

    /// <summary>
    /// 📈 Estatísticas do validador
    /// </summary>
    public class SmartValidatorStats
    {
        public int UniqueCrashResults { get; set; }
        public int UniqueDoubleResults { get; set; }
        public int ValidatedPatterns { get; set; }
        public int HistoricalCrashes { get; set; }
        public int HistoricalDoubles { get; set; }
        public int ProcessedCrashIds { get; set; }
        public int ProcessedDoubleIds { get; set; }
        public DateTime LastUpdate { get; set; }

        public string DisplayText =>
            $"🧠 Validador: {UniqueCrashResults}C + {UniqueDoubleResults}D únicos | {ValidatedPatterns} padrões validados";
    }

    #endregion
}