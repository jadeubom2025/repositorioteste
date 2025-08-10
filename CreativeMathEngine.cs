using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StrixBotAI.Models;

namespace StrixBotAI.Mathematics
{
    /// <summary>
    /// 🎨 Motor de cálculos criativos do Strix Bot
    /// Transforma valores em estratégias matemáticas inovadoras
    /// Exemplo: 3.63 → 3+6+3=12 → +30min = entrada às 21:42
    /// </summary>
    public class CreativeMathEngine
    {
        private readonly Random _random;
        private readonly List<CreativeFormula> _activeFormulas;

        public CreativeMathEngine()
        {
            _random = new Random();
            _activeFormulas = InitializeCreativeFormulas();
        }

        #region 🎯 MAIN CREATIVE CALCULATIONS

        /// <summary>
        /// 🎲 Aplica cálculo criativo baseado no último resultado
        /// </summary>
        public async Task<CreativeCalculationResult> ApplyCreativeCalculation(
            decimal value,
            DateTime currentTime,
            string gameType = "crash")
        {
            try
            {
                var results = new List<CreativeCalculationResult>();

                // 🔢 Soma de dígitos
                results.Add(CalculateDigitSum(value, currentTime, gameType));

                // ⏰ Cálculo temporal
                results.Add(CalculateTimeBasedEntry(value, currentTime, gameType));

                // 🎯 Multiplicação por padrão
                results.Add(CalculatePatternMultiplication(value, currentTime, gameType));

                // 📐 Raiz quadrada criativa
                results.Add(CalculateCreativeSquareRoot(value, currentTime, gameType));

                // 🔄 Divisão por dia da semana
                results.Add(CalculateWeekDayDivision(value, currentTime, gameType));

                // 🎨 Potenciação por sequência
                results.Add(CalculatePowerSequence(value, currentTime, gameType));

                // 🎲 Seletor aleatório ponderado
                results.Add(CalculateRandomWeighted(value, currentTime, gameType));

                // 🧮 Fórmula personalizada do usuário
                results.Add(await CalculateUserCustomFormula(value, currentTime, gameType));

                // 🎯 Retorna o resultado com maior confiança
                var bestResult = results
                    .Where(r => r.IsValid && r.Confidence >= 50)
                    .OrderByDescending(r => r.Confidence)
                    .FirstOrDefault();

                return bestResult ?? results.OrderByDescending(r => r.Confidence).First();
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult
                {
                    IsValid = false,
                    Error = ex.Message,
                    MethodUsed = "Error Handler"
                };
            }
        }

        #endregion

        #region 🔢 SPECIFIC CALCULATION METHODS

        /// <summary>
        /// 🔢 Soma de dígitos + tempo
        /// Exemplo: 3.63 → 3+6+3=12 → +minuto atual = próxima entrada
        /// </summary>
        private CreativeCalculationResult CalculateDigitSum(decimal value, DateTime currentTime, string gameType)
        {
            try
            {
                // Extrai dígitos do valor
                var digits = ExtractDigits(value);
                var digitSum = digits.Sum();

                // Combina com tempo atual
                var currentMinute = currentTime.Minute;
                var currentSecond = currentTime.Second;

                // Calcula próximo momento de entrada
                var targetMinute = (currentMinute + digitSum) % 60;
                var nextEntry = currentTime.Date
                    .AddHours(currentTime.Hour)
                    .AddMinutes(targetMinute);

                // Se já passou, adiciona 1 hora
                if (nextEntry <= currentTime)
                {
                    nextEntry = nextEntry.AddHours(1);
                }

                // Calcula multiplicador baseado na soma
                var targetMultiplier = gameType == "crash"
                    ? Math.Max(1.2m, Math.Min(digitSum / 4.0m, 10.0m))
                    : 2.0m; // Para double sempre 2x (red/black)

                var confidence = CalculateTimeBasedConfidence(digitSum, currentTime);

                return new CreativeCalculationResult
                {
                    IsValid = true,
                    MethodUsed = "Soma de Dígitos",
                    OriginalValue = value,
                    CalculatedValue = digitSum,
                    TargetMultiplier = targetMultiplier,
                    NextEntryTime = nextEntry,
                    Confidence = confidence,
                    Formula = $"{string.Join("+", digits)} = {digitSum} → +{currentMinute}min = {targetMinute:D2}:{currentSecond:D2}",
                    Reasoning = $"Soma dos dígitos ({digitSum}) aplicada ao tempo para entrada às {nextEntry:HH:mm}",
                    GameType = gameType
                };
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult { IsValid = false, Error = ex.Message };
            }
        }

