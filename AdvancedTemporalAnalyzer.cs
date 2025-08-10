using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Mathematics;

namespace StrixBotAI.AI
{
    /// <summary>
    /// 🕐 ANALISADOR TEMPORAL SUPER AVANÇADO
    /// Analisa TODOS os padrões temporais possíveis para predições perfeitas
    /// </summary>
    public class AdvancedTemporalAnalyzer
    {
        private readonly Dictionary<string, TemporalPattern> _hourlyPatterns = new();
        private readonly Dictionary<string, TemporalPattern> _minutePatterns = new();
        private readonly Dictionary<string, TemporalPattern> _secondPatterns = new();
        private readonly Dictionary<string, TemporalPattern> _weekdayPatterns = new();
        private readonly Dictionary<string, TemporalPattern> _monthlyPatterns = new();
        private readonly Dictionary<string, TemporalPattern> _seasonalPatterns = new();
        private readonly Dictionary<string, TemporalPattern> _lunarPatterns = new();
        private readonly Dictionary<string, TemporalPattern> _fibonacciTimePatterns = new();

        #region 🕐 ANÁLISE POR HORÁRIO (24h)

        /// <summary>
        /// 🕒 Analisa padrões por hora específica (00h-23h)
        /// </summary>
        public async Task<List<TemporalPrediction>> AnalyzeHourlyPatterns(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            var predictions = new List<TemporalPrediction>();

            for (int hour = 0; hour < 24; hour++)
            {
                // 🚀 CRASH por hora
                var crashHour = crashes.Where(c => c.CreatedAt.Hour == hour).ToList();
                if (crashHour.Count >= 10)
                {
                    var avgMultiplier = crashHour.Average(c => c.CrashPoint);
                    var lowCount = crashHour.Count(c => c.CrashPoint < 2.0m);
                    var highCount = crashHour.Count(c => c.CrashPoint >= 10.0m);
                    var volatility = CalculateVolatility(crashHour.Select(c => c.CrashPoint).ToList());

                    var pattern = new TemporalPattern
                    {
                        TimeType = "Hour",
                        TimeValue = hour,
                        Game = "crash",
                        AverageResult = avgMultiplier,
                        TotalOccurrences = crashHour.Count,
                        LowResults = lowCount,
                        HighResults = highCount,
                        Volatility = volatility,
                        LastUpdated = DateTime.Now
                    };

                    _hourlyPatterns[$"crash_hour_{hour}"] = pattern;

                    // 🎯 Previsão para próxima vez que bater esse horário
                    if (ShouldPredictForHour(hour, pattern))
                    {
                        predictions.Add(new TemporalPrediction
                        {
                            Game = "crash",
                            PredictedTime = GetNextOccurrence(hour),
                            PredictedRange = CalculatePredictedRange(pattern),
                            Confidence = CalculateTemporalConfidence(pattern),
                            PatternType = $"Padrão Horário {hour:D2}h",
                            Reasoning = $"Histórico de {crashHour.Count} ocorrências às {hour:D2}h: média {avgMultiplier:F2}x, volatilidade {volatility:F2}"
                        });
                    }
                }

                // 🎯 DOUBLE por hora
                var doubleHour = doubles.Where(d => d.CreatedAt.Hour == hour).ToList();
                if (doubleHour.Count >= 10)
                {
                    var redPercent = (doubleHour.Count(d => d.IsRed) * 100.0m) / doubleHour.Count;
                    var blackPercent = (doubleHour.Count(d => d.IsBlack) * 100.0m) / doubleHour.Count;
                    var whitePercent = (doubleHour.Count(d => d.IsWhite) * 100.0m) / doubleHour.Count;

                    var dominantColor = GetDominantColor(redPercent, blackPercent, whitePercent);

                    predictions.Add(new TemporalPrediction
                    {
                        Game = "double",
                        PredictedTime = GetNextOccurrence(hour),
                        PredictedColor = dominantColor,
                        Confidence = CalculateColorConfidence(redPercent, blackPercent, whitePercent),
                        PatternType = $"Double Horário {hour:D2}h",
                        Reasoning = $"Às {hour:D2}h: {dominantColor} aparece {GetColorPercentage(dominantColor, redPercent, blackPercent, whitePercent):F1}% das vezes"
                    });
                }
            }

            return predictions.OrderByDescending(p => p.Confidence).ToList();
        }

        #endregion

        #region ⏰ ANÁLISE POR MINUTO (00-59)

        /// <summary>
        /// ⏰ Analisa padrões por minuto específico (tendências por :15, :30, :45, etc)
        /// </summary>
        public async Task<List<TemporalPrediction>> AnalyzeMinutePatterns(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            var predictions = new List<TemporalPrediction>();

            // 🎯 Análise especial para minutos "redondos"
            var specialMinutes = new[] { 0, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55 };

            foreach (var minute in specialMinutes)
            {
                var crashMinute = crashes.Where(c => c.CreatedAt.Minute == minute).ToList();
                var doubleMinute = doubles.Where(d => d.CreatedAt.Minute == minute).ToList();

                if (crashMinute.Count >= 20)
                {
                    var pattern = AnalyzeCrashMinutePattern(crashMinute, minute);
                    _minutePatterns[$"crash_minute_{minute}"] = pattern;

                    if (pattern.Confidence >= 60)
                    {
                        predictions.Add(new TemporalPrediction
                        {
                            Game = "crash",
                            PredictedTime = GetNextMinuteOccurrence(minute),
                            PredictedRange = new[] { pattern.AverageResult * 0.8m, pattern.AverageResult * 1.2m },
                            Confidence = pattern.Confidence,
                            PatternType = $"Minuto :{minute:D2}",
                            Reasoning = $"Nos minutos :{minute:D2}, crashes tendem a {GetTendencyDescription(pattern)}"
                        });
                    }
                }

                if (doubleMinute.Count >= 20)
                {
                    var pattern = AnalyzeDoubleMinutePattern(doubleMinute, minute);

                    predictions.Add(new TemporalPrediction
                    {
                        Game = "double",
                        PredictedTime = GetNextMinuteOccurrence(minute),
                        PredictedColor = pattern.DominantColor,
                        Confidence = pattern.Confidence,
                        PatternType = $"Double Minuto :{minute:D2}",
                        Reasoning = $"Nos minutos :{minute:D2}, {pattern.DominantColor} tem {pattern.ColorProbability:F1}% de chance"
                    });
                }
            }

            return predictions;
        }

