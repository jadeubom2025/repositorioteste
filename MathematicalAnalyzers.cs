using StrixBotAI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace StrixBotAI.AI
{
    /// <summary>
    /// 🔬 CLASSES DOS ANALISADORES MATEMÁTICOS
    /// Criar arquivo: StrixBotAI/AI/MathematicalAnalyzers.cs
    /// </summary>

    #region ⚛️ ANALISADOR QUÂNTICO

    /// <summary>
    /// ⚛️ Analisador de padrões quânticos
    /// </summary>
    public class QuantumPatternAnalyzer : IDisposable
    {
        private readonly int _qubits;
        private readonly Random _random;

        public QuantumPatternAnalyzer(int qubits = 8)
        {
            _qubits = qubits;
            _random = new Random();
        }

        public QuantumAnalysisResult AnalyzeQuantumPatterns(List<decimal> data)
        {
            try
            {
                if (data.Count < 10) return new QuantumAnalysisResult { QuantumAlgorithm = "Dados insuficientes" };

                // 🌊 Simula estado quântico baseado nos dados
                var quantumState = CreateQuantumState(data);
                var entanglement = CalculateEntanglement(quantumState);
                var eigenValues = CalculateEigenValues(data);
                var quantumEntropy = CalculateQuantumEntropy(quantumState);

                // 🚀 Verifica se há vantagem quântica
                var hasAdvantage = entanglement > 0.5m && quantumEntropy > 0.3m;

                return new QuantumAnalysisResult
                {
                    QuantumState = quantumState,
                    Entanglement = entanglement,
                    EigenValues = eigenValues,
                    QuantumEntropy = quantumEntropy,
                    HasQuantumAdvantage = hasAdvantage,
                    QubitsUsed = _qubits,
                    QuantumAlgorithm = "Quantum Pattern Search",
                    CircuitDepth = CalculateCircuitDepth(data.Count),
                    NoiseLevel = CalculateNoiseLevel(data)
                };
            }
            catch (Exception ex)
            {
                return new QuantumAnalysisResult
                {
                    QuantumAlgorithm = $"Erro: {ex.Message}",
                    QubitsUsed = _qubits
                };
            }
        }

        // Fix: Convert List<decimal> to List<double> for Complex and Math operations
        private List<Complex> CreateQuantumState(List<decimal> data)
        {
            var state = new List<Complex>();
            var stateSize = (int)Math.Pow(2, _qubits);
            var normalizedData = NormalizeData(data).Select(x => (double)x).ToList();
            for (int i = 0; i < stateSize; i++)
            {
                var index = i % normalizedData.Count;
                var amplitude = normalizedData[index];
                var phase = 2 * Math.PI * i / stateSize;
                state.Add(new Complex(
                    amplitude * Math.Cos(phase),
                    amplitude * Math.Sin(phase)
                ));
            }
            // Normalize quantum state
            var norm = Math.Sqrt(state.Sum(c => c.Real * c.Real + c.Imaginary * c.Imaginary));
            if (norm > 0)
            {
                for (int i = 0; i < state.Count; i++)
                {
                    state[i] = new Complex(state[i].Real / norm, state[i].Imaginary / norm);
                }
            }
            return state;
        }

        private decimal CalculateEntanglement(List<Complex> quantumState)
        {
            var probabilities = quantumState.Select(c => c.Magnitude * c.Magnitude).ToList();
            var entropy = -probabilities.Where(p => p > 0).Sum(p => p * Math.Log(p, 2));
            var maxEntropy = Math.Log(quantumState.Count, 2);
            return maxEntropy > 0 ? (decimal)(entropy / maxEntropy) : 0;
        }

        private List<decimal> CalculateEigenValues(List<decimal> data)
        {
            // Calcula autovalores simplificados da matriz de correlação
            var eigenValues = new List<decimal>();
            var n = Math.Min(data.Count, 10); // Limita para performance

            for (int i = 0; i < n; i++)
            {
                var sum = 0m;
                for (int j = 0; j < Math.Min(data.Count - i, 10); j++)
                {
                    sum += data[i + j] * data[j];
                }
                eigenValues.Add(sum / n);
            }

            return eigenValues.OrderByDescending(x => x).ToList();
        }

        private decimal CalculateQuantumEntropy(List<Complex> quantumState)
        {
            var probabilities = quantumState.Select(c => c.Magnitude * c.Magnitude).ToList();
            var entropy = -probabilities.Where(p => p > 0).Sum(p => p * Math.Log(p));
            return (decimal)entropy;
        }

        private decimal CalculateCircuitDepth(int dataSize)
        {
            // Profundidade do circuito baseada no tamanho dos dados
            return (decimal)Math.Log(dataSize, 2) + _qubits;
        }

        private decimal CalculateNoiseLevel(List<decimal> data)
        {
            // Estima nível de ruído baseado na variabilidade dos dados
            if (data.Count < 2) return 0;

            var mean = data.Average();
            var variance = data.Average(x => (x - mean) * (x - mean));
            return (decimal)Math.Sqrt((double)variance) / (Math.Abs(mean) + 1);
        }

        private List<decimal> NormalizeData(List<decimal> data)
        {
            if (data.Count == 0) return new List<decimal>();

            var min = data.Min();
            var max = data.Max();
            var range = max - min;

            if (range == 0) return data.Select(x => 0.5m).ToList();

            return data.Select(x => (x - min) / range).ToList();
        }

        public void Dispose() { /* No unmanaged resources, but required for interface */ }
    }

    #endregion

    #region 🌊 ANALISADOR FOURIER

    /// <summary>
    /// 🌊 Motor de análise de Fourier
    /// </summary>
    public class FourierAnalysisEngine : IDisposable
    {
        public FourierAnalysisResult AnalyzeFourierTransform(List<decimal> data)
        {
            try
            {
                if (data.Count < 4) return new FourierAnalysisResult();

                // 📊 Calcula FFT simplificada
                var complexData = data.Select(x => new Complex((double)x, 0)).ToList();
                var fftResult = ComputeFFT(complexData);

                // 📈 Calcula espectro de potência
                var powerSpectrum = fftResult.Select(c => c.Magnitude * c.Magnitude).ToList();
                var powerSpectrumDecimal = powerSpectrum.Select(x => (decimal)x).ToList();

                // 🎯 Encontra frequências dominantes
                var dominantFreqs = FindDominantFrequencies(powerSpectrumDecimal);

                // 🔍 Detecta padrões periódicos
                var (hasPeriodic, periodLength) = DetectPeriodicPattern(powerSpectrumDecimal);

                // 📊 Calcula entropia espectral
                var spectralEntropy = CalculateSpectralEntropy(powerSpectrumDecimal);

                return new FourierAnalysisResult
                {
                    FrequencyDomain = fftResult,
                    PowerSpectrum = powerSpectrumDecimal,
                    DominantFrequencies = dominantFreqs,
                    FundamentalFrequency = dominantFreqs.FirstOrDefault(),
                    SpectralEntropy = spectralEntropy,
                    HasPeriodicPattern = hasPeriodic,
                    PeriodLength = periodLength,
                    NoiseLevel = CalculateNoiseLevel(powerSpectrumDecimal)
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise Fourier: {ex.Message}");
                return new FourierAnalysisResult();
            }
        }

        private List<Complex> ComputeFFT(List<Complex> data)
        {
            // FFT simplificada usando algoritmo Cooley-Tukey
            var n = data.Count;
            if (n <= 1) return data;

            // Garante que n é potência de 2
            var powerOfTwo = (int)Math.Pow(2, Math.Ceiling(Math.Log(n, 2)));
            while (data.Count < powerOfTwo)
                data.Add(new Complex(0, 0));

            return FFTRecursive(data);
        }

        private List<Complex> FFTRecursive(List<Complex> data)
        {
            var n = data.Count;
            if (n <= 1) return data;

            // Divide
            var even = new List<Complex>();
            var odd = new List<Complex>();

            for (int i = 0; i < n; i++)
            {
                if (i % 2 == 0) even.Add(data[i]);
                else odd.Add(data[i]);
            }

            // Conquista
            var evenFFT = FFTRecursive(even);
            var oddFFT = FFTRecursive(odd);

            // Combina
            var result = new List<Complex>(new Complex[n]);
            for (int k = 0; k < n / 2; k++)
            {
                var angle = -2 * Math.PI * k / n;
                var twiddle = new Complex(Math.Cos(angle), Math.Sin(angle));
                var t = twiddle * oddFFT[k];

                result[k] = evenFFT[k] + t;
                result[k + n / 2] = evenFFT[k] - t;
            }

            return result;
        }

        private List<decimal> FindDominantFrequencies(List<decimal> powerSpectrum)
        {
            var frequencies = new List<decimal>();
            var threshold = powerSpectrum.Max() * 0.1m; // 10% do pico máximo

            for (int i = 1; i < powerSpectrum.Count / 2; i++) // Só frequências positivas
            {
                if (powerSpectrum[i] > threshold)
                {
                    frequencies.Add((decimal)i / powerSpectrum.Count);
                }
            }

            return frequencies.OrderByDescending(f => powerSpectrum[(int)(f * powerSpectrum.Count)]).Take(5).ToList();
        }

        private (bool hasPeriodic, int periodLength) DetectPeriodicPattern(List<decimal> powerSpectrum)
        {
            var maxPower = powerSpectrum.Max();
            var maxIndex = powerSpectrum.IndexOf(maxPower);

            // Se o pico principal não está em DC (índice 0) e é significativo
            if (maxIndex > 0 && maxPower > powerSpectrum.Average() * 3)
            {
                var periodLength = powerSpectrum.Count / maxIndex;
                return (true, periodLength);
            }

            return (false, 0);
        }

        private decimal CalculateSpectralEntropy(List<decimal> powerSpectrum)
        {
            var totalPower = powerSpectrum.Sum();
            if (totalPower == 0) return 0;

            var normalizedSpectrum = powerSpectrum.Select(p => p / totalPower).ToList();
            var entropy = -normalizedSpectrum.Where(p => p > 0).Sum(p => (double)p * Math.Log((double)p, 2));
            return (decimal)entropy;
        }

        private decimal CalculateNoiseLevel(List<decimal> powerSpectrum)
        {
            // Estima ruído como a mediana do espectro
            var sortedSpectrum = powerSpectrum.OrderBy(x => x).ToList();
            var medianIndex = sortedSpectrum.Count / 2;
            // Fix: Use double for median calculation
            return (decimal)sortedSpectrum[medianIndex];
        }

        public void Dispose() { /* No unmanaged resources, but required for interface */ }
    }

    #endregion

    #region 〰️ ANALISADOR WAVELET

    /// <summary>
    /// 〰️ Motor de transformada Wavelet
    /// </summary>
    public class WaveletTransformEngine : IDisposable
    {
        private readonly string _waveletType;

        public WaveletTransformEngine(string waveletType = "db4")
        {
            _waveletType = waveletType;
        }

        public WaveletAnalysisResult AnalyzeWaveletTransform(List<decimal> data)
        {
            try
            {
                if (data.Count < 4) return new WaveletAnalysisResult();

                var maxLevels = (int)Math.Floor(Math.Log(data.Count, 2));
                var levels = Math.Min(maxLevels, 6); // Máximo 6 níveis

                var (coefficients, trend, details) = ComputeWaveletTransform(data, levels);
                var energyDist = CalculateEnergyDistribution(coefficients);
                var significantScales = FindSignificantScales(details);

                return new WaveletAnalysisResult
                {
                    WaveletCoefficients = coefficients,
                    TrendComponent = trend,
                    DetailComponents = details,
                    EnergyDistribution = energyDist,
                    WaveletType = _waveletType,
                    DecompositionLevels = levels,
                    HasMultiScalePattern = significantScales.Count > 1,
                    SignificantScales = significantScales
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise Wavelet: {ex.Message}");
                return new WaveletAnalysisResult { WaveletType = _waveletType };
            }
        }

        private (List<List<decimal>> coefficients, List<decimal> trend, List<List<decimal>> details)
            ComputeWaveletTransform(List<decimal> data, int levels)
        {
            var coefficients = new List<List<decimal>>();
            var details = new List<List<decimal>>();
            var currentSignal = new List<decimal>(data);

            // Coeficientes da wavelet Daubechies-4 simplificados
            var h = new decimal[] { 0.4829629131m, 0.8365163037m, 0.2241438680m, -0.1294095226m };
            var g = new decimal[] { -0.1294095226m, -0.2241438680m, 0.8365163037m, -0.4829629131m };

            for (int level = 0; level < levels; level++)
            {
                var (approx, detail) = WaveletDecomposition(currentSignal, h, g);

                coefficients.Add(new List<decimal>(approx));
                details.Add(detail);

                currentSignal = approx;

                if (currentSignal.Count < 4) break; // Para se muito pequeno
            }

            return (coefficients, currentSignal, details);
        }

        private (List<decimal> approximation, List<decimal> detail)
            WaveletDecomposition(List<decimal> signal, decimal[] h, decimal[] g)
        {
            var n = signal.Count;
            var approx = new List<decimal>();
            var detail = new List<decimal>();

            // Convolução e downsampling
            for (int i = 0; i < n; i += 2)
            {
                decimal approxSum = 0, detailSum = 0;

                for (int j = 0; j < h.Length; j++)
                {
                    var index = (i + j) % n; // Extensão circular
                    approxSum += signal[index] * h[j];
                    detailSum += signal[index] * g[j];
                }

                approx.Add(approxSum);
                detail.Add(detailSum);
            }

            return (approx, detail);
        }

        private List<decimal> CalculateEnergyDistribution(List<List<decimal>> coefficients)
        {
            var energies = new List<decimal>();

            foreach (var level in coefficients)
            {
                var energy = level.Sum(c => c * c);
                energies.Add(energy);
            }

            var totalEnergy = energies.Sum();
            return totalEnergy > 0 ? energies.Select(e => e / totalEnergy).ToList() : energies;
        }

        private List<int> FindSignificantScales(List<List<decimal>> details)
        {
            var significantScales = new List<int>();

            for (int i = 0; i < details.Count; i++)
            {
                var energy = details[i].Sum(d => d * d);
                var threshold = details.SelectMany(d => d).Average(d => d * d);

                if (energy > threshold)
                {
                    significantScales.Add(i + 1);
                }
            }

            return significantScales;
        }

        public void Dispose() { /* No unmanaged resources, but required for interface */ }
    }

    #endregion

    #region 🧠 SIMULADOR DE REDE NEURAL

    /// <summary>
    /// 🧠 Simulador de rede neural
    /// </summary>
    public class NeuralNetworkSimulator : IDisposable
    {
        private readonly int[] _architecture;
        private readonly Random _random;
        private List<decimal[][]> _weights;
        private List<decimal[]> _biases;

        public NeuralNetworkSimulator(int[] architecture = null)
        {
            _architecture = architecture ?? new int[] { 10, 20, 15, 1 };
            _random = new Random(42);
            InitializeNetwork();
        }

        public NeuralNetworkResult TrainAndPredict(List<decimal> data)
        {
            try
            {
                if (data.Count < _architecture[0])
                    return new NeuralNetworkResult { NetworkArchitecture = "Dados insuficientes" };

                // Prepara dados de treinamento
                var (inputs, targets) = PrepareTrainingData(data);

                // Treina a rede
                var (trainingAcc, validationAcc, lossHistory, converged) = TrainNetwork(inputs, targets);

                // Faz predições
                var predictions = MakePredictions(inputs.TakeLast(5).ToList());
                var probabilities = predictions.Select(p => Sigmoid(p)).ToList();

                return new NeuralNetworkResult
                {
                    Predictions = predictions,
                    Probabilities = probabilities,
                    Confidence = CalculateConfidence(probabilities),
                    NetworkArchitecture = string.Join("-", _architecture),
                    Epochs = lossHistory.Count,
                    TrainingAccuracy = trainingAcc,
                    ValidationAccuracy = validationAcc,
                    Loss = lossHistory.LastOrDefault(),
                    LossHistory = lossHistory,
                    HasConverged = converged
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na rede neural: {ex.Message}");
                return new NeuralNetworkResult { NetworkArchitecture = $"Erro: {ex.Message}" };
            }
        }

        private void InitializeNetwork()
        {
            _weights = new List<decimal[][]>();
            _biases = new List<decimal[]>();

            for (int i = 0; i < _architecture.Length - 1; i++)
            {
                var layerWeights = new decimal[_architecture[i]][];
                for (int j = 0; j < _architecture[i]; j++)
                {
                    layerWeights[j] = new decimal[_architecture[i + 1]];
                    for (int k = 0; k < _architecture[i + 1]; k++)
                    {
                        // Inicialização Xavier
                        var limit = (decimal)Math.Sqrt(6.0 / (_architecture[i] + _architecture[i + 1]));
                        layerWeights[j][k] = ((decimal)_random.NextDouble() * 2 - 1) * limit;
                    }
                }
                _weights.Add(layerWeights);

                var layerBiases = new decimal[_architecture[i + 1]];
                for (int j = 0; j < _architecture[i + 1]; j++)
                {
                    layerBiases[j] = ((decimal)_random.NextDouble() * 2 - 1) * 0.1m;
                }
                _biases.Add(layerBiases);
            }
        }

        private (List<decimal[]> inputs, List<decimal> targets) PrepareTrainingData(List<decimal> data)
        {
            var inputs = new List<decimal[]>();
            var targets = new List<decimal>();
            var windowSize = _architecture[0];

            for (int i = 0; i < data.Count - windowSize; i++)
            {
                var input = data.Skip(i).Take(windowSize).ToArray();
                var target = data[i + windowSize];

                inputs.Add(input);
                targets.Add(target);
            }

            return (inputs, targets);
        }

        private (decimal trainingAcc, decimal validationAcc, List<decimal> lossHistory, bool converged)
            TrainNetwork(List<decimal[]> inputs, List<decimal> targets)
        {
            var lossHistory = new List<decimal>();
            var learningRate = 0.01m;
            var epochs = 100;
            var tolerance = 1e-6m;
            var patience = 10;
            var bestLoss = decimal.MaxValue;
            var patienceCounter = 0;

            // Divide dados em treino e validação
            var trainSize = (int)(inputs.Count * 0.8);
            var trainInputs = inputs.Take(trainSize).ToList();
            var trainTargets = targets.Take(trainSize).ToList();
            var valInputs = inputs.Skip(trainSize).ToList();
            var valTargets = targets.Skip(trainSize).ToList();

            for (int epoch = 0; epoch < epochs; epoch++)
            {
                decimal totalLoss = 0;

                // Forward e backward pass para cada amostra de treino
                for (int i = 0; i < trainInputs.Count; i++)
                {
                    var prediction = ForwardPass(trainInputs[i]);
                    var loss = (prediction - trainTargets[i]) * (prediction - trainTargets[i]) / 2;
                    totalLoss += loss;

                    BackwardPass(trainInputs[i], trainTargets[i], prediction, learningRate);
                }

                var avgLoss = totalLoss / trainInputs.Count;
                lossHistory.Add(avgLoss);

                // Early stopping
                if (avgLoss < bestLoss - tolerance)
                {
                    bestLoss = avgLoss;
                    patienceCounter = 0;
                }
                else
                {
                    patienceCounter++;
                    if (patienceCounter >= patience) break;
                }
            }

            // Calcula accuracy
            var trainAcc = CalculateAccuracy(trainInputs, trainTargets);
            var valAcc = CalculateAccuracy(valInputs, valTargets);
            var converged = patienceCounter < patience;

            return (trainAcc, valAcc, lossHistory, converged);
        }

        private decimal ForwardPass(decimal[] input)
        {
            var activation = input.ToArray();

            for (int layer = 0; layer < _weights.Count; layer++)
            {
                var nextActivation = new decimal[_architecture[layer + 1]];

                for (int j = 0; j < _architecture[layer + 1]; j++)
                {
                    decimal sum = _biases[layer][j];
                    for (int i = 0; i < _architecture[layer]; i++)
                    {
                        sum += activation[i] * _weights[layer][i][j];
                    }

                    // Aplica função de ativação (ReLU para camadas ocultas, linear para saída)
                    nextActivation[j] = layer < _weights.Count - 1 ? Math.Max(0, sum) : sum;
                }

                activation = nextActivation;
            }

            return activation[0]; // Assumindo saída única
        }

        private void BackwardPass(decimal[] input, decimal target, decimal prediction, decimal learningRate)
        {
            // Backpropagation simplificada
            var error = prediction - target;

            // Atualiza pesos da última camada
            var lastLayerIndex = _weights.Count - 1;
            var prevActivation = ComputeLayerActivation(input, lastLayerIndex);

            for (int i = 0; i < _architecture[lastLayerIndex]; i++)
            {
                _weights[lastLayerIndex][i][0] -= learningRate * error * prevActivation[i];
            }
            _biases[lastLayerIndex][0] -= learningRate * error;
        }

        private decimal[] ComputeLayerActivation(decimal[] input, int layerIndex)
        {
            var activation = input.ToArray();

            for (int layer = 0; layer < layerIndex; layer++)
            {
                var nextActivation = new decimal[_architecture[layer + 1]];

                for (int j = 0; j < _architecture[layer + 1]; j++)
                {
                    decimal sum = _biases[layer][j];
                    for (int i = 0; i < _architecture[layer]; i++)
                    {
                        sum += activation[i] * _weights[layer][i][j];
                    }
                    nextActivation[j] = Math.Max(0, sum); // ReLU
                }

                activation = nextActivation;
            }

            return activation;
        }

        private List<decimal> MakePredictions(List<decimal[]> inputs)
        {
            return inputs.Select(input => ForwardPass(input)).ToList();
        }

        private decimal CalculateAccuracy(List<decimal[]> inputs, List<decimal> targets)
        {
            if (inputs.Count == 0) return 0;

            int correct = 0;
            for (int i = 0; i < inputs.Count; i++)
            {
                var prediction = ForwardPass(inputs[i]);
                var error = Math.Abs(prediction - targets[i]);
                if (error < 0.1m) correct++; // Considera correto se erro < 10%
            }

            return (decimal)correct / inputs.Count * 100;
        }

        private decimal CalculateConfidence(List<decimal> probabilities)
        {
            return probabilities.Count > 0 ? probabilities.Average() * 100 : 0;
        }

        private decimal Sigmoid(decimal x)
        {
            return 1 / (1 + (decimal)Math.Exp(-(double)x));
        }

        public void Dispose() { /* No unmanaged resources, but required for interface */ }
    }

    #endregion

    #region 🧬 OTIMIZADOR GENÉTICO

    /// <summary>
    /// 🧬 Otimizador usando algoritmo genético
    /// </summary>
    public class GeneticAlgorithmOptimizer : IDisposable
    {
        private readonly int _populationSize;
        private readonly decimal _mutationRate;
        private readonly decimal _crossoverRate;
        private readonly Random _random;

        public GeneticAlgorithmOptimizer(int populationSize = 50, decimal mutationRate = 0.1m, decimal crossoverRate = 0.8m)
        {
            _populationSize = populationSize;
            _mutationRate = mutationRate;
            _crossoverRate = crossoverRate;
            _random = new Random(42);
        }

        public GeneticOptimizationResult OptimizeParameters(List<decimal> data, int generations = 100)
        {
            try
            {
                if (data.Count < 10) return new GeneticOptimizationResult();

                var startTime = DateTime.Now;
                var chromosomeLength = 10; // Parâmetros a otimizar

                // Inicializa população
                var population = InitializePopulation(chromosomeLength);
                var fitnessHistory = new List<decimal>();
                decimal bestFitness = decimal.MinValue;
                List<decimal> bestChromosome = null;
                int stagnationCounter = 0;
                bool hasConverged = false;

                for (int generation = 0; generation < generations; generation++)
                {
                    // Avalia fitness
                    var fitnessScores = population.Select(chromosome => EvaluateFitness(chromosome, data)).ToList();

                    // Encontra melhor
                    var currentBestIndex = fitnessScores.IndexOf(fitnessScores.Max());
                    var currentBestFitness = fitnessScores[currentBestIndex];

                    if (currentBestFitness > bestFitness)
                    {
                        bestFitness = currentBestFitness;
                        bestChromosome = new List<decimal>(population[currentBestIndex]);
                        stagnationCounter = 0;
                    }
                    else
                    {
                        stagnationCounter++;
                    }

                    fitnessHistory.Add(bestFitness);

                    // Critério de convergência
                    if (stagnationCounter >= 20 || bestFitness > 0.95m)
                    {
                        hasConverged = true;
                        break;
                    }

                    // Nova geração
                    population = CreateNewGeneration(population, fitnessScores);
                }

                return new GeneticOptimizationResult
                {
                    BestChromosome = bestChromosome ?? new List<decimal>(),
                    BestFitness = bestFitness,
                    Generations = fitnessHistory.Count,
                    PopulationSize = _populationSize,
                    MutationRate = _mutationRate,
                    CrossoverRate = _crossoverRate,
                    FitnessHistory = fitnessHistory,
                    HasConverged = hasConverged,
                    OptimizationTime = DateTime.Now - startTime
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na otimização genética: {ex.Message}");
                return new GeneticOptimizationResult();
            }
        }

        private List<List<decimal>> InitializePopulation(int chromosomeLength)
        {
            var population = new List<List<decimal>>();

            for (int i = 0; i < _populationSize; i++)
            {
                var chromosome = new List<decimal>();
                for (int j = 0; j < chromosomeLength; j++)
                {
                    chromosome.Add((decimal)_random.NextDouble());
                }
                population.Add(chromosome);
            }

            return population;
        }

        private decimal EvaluateFitness(List<decimal> chromosome, List<decimal> data)
        {
            // Fitness baseado na capacidade de predizer padrões nos dados
            var predictions = new List<decimal>();
            var windowSize = Math.Min(chromosome.Count, data.Count / 2);

            for (int i = windowSize; i < data.Count; i++)
            {
                decimal prediction = 0;
                for (int j = 0; j < windowSize; j++)
                {
                    prediction += data[i - j - 1] * chromosome[j];
                }
                predictions.Add(prediction);
            }

            // Calcula correlação com dados reais
            var targets = data.Skip(windowSize).ToList();
            var correlation = CalculateCorrelation(predictions, targets);

            return Math.Max(0, correlation); // Fitness não pode ser negativo
        }

        private decimal CalculateCorrelation(List<decimal> x, List<decimal> y)
        {
            if (x.Count != y.Count || x.Count == 0) return 0;

            var meanX = x.Average();
            var meanY = y.Average();

            var numerator = x.Zip(y, (xi, yi) => (xi - meanX) * (yi - meanY)).Sum();
            var denomX = (decimal)Math.Sqrt((double)x.Sum(xi => (xi - meanX) * (xi - meanX)));
            var denomY = (decimal)Math.Sqrt((double)y.Sum(yi => (yi - meanY) * (yi - meanY)));

            // Fix: Convert decimal to double for Math.Log in correlation dimension
            return denomX * denomY > 0 ? numerator / (denomX * denomY) : 0;
        }

        private List<List<decimal>> CreateNewGeneration(List<List<decimal>> population, List<decimal> fitnessScores)
        {
            var newPopulation = new List<List<decimal>>();

            // Elitismo - mantém os melhores
            var eliteCount = _populationSize / 10;
            var eliteIndices = fitnessScores
                .Select((fitness, index) => new { Fitness = fitness, Index = index })
                .OrderByDescending(x => x.Fitness)
                .Take(eliteCount)
                .Select(x => x.Index)
                .ToList();

            foreach (var index in eliteIndices)
            {
                newPopulation.Add(new List<decimal>(population[index]));
            }

            // Gera resto da população
            while (newPopulation.Count < _populationSize)
            {
                var parent1 = TournamentSelection(population, fitnessScores);
                var parent2 = TournamentSelection(population, fitnessScores);

                var (child1, child2) = Crossover(parent1, parent2);

                Mutate(child1);
                Mutate(child2);

                newPopulation.Add(child1);
                if (newPopulation.Count < _populationSize)
                    newPopulation.Add(child2);
            }

            return newPopulation;
        }

        private List<decimal> TournamentSelection(List<List<decimal>> population, List<decimal> fitnessScores)
        {
            var tournamentSize = 3;
            var bestIndex = _random.Next(population.Count);
            var bestFitness = fitnessScores[bestIndex];

            for (int i = 1; i < tournamentSize; i++)
            {
                var index = _random.Next(population.Count);
                if (fitnessScores[index] > bestFitness)
                {
                    bestIndex = index;
                    bestFitness = fitnessScores[index];
                }
            }

            return new List<decimal>(population[bestIndex]);
        }

        private (List<decimal> child1, List<decimal> child2) Crossover(List<decimal> parent1, List<decimal> parent2)
        {
            var child1 = new List<decimal>(parent1);
            var child2 = new List<decimal>(parent2);

            if ((decimal)_random.NextDouble() < _crossoverRate)
            {
                var crossoverPoint = _random.Next(1, parent1.Count);

                for (int i = crossoverPoint; i < parent1.Count; i++)
                {
                    child1[i] = parent2[i];
                    child2[i] = parent1[i];
                }
            }

            return (child1, child2);
        }

        private void Mutate(List<decimal> chromosome)
        {
            for (int i = 0; i < chromosome.Count; i++)
            {
                if ((decimal)_random.NextDouble() < _mutationRate)
                {
                    chromosome[i] = (decimal)_random.NextDouble();
                }
            }
        }

        public void Dispose() { /* No unmanaged resources, but required for interface */ }
    }

    #endregion

    #region 🌀 ANALISADOR DE CAOS

    /// <summary>
    /// 🌀 Analisador de Teoria do Caos
    /// </summary>
    public class ChaosTheoryAnalyzer : IDisposable
    {
        public ChaosAnalysisResult AnalyzeChaos(List<decimal> data)
        {
            try
            {
                if (data.Count < 50) return new ChaosAnalysisResult();

                // Calcula expoente de Lyapunov
                var lyapunovExponent = CalculateLyapunovExponent(data);

                // Calcula dimensão fractal
                var fractalDimension = CalculateFractalDimension(data);

                // Calcula expoente de Hurst
                var hurstExponent = CalculateHurstExponent(data);

                // Determina se é caótico
                var isChaotic = lyapunovExponent > 0;

                // Calcula horizonte de predição
                var predictionHorizon = lyapunovExponent > 0 ? 1 / lyapunovExponent : decimal.MaxValue;

                // Reconstroi atrator
                var attractorPoints = ReconstructAttractor(data);

                // Calcula taxa de recorrência
                var recurrenceRate = CalculateRecurrenceRate(data);

                return new ChaosAnalysisResult
                {
                    LyapunovExponent = lyapunovExponent,
                    FractalDimension = fractalDimension,
                    HurstExponent = hurstExponent,
                    IsChaotic = isChaotic,
                    PredictabilityHorizon = Math.Min(predictionHorizon, 1000),
                    AttractorPoints = attractorPoints,
                    RecurrenceRate = recurrenceRate,
                    EmbeddingDimension = CalculateOptimalEmbeddingDimension(data)
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise de caos: {ex.Message}");
                return new ChaosAnalysisResult();
            }
        }

        private decimal CalculateLyapunovExponent(List<decimal> data)
        {
            // Algoritmo simplificado para calcular expoente de Lyapunov
            var n = data.Count;
            var sumLog = 0m;
            var count = 0;

            for (int i = 1; i < n - 1; i++)
            {
                var derivative = Math.Abs(data[i + 1] - data[i]);
                // Fix: Convert decimal to double for Math.Log
                sumLog += (decimal)Math.Log((double)derivative);
                count++;
            }

            return count > 0 ? sumLog / count : 0;
        }

        private decimal CalculateFractalDimension(List<decimal> data)
        {
            // Dimensão de correlação usando algoritmo Grassberger-Procaccia
            var embedDim = 3;
            var embedded = EmbedTimeSeries(data, embedDim, 1);

            var distances = new List<decimal>();
            for (int i = 0; i < embedded.Count; i++)
            {
                for (int j = i + 1; j < embedded.Count; j++)
                {
                    var distance = EuclideanDistance(embedded[i], embedded[j]);
                    distances.Add(distance);
                }
            }

            distances.Sort();

            // Calcula dimensão de correlação
            var correlationDim = 0m;
            var rValues = new[] { 0.1m, 0.2m, 0.3m, 0.4m, 0.5m };

            for (int k = 1; k < rValues.Length; k++)
            {
                var r1 = rValues[k - 1];
                var r2 = rValues[k];

                var c1 = distances.Count(d => d <= r1) / (decimal)distances.Count;
                var c2 = distances.Count(d => d <= r2) / (decimal)distances.Count;

                if (c1 > 0 && c2 > 0 && r1 > 0 && r2 > 0)
                {
                    // Fix: Convert decimal to double for Math.Log in correlation dimension
                    correlationDim += (decimal)((Math.Log((double)c2) - Math.Log((double)c1)) /
                                               (Math.Log((double)r2) - Math.Log((double)r1)));
                }
            }

            return correlationDim / (rValues.Length - 1);
        }

        private decimal CalculateHurstExponent(List<decimal> data)
        {
            // R/S analysis para calcular expoente de Hurst
            var n = data.Count;
            var mean = data.Average();

            // Calcula desvios acumulados
            var cumDeviations = new List<decimal>();
            decimal cumSum = 0;

            foreach (var value in data)
            {
                cumSum += value - mean;
                cumDeviations.Add(cumSum);
            }

            // Calcula range
            var range = cumDeviations.Max() - cumDeviations.Min();

            // Calcula desvio padrão
            var variance = data.Average(x => (x - mean) * (x - mean));
            // Fix: Convert decimal to double for Math.Sqrt
            var stdDev = (decimal)Math.Sqrt((double)variance);

            // R/S ratio
            var rs = stdDev > 0 ? range / stdDev : 0;

            // Hurst exponent
            return rs > 0 ? (decimal)(Math.Log((double)rs) / Math.Log(n)) : 0.5m;
        }

        private List<List<decimal>> EmbedTimeSeries(List<decimal> data, int dimension, int delay)
        {
            var embedded = new List<List<decimal>>();

            for (int i = 0; i <= data.Count - dimension * delay; i++)
            {
                var vector = new List<decimal>();
                for (int j = 0; j < dimension; j++)
                {
                    vector.Add(data[i + j * delay]);
                }
                embedded.Add(vector);
            }

            return embedded;
        }

        private decimal EuclideanDistance(List<decimal> point1, List<decimal> point2)
        {
            decimal sum = 0;
            for (int i = 0; i < Math.Min(point1.Count, point2.Count); i++)
            {
                var diff = point1[i] - point2[i];
                sum += diff * diff;
            }
            // Fix: Convert decimal to double for Math.Sqrt in EuclideanDistance
            return (decimal)Math.Sqrt((double)sum);
        }

        private List<decimal> ReconstructAttractor(List<decimal> data)
        {
            // Simplificação: retorna pontos representativos do atrator
            var attractorPoints = new List<decimal>();
            var step = Math.Max(1, data.Count / 100); // Máximo 100 pontos

            for (int i = 0; i < data.Count; i += step)
            {
                attractorPoints.Add(data[i]);
            }

            return attractorPoints;
        }

        private decimal CalculateRecurrenceRate(List<decimal> data)
        {
            // Taxa de recorrência simplificada
            var threshold = CalculateStandardDeviation(data) * 0.1m;
            var recurrences = 0;
            var totalPairs = 0;

            for (int i = 0; i < data.Count; i++)
            {
                for (int j = i + 1; j < data.Count; j++)
                {
                    totalPairs++;
                    if (Math.Abs(data[i] - data[j]) <= threshold)
                    {
                        recurrences++;
                    }
                }
            }

            return totalPairs > 0 ? (decimal)recurrences / totalPairs : 0;
        }

        private int CalculateOptimalEmbeddingDimension(List<decimal> data)
        {
            // Algoritmo simplificado para encontrar dimensão ótima de embedding
            var maxDim = Math.Min(10, data.Count / 10);
            var optimalDim = 3; // Valor padrão

            for (int dim = 2; dim <= maxDim; dim++)
            {
                var embedded = EmbedTimeSeries(data, dim, 1);
                if (embedded.Count < 10) break;

                // Critério simples: dimensão que maximize a complexidade sem overfitting
                var complexity = CalculateComplexity(embedded);
                if (complexity > 0.5m && complexity < 0.9m)
                {
                    optimalDim = dim;
                    break;
                }
            }

            return optimalDim;
        }

        private decimal CalculateComplexity(List<List<decimal>> embedded)
        {
            // Medida simples de complexidade baseada na variabilidade
            if (embedded.Count == 0) return 0;

            var allValues = embedded.SelectMany(x => x).ToList();
            var std = CalculateStandardDeviation(allValues);
            var mean = allValues.Average();

            return mean != 0 ? std / Math.Abs(mean) : 0;
        }

        private decimal CalculateStandardDeviation(List<decimal> values)
        {
            if (values.Count < 2) return 0;

            var mean = values.Average();
            var variance = values.Average(x => (x - mean) * (x - mean));
            // Fix: Convert decimal to double for Math.Sqrt in standard deviation
            return (decimal)Math.Sqrt((double)variance);
        }

        public void Dispose() { /* No unmanaged resources, but required for interface */ }
    }

    #endregion

    #region 📊 MOTOR DE INFERÊNCIA ESTATÍSTICA

    /// <summary>
    /// 📊 Motor de inferência estatística avançada
    /// </summary>
    public class StatisticalInferenceEngine : IDisposable
    {
        public StatisticalAnalysisResult PerformStatisticalAnalysis(List<decimal> data)
        {
            try
            {
                if (data.Count < 3) return new StatisticalAnalysisResult();

                var sortedData = data.OrderBy(x => x).ToList();
                var n = data.Count;

                // Estatísticas básicas
                var mean = data.Average();
                var median = CalculateMedian(sortedData);
                var variance = data.Average(x => (x - mean) * (x - mean));
                var stdDev = (decimal)Math.Sqrt((double)variance);
                var min = sortedData.First();
                var max = sortedData.Last();

                // Momentos estatísticos
                var skewness = CalculateSkewness(data, mean, stdDev);
                var kurtosis = CalculateKurtosis(data, mean, stdDev);

                // Intervalo de confiança 95%
                var standardError = stdDev / (decimal)Math.Sqrt(n);
                var marginOfError = 1.96m * standardError; // Z-score para 95%
                var ci95Lower = mean - marginOfError;
                var ci95Upper = mean + marginOfError;

                // Teste de normalidade (Shapiro-Wilk simplificado)
                var isNormal = TestNormality(data, mean, stdDev);

                // Identificação da distribuição
                var distributionType = IdentifyDistribution(data, mean, stdDev, skewness, kurtosis);

                // Detecção de outliers
                var outliers = DetectOutliers(data, mean, stdDev);

                return new StatisticalAnalysisResult
                {
                    Mean = mean,
                    Median = median,
                    StandardDeviation = stdDev,
                    Variance = variance,
                    Skewness = skewness,
                    Kurtosis = kurtosis,
                    Minimum = min,
                    Maximum = max,
                    SampleSize = n,
                    ConfidenceInterval95Lower = ci95Lower,
                    ConfidenceInterval95Upper = ci95Upper,
                    IsNormalDistribution = isNormal,
                    DistributionType = distributionType,
                    Outliers = outliers
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na análise estatística: {ex.Message}");
                return new StatisticalAnalysisResult();
            }
        }

        private decimal CalculateMedian(List<decimal> sortedData)
        {
            var n = sortedData.Count;
            if (n % 2 == 0)
                return (sortedData[n / 2 - 1] + sortedData[n / 2]) / 2;
            else
                return sortedData[n / 2];
        }

        private decimal CalculateSkewness(List<decimal> data, decimal mean, decimal stdDev)
        {
            if (stdDev == 0) return 0;

            var n = data.Count;
            var sum = data.Sum(x => (decimal)Math.Pow((double)((x - mean) / stdDev), 3));
            return (n / ((n - 1) * (n - 2))) * sum;
        }

        private decimal CalculateKurtosis(List<decimal> data, decimal mean, decimal stdDev)
        {
            if (stdDev == 0) return 0;

            var n = data.Count;
            var sum = data.Sum(x => (decimal)Math.Pow((double)((x - mean) / stdDev), 4));
            var kurtosis = (n * (n + 1) / ((n - 1) * (n - 2) * (n - 3))) * sum;
            var adjustment = 3 * (n - 1) * (n - 1) / ((n - 2) * (n - 3));
            return kurtosis - adjustment; // Excess kurtosis
        }

        private bool TestNormality(List<decimal> data, decimal mean, decimal stdDev)
        {
            // Teste simples baseado em regra empírica (68-95-99.7)
            if (stdDev == 0) return false;

            var within1Std = data.Count(x => Math.Abs(x - mean) <= stdDev);
            var within2Std = data.Count(x => Math.Abs(x - mean) <= 2 * stdDev);

            var ratio1Std = (decimal)within1Std / data.Count;
            var ratio2Std = (decimal)within2Std / data.Count;

            // Aceita como normal se estiver próximo da regra empírica
            return ratio1Std >= 0.6m && ratio1Std <= 0.75m && ratio2Std >= 0.9m;
        }

        private string IdentifyDistribution(List<decimal> data, decimal mean, decimal stdDev, decimal skewness, decimal kurtosis)
        {
            // Identifica distribuição baseada em momentos estatísticos
            if (Math.Abs(skewness) < 0.5m && Math.Abs(kurtosis) < 0.5m)
                return "Normal";
            else if (skewness > 1.0m)
                return "Log-Normal";
            else if (skewness < -1.0m)
                return "Beta";
            else if (kurtosis > 1.0m)
                return "Student-t";
            else if (kurtosis < -1.0m)
                return "Uniforme";
            else if (data.All(x => x >= 0) && skewness > 0.5m)
                return "Exponencial";
            else
                return "Não-paramétrica";
        }

        private List<decimal> DetectOutliers(List<decimal> data, decimal mean, decimal stdDev)
        {
            // Método Z-score para detecção de outliers
            var zThreshold = 2.5m; // Limite para Z-score
            var outliers = new List<decimal>();

            foreach (var value in data)
            {
                // Fix: Use double for Z-score calculation
                var zScore = stdDev > 0 ? (decimal)Math.Abs((double)(value - mean) / (double)stdDev) : 0;
                if (zScore > zThreshold)
                {
                    outliers.Add(value);
                }
            }

            return outliers;
        }

        public void Dispose() { /* No unmanaged resources, but required for interface */ }
    }

    #endregion
}