        /// <summary>
        /// ⏰ Cálculo temporal baseado em horário
        /// </summary>
        private CreativeCalculationResult CalculateTimeBasedEntry(decimal value, DateTime currentTime, string gameType)
        {
            try
            {
                var hour = currentTime.Hour;
                var minute = currentTime.Minute;

                // Aplica valor ao horário de forma criativa
                var adjustedValue = value + (hour * 0.1m) + (minute * 0.01m);
                var digits = ExtractDigits(adjustedValue);
                var timeSum = digits.Sum() + hour + minute;

                // Calcula próxima entrada baseada no padrão temporal
                var minutesToAdd = (timeSum % 30) + 1; // Entre 1 e 30 minutos
                var nextEntry = currentTime.AddMinutes(minutesToAdd);

                var targetMultiplier = gameType == "crash"
                    ? Math.Max(1.5m, Math.Min(timeSum / 10.0m, 8.0m))
                    : 2.0m;

                var confidence = CalculateHourBasedConfidence(hour) +
                               (minute % 10 == 0 ? 15 : 0); // Boost para minutos redondos

                return new CreativeCalculationResult
                {
                    IsValid = true,
                    MethodUsed = "Cálculo Temporal",
                    OriginalValue = value,
                    CalculatedValue = timeSum,
                    TargetMultiplier = targetMultiplier,
                    NextEntryTime = nextEntry,
                    Confidence = Math.Min(confidence, 95),
                    Formula = $"{value} + {hour}h + {minute}m = {adjustedValue} → Σ = {timeSum}",
                    Reasoning = $"Valor ajustado por horário, entrada em {minutesToAdd} minutos",
                    GameType = gameType
                };
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult { IsValid = false, Error = ex.Message };
            }
        }

        /// <summary>
        /// 🎯 Multiplicação por padrão detectado
        /// </summary>
        private CreativeCalculationResult CalculatePatternMultiplication(decimal value, DateTime currentTime, string gameType)
        {
            try
            {
                // Detecta padrão baseado no valor
                var pattern = DetectNumericalPattern(value);
                var multiplier = pattern.PatternStrength;

                var calculatedValue = value * multiplier;
                var nextEntry = currentTime.AddMinutes((double)(multiplier * 2));

                var targetMultiplier = gameType == "crash"
                    ? Math.Max(2.0m, Math.Min(calculatedValue / 2, 6.0m))
                    : 2.0m;

                var confidence = pattern.Confidence + (multiplier >= 2 ? 20 : 0);

                return new CreativeCalculationResult
                {
                    IsValid = pattern.IsValid,
                    MethodUsed = "Multiplicação por Padrão",
                    OriginalValue = value,
                    CalculatedValue = calculatedValue,
                    TargetMultiplier = targetMultiplier,
                    NextEntryTime = nextEntry,
                    Confidence = Math.Min(confidence, 90),
                    Formula = $"{value} × {multiplier} = {calculatedValue}",
                    Reasoning = $"Padrão {pattern.PatternType} detectado, multiplicador {multiplier}",
                    GameType = gameType
                };
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult { IsValid = false, Error = ex.Message };
            }
        }