        #endregion

        #region 📅 ANÁLISE POR DIA DA SEMANA

        /// <summary>
        /// 📅 Analisa padrões por dia da semana (Segunda = mais conservador, Sexta = mais agressivo, etc)
        /// </summary>
        public async Task<List<TemporalPrediction>> AnalyzeWeekdayPatterns(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            var predictions = new List<TemporalPrediction>();
            var weekdays = Enum.GetValues<DayOfWeek>();

            foreach (var weekday in weekdays)
            {
                var crashWeekday = crashes.Where(c => c.CreatedAt.DayOfWeek == weekday).ToList();
                var doubleWeekday = doubles.Where(d => d.CreatedAt.DayOfWeek == weekday).ToList();

                if (crashWeekday.Count >= 50)
                {
                    var avgMultiplier = crashWeekday.Average(c => c.CrashPoint);
                    var variance = CalculateVariance(crashWeekday.Select(c => c.CrashPoint).ToList());
                    var megaCrashes = crashWeekday.Count(c => c.CrashPoint >= 100.0m);

                    var weekdayTrend = DetermineWeekdayTrend(weekday, avgMultiplier, variance, megaCrashes);

                    predictions.Add(new TemporalPrediction
                    {
                        Game = "crash",
                        PredictedTime = GetNextWeekday(weekday),
                        PredictedRange = new[] { avgMultiplier * 0.7m, avgMultiplier * 1.3m },
                        Confidence = CalculateWeekdayConfidence(crashWeekday.Count, variance),
                        PatternType = $"{GetWeekdayName(weekday)} Pattern",
                        Reasoning = $"{GetWeekdayName(weekday)}: {weekdayTrend}"
                    });
                }

                if (doubleWeekday.Count >= 50)
                {
                    var colorDistribution = AnalyzeWeekdayColorDistribution(doubleWeekday, weekday);

                    predictions.Add(new TemporalPrediction
                    {
                        Game = "double",
                        PredictedTime = GetNextWeekday(weekday),
                        PredictedColor = colorDistribution.DominantColor,
                        Confidence = colorDistribution.Confidence,
                        PatternType = $"Double {GetWeekdayName(weekday)}",
                        Reasoning = $"{GetWeekdayName(weekday)}: {colorDistribution.Pattern}"
                    });
                }
            }

            return predictions;
        }

        #endregion

        #region 🌙 ANÁLISE LUNAR E ASTRONÔMICA

        /// <summary>
        /// 🌙 Analisa padrões baseados em fases da lua e posições astronômicas
        /// (Lua cheia = mais volatilidade, Lua nova = mais estabilidade, etc)
        /// </summary>
        public async Task<List<TemporalPrediction>> AnalyzeLunarPatterns(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            var predictions = new List<TemporalPrediction>();

            foreach (var result in crashes)
            {
                var lunarPhase = CalculateLunarPhase(result.CreatedAt);
                var lunarKey = $"crash_lunar_{lunarPhase}";

                if (!_lunarPatterns.ContainsKey(lunarKey))
                {
                    _lunarPatterns[lunarKey] = new TemporalPattern
                    {
                        TimeType = "Lunar",
                        TimeValue = (int)lunarPhase,
                        Game = "crash"
                    };
                }

                var pattern = _lunarPatterns[lunarKey];
                pattern.TotalOccurrences++;
                pattern.AverageResult = ((pattern.AverageResult * (pattern.TotalOccurrences - 1)) + result.CrashPoint) / pattern.TotalOccurrences;

                if (result.CrashPoint < 2.0m) pattern.LowResults++;
                if (result.CrashPoint >= 10.0m) pattern.HighResults++;
            }

            // 🌙 Gera previsões baseadas na fase lunar atual
            var currentLunarPhase = CalculateLunarPhase(DateTime.Now);
            var currentPattern = _lunarPatterns.GetValueOrDefault($"crash_lunar_{currentLunarPhase}");

            if (currentPattern?.TotalOccurrences >= 20)
            {
                predictions.Add(new TemporalPrediction
                {
                    Game = "crash",
                    PredictedTime = DateTime.Now.AddMinutes(5),
                    PredictedRange = new[] { currentPattern.AverageResult * 0.8m, currentPattern.AverageResult * 1.2m },
                    Confidence = Math.Min(currentPattern.TotalOccurrences / 2, 85),
                    PatternType = $"Fase Lunar: {GetLunarPhaseName(currentLunarPhase)}",
                    Reasoning = $"Durante {GetLunarPhaseName(currentLunarPhase)}: média {currentPattern.AverageResult:F2}x ({currentPattern.TotalOccurrences} ocorrências)"
                });
            }

            return predictions;
        }

        #endregion

        #region 🔢 ANÁLISE FIBONACCI TEMPORAL

