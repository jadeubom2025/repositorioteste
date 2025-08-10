using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StrixBotAI.Mathematics
{
    /// <summary>
    /// 🧮 Processador de fórmulas matemáticas avançadas do Strix Bot
    /// Aplica matemática real de faculdade para análise de apostas
    /// </summary>
    public class FormulaProcessor
    {
        /// <summary>
        /// 📐 Resolve equação de Bhaskara para encontrar pontos ótimos
        /// Usado para calcular multiplicadores ideais baseado em padrões
        /// </summary>
        public static BhaskaraResult SolveBhaskara(decimal a, decimal b, decimal c)
        {
            try
            {
                // Δ = b² - 4ac
                var delta = (b * b) - (4 * a * c);

                if (delta < 0)
                {
                    return new BhaskaraResult
                    {
                        HasRealRoots = false,
                        Delta = delta,
                        Interpretation = "Sem raízes reais - Padrão instável"
                    };
                }

                var sqrtDelta = (decimal)Math.Sqrt((double)delta);

                // x1 = (-b + √Δ) / 2a
                var x1 = (-b + sqrtDelta) / (2 * a);

                // x2 = (-b - √Δ) / 2a  
                var x2 = (-b - sqrtDelta) / (2 * a);

                return new BhaskaraResult
                {
                    HasRealRoots = true,
                    Delta = delta,
                    X1 = x1,
                    X2 = x2,
                    OptimalPoint = Math.Abs(x1) < Math.Abs(x2) ? x1 : x2,
                    Interpretation = InterpretBhaskaraForTrading(x1, x2, delta)
                };
            }
            catch (Exception ex)
            {
                return new BhaskaraResult
                {
                    HasRealRoots = false,
                    Error = ex.Message
                };
            }
        }

        /// <summary>
        /// 🎯 Interpreta resultado de Bhaskara para trading
        /// </summary>
        private static string InterpretBhaskaraForTrading(decimal x1, decimal x2, decimal delta)
        {
            var optimalPoint = Math.Abs(x1) < Math.Abs(x2) ? x1 : x2;

            if (optimalPoint >= 1.5m && optimalPoint <= 10.0m)
            {
                return $"✅ Ponto ótimo: {optimalPoint:F2}x - Delta estável ({delta:F2})";
            }
            else if (optimalPoint > 10.0m)
            {
                return $"🔥 Alta volatilidade: {optimalPoint:F2}x - Risco elevado";
            }
            else
            {
                return $"⚠️ Baixa expectativa: {optimalPoint:F2}x - Aguardar padrão melhor";
            }
        }

        /// <summary>
        /// 🔢 Calcula MMC (Mínimo Múltiplo Comum) para detectar ciclos
        /// Usado para encontrar padrões repetitivos em sequências
        /// </summary>
        public static long CalculateMMC(params int[] numbers)
        {
            if (numbers.Length == 0) return 0;
            if (numbers.Length == 1) return numbers[0];

            long mmc = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                mmc = (mmc * numbers[i]) / CalculateMDC((int)mmc, numbers[i]);
            }

            return Math.Abs(mmc);
        }

        /// <summary>
        /// 🔢 Calcula MDC (Máximo Divisor Comum) para simplificar padrões
        /// </summary>
        public static int CalculateMDC(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }

        /// <summary>
        /// 📊 Calcula probabilidade acumulada baseada em histórico
        /// P(X ≤ x) = eventos favoráveis / total de eventos
        /// </summary>
        public static decimal CalculateAccumulatedProbability<T>(
            List<T> history,
            Func<T, bool> condition,
            int lookbackPeriod = 100)
        {
            if (history.Count == 0) return 0;

            var recentHistory = history.Take(lookbackPeriod).ToList();
            var favorableEvents = recentHistory.Count(condition);

            return (decimal)favorableEvents / recentHistory.Count * 100;
        }

        /// <summary>
        /// 📈 Calcula média móvel exponencial para suavizar volatilidade
        /// EMA = (valor atual × multiplicador) + (EMA anterior × (1 - multiplicador))
        /// </summary>
        public static decimal CalculateEMA(List<decimal> values, int period)
        {
            if (values.Count == 0) return 0;
            if (values.Count < period) return values.Average();

            decimal multiplier = 2.0m / (period + 1);
            decimal ema = values.Take(period).Average(); // SMA inicial

            foreach (var value in values.Skip(period))
            {
                ema = (value * multiplier) + (ema * (1 - multiplier));
            }

            return ema;
        }

        /// <summary>
        /// 📐 Calcula regressão linear para detectar tendências
        /// y = ax + b
        /// </summary>
        public static LinearRegressionResult CalculateLinearRegression(List<decimal> values)
        {
            if (values.Count < 2)
                return new LinearRegressionResult { IsValid = false };

            int n = values.Count;
            var xValues = Enumerable.Range(1, n).Select(x => (decimal)x).ToList();

            // Cálculo de a (coeficiente angular)
            var sumX = xValues.Sum();
            var sumY = values.Sum();
            var sumXY = xValues.Zip(values, (x, y) => x * y).Sum();
            var sumX2 = xValues.Sum(x => x * x);

            var a = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
            var b = (sumY - a * sumX) / n;

            // Coeficiente de correlação (R²)
            var avgY = values.Average();
            var ssRes = values.Zip(xValues, (y, x) => Math.Pow((double)(y - (a * x + b)), 2)).Sum();
            var ssTot = values.Sum(y => Math.Pow((double)(y - avgY), 2));
            var r2 = 1 - (ssRes / ssTot);

            return new LinearRegressionResult
            {
                IsValid = true,
                Slope = a,
                Intercept = b,
                RSquared = (decimal)r2,
                Trend = a > 0.01m ? "📈 Ascendente" : a < -0.01m ? "📉 Descendente" : "➡️ Lateral",
                Prediction = a * (n + 1) + b // Próximo valor previsto
            };
        }

        /// <summary>
        /// 🎲 Calcula entropia para medir aleatoriedade
        /// H(X) = -Σ P(x) × log₂(P(x))
        /// </summary>
        public static decimal CalculateEntropy<T>(List<T> sequence) where T : IEquatable<T>
        {
            if (sequence.Count == 0) return 0;

            var frequencies = sequence
                .GroupBy(x => x)
                .ToDictionary(g => g.Key, g => (decimal)g.Count() / sequence.Count);

            decimal entropy = 0;
            foreach (var freq in frequencies.Values)
            {
                if (freq > 0)
                {
                    entropy -= freq * (decimal)Math.Log2((double)freq);
                }
            }

            return entropy;
        }

        /// <summary>
        /// 📊 Calcula desvio padrão para medir volatilidade
        /// σ = √(Σ(x - μ)² / N)
        /// </summary>
        public static decimal CalculateStandardDeviation(List<decimal> values)
        {
            if (values.Count == 0) return 0;

            var mean = values.Average();
            var sumOfSquares = values.Sum(x => Math.Pow((double)(x - mean), 2));
            var variance = sumOfSquares / values.Count;

            return (decimal)Math.Sqrt(variance);
        }

        /// <summary>
        /// 🎯 Calcula coeficiente de variação (risco/retorno)
        /// CV = (desvio padrão / média) × 100
        /// </summary>
        public static decimal CalculateCoefficientOfVariation(List<decimal> values)
        {
            if (values.Count == 0) return 0;

            var mean = values.Average();
            if (mean == 0) return 0;

            var stdDev = CalculateStandardDeviation(values);
            return (stdDev / Math.Abs(mean)) * 100;
        }

        /// <summary>
        /// 🔍 Detecta outliers usando método IQR
        /// Outlier = valor < Q1 - 1.5×IQR ou valor > Q3 + 1.5×IQR
        /// </summary>
        public static OutlierAnalysis DetectOutliers(List<decimal> values)
        {
            if (values.Count < 4)
                return new OutlierAnalysis { IsValid = false };

            var sorted = values.OrderBy(x => x).ToList();
            var q1Index = sorted.Count / 4;
            var q3Index = 3 * sorted.Count / 4;

            var q1 = sorted[q1Index];
            var q3 = sorted[q3Index];
            var iqr = q3 - q1;

            var lowerBound = q1 - 1.5m * iqr;
            var upperBound = q3 + 1.5m * iqr;

            var outliers = values.Where(x => x < lowerBound || x > upperBound).ToList();

            return new OutlierAnalysis
            {
                IsValid = true,
                Q1 = q1,
                Q3 = q3,
                IQR = iqr,
                LowerBound = lowerBound,
                UpperBound = upperBound,
                Outliers = outliers,
                OutlierCount = outliers.Count,
                OutlierPercentage = (decimal)outliers.Count / values.Count * 100
            };
        }

        /// <summary>
        /// 🧮 Aplica fórmula personalizada baseada em string
        /// Permite criar fórmulas dinâmicas para estratégias
        /// </summary>
        public static decimal ApplyCustomFormula(string formula, Dictionary<string, decimal> variables)
        {
            try
            {
                // Substitui variáveis na fórmula
                foreach (var variable in variables)
                {
                    formula = formula.Replace($"{{{variable.Key}}}", variable.Value.ToString());
                }

                // Aqui você pode usar uma biblioteca como NCalc ou criar um parser simples
                // Por simplicidade, implemento algumas fórmulas comuns:

                if (formula.Contains("sqrt"))
                {
                    var number = ExtractNumber(formula, "sqrt");
                    return (decimal)Math.Sqrt((double)number);
                }

                if (formula.Contains("pow"))
                {
                    var parts = formula.Split(',');
                    if (parts.Length == 2)
                    {
                        var baseNum = ExtractNumber(parts[0], "pow");
                        var exponent = decimal.Parse(parts[1].Trim().TrimEnd(')'));
                        return (decimal)Math.Pow((double)baseNum, (double)exponent);
                    }
                }

                // Operações básicas
                return EvaluateBasicFormula(formula);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na fórmula personalizada: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// 🔢 Extrai número de função matemática
        /// </summary>
        private static decimal ExtractNumber(string formula, string function)
        {
            var startIndex = formula.IndexOf($"{function}(") + function.Length + 1;
            var endIndex = formula.IndexOf(')', startIndex);
            var numberStr = formula.Substring(startIndex, endIndex - startIndex);
            return decimal.Parse(numberStr);
        }

        /// <summary>
        /// ➕ Avalia fórmula básica (+, -, *, /)
        /// </summary>
        private static decimal EvaluateBasicFormula(string formula)
        {
            // Implementação simplificada - em produção use uma biblioteca robusta
            formula = formula.Replace(" ", "");

            // Por simplicidade, assume formato "a+b", "a-b", "a*b", "a/b"
            if (formula.Contains("+"))
            {
                var parts = formula.Split('+');
                return decimal.Parse(parts[0]) + decimal.Parse(parts[1]);
            }

            if (formula.Contains("-") && !formula.StartsWith("-"))
            {
                var parts = formula.Split('-');
                return decimal.Parse(parts[0]) - decimal.Parse(parts[1]);
            }

            if (formula.Contains("*"))
            {
                var parts = formula.Split('*');
                return decimal.Parse(parts[0]) * decimal.Parse(parts[1]);
            }

            if (formula.Contains("/"))
            {
                var parts = formula.Split('/');
                return decimal.Parse(parts[0]) / decimal.Parse(parts[1]);
            }

            return decimal.Parse(formula);
        }
    }

    #region 📊 RESULT MODELS

    /// <summary>
    /// 📐 Resultado da equação de Bhaskara
    /// </summary>
    public class BhaskaraResult
    {
        public bool HasRealRoots { get; set; }
        public decimal Delta { get; set; }
        public decimal X1 { get; set; }
        public decimal X2 { get; set; }
        public decimal OptimalPoint { get; set; }
        public string Interpretation { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;

        public bool IsStablePattern => HasRealRoots && Delta >= 0 && OptimalPoint >= 1.2m && OptimalPoint <= 10.0m;
        public string RiskLevel => OptimalPoint switch
        {
            >= 5.0m => "🔴 Alto Risco",
            >= 2.5m => "🟡 Médio Risco",
            >= 1.5m => "🟢 Baixo Risco",
            _ => "⚪ Muito Baixo"
        };

        public override string ToString() => HasRealRoots
            ? $"📐 Bhaskara: {OptimalPoint:F2}x | {RiskLevel} | {Interpretation}"
            : $"📐 Bhaskara: ❌ {Error}";
    }

    /// <summary>
    /// 📈 Resultado da regressão linear
    /// </summary>
    public class LinearRegressionResult
    {
        public bool IsValid { get; set; }
        public decimal Slope { get; set; } // Coeficiente angular (a)
        public decimal Intercept { get; set; } // Coeficiente linear (b)
        public decimal RSquared { get; set; } // Coeficiente de determinação
        public string Trend { get; set; } = string.Empty;
        public decimal Prediction { get; set; } // Próximo valor previsto

        public string ConfidenceLevel => RSquared switch
        {
            >= 0.8m => "🔥 Muito Alta",
            >= 0.6m => "✅ Alta",
            >= 0.4m => "🟡 Média",
            >= 0.2m => "🟠 Baixa",
            _ => "❌ Muito Baixa"
        };

        public bool IsReliable => IsValid && RSquared >= 0.4m;

        public override string ToString() => IsValid
            ? $"📈 Regressão: {Trend} | R²={RSquared:F2} | Pred: {Prediction:F2} | {ConfidenceLevel}"
            : "📈 Regressão: ❌ Dados insuficientes";
    }

    /// <summary>
    /// 🔍 Análise de outliers
    /// </summary>
    public class OutlierAnalysis
    {
        public bool IsValid { get; set; }
        public decimal Q1 { get; set; } // Primeiro quartil
        public decimal Q3 { get; set; } // Terceiro quartil
        public decimal IQR { get; set; } // Intervalo interquartil
        public decimal LowerBound { get; set; } // Limite inferior
        public decimal UpperBound { get; set; } // Limite superior
        public List<decimal> Outliers { get; set; } = new();
        public int OutlierCount { get; set; }
        public decimal OutlierPercentage { get; set; }

        public string OutlierLevel => OutlierPercentage switch
        {
            >= 20 => "🔴 Muitos outliers - Padrão instável",
            >= 10 => "🟡 Alguns outliers - Cautela",
            >= 5 => "🟢 Poucos outliers - Padrão estável",
            _ => "✅ Sem outliers - Padrão muito estável"
        };

        public bool HasStablePattern => IsValid && OutlierPercentage <= 15;

        public override string ToString() => IsValid
            ? $"🔍 Outliers: {OutlierCount} ({OutlierPercentage:F1}%) | {OutlierLevel}"
            : "🔍 Outliers: ❌ Dados insuficientes";
    }

    #endregion
}