        /// <summary>
        /// 📐 Raiz quadrada criativa
        /// </summary>
        private CreativeCalculationResult CalculateCreativeSquareRoot(decimal value, DateTime currentTime, string gameType)
        {
            try
            {
                var sqrtValue = (decimal)Math.Sqrt((double)Math.Abs(value));
                var roundedSqrt = Math.Round(sqrtValue, 2);

                // Aplica criatividade na raiz
                var digits = ExtractDigits(roundedSqrt);
                var digitProduct = digits.Aggregate(1, (acc, digit) => acc * Math.Max(digit, 1));

                var minutesToAdd = (digitProduct % 15) + 1; // 1 a 15 minutos
                var nextEntry = currentTime.AddMinutes(minutesToAdd);

                var targetMultiplier = gameType == "crash"
                    ? Math.Max(1.5m, Math.Min(roundedSqrt + 1, 5.0m))
                    : 2.0m;

                var confidence = 60 + (roundedSqrt >= 1.5m && roundedSqrt <= 3.0m ? 25 : 0);

                return new CreativeCalculationResult
                {
                    IsValid = true,
                    MethodUsed = "Raiz Quadrada Criativa",
                    OriginalValue = value,
                    CalculatedValue = roundedSqrt,
                    TargetMultiplier = targetMultiplier,
                    NextEntryTime = nextEntry,
                    Confidence = confidence,
                    Formula = $"√{value} = {roundedSqrt} → Π dígitos = {digitProduct}",
                    Reasoning = $"Raiz quadrada com produto dos dígitos, entrada em {minutesToAdd}min",
                    GameType = gameType
                };
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult { IsValid = false, Error = ex.Message };
            }
        }

        /// <summary>
        /// 🔄 Divisão por dia da semana
        /// </summary>
        private CreativeCalculationResult CalculateWeekDayDivision(decimal value, DateTime currentTime, string gameType)
        {
            try
            {
                var dayOfWeek = (int)currentTime.DayOfWeek + 1; // 1-7
                var dividedValue = value / dayOfWeek;

                var adjustedValue = Math.Round(dividedValue * 10, 0) / 10; // Arredonda para 1 decimal
                var minutesToAdd = (int)(adjustedValue * dayOfWeek) % 20 + 1;

                var nextEntry = currentTime.AddMinutes(minutesToAdd);

                var targetMultiplier = gameType == "crash"
                    ? Math.Max(1.3m, Math.Min(adjustedValue + dayOfWeek * 0.3m, 7.0m))
                    : 2.0m;

                // Boost para certos dias da semana
                var dayBoost = dayOfWeek switch
                {
                    1 => 10, // Segunda - início da semana
                    3 => 15, // Quarta - meio da semana
                    5 => 20, // Sexta - fim da semana
                    _ => 0
                };

                var confidence = 55 + dayBoost;

                return new CreativeCalculationResult
                {
                    IsValid = true,
                    MethodUsed = "Divisão por Dia da Semana",
                    OriginalValue = value,
                    CalculatedValue = adjustedValue,
                    TargetMultiplier = targetMultiplier,
                    NextEntryTime = nextEntry,
                    Confidence = confidence,
                    Formula = $"{value} ÷ {dayOfWeek} = {dividedValue} → {adjustedValue}",
                    Reasoning = $"Divisão por {GetDayName(dayOfWeek)}, entrada em {minutesToAdd}min",
                    GameType = gameType
                };
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult { IsValid = false, Error = ex.Message };
            }
        }