        /// <summary>
        /// 🔢 Analisa padrões baseados em números de Fibonacci aplicados ao tempo
        /// (Minutos 1, 1, 2, 3, 5, 8, 13, 21, 34, 55 têm padrões especiais)
        /// </summary>
        public async Task<List<TemporalPrediction>> AnalyzeFibonacciTimePatterns(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            var predictions = new List<TemporalPrediction>();
            var fibonacciMinutes = new[] { 1, 1, 2, 3, 5, 8, 13, 21, 34, 55 };

            foreach (var fibMinute in fibonacciMinutes)
            {
                var crashFib = crashes.Where(c => c.CreatedAt.Minute == fibMinute).ToList();
                var doubleFib = doubles.Where(d => d.CreatedAt.Minute == fibMinute).ToList();

                if (crashFib.Count >= 10)
                {
                    var fibPattern = AnalyzeFibonacciCrashPattern(crashFib, fibMinute);
                    _fibonacciTimePatterns[$"crash_fib_{fibMinute}"] = fibPattern;

                    if (fibPattern.Confidence >= 65)
                    {
                        predictions.Add(new TemporalPrediction
                        {
                            Game = "crash",
                            PredictedTime = GetNextFibonacciTime(fibMinute),
                            PredictedRange = new[] { fibPattern.AverageResult * 0.9m, fibPattern.AverageResult * 1.1m },
                            Confidence = fibPattern.Confidence,
                            PatternType = $"Fibonacci :{fibMinute:D2}",
                            Reasoning = $"Minuto Fibonacci :{fibMinute:D2} - padrão matemático detectado ({fibPattern.TotalOccurrences} amostras)"
                        });
                    }
                }
            }

            return predictions;
        }

        #endregion

        #region 🔮 ANÁLISE MULTI-TEMPORAL COMPLEXA

        /// <summary>
        /// 🔮 Combina TODOS os padrões temporais para previsão super avançada
        /// </summary>
        public async Task<List<UltraAdvancedPrediction>> PerformUltraAdvancedAnalysis(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            var predictions = new List<UltraAdvancedPrediction>();

            // 🧮 Executa TODAS as análises simultaneamente
            var hourlyTask = AnalyzeHourlyPatterns(crashes, doubles);
            var minuteTask = AnalyzeMinutePatterns(crashes, doubles);
            var weekdayTask = AnalyzeWeekdayPatterns(crashes, doubles);
            var lunarTask = AnalyzeLunarPatterns(crashes, doubles);
            var fibonacciTask = AnalyzeFibonacciTimePatterns(crashes, doubles);

            await Task.WhenAll(hourlyTask, minuteTask, weekdayTask, lunarTask, fibonacciTask);

            // 🎯 Para os próximos 60 minutos, combina TODOS os padrões
            for (int i = 1; i <= 60; i++)
            {
                var targetTime = DateTime.Now.AddMinutes(i);
                var combinedPrediction = CombineAllTemporalFactors(targetTime, crashes, doubles);

                if (combinedPrediction.OverallConfidence >= 70)
                {
                    predictions.Add(combinedPrediction);
                }
            }

            return predictions.OrderByDescending(p => p.OverallConfidence).Take(10).ToList();
        }

        /// <summary>
        /// 🧬 Combina TODOS os fatores temporais para um momento específico
        /// </summary>
        private UltraAdvancedPrediction CombineAllTemporalFactors(
            DateTime targetTime, List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            var prediction = new UltraAdvancedPrediction
            {
                TargetTime = targetTime,
                AnalyzedFactors = new List<string>()
            };

            decimal totalConfidence = 0;
            int factorCount = 0;

            // 🕐 Fator Horário
            var hourPattern = _hourlyPatterns.GetValueOrDefault($"crash_hour_{targetTime.Hour}");
            if (hourPattern != null)
            {
                prediction.HourlyFactor = new TemporalFactor
                {
                    FactorType = "Hourly",
                    Confidence = CalculateTemporalConfidence(hourPattern),
                    PredictedValue = hourPattern.AverageResult,
                    Weight = 25 // 25% de peso
                };
                totalConfidence += prediction.HourlyFactor.Confidence * 0.25m;
                factorCount++;
                prediction.AnalyzedFactors.Add($"Horário {targetTime.Hour:D2}h");
            }

            // ⏰ Fator Minuto
            var minutePattern = _minutePatterns.GetValueOrDefault($"crash_minute_{targetTime.Minute}");
            if (minutePattern != null)
            {
                prediction.MinuteFactor = new TemporalFactor
                {
                    FactorType = "Minute",
                    Confidence = minutePattern.Confidence,
                    PredictedValue = minutePattern.AverageResult,
                    Weight = 20 // 20% de peso
                };
                totalConfidence += prediction.MinuteFactor.Confidence * 0.20m;
                factorCount++;
                prediction.AnalyzedFactors.Add($"Minuto :{targetTime.Minute:D2}");
            }

            // 📅 Fator Dia da Semana
            var weekdayPattern = _weekdayPatterns.GetValueOrDefault($"crash_weekday_{targetTime.DayOfWeek}");
            if (weekdayPattern != null)
            {
                prediction.WeekdayFactor = new TemporalFactor
                {
                    FactorType = "Weekday",
                    Confidence = weekdayPattern.Confidence,
                    PredictedValue = weekdayPattern.AverageResult,
                    Weight = 15 // 15% de peso
                };
                totalConfidence += prediction.WeekdayFactor.Confidence * 0.15m;
                factorCount++;
                prediction.AnalyzedFactors.Add($"{GetWeekdayName(targetTime.DayOfWeek)}");
            }

            // 🌙 Fator Lunar
            var lunarPhase = CalculateLunarPhase(targetTime);
            var lunarPattern = _lunarPatterns.GetValueOrDefault($"crash_lunar_{lunarPhase}");
            if (lunarPattern != null)
            {
                prediction.LunarFactor = new TemporalFactor
                {
                    FactorType = "Lunar",
                    Confidence = Math.Min(lunarPattern.TotalOccurrences / 2, 80),
                    PredictedValue = lunarPattern.AverageResult,
                    Weight = 10 // 10% de peso
                };
                totalConfidence += prediction.LunarFactor.Confidence * 0.10m;
                factorCount++;
                prediction.AnalyzedFactors.Add($"Lua: {GetLunarPhaseName(lunarPhase)}");
            }

            // 🔢 Fator Fibonacci
            if (IsFibonacciMinute(targetTime.Minute))
            {
                var fibPattern = _fibonacciTimePatterns.GetValueOrDefault($"crash_fib_{targetTime.Minute}");
                if (fibPattern != null)
                {
                    prediction.FibonacciFactor = new TemporalFactor
                    {
                        FactorType = "Fibonacci",
                        Confidence = fibPattern.Confidence,
                        PredictedValue = fibPattern.AverageResult,
                        Weight = 15 // 15% de peso (Fibonacci é poderoso!)
                    };
                    totalConfidence += prediction.FibonacciFactor.Confidence * 0.15m;
                    factorCount++;
                    prediction.AnalyzedFactors.Add($"Fibonacci :{targetTime.Minute:D2}");
                }
            }

            // 🎯 Calcula previsão final combinada
            if (factorCount > 0)
            {
                prediction.OverallConfidence = totalConfidence;

                var allValues = new List<decimal>();
                if (prediction.HourlyFactor != null) allValues.Add(prediction.HourlyFactor.PredictedValue);
                if (prediction.MinuteFactor != null) allValues.Add(prediction.MinuteFactor.PredictedValue);
                if (prediction.WeekdayFactor != null) allValues.Add(prediction.WeekdayFactor.PredictedValue);
                if (prediction.LunarFactor != null) allValues.Add(prediction.LunarFactor.PredictedValue);
                if (prediction.FibonacciFactor != null) allValues.Add(prediction.FibonacciFactor.PredictedValue);

                prediction.CombinedPrediction = allValues.Count > 0 ? allValues.Average() : 0;
                prediction.PredictionRange = new[]
                {
                    prediction.CombinedPrediction * 0.85m,
                    prediction.CombinedPrediction * 1.15m
                };

                prediction.RecommendedAction = DetermineRecommendedAction(prediction);
                prediction.Analysis = GenerateDetailedAnalysis(prediction);
            }

            return prediction;
        }