        /// <summary>
        /// 🎨 Potenciação por sequência
        /// </summary>
        private CreativeCalculationResult CalculatePowerSequence(decimal value, DateTime currentTime, string gameType)
        {
            try
            {
                var baseValue = Math.Max(1.1m, Math.Min(value, 3.0m)); // Limita base
                var exponent = (currentTime.Second % 3) + 1; // Expoente entre 1 e 3

                var poweredValue = (decimal)Math.Pow((double)baseValue, exponent);
                var normalizedValue = Math.Min(poweredValue, 100); // Evita valores muito altos

                var minutesToAdd = ((int)normalizedValue % 25) + 1;
                var nextEntry = currentTime.AddMinutes(minutesToAdd);

                var targetMultiplier = gameType == "crash"
                    ? Math.Max(1.4m, Math.Min(normalizedValue / 5, 8.0m))
                    : 2.0m;

                var confidence = 65 + (exponent == 2 ? 15 : 0); // Boost para expoente 2

                return new CreativeCalculationResult
                {
                    IsValid = true,
                    MethodUsed = "Potenciação por Sequência",
                    OriginalValue = value,
                    CalculatedValue = normalizedValue,
                    TargetMultiplier = targetMultiplier,
                    NextEntryTime = nextEntry,
                    Confidence = confidence,
                    Formula = $"{baseValue}^{exponent} = {poweredValue} → {normalizedValue}",
                    Reasoning = $"Potenciação com expoente {exponent}, entrada em {minutesToAdd}min",
                    GameType = gameType
                };
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult { IsValid = false, Error = ex.Message };
            }
        }

        /// <summary>
        /// 🎲 Seletor aleatório ponderado
        /// </summary>
        private CreativeCalculationResult CalculateRandomWeighted(decimal value, DateTime currentTime, string gameType)
        {
            try
            {
                // Usa valor como seed para reprodutibilidade
                var seed = (int)(value * 1000) + currentTime.Minute;
                var rnd = new Random(seed);

                // Pesos baseados no valor original
                var weights = new decimal[]
                {
                    value > 5 ? 30 : 10,  // Alto
                    value > 2 ? 40 : 20,  // Médio
                    value <= 2 ? 30 : 70  // Baixo
                };

                var selectedIndex = GetWeightedRandomIndex(weights, rnd);
                var multipliers = new decimal[] { 4.0m, 2.5m, 1.8m };
                var minutes = new int[] { 10, 5, 2 };

                var targetMultiplier = gameType == "crash" ? multipliers[selectedIndex] : 2.0m;
                var minutesToAdd = minutes[selectedIndex];
                var nextEntry = currentTime.AddMinutes(minutesToAdd);

                var confidence = 50 + (selectedIndex * 10);

                return new CreativeCalculationResult
                {
                    IsValid = true,
                    MethodUsed = "Seletor Aleatório Ponderado",
                    OriginalValue = value,
                    CalculatedValue = multipliers[selectedIndex],
                    TargetMultiplier = targetMultiplier,
                    NextEntryTime = nextEntry,
                    Confidence = confidence,
                    Formula = $"Random({seed}) → Peso[{selectedIndex}] = {multipliers[selectedIndex]}",
                    Reasoning = $"Seleção ponderada baseada em {value}, categoria {GetRiskCategory(selectedIndex)}",
                    GameType = gameType
                };
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult { IsValid = false, Error = ex.Message };
            }
        }

        /// <summary>
        /// 🧮 Fórmula personalizada do usuário
        /// </summary>
        private async Task<CreativeCalculationResult> CalculateUserCustomFormula(decimal value, DateTime currentTime, string gameType)
        {
            try
            {
                // Por padrão, usa uma fórmula híbrida criativa
                var digits = ExtractDigits(value);
                var hour = currentTime.Hour;
                var minute = currentTime.Minute;

                // Fórmula: (Σ dígitos × hora) + minuto + valor
                var hybridValue = (digits.Sum() * hour * 0.1m) + minute + value;
                var normalizedValue = hybridValue % 50; // Normaliza para 0-50

                var minutesToAdd = ((int)normalizedValue % 15) + 1;
                var nextEntry = currentTime.AddMinutes(minutesToAdd);

                var targetMultiplier = gameType == "crash"
                    ? Math.Max(1.6m, Math.Min(normalizedValue / 10 + 1, 6.0m))
                    : 2.0m;

                var confidence = 70 + (normalizedValue >= 10 && normalizedValue <= 30 ? 20 : 0);

                return new CreativeCalculationResult
                {
                    IsValid = true,
                    MethodUsed = "Fórmula Híbrida Personalizada",
                    OriginalValue = value,
                    CalculatedValue = normalizedValue,
                    TargetMultiplier = targetMultiplier,
                    NextEntryTime = nextEntry,
                    Confidence = Math.Min(confidence, 95),
                    Formula = $"({digits.Sum()} × {hour} × 0.1) + {minute} + {value} = {hybridValue} → {normalizedValue}",
                    Reasoning = $"Fórmula híbrida combinando dígitos, tempo e valor original",
                    GameType = gameType
                };
            }
            catch (Exception ex)
            {
                return new CreativeCalculationResult { IsValid = false, Error = ex.Message };
            }
        }

        #endregion

        #region 🔧 HELPER METHODS

        /// <summary>
        /// 🔢 Extrai dígitos de um valor decimal
        /// </summary>
        private List<int> ExtractDigits(decimal value)
        {
            var valueStr = Math.Abs(value).ToString("F2").Replace(".", "").Replace(",", "");
            return valueStr.Where(char.IsDigit).Select(c => int.Parse(c.ToString())).ToList();
        }

        /// <summary>
        /// 📊 Calcula confiança baseada no tempo
        /// </summary>
        private decimal CalculateTimeBasedConfidence(int digitSum, DateTime currentTime)
        {
            var baseConfidence = 60m;

            // Boost para horários "redondos"
            if (currentTime.Minute % 15 == 0) baseConfidence += 15;
            if (currentTime.Second % 30 == 0) baseConfidence += 10;

            // Boost para somas "especiais"
            if (digitSum % 7 == 0) baseConfidence += 20; // Múltiplos de 7
            if (digitSum >= 10 && digitSum <= 20) baseConfidence += 15; // Faixa ótima

            return Math.Min(baseConfidence, 95);
        }

        /// <summary>
        /// ⏰ Calcula confiança baseada na hora
        /// </summary>
        private decimal CalculateHourBasedConfidence(int hour)
        {
            return hour switch
            {
                >= 9 and <= 11 => 80,  // Manhã ativa
                >= 14 and <= 16 => 85, // Tarde ativa
                >= 19 and <= 22 => 90, // Noite ativa
                >= 0 and <= 2 => 70,   // Madrugada
                _ => 60                 // Outros horários
            };
        }

        /// <summary>
        /// 🎯 Detecta padrão numérico
        /// </summary>
        private PatternDetectionResult DetectNumericalPattern(decimal value)
        {
            var digits = ExtractDigits(value);

            // Verifica sequência crescente
            if (IsIncreasingSequence(digits))
            {
                return new PatternDetectionResult
                {
                    IsValid = true,
                    PatternType = "Sequência Crescente",
                    PatternStrength = 2.5m,
                    Confidence = 80
                };
            }

            // Verifica números repetidos
            if (HasRepeatingDigits(digits))
            {
                return new PatternDetectionResult
                {
                    IsValid = true,
                    PatternType = "Dígitos Repetidos",
                    PatternStrength = 1.8m,
                    Confidence = 70
                };
            }

            // Padrão padrão
            return new PatternDetectionResult
            {
                IsValid = true,
                PatternType = "Padrão Básico",
                PatternStrength = 1.2m,
                Confidence = 50
            };
        }

        /// <summary>
        /// 📈 Verifica sequência crescente
        /// </summary>
        private bool IsIncreasingSequence(List<int> digits)
        {
            for (int i = 1; i < digits.Count; i++)
            {
                if (digits[i] <= digits[i - 1]) return false;
            }
            return digits.Count >= 3;
        }

        /// <summary>
        /// 🔁 Verifica dígitos repetidos
        /// </summary>
        private bool HasRepeatingDigits(List<int> digits)
        {
            return digits.GroupBy(d => d).Any(g => g.Count() >= 2);
        }