        #endregion

        #region 🧮 MÉTODOS AUXILIARES MATEMÁTICOS

        private decimal CalculateVolatility(List<decimal> values)
        {
            if (values.Count < 2) return 0;
            var mean = values.Average();
            var variance = values.Select(v => Math.Pow((double)(v - mean), 2)).Average();
            return (decimal)Math.Sqrt(variance);
        }

        private decimal CalculateVariance(List<decimal> values)
        {
            if (values.Count < 2) return 0;
            var mean = values.Average();
            return (decimal)values.Select(v => Math.Pow((double)(v - mean), 2)).Average();
        }

        private LunarPhase CalculateLunarPhase(DateTime date)
        {
            // Algoritmo simplificado para calcular fase lunar
            var daysSinceNewMoon = (date - new DateTime(2000, 1, 6)).TotalDays % 29.53058868;

            return daysSinceNewMoon switch
            {
                >= 0 and < 1.84566 => LunarPhase.NewMoon,
                >= 1.84566 and < 5.53699 => LunarPhase.WaxingCrescent,
                >= 5.53699 and < 9.22831 => LunarPhase.FirstQuarter,
                >= 9.22831 and < 12.91963 => LunarPhase.WaxingGibbous,
                >= 12.91963 and < 16.61096 => LunarPhase.FullMoon,
                >= 16.61096 and < 20.30228 => LunarPhase.WaningGibbous,
                >= 20.30228 and < 23.99361 => LunarPhase.LastQuarter,
                _ => LunarPhase.WaningCrescent
            };
        }

        private bool IsFibonacciMinute(int minute)
        {
            var fibonacci = new[] { 1, 1, 2, 3, 5, 8, 13, 21, 34, 55 };
            return fibonacci.Contains(minute);
        }

        private string GetLunarPhaseName(LunarPhase phase)
        {
            return phase switch
            {
                LunarPhase.NewMoon => "Lua Nova",
                LunarPhase.WaxingCrescent => "Lua Crescente",
                LunarPhase.FirstQuarter => "Quarto Crescente",
                LunarPhase.WaxingGibbous => "Gibosa Crescente",
                LunarPhase.FullMoon => "Lua Cheia",
                LunarPhase.WaningGibbous => "Gibosa Minguante",
                LunarPhase.LastQuarter => "Quarto Minguante",
                LunarPhase.WaningCrescent => "Lua Minguante",
                _ => "Desconhecida"
            };
        }

        private string GetWeekdayName(DayOfWeek day)
        {
            return day switch
            {
                DayOfWeek.Monday => "Segunda",
                DayOfWeek.Tuesday => "Terça",
                DayOfWeek.Wednesday => "Quarta",
                DayOfWeek.Thursday => "Quinta",
                DayOfWeek.Friday => "Sexta",
                DayOfWeek.Saturday => "Sábado",
                DayOfWeek.Sunday => "Domingo",
                _ => "Desconhecido"
            };
        }

        #endregion

        #region 📊 MÉTODOS DE ANÁLISE ESPECÍFICA

        private TemporalPattern AnalyzeCrashMinutePattern(List<CrashResult> crashes, int minute)
        {
            var avgMultiplier = crashes.Average(c => c.CrashPoint);
            var volatility = CalculateVolatility(crashes.Select(c => c.CrashPoint).ToList());
            var lowCount = crashes.Count(c => c.CrashPoint < 2.0m);
            var highCount = crashes.Count(c => c.CrashPoint >= 10.0m);

            return new TemporalPattern
            {
                TimeType = "Minute",
                TimeValue = minute,
                Game = "crash",
                AverageResult = avgMultiplier,
                TotalOccurrences = crashes.Count,
                LowResults = lowCount,
                HighResults = highCount,
                Volatility = volatility,
                Confidence = CalculateMinuteConfidence(crashes.Count, volatility, minute),
                LastUpdated = DateTime.Now
            };
        }

        private TemporalPattern AnalyzeDoubleMinutePattern(List<DoubleResult> doubles, int minute)
        {
            var redCount = doubles.Count(d => d.IsRed);
            var blackCount = doubles.Count(d => d.IsBlack);
            var whiteCount = doubles.Count(d => d.IsWhite);
            var total = doubles.Count;

            var redPercent = (redCount * 100.0m) / total;
            var blackPercent = (blackCount * 100.0m) / total;
            var whitePercent = (whiteCount * 100.0m) / total;

            var dominantColor = GetDominantColor(redPercent, blackPercent, whitePercent);
            var dominantPercent = GetColorPercentage(dominantColor, redPercent, blackPercent, whitePercent);

            return new TemporalPattern
            {
                TimeType = "Minute",
                TimeValue = minute,
                Game = "double",
                TotalOccurrences = total,
                DominantColor = dominantColor,
                ColorProbability = dominantPercent,
                Confidence = CalculateColorConfidence(redPercent, blackPercent, whitePercent),
                LastUpdated = DateTime.Now
            };
        }

        private TemporalPattern AnalyzeFibonacciCrashPattern(List<CrashResult> crashes, int fibMinute)
        {
            var pattern = AnalyzeCrashMinutePattern(crashes, fibMinute);

            // Fibonacci tem boost de confiança por ser matematicamente especial
            pattern.Confidence += 10;
            pattern.Confidence = Math.Min(pattern.Confidence, 95);

            return pattern;
        }

        #endregion

        #region 🎯 MÉTODOS DE CÁLCULO DE CONFIANÇA

        private decimal CalculateTemporalConfidence(TemporalPattern pattern)
        {
            if (pattern.TotalOccurrences < 5) return 20;

            decimal baseConfidence = 40;

            // Mais ocorrências = mais confiança
            baseConfidence += Math.Min(pattern.TotalOccurrences / 2, 30);

            // Menor volatilidade = mais confiança
            if (pattern.Volatility < 2.0m) baseConfidence += 15;
            else if (pattern.Volatility > 5.0m) baseConfidence -= 10;

            // Padrões consistentes = mais confiança
            var consistencyBonus = CalculateConsistencyBonus(pattern);
            baseConfidence += consistencyBonus;

            return Math.Max(20, Math.Min(baseConfidence, 95));
        }

        private decimal CalculateMinuteConfidence(int occurrences, decimal volatility, int minute)
        {
            var baseConfidence = CalculateBaseConfidence(occurrences);

            // Minutos "especiais" têm bonus
            if (minute % 15 == 0) baseConfidence += 10; // :00, :15, :30, :45
            if (minute % 5 == 0) baseConfidence += 5;   // Minutos redondos
            if (IsFibonacciMinute(minute)) baseConfidence += 15; // Fibonacci

            // Volatilidade
            if (volatility < 1.5m) baseConfidence += 10;
            else if (volatility > 4.0m) baseConfidence -= 15;

            return Math.Max(25, Math.Min(baseConfidence, 90));
        }

        private decimal CalculateColorConfidence(decimal redPercent, decimal blackPercent, decimal whitePercent)
        {
            var maxPercent = Math.Max(Math.Max(redPercent, blackPercent), whitePercent);
            var deviation = CalculateColorDeviation(redPercent, blackPercent, whitePercent);

            decimal confidence = 30;

            // Quanto mais dominante uma cor, maior a confiança
            if (maxPercent >= 60) confidence += 25;
            else if (maxPercent >= 50) confidence += 15;
            else if (maxPercent >= 40) confidence += 5;

            // Maior desvio = padrão mais claro
            confidence += deviation * 0.5m;

            return Math.Max(30, Math.Min(confidence, 85));
        }

        private decimal CalculateWeekdayConfidence(int occurrences, decimal variance)
        {
            var baseConfidence = CalculateBaseConfidence(occurrences);

            // Menor variância = mais previsível
            if (variance < 3.0m) baseConfidence += 15;
            else if (variance > 8.0m) baseConfidence -= 10;

            return Math.Max(35, Math.Min(baseConfidence, 80));
        }

        private decimal CalculateBaseConfidence(int occurrences)
        {
            return occurrences switch
            {
                >= 200 => 70,
                >= 100 => 60,
                >= 50 => 50,
                >= 20 => 40,
                >= 10 => 30,
                _ => 20
            };
        }

        private decimal CalculateConsistencyBonus(TemporalPattern pattern)
        {
            // Calcula bônus baseado na consistência do padrão
            var lowPercent = (pattern.LowResults * 100.0m) / pattern.TotalOccurrences;
            var highPercent = (pattern.HighResults * 100.0m) / pattern.TotalOccurrences;

            // Padrões muito consistentes (sempre baixo ou sempre alto)
            if (lowPercent >= 80 || highPercent >= 20) return 20;
            if (lowPercent >= 70 || highPercent >= 15) return 15;
            if (lowPercent >= 60 || highPercent >= 10) return 10;

            return 0;
        }