        /// <summary>
        /// 🎲 Seleção aleatória ponderada
        /// </summary>
        private int GetWeightedRandomIndex(decimal[] weights, Random rnd)
        {
            var totalWeight = weights.Sum();
            var randomValue = (decimal)rnd.NextDouble() * totalWeight;

            decimal currentWeight = 0;
            for (int i = 0; i < weights.Length; i++)
            {
                currentWeight += weights[i];
                if (randomValue <= currentWeight) return i;
            }

            return weights.Length - 1;
        }

        /// <summary>
        /// 📊 Retorna categoria de risco
        /// </summary>
        private string GetRiskCategory(int index)
        {
            return index switch
            {
                0 => "Alto Risco",
                1 => "Médio Risco",
                2 => "Baixo Risco",
                _ => "Indefinido"
            };
        }

        /// <summary>
        /// 📅 Retorna nome do dia
        /// </summary>
        private string GetDayName(int dayOfWeek)
        {
            return dayOfWeek switch
            {
                1 => "Segunda",
                2 => "Terça",
                3 => "Quarta",
                4 => "Quinta",
                5 => "Sexta",
                6 => "Sábado",
                7 => "Domingo",
                _ => "Indefinido"
            };
        }

        /// <summary>
        /// 🔧 Inicializa fórmulas criativas
        /// </summary>
        private List<CreativeFormula> InitializeCreativeFormulas()
        {
            return new List<CreativeFormula>
            {
                new CreativeFormula
                {
                    Name = "Soma de Dígitos",
                    Description = "Soma os dígitos do valor e aplica ao tempo",
                    Priority = 90,
                    IsActive = true
                },
                new CreativeFormula
                {
                    Name = "Multiplicação Temporal",
                    Description = "Multiplica valor por componentes de tempo",
                    Priority = 80,
                    IsActive = true
                },
                new CreativeFormula
                {
                    Name = "Raiz Criativa",
                    Description = "Calcula raiz e aplica produto dos dígitos",
                    Priority = 70,
                    IsActive = true
                },
                new CreativeFormula
                {
                    Name = "Potenciação Sequencial",
                    Description = "Eleva valor a potências baseadas em tempo",
                    Priority = 60,
                    IsActive = true
                }
            };
        }

        #endregion

        #region 📈 PUBLIC METHODS

        /// <summary>
        /// 🎯 Retorna fórmulas ativas
        /// </summary>
        public List<CreativeFormula> GetActiveFormulas()
        {
            return _activeFormulas.Where(f => f.IsActive).OrderByDescending(f => f.Priority).ToList();
        }

        /// <summary>
        /// ⚙️ Ativa/desativa fórmula
        /// </summary>
        public void ToggleFormula(string formulaName, bool isActive)
        {
            var formula = _activeFormulas.FirstOrDefault(f => f.Name == formulaName);
            if (formula != null)
            {
                formula.IsActive = isActive;
                Console.WriteLine($"🔧 Fórmula '{formulaName}' {(isActive ? "ativada" : "desativada")}");
            }
        }

        /// <summary>
        /// 🎲 Aplica múltiplas estratégias e retorna a melhor
        /// </summary>
        public async Task<List<CreativeCalculationResult>> ApplyAllStrategies(
            decimal value,
            DateTime currentTime,
            string gameType = "crash")
        {
            var results = new List<CreativeCalculationResult>();

            foreach (var formula in _activeFormulas.Where(f => f.IsActive))
            {
                CreativeCalculationResult result = formula.Name switch
                {
                    "Soma de Dígitos" => CalculateDigitSum(value, currentTime, gameType),
                    "Multiplicação Temporal" => CalculateTimeBasedEntry(value, currentTime, gameType),
                    "Raiz Criativa" => CalculateCreativeSquareRoot(value, currentTime, gameType),
                    "Potenciação Sequencial" => CalculatePowerSequence(value, currentTime, gameType),
                    _ => await CalculateUserCustomFormula(value, currentTime, gameType)
                };

                if (result.IsValid)
                {
                    results.Add(result);
                }
            }

            return results.OrderByDescending(r => r.Confidence).ToList();
        }