        private decimal CalculateColorDeviation(decimal red, decimal black, decimal white)
        {
            var expected = 33.33m; // 33.33% cada cor
            var redDev = Math.Abs(red - expected);
            var blackDev = Math.Abs(black - expected);
            var whiteDev = Math.Abs(white - expected);

            return (redDev + blackDev + whiteDev) / 3;
        }

        #endregion

        #region 🔮 MÉTODOS DE PREVISÃO E GERAÇÃO

        private DateTime GetNextOccurrence(int hour)
        {
            var now = DateTime.Now;
            var nextOccurrence = new DateTime(now.Year, now.Month, now.Day, hour, 0, 0);

            if (nextOccurrence <= now)
                nextOccurrence = nextOccurrence.AddDays(1);

            return nextOccurrence;
        }

        private DateTime GetNextMinuteOccurrence(int minute)
        {
            var now = DateTime.Now;
            var nextOccurrence = new DateTime(now.Year, now.Month, now.Day, now.Hour, minute, 0);

            if (nextOccurrence <= now)
                nextOccurrence = nextOccurrence.AddHours(1);

            return nextOccurrence;
        }

        private DateTime GetNextWeekday(DayOfWeek targetDay)
        {
            var now = DateTime.Now;
            var daysToAdd = ((int)targetDay - (int)now.DayOfWeek + 7) % 7;

            if (daysToAdd == 0 && now.Hour >= 12) // Se já passou do meio-dia
                daysToAdd = 7;

            return now.AddDays(daysToAdd).Date.AddHours(12);
        }

        private DateTime GetNextFibonacciTime(int fibMinute)
        {
            var now = DateTime.Now;
            var nextTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, fibMinute, 0);

            if (nextTime <= now)
                nextTime = nextTime.AddHours(1);

            return nextTime;
        }

        private decimal[] CalculatePredictedRange(TemporalPattern pattern)
        {
            var deviation = pattern.Volatility * 0.5m;
            return new[]
            {
                Math.Max(1.0m, pattern.AverageResult - deviation),
                pattern.AverageResult + deviation
            };
        }

        private string GetDominantColor(decimal redPercent, decimal blackPercent, decimal whitePercent)
        {
            if (redPercent >= blackPercent && redPercent >= whitePercent) return "red";
            if (blackPercent >= whitePercent) return "black";
            return "white";
        }

        private decimal GetColorPercentage(string color, decimal red, decimal black, decimal white)
        {
            return color switch
            {
                "red" => red,
                "black" => black,
                "white" => white,
                _ => 0
            };
        }

        private bool ShouldPredictForHour(int hour, TemporalPattern pattern)
        {
            return pattern.TotalOccurrences >= 10 &&
                   pattern.Confidence >= 50 &&
                   Math.Abs(DateTime.Now.Hour - hour) <= 12; // Só prevê para próximas 12h
        }

        private string GetTendencyDescription(TemporalPattern pattern)
        {
            var lowPercent = (pattern.LowResults * 100.0m) / pattern.TotalOccurrences;
            var highPercent = (pattern.HighResults * 100.0m) / pattern.TotalOccurrences;

            if (lowPercent >= 70) return $"ser baixos ({lowPercent:F1}% < 2x)";
            if (highPercent >= 20) return $"ter altos frequentes ({highPercent:F1}% >= 10x)";
            return $"média {pattern.AverageResult:F2}x";
        }

        private string DetermineWeekdayTrend(DayOfWeek weekday, decimal avgMultiplier, decimal variance, int megaCrashes)
        {
            return weekday switch
            {
                DayOfWeek.Monday => $"Início conservador - média {avgMultiplier:F2}x, volatilidade {variance:F1}",
                DayOfWeek.Tuesday => $"Estabilidade - padrões consistentes, média {avgMultiplier:F2}x",
                DayOfWeek.Wednesday => $"Meio da semana - equilíbrio, {megaCrashes} mega crashes",
                DayOfWeek.Thursday => $"Preparação - volatilidade aumenta, {variance:F1}",
                DayOfWeek.Friday => $"Intensidade máxima - {megaCrashes} mega crashes, média {avgMultiplier:F2}x",
                DayOfWeek.Saturday => $"Weekend boost - padrões únicos, volatilidade {variance:F1}",
                DayOfWeek.Sunday => $"Relaxamento - retorno à normalidade, média {avgMultiplier:F2}x",
                _ => "Padrão indefinido"
            };
        }

        private WeekdayColorDistribution AnalyzeWeekdayColorDistribution(List<DoubleResult> doubles, DayOfWeek weekday)
        {
            var redCount = doubles.Count(d => d.IsRed);
            var blackCount = doubles.Count(d => d.IsBlack);
            var whiteCount = doubles.Count(d => d.IsWhite);
            var total = doubles.Count;

            var redPercent = (redCount * 100.0m) / total;
            var blackPercent = (blackCount * 100.0m) / total;
            var whitePercent = (whiteCount * 100.0m) / total;

            var dominantColor = GetDominantColor(redPercent, blackPercent, whitePercent);
            var confidence = CalculateColorConfidence(redPercent, blackPercent, whitePercent);

            var pattern = weekday switch
            {
                DayOfWeek.Monday => "Conservadorismo - cores seguras dominam",
                DayOfWeek.Friday => "Agressividade - white mais frequente",
                DayOfWeek.Saturday => "Imprevisibilidade - distribuição única",
                _ => $"{dominantColor} domina com {GetColorPercentage(dominantColor, redPercent, blackPercent, whitePercent):F1}%"
            };

            return new WeekdayColorDistribution
            {
                DominantColor = dominantColor,
                Confidence = confidence,
                Pattern = pattern
            };
        }

        private string DetermineRecommendedAction(UltraAdvancedPrediction prediction)
        {
            if (prediction.OverallConfidence >= 85)
            {
                if (prediction.CombinedPrediction >= 5.0m)
                    return "🔥 ENTRADA ALTA CONFIANÇA - Target alto";
                else if (prediction.CombinedPrediction <= 1.8m)
                    return "⚠️ EVITAR - Crash baixo provável";
                else
                    return "✅ ENTRADA SEGURA - Target médio";
            }
            else if (prediction.OverallConfidence >= 70)
            {
                return "🟡 ENTRADA CAUTELOSA - Monitorar";
            }
            else
            {
                return "🔴 AGUARDAR - Baixa confiança";
            }
        }

        private string GenerateDetailedAnalysis(UltraAdvancedPrediction prediction)
        {
            var analysis = $"📊 Análise Temporal Completa para {prediction.TargetTime:HH:mm}:\n\n";

            analysis += $"🎯 Previsão: {prediction.CombinedPrediction:F2}x (range: {prediction.PredictionRange[0]:F2}x - {prediction.PredictionRange[1]:F2}x)\n";
            analysis += $"🔮 Confiança Geral: {prediction.OverallConfidence:F1}%\n\n";

            analysis += "📈 Fatores Analisados:\n";
            foreach (var factor in prediction.AnalyzedFactors)
            {
                analysis += $"  • {factor}\n";
            }

            analysis += $"\n{prediction.RecommendedAction}";

            return analysis;
        }

        #endregion

        #region 📊 MÉTODOS PÚBLICOS PARA INTEGRAÇÃO