        #endregion
    }

    #region 📊 SUPPORTING MODELS

    /// <summary>
    /// 🎨 Resultado de cálculo criativo
    /// </summary>
    public class CreativeCalculationResult
    {
        public bool IsValid { get; set; }
        public string MethodUsed { get; set; } = string.Empty;
        public decimal OriginalValue { get; set; }
        public decimal CalculatedValue { get; set; }
        public decimal TargetMultiplier { get; set; }
        public DateTime NextEntryTime { get; set; }
        public decimal Confidence { get; set; }
        public string Formula { get; set; } = string.Empty;
        public string Reasoning { get; set; } = string.Empty;
        public string GameType { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;

        // 🎯 Propriedades calculadas
        public string ConfidenceLevel => Confidence switch
        {
            >= 90 => "🔥 Muito Alta",
            >= 80 => "✅ Alta",
            >= 70 => "🟢 Boa",
            >= 60 => "🟡 Média",
            >= 50 => "🟠 Baixa",
            _ => "❌ Muito Baixa"
        };

        public bool IsHighConfidence => Confidence >= 75;
        public bool IsRecommended => IsValid && Confidence >= 60;

        public string TimeUntilEntry
        {
            get
            {
                var timespan = NextEntryTime - DateTime.Now;
                if (timespan.TotalMinutes < 0) return "⏰ Entrada imediata";
                if (timespan.TotalHours >= 1) return $"⏰ Em {timespan.Hours}h {timespan.Minutes}m";
                return $"⏰ Em {timespan.Minutes}m {timespan.Seconds}s";
            }
        }

        public string DisplayText => IsValid
            ? $"🎨 {MethodUsed}: {TargetMultiplier:F1}x | {ConfidenceLevel} ({Confidence:F0}%) | {TimeUntilEntry}"
            : $"❌ {MethodUsed}: {Error}";

        public string DetailedInfo => IsValid
            ? $"📐 {Formula}\n💡 {Reasoning}\n🎯 Multiplicador: {TargetMultiplier:F2}x\n{TimeUntilEntry}"
            : $"❌ Erro: {Error}";

        public override string ToString() => DisplayText;
    }

    /// <summary>
    /// 🎯 Resultado de detecção de padrão
    /// </summary>
    public class PatternDetectionResult
    {
        public bool IsValid { get; set; }
        public string PatternType { get; set; } = string.Empty;
        public decimal PatternStrength { get; set; }
        public decimal Confidence { get; set; }

        public override string ToString() => IsValid
            ? $"🎯 {PatternType}: Força {PatternStrength:F1} | {Confidence:F0}%"
            : "❌ Nenhum padrão detectado";
    }

    /// <summary>
    /// 🧮 Fórmula criativa configurável
    /// </summary>
    public class CreativeFormula
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; } // 1-100
        public bool IsActive { get; set; }
        public DateTime LastUsed { get; set; }
        public int TimesUsed { get; set; }
        public decimal SuccessRate { get; set; }

        public string StatusText => IsActive
            ? $"✅ {Name} (Prioridade: {Priority}) | Taxa: {SuccessRate:F1}% | Usado: {TimesUsed}x"
            : $"⏸️ {Name} (Inativo)";

        public void RegisterUsage(bool success)
        {
            TimesUsed++;
            LastUsed = DateTime.Now;

            if (TimesUsed == 1)
            {
                SuccessRate = success ? 100 : 0;
            }
            else
            {
                var successCount = (SuccessRate / 100) * (TimesUsed - 1);
                if (success) successCount++;
                SuccessRate = (successCount / TimesUsed) * 100;
            }
        }

        public override string ToString() => StatusText;
    }

    #endregion
}