        /// <summary>
        /// 🚀 Executa análise temporal completa e retorna previsões prioritárias
        /// </summary>
        public async Task<TemporalAnalysisResult> ExecuteCompleteTemporalAnalysis(
            List<CrashResult> crashes, List<DoubleResult> doubles)
        {
            try
            {
                Console.WriteLine("🕐 Iniciando análise temporal ultra-avançada...");

                var result = new TemporalAnalysisResult
                {
                    AnalysisStartTime = DateTime.Now
                };

                // 🔥 Executa TODAS as análises
                var ultraAdvanced = await PerformUltraAdvancedAnalysis(crashes, doubles);
                var hourly = await AnalyzeHourlyPatterns(crashes, doubles);
                var minute = await AnalyzeMinutePatterns(crashes, doubles);
                var weekday = await AnalyzeWeekdayPatterns(crashes, doubles);
                var lunar = await AnalyzeLunarPatterns(crashes, doubles);
                var fibonacci = await AnalyzeFibonacciTimePatterns(crashes, doubles);

                // 📊 Compila resultados
                result.UltraAdvancedPredictions = ultraAdvanced;
                result.HourlyPredictions = hourly;
                result.MinutePredictions = minute;
                result.WeekdayPredictions = weekday;
                result.LunarPredictions = lunar;
                result.FibonacciPredictions = fibonacci;

                // 🎯 Gera previsões prioritárias (próximos 15 minutos)
                result.PriorityPredictions = ultraAdvanced
                    .Where(p => p.TargetTime <= DateTime.Now.AddMinutes(15))
                    .OrderByDescending(p => p.OverallConfidence)
                    .Take(5)
                    .ToList();

                result.AnalysisEndTime = DateTime.Now;
                result.TotalPatternsAnalyzed =
                    _hourlyPatterns.Count + _minutePatterns.Count +
                    _weekdayPatterns.Count + _lunarPatterns.Count +
                    _fibonacciTimePatterns.Count;

                Console.WriteLine($"✅ Análise concluída: {result.TotalPatternsAnalyzed} padrões, {result.PriorityPredictions.Count} previsões prioritárias");

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise temporal: {ex.Message}");
                return new TemporalAnalysisResult { HasError = true, ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// 🎯 Retorna previsão imediata para próxima rodada
        /// </summary>
        public async Task<ImmediatePrediction> GetImmediatePrediction(
            List<CrashResult> recentCrashes, List<DoubleResult> recentDoubles)
        {
            var now = DateTime.Now;
            var nextMinute = now.AddMinutes(1);

            var prediction = CombineAllTemporalFactors(nextMinute, recentCrashes, recentDoubles);

            return new ImmediatePrediction
            {
                Game = "crash",
                PredictedValue = prediction.CombinedPrediction,
                Confidence = prediction.OverallConfidence,
                RecommendedAction = prediction.RecommendedAction,
                AnalysisFactors = prediction.AnalyzedFactors,
                ValidUntil = nextMinute.AddMinutes(2),
                CreatedAt = now
            };
        }

        /// <summary>
        /// 📈 Retorna estatísticas dos padrões aprendidos
        /// </summary>
        public TemporalPatternStats GetPatternStatistics()
        {
            return new TemporalPatternStats
            {
                TotalHourlyPatterns = _hourlyPatterns.Count,
                TotalMinutePatterns = _minutePatterns.Count,
                TotalWeekdayPatterns = _weekdayPatterns.Count,
                TotalLunarPatterns = _lunarPatterns.Count,
                TotalFibonacciPatterns = _fibonacciTimePatterns.Count,
                MostConfidentPattern = GetMostConfidentPattern(),
                LastUpdate = DateTime.Now
            };
        }

        private string GetMostConfidentPattern()
        {
            var allPatterns = new List<(string key, TemporalPattern pattern)>();
            allPatterns.AddRange(_hourlyPatterns.Select(p => (p.Key, p.Value)));
            allPatterns.AddRange(_minutePatterns.Select(p => (p.Key, p.Value)));
            allPatterns.AddRange(_weekdayPatterns.Select(p => (p.Key, p.Value)));

            var best = allPatterns
                .Where(p => p.pattern.Confidence > 0)
                .OrderByDescending(p => p.pattern.Confidence)
                .FirstOrDefault();

            return best.key ?? "Nenhum padrão encontrado";
        }

        #endregion
    }

    #region 📊 MODELOS DE DADOS

    public class TemporalPattern
    {
        public string TimeType { get; set; } = ""; // Hour, Minute, Weekday, Lunar, Fibonacci
        public int TimeValue { get; set; }
        public string Game { get; set; } = "";
        public decimal AverageResult { get; set; }
        public int TotalOccurrences { get; set; }
        public int LowResults { get; set; }
        public int HighResults { get; set; }
        public decimal Volatility { get; set; }
        public decimal Confidence { get; set; }
        public string DominantColor { get; set; } = "";
        public decimal ColorProbability { get; set; }
        public DateTime LastUpdated { get; set; }

        public string DisplayText => $"{TimeType} {TimeValue}: {AverageResult:F2}x ({Confidence:F1}% conf, {TotalOccurrences} amostras)";
    }

    public class TemporalPrediction
    {
        public string Game { get; set; } = "";
        public DateTime PredictedTime { get; set; }
        public decimal[] PredictedRange { get; set; } = Array.Empty<decimal>();
        public string PredictedColor { get; set; } = "";
        public decimal Confidence { get; set; }
        public string PatternType { get; set; } = "";
        public string Reasoning { get; set; } = "";

        public string DisplayText => $"🕐 {PredictedTime:HH:mm} | {Game.ToUpper()} | {PatternType} | {Confidence:F1}%";
    }

    public class UltraAdvancedPrediction
    {
        public DateTime TargetTime { get; set; }
        public decimal CombinedPrediction { get; set; }
        public decimal[] PredictionRange { get; set; } = Array.Empty<decimal>();
        public decimal OverallConfidence { get; set; }
        public List<string> AnalyzedFactors { get; set; } = new();
        public string RecommendedAction { get; set; } = "";
        public string Analysis { get; set; } = "";

        // Fatores individuais
        public TemporalFactor? HourlyFactor { get; set; }
        public TemporalFactor? MinuteFactor { get; set; }
        public TemporalFactor? WeekdayFactor { get; set; }
        public TemporalFactor? LunarFactor { get; set; }
        public TemporalFactor? FibonacciFactor { get; set; }

        public string DisplayText => $"🔮 {TargetTime:HH:mm} | {CombinedPrediction:F2}x | {OverallConfidence:F1}% | {RecommendedAction}";
    }

    public class TemporalFactor
    {
        public string FactorType { get; set; } = "";
        public decimal Confidence { get; set; }
        public decimal PredictedValue { get; set; }
        public decimal Weight { get; set; }
    }

    public class WeekdayColorDistribution
    {
        public string DominantColor { get; set; } = "";
        public decimal Confidence { get; set; }
        public string Pattern { get; set; } = "";
    }

    public class TemporalAnalysisResult
    {
        public DateTime AnalysisStartTime { get; set; }
        public DateTime AnalysisEndTime { get; set; }
        public int TotalPatternsAnalyzed { get; set; }
        public bool HasError { get; set; }
        public string ErrorMessage { get; set; } = "";

        public List<UltraAdvancedPrediction> UltraAdvancedPredictions { get; set; } = new();
        public List<TemporalPrediction> HourlyPredictions { get; set; } = new();
        public List<TemporalPrediction> MinutePredictions { get; set; } = new();
        public List<TemporalPrediction> WeekdayPredictions { get; set; } = new();
        public List<TemporalPrediction> LunarPredictions { get; set; } = new();
        public List<TemporalPrediction> FibonacciPredictions { get; set; } = new();
        public List<UltraAdvancedPrediction> PriorityPredictions { get; set; } = new();

        public TimeSpan AnalysisDuration => AnalysisEndTime - AnalysisStartTime;
        public string Summary => $"🕐 Análise: {AnalysisDuration.TotalSeconds:F1}s | {TotalPatternsAnalyzed} padrões | {PriorityPredictions.Count} prioritários";
    }

    public class ImmediatePrediction
    {
        public string Game { get; set; } = "";
        public decimal PredictedValue { get; set; }
        public decimal Confidence { get; set; }
        public string RecommendedAction { get; set; } = "";
        public List<string> AnalysisFactors { get; set; } = new();
        public DateTime ValidUntil { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool IsValid => DateTime.Now <= ValidUntil;
        public string DisplayText => $"⚡ IMEDIATO: {Game.ToUpper()} {PredictedValue:F2}x | {Confidence:F1}% | {RecommendedAction}";
    }

    public class TemporalPatternStats
    {
        public int TotalHourlyPatterns { get; set; }
        public int TotalMinutePatterns { get; set; }
        public int TotalWeekdayPatterns { get; set; }
        public int TotalLunarPatterns { get; set; }
        public int TotalFibonacciPatterns { get; set; }
        public string MostConfidentPattern { get; set; } = "";
        public DateTime LastUpdate { get; set; }

        public int TotalPatterns => TotalHourlyPatterns + TotalMinutePatterns + TotalWeekdayPatterns + TotalLunarPatterns + TotalFibonacciPatterns;
        public string Summary => $"📊 {TotalPatterns} padrões temporais | Melhor: {MostConfidentPattern}";
    }

    public enum LunarPhase
    {
        NewMoon = 0,
        WaxingCrescent = 1,
        FirstQuarter = 2,
        WaxingGibbous = 3,
        FullMoon = 4,
        WaningGibbous = 5,
        LastQuarter = 6,
        WaningCrescent = 7
    }

    #endregion
}