using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StrixBotAI.Configuration
{
    /// <summary>
    /// 🧮 CONFIGURAÇÕES MATEMÁTICAS COMPLETAS
    /// Todas as estratégias e algoritmos em formato JSON configurável
    /// </summary>
    public class MathematicalStrategiesConfig
    {
        // 📊 Análises Fundamentais
        public StatisticalConfig StatisticalAnalysis { get; set; } = new();
        public FourierConfig FourierAnalysis { get; set; } = new();
        public WaveletConfig WaveletAnalysis { get; set; } = new();

        // 🧠 Machine Learning
        public NeuralNetworkConfig NeuralNetworks { get; set; } = new();
        public GeneticConfig GeneticAlgorithm { get; set; } = new();
        public DeepLearningConfig DeepLearning { get; set; } = new();

        // 🌀 Análises Avançadas
        public ChaosConfig ChaosTheory { get; set; } = new();
        public QuantumConfig QuantumAnalysis { get; set; } = new();
        public FractalConfig FractalAnalysis { get; set; } = new();

        // 🎲 Probabilidade e Simulação
        public MonteCarloConfig MonteCarloSimulation { get; set; } = new();
        public BayesianConfig BayesianInference { get; set; } = new();
        public MarkovConfig MarkovChain { get; set; } = new();

        // 🕐 Análise Temporal
        public TemporalConfig TemporalAnalysis { get; set; } = new();

        // 📈 Estratégias de Trading
        public TradingStrategiesConfig TradingStrategies { get; set; } = new();

        // ⚙️ Configurações Gerais
        public GeneralMathConfig GeneralSettings { get; set; } = new();
    }

    #region 📊 CONFIGURAÇÕES ESTATÍSTICAS

    public class StatisticalConfig
    {
        public bool Enabled { get; set; } = true;
        public int MinSampleSize { get; set; } = 50;
        public decimal ConfidenceLevel { get; set; } = 95.0m;
        public bool UseAdvancedDistributions { get; set; } = true;
        public bool EnableOutlierDetection { get; set; } = true;
        public int AutoCorrelationLags { get; set; } = 20;

        // Testes estatísticos
        public bool PerformNormalityTests { get; set; } = true;
        public bool PerformStationarityTests { get; set; } = true;
        public bool PerformHomoscedasticityTests { get; set; } = true;

        // Distribuições a testar
        public List<string> DistributionTests { get; set; } = new()
        {
            "normal", "lognormal", "exponential", "gamma", "weibull", "beta", "student_t"
        };

        // Métodos de estimação
        public string ParameterEstimationMethod { get; set; } = "maximum_likelihood";
        public bool UseRobustEstimators { get; set; } = true;
        public decimal OutlierThreshold { get; set; } = 3.0m; // Z-score
    }

    #endregion

    #region 🌊 CONFIGURAÇÕES FOURIER

    public class FourierConfig
    {
        public bool Enabled { get; set; } = true;
        public int WindowSize { get; set; } = 256;
        public int OverlapPercentage { get; set; } = 50;
        public bool FilterFrequencies { get; set; } = true;
        public int MaxFrequencies { get; set; } = 10;
        public decimal NoiseThreshold { get; set; } = 0.1m;

        // Tipos de janelas
        public string WindowFunction { get; set; } = "hann"; // hann, hamming, blackman, bartlett
        public bool ZeroPadding { get; set; } = true;
        public int ZeroPaddingFactor { get; set; } = 2;

        // Filtros
        public bool ApplyLowPassFilter { get; set; } = true;
        public decimal LowPassCutoff { get; set; } = 0.1m;
        public bool ApplyHighPassFilter { get; set; } = false;
        public decimal HighPassCutoff { get; set; } = 0.01m;

        // Análise espectral
        public bool CalculatePowerSpectrum { get; set; } = true;
        public bool CalculatePhaseSpectrum { get; set; } = true;
        public bool CalculateCoherence { get; set; } = true;
        public bool CalculateSpectralEntropy { get; set; } = true;
    }

    #endregion

    #region 〰️ CONFIGURAÇÕES WAVELET

    public class WaveletConfig
    {
        public bool Enabled { get; set; } = true;
        public string WaveletType { get; set; } = "db4"; // daubechies, haar, biorthogonal, coiflets
        public int DecompositionLevels { get; set; } = 5;
        public bool DenoisingEnabled { get; set; } = true;
        public string ThresholdMode { get; set; } = "soft"; // soft, hard
        public string ThresholdSelection { get; set; } = "sure"; // sure, minimaxi, bayes

        // Wavelet contínua
        public bool UseContinuousWavelet { get; set; } = true;
        public int ScaleMin { get; set; } = 1;
        public int ScaleMax { get; set; } = 100;
        public int ScaleSteps { get; set; } = 50;

        // Análise multi-resolução
        public bool ExtractTrendComponent { get; set; } = true;
        public bool ExtractDetailComponents { get; set; } = true;
        public bool CalculateEnergy { get; set; } = true;

        // Detecção de singularidades
        public bool DetectSingularities { get; set; } = true;
        public decimal SingularityThreshold { get; set; } = 0.5m;
        public int SingularityWindow { get; set; } = 10;
    }

    #endregion

    #region 🧠 CONFIGURAÇÕES REDES NEURAIS

    public class NeuralNetworkConfig
    {
        public bool Enabled { get; set; } = true;
        public int[] Architecture { get; set; } = { 20, 50, 30, 20, 1 };
        public decimal LearningRate { get; set; } = 0.001m;
        public int Epochs { get; set; } = 1000;
        public int BatchSize { get; set; } = 32;
        public decimal ValidationSplit { get; set; } = 0.2m;
        public int EarlyStoppingPatience { get; set; } = 50;
        public decimal DropoutRate { get; set; } = 0.2m;

        // Funções de ativação
        public string HiddenActivation { get; set; } = "relu"; // relu, tanh, sigmoid, leaky_relu
        public string OutputActivation { get; set; } = "linear"; // linear, sigmoid, tanh

        // Otimização
        public string Optimizer { get; set; } = "adam"; // adam, sgd, rmsprop, adagrad
        public decimal Momentum { get; set; } = 0.9m;
        public decimal WeightDecay { get; set; } = 0.0001m;

        // Regularização
        public bool UseBatchNormalization { get; set; } = true;
        public bool UseL2Regularization { get; set; } = true;
        public decimal L2Lambda { get; set; } = 0.01m;

        // Inicialização
        public string WeightInitialization { get; set; } = "xavier"; // xavier, he, random, zeros
        public bool UsePretrainedWeights { get; set; } = false;
    }

    #endregion

    #region 🧬 CONFIGURAÇÕES ALGORITMO GENÉTICO

    public class GeneticConfig
    {
        public bool Enabled { get; set; } = true;
        public int PopulationSize { get; set; } = 100;
        public int Generations { get; set; } = 500;
        public decimal MutationRate { get; set; } = 0.1m;
        public decimal CrossoverRate { get; set; } = 0.8m;
        public decimal ElitismRate { get; set; } = 0.2m;
        public int TournamentSize { get; set; } = 5;

        // Tipos de seleção
        public string SelectionMethod { get; set; } = "tournament"; // tournament, roulette, rank, random
        public string CrossoverMethod { get; set; } = "uniform"; // uniform, single_point, two_point
        public string MutationMethod { get; set; } = "gaussian"; // gaussian, uniform, bit_flip

        // Diversidade
        public bool MaintainDiversity { get; set; } = true;
        public decimal DiversityThreshold { get; set; } = 0.1m;
        public int DiversityCheckInterval { get; set; } = 50;

        // Convergência
        public bool EnableAdaptiveMutation { get; set; } = true;
        public decimal ConvergenceThreshold { get; set; } = 0.001m;
        public int StagnationLimit { get; set; } = 100;

        // Objetivos múltiplos
        public bool MultiObjective { get; set; } = false;
        public List<string> Objectives { get; set; } = new() { "profit", "win_rate", "drawdown" };
        public List<decimal> ObjectiveWeights { get; set; } = new() { 0.5m, 0.3m, 0.2m };
    }

    #endregion

    #region 🌀 CONFIGURAÇÕES TEORIA DO CAOS

    public class ChaosConfig
    {
        public bool Enabled { get; set; } = true;
        public int EmbeddingDimension { get; set; } = 3;
        public int TimeDelay { get; set; } = 1;
        public int MinNeighbors { get; set; } = 10;
        public int MaxNeighbors { get; set; } = 100;
        public bool CalculateLyapunov { get; set; } = true;
        public bool CalculateFractalDimension { get; set; } = true;

        // Métodos de embedding
        public string EmbeddingMethod { get; set; } = "takens"; // takens, svd, pca
        public bool OptimizeEmbedding { get; set; } = true;
        public int MaxEmbeddingDim { get; set; } = 10;

        // Análise de recorrência
        public bool PerformRecurrenceAnalysis { get; set; } = true;
        public decimal RecurrenceThreshold { get; set; } = 0.1m;
        public bool CalculateRQA { get; set; } = true;

        // Detecção de caos
        public decimal ChaosThreshold { get; set; } = 0.0m; // Lyapunov > 0
        public bool Use01Test { get; set; } = true;
        public int TestLength { get; set; } = 1000;

        // Predição caótica
        public bool EnableChaoticPrediction { get; set; } = true;
        public int PredictionHorizon { get; set; } = 10;
        public string PredictionMethod { get; set; } = "local_linear"; // local_linear, rbf, polynomial
    }

    #endregion

    #region ⚛️ CONFIGURAÇÕES ANÁLISE QUÂNTICA

    public class QuantumConfig
    {
        public bool Enabled { get; set; } = false; // Experimental
        public int QubitsCount { get; set; } = 8;
        public List<string> QuantumGates { get; set; } = new() { "H", "CNOT", "RZ", "RY", "X", "Y", "Z" };
        public int SimulationRuns { get; set; } = 1000;
        public string NoiseModel { get; set; } = "depolarizing"; // depolarizing, bitflip, phaseflip
        public decimal ErrorRate { get; set; } = 0.01m;

        // Algoritmos quânticos
        public bool UseQuantumFourierTransform { get; set; } = true;
        public bool UseGroverSearch { get; set; } = true;
        public bool UseShorAlgorithm { get; set; } = false;
        public bool UseVQE { get; set; } = false; // Variational Quantum Eigensolver

        // Simulação
        public string Backend { get; set; } = "statevector_simulator";
        public int MaxCircuitDepth { get; set; } = 100;
        public bool OptimizeCircuit { get; set; } = true;

        // Entanglement
        public bool AnalyzeEntanglement { get; set; } = true;
        public string EntanglementMeasure { get; set; } = "concurrence"; // concurrence, negativity, entropy

        // Quantum Machine Learning
        public bool UseQuantumML { get; set; } = false;
        public string QuantumMLModel { get; set; } = "qnn"; // qnn, qsvm, qgan
    }

    #endregion

    #region 🌿 CONFIGURAÇÕES ANÁLISE FRACTAL

    public class FractalConfig
    {
        public bool Enabled { get; set; } = true;
        public int MinBoxSize { get; set; } = 2;
        public int MaxBoxSize { get; set; } = 64;
        public int ScaleSteps { get; set; } = 20;
        public int HurstWindow { get; set; } = 100;
        public double[] MultifractalQ { get; set; } = { -5, -3, -1, 0, 1, 3, 5 };

        // Métodos de cálculo
        public string FractalMethod { get; set; } = "box_counting"; // box_counting, correlation, higuchi
        public bool CalculateHurstExponent { get; set; } = true;
        public string HurstMethod { get; set; } = "rs"; // rs, dfa, wavelet

        // Análise multifractal
        public bool MultifractalAnalysis { get; set; } = true;
        public bool CalculateSingularitySpectrum { get; set; } = true;
        public int MultifractalMoments { get; set; } = 100;

        // Conjuntos de Julia e Mandelbrot
        public bool AnalyzeJuliaSet { get; set; } = false;
        public bool AnalyzeMandelbrotSet { get; set; } = false;
        public int MaxIterations { get; set; } = 1000;
        public decimal EscapeRadius { get; set; } = 2.0m;
    }

    #endregion

    #region 🎲 CONFIGURAÇÕES MONTE CARLO

    public class MonteCarloConfig
    {
        public bool Enabled { get; set; } = true;
        public int SimulationRuns { get; set; } = 10000;
        public decimal ConfidenceLevel { get; set; } = 95.0m;
        public bool VarianceReduction { get; set; } = true;
        public bool AntitheticVariables { get; set; } = true;
        public bool ControlVariates { get; set; } = false;

        // Geração de números aleatórios
        public string RandomGenerator { get; set; } = "mersenne_twister";
        public int RandomSeed { get; set; } = 12345;
        public bool UseQuasiRandom { get; set; } = false;

        // Estratégias de simulação
        public bool ImportanceSampling { get; set; } = false;
        public bool StratifiedSampling { get; set; } = true;
        public int StratificationLevels { get; set; } = 10;

        // Otimização
        public bool ParallelExecution { get; set; } = true;
        public int MaxThreads { get; set; } = Environment.ProcessorCount;
        public int BatchSize { get; set; } = 1000;

        // Análise de risco
        public bool CalculateVaR { get; set; } = true;
        public List<decimal> VaRLevels { get; set; } = new() { 0.01m, 0.05m, 0.10m };
        public bool CalculateCVaR { get; set; } = true;
        public bool CalculateMaxDrawdown { get; set; } = true;
    }

    #endregion

    #region 🎯 CONFIGURAÇÕES BAYESIANAS

    public class BayesianConfig
    {
        public bool Enabled { get; set; } = true;
        public string PriorType { get; set; } = "non_informative"; // informative, non_informative, jeffreys
        public int MCMCChains { get; set; } = 4;
        public int MCMCIterations { get; set; } = 5000;
        public int BurnInPeriod { get; set; } = 1000;
        public int ThinningInterval { get; set; } = 1;

        // Tipos de prior
        public Dictionary<string, object> PriorParameters { get; set; } = new()
        {
            ["mean_prior"] = new { distribution = "normal", mean = 0.0, std = 1.0 },
            ["variance_prior"] = new { distribution = "inverse_gamma", alpha = 1.0, beta = 1.0 }
        };

        // MCMC settings
        public string MCMCAlgorithm { get; set; } = "nuts"; // nuts, hmc, metropolis
        public decimal AcceptanceRate { get; set; } = 0.8m;
        public bool AdaptStepSize { get; set; } = true;
        public decimal MaxTreeDepth { get; set; } = 10;

        // Diagnósticos
        public bool CalculateRHat { get; set; } = true;
        public bool CalculateEffectiveSampleSize { get; set; } = true;
        public bool PlotTracePlots { get; set; } = false;

        // Model comparison
        public bool CalculateWAIC { get; set; } = true;
        public bool CalculateLOO { get; set; } = true;
        public bool CalculateDIC { get; set; } = true;
    }

    #endregion

    #region 🔗 CONFIGURAÇÕES MARKOV

    public class MarkovConfig
    {
        public bool Enabled { get; set; } = true;
        public int Order { get; set; } = 2; // Ordem da cadeia
        public int States { get; set; } = 10;
        public decimal TransitionSmoothing { get; set; } = 0.01m;
        public bool StationarityTest { get; set; } = true;
        public decimal ConvergenceThreshold { get; set; } = 0.001m;

        // Discretização
        public string DiscretizationMethod { get; set; } = "quantile"; // quantile, equal_width, kmeans
        public bool AdaptiveStates { get; set; } = true;
        public int MinStateOccurrences { get; set; } = 10;

        // Análise da cadeia
        public bool CalculateStationaryDistribution { get; set; } = true;
        public bool CalculateAbsorptionProbabilities { get; set; } = false;
        public bool CalculateFirstPassageTimes { get; set; } = true;

        // Predição
        public int PredictionSteps { get; set; } = 10;
        public bool CalculatePredictionIntervals { get; set; } = true;
        public decimal PredictionConfidence { get; set; } = 0.95m;

        // Hidden Markov Models
        public bool UseHMM { get; set; } = false;
        public int HiddenStates { get; set; } = 5;
        public string HMMAlgorithm { get; set; } = "baum_welch"; // baum_welch, viterbi
    }

    #endregion

    #region 🤖 CONFIGURAÇÕES DEEP LEARNING

    public class DeepLearningConfig
    {
        public bool Enabled { get; set; } = false; // Requer GPU/recursos
        public bool UseLSTM { get; set; } = true;
        public bool UseGRU { get; set; } = true;
        public bool UseCNN { get; set; } = false;
        public bool UseTransformer { get; set; } = false;
        public int SequenceLength { get; set; } = 50;
        public int HiddenUnits { get; set; } = 128;
        public int NumLayers { get; set; } = 3;
        public int AttentionHeads { get; set; } = 8;

        // LSTM/GRU específico
        public decimal DropoutRate { get; set; } = 0.2m;
        public bool BidirectionalRNN { get; set; } = true;
        public bool UseAttention { get; set; } = true;

        // CNN específico
        public List<int> FilterSizes { get; set; } = new() { 3, 5, 7 };
        public int FiltersPerSize { get; set; } = 64;
        public int PoolingSize { get; set; } = 2;

        // Transformer específico
        public int EmbeddingDim { get; set; } = 256;
        public int FeedForwardDim { get; set; } = 512;
        public decimal AttentionDropout { get; set; } = 0.1m;

        // Treinamento
        public decimal LearningRate { get; set; } = 0.001m;
        public int BatchSize { get; set; } = 64;
        public int Epochs { get; set; } = 100;
        public bool UseEarlyStopping { get; set; } = true;
        public int Patience { get; set; } = 10;

        // Ensemble
        public bool UseEnsemble { get; set; } = true;
        public List<string> EnsembleModels { get; set; } = new() { "lstm", "gru", "cnn" };
        public string EnsembleMethod { get; set; } = "weighted_average"; // weighted_average, voting, stacking
    }

    #endregion

    #region 🕐 CONFIGURAÇÕES TEMPORAIS

    public class TemporalConfig
    {
        public bool Enabled { get; set; } = true;
        public bool AnalyzeHourly { get; set; } = true;
        public bool AnalyzeMinutes { get; set; } = true;
        public bool AnalyzeWeekdays { get; set; } = true;
        public bool AnalyzeLunar { get; set; } = true;
        public bool AnalyzeFibonacci { get; set; } = true;
        public int MaxPatternAge { get; set; } = 30; // dias
        public int MinPatternOccurrences { get; set; } = 10;
        public decimal TemporalWeight { get; set; } = 0.3m; // 30% de peso nas decisões

        // Padrões temporais específicos
        public List<int> SpecialMinutes { get; set; } = new() { 0, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55 };
        public List<int> FibonacciMinutes { get; set; } = new() { 1, 1, 2, 3, 5, 8, 13, 21, 34, 55 };

        // Análise lunar
        public bool UseLunarCycles { get; set; } = true;
        public bool UseAstronomicalEvents { get; set; } = false;
        public decimal LunarInfluence { get; set; } = 0.1m; // 10% de influência

        // Sazonalidade
        public bool AnalyzeSeasonality { get; set; } = true;
        public bool AnalyzeMonthlyPatterns { get; set; } = true;
        public bool AnalyzeQuarterlyPatterns { get; set; } = false;

        // Cache e otimização
        public int PatternCacheSize { get; set; } = 1000;
        public bool OptimizePatternSearch { get; set; } = true;
        public decimal MinPatternConfidence { get; set; } = 0.6m;
    }

    #endregion

    #region 📈 CONFIGURAÇÕES ESTRATÉGIAS DE TRADING

    public class TradingStrategiesConfig
    {
        // Estratégias de gestão de banca
        public MartingaleConfig Martingale { get; set; } = new();
        public FibonacciConfig Fibonacci { get; set; } = new();
        public SoroConfig Soro { get; set; } = new();
        public DalembertConfig Dalembert { get; set; } = new();
        public LabouchereConfig Labouchere { get; set; } = new();
        public ParoliConfig Paroli { get; set; } = new();
        public KellyConfig Kelly { get; set; } = new();

        // Estratégias específicas por jogo
        public CrashStrategiesConfig CrashStrategies { get; set; } = new();
        public DoubleStrategiesConfig DoubleStrategies { get; set; } = new();

        // Combinação de estratégias
        public bool AllowHybridStrategies { get; set; } = true;
        public bool AutoSwitchStrategies { get; set; } = true;
        public decimal StrategyChangeThreshold { get; set; } = 0.2m; // 20% de drawdown
    }

    public class MartingaleConfig
    {
        public bool Enabled { get; set; } = true;
        public decimal Multiplier { get; set; } = 2.0m;
        public int MaxSequence { get; set; } = 5;
        public decimal MaxBetLimit { get; set; } = 1000.0m;
        public bool UseProgressive { get; set; } = false;
        public decimal ProgressiveFactor { get; set; } = 1.1m;
    }

    public class FibonacciConfig
    {
        public bool Enabled { get; set; } = true;
        public List<int> Sequence { get; set; } = new() { 1, 1, 2, 3, 5, 8, 13, 21, 34, 55 };
        public int MaxPosition { get; set; } = 8;
        public bool ResetOnWin { get; set; } = true;
        public bool UseCustomSequence { get; set; } = false;
    }

    public class SoroConfig
    {
        public bool Enabled { get; set; } = true;
        public List<decimal> Sequence { get; set; } = new() { 1, 1, 2, 4, 8, 16 };
        public int MaxLevel { get; set; } = 5;
        public bool ResetOnWin { get; set; } = true;
        public decimal LossLimit { get; set; } = 100.0m;
    }

    public class DalembertConfig
    {
        public bool Enabled { get; set; } = true;
        public decimal Unit { get; set; } = 1.0m;
        public decimal MaxBet { get; set; } = 50.0m;
        public decimal MinBet { get; set; } = 1.0m;
        public bool UseGrandMartingale { get; set; } = false;
    }

    public class LabouchereConfig
    {
        public bool Enabled { get; set; } = false;
        public List<decimal> InitialSequence { get; set; } = new() { 1, 2, 3, 4, 5 };
        public bool SplitOnLoss { get; set; } = true;
        public decimal MaxSequenceSum { get; set; } = 100.0m;
    }

    public class ParoliConfig
    {
        public bool Enabled { get; set; } = true;
        public int MaxWinSequence { get; set; } = 3;
        public decimal BaseUnit { get; set; } = 1.0m;
        public bool ResetOnLoss { get; set; } = true;
        public bool PyramidMode { get; set; } = false;
    }

    public class KellyConfig
    {
        public bool Enabled { get; set; } = true;
        public decimal MaxKellyFraction { get; set; } = 0.25m; // 25% máximo
        public bool UseFractionalKelly { get; set; } = true;
        public decimal KellyFraction { get; set; } = 0.5m; // 50% do Kelly completo
        public int WindowSize { get; set; } = 100; // Para cálculo de probabilidades
    }

    public class CrashStrategiesConfig
    {
        public bool UseFixedTargets { get; set; } = false;
        public List<decimal> FixedTargetList { get; set; } = new() { 2.0m, 3.0m, 5.0m };
        public bool UseAdaptiveTargets { get; set; } = true;
        public decimal MinTarget { get; set; } = 1.2m;
        public decimal MaxTarget { get; set; } = 50.0m;
        public bool UsePartialCashout { get; set; } = false;
        public List<decimal> CashoutPercentages { get; set; } = new() { 0.5m, 0.3m, 0.2m };
        public List<decimal> CashoutTargets { get; set; } = new() { 2.0m, 5.0m, 10.0m };
    }

    public class DoubleStrategiesConfig
    {
        public bool UseSingleColor { get; set; } = true;
        public bool UseColorCoverage { get; set; } = false; // red+white, black+white
        public bool AllowWhiteOnly { get; set; } = false;
        public decimal WhiteRiskThreshold { get; set; } = 0.8m; // 80% de confiança para white

        // Cobertura de cores
        public decimal RedWhiteRatio { get; set; } = 0.7m; // 70% red, 30% white
        public decimal BlackWhiteRatio { get; set; } = 0.7m; // 70% black, 30% white

        // Padrões de cores
        public bool UseColorPatterns { get; set; } = true;
        public int MaxSameColorSequence { get; set; } = 4;
        public bool CountWhiteAsBreaker { get; set; } = true;

        // Análise de cores
        public bool AnalyzeColorDistribution { get; set; } = true;
        public int DistributionWindow { get; set; } = 50;
        public decimal ColorImbalanceThreshold { get; set; } = 0.2m; // 20% desvio
    }

    #endregion

    #region ⚙️ CONFIGURAÇÕES GERAIS

    public class GeneralMathConfig
    {
        // Performance e recursos
        public bool EnableParallelProcessing { get; set; } = true;
        public int MaxThreads { get; set; } = Environment.ProcessorCount;
        public int MaxMemoryUsageMB { get; set; } = 1024; // 1GB
        public bool OptimizeForSpeed { get; set; } = true;
        public bool CacheResults { get; set; } = true;
        public int CacheSize { get; set; } = 10000;

        // Precisão e tolerância
        public decimal NumericalTolerance { get; set; } = 1e-6m;
        public int MaxIterations { get; set; } = 10000;
        public bool UseHighPrecision { get; set; } = false;

        // Logging e debug
        public bool EnableDetailedLogging { get; set; } = false;
        public bool SaveIntermediateResults { get; set; } = false;
        public string LogLevel { get; set; } = "INFO"; // DEBUG, INFO, WARNING, ERROR
        public bool ProfilePerformance { get; set; } = false;

        // Validação
        public bool ValidateInputData { get; set; } = true;
        public bool ValidateResults { get; set; } = true;
        public decimal MinDataQuality { get; set; } = 0.8m; // 80% de qualidade mínima

        // Adaptação automática
        public bool AutoTuneParameters { get; set; } = true;
        public bool AdaptToMarketConditions { get; set; } = true;
        public int AdaptationInterval { get; set; } = 1000; // A cada 1000 amostras

        // Backup e recuperação
        public bool AutoBackupModels { get; set; } = true;
        public int BackupInterval { get; set; } = 3600; // 1 hora em segundos
        public int MaxBackupFiles { get; set; } = 10;
        public bool LoadBestModelOnStart { get; set; } = true;

        // Experimentação
        public bool EnableExperimentalFeatures { get; set; } = false;
        public bool A_B_Testing { get; set; } = false;
        public decimal ExperimentalWeight { get; set; } = 0.1m; // 10% experimental

        // Configurações avançadas por algoritmo
        public Dictionary<string, Dictionary<string, object>> AdvancedSettings { get; set; } = new()
        {
            ["fourier"] = new Dictionary<string, object>
            {
                ["use_fftw"] = true,
                ["optimize_plan"] = true,
                ["thread_safe"] = true
            },
            ["wavelet"] = new Dictionary<string, object>
            {
                ["boundary_condition"] = "symmetric",
                ["extension_mode"] = "periodization",
                ["precision"] = "double"
            },
            ["neural_networks"] = new Dictionary<string, object>
            {
                ["use_gpu"] = false,
                ["mixed_precision"] = false,
                ["gradient_clipping"] = true,
                ["gradient_clip_value"] = 1.0
            },
            ["genetic_algorithm"] = new Dictionary<string, object>
            {
                ["island_model"] = false,
                ["migration_rate"] = 0.1,
                ["migration_interval"] = 100
            },
            ["chaos_theory"] = new Dictionary<string, object>
            {
                ["use_gpu_acceleration"] = false,
                ["high_precision_arithmetic"] = false,
                ["parallel_lyapunov"] = true
            },
            ["quantum_analysis"] = new Dictionary<string, object>
            {
                ["backend"] = "statevector_simulator",
                ["shots"] = 1000,
                ["optimization_level"] = 1,
                ["resilience_level"] = 0
            }
        };

        // Métricas de qualidade
        public QualityMetricsConfig QualityMetrics { get; set; } = new();
    }

    public class QualityMetricsConfig
    {
        // Métricas de precisão
        public bool CalculateMAE { get; set; } = true; // Mean Absolute Error
        public bool CalculateMSE { get; set; } = true; // Mean Squared Error
        public bool CalculateRMSE { get; set; } = true; // Root Mean Squared Error
        public bool CalculateMAPE { get; set; } = true; // Mean Absolute Percentage Error

        // Métricas de classificação
        public bool CalculateAccuracy { get; set; } = true;
        public bool CalculatePrecision { get; set; } = true;
        public bool CalculateRecall { get; set; } = true;
        public bool CalculateF1Score { get; set; } = true;
        public bool CalculateAUC { get; set; } = true;

        // Métricas de trading
        public bool CalculateSharpeRatio { get; set; } = true;
        public bool CalculateSortinoRatio { get; set; } = true;
        public bool CalculateCalmarRatio { get; set; } = true;
        public bool CalculateMaxDrawdown { get; set; } = true;
        public bool CalculateWinRate { get; set; } = true;
        public bool CalculateProfitFactor { get; set; } = true;

        // Thresholds de qualidade
        public decimal MinAccuracy { get; set; } = 0.6m; // 60%
        public decimal MinPrecision { get; set; } = 0.6m; // 60%
        public decimal MinSharpeRatio { get; set; } = 1.0m;
        public decimal MaxDrawdown { get; set; } = 0.2m; // 20%
        public decimal MinWinRate { get; set; } = 0.55m; // 55%

        // Janelas de avaliação
        public int ShortTermWindow { get; set; } = 100;
        public int MediumTermWindow { get; set; } = 500;
        public int LongTermWindow { get; set; } = 2000;

        // Alertas de qualidade
        public bool EnableQualityAlerts { get; set; } = true;
        public decimal QualityDegradationThreshold { get; set; } = 0.1m; // 10% degradação
        public int ConsecutiveFailuresAlert { get; set; } = 5;
    }

    #endregion

    #region 🎯 CONFIGURAÇÕES DE OTIMIZAÇÃO

    public class OptimizationConfig
    {
        // Otimização de hiperparâmetros
        public bool EnableHyperparameterOptimization { get; set; } = true;
        public string OptimizationMethod { get; set; } = "bayesian"; // grid, random, bayesian, genetic
        public int OptimizationTrials { get; set; } = 100;
        public decimal OptimizationTimeout { get; set; } = 3600; // 1 hora

        // Grid search
        public bool UseGridSearch { get; set; } = false;
        public Dictionary<string, object[]> GridSearchSpace { get; set; } = new();

        // Random search
        public bool UseRandomSearch { get; set; } = true;
        public int RandomSearchIterations { get; set; } = 50;
        public int RandomSeed { get; set; } = 42;

        // Bayesian optimization
        public bool UseBayesianOptimization { get; set; } = true;
        public string AcquisitionFunction { get; set; } = "expected_improvement"; // ei, poi, ucb
        public int InitialRandomPoints { get; set; } = 10;
        public string SurrogateModel { get; set; } = "gaussian_process";

        // Multi-objective optimization
        public bool UseMultiObjectiveOptimization { get; set; } = false;
        public List<string> Objectives { get; set; } = new() { "accuracy", "profit", "drawdown" };
        public string MOOAlgorithm { get; set; } = "nsga2"; // nsga2, spea2, moea_d

        // Constraints
        public Dictionary<string, (double min, double max)> ParameterBounds { get; set; } = new();
        public List<string> IntegerParameters { get; set; } = new();
        public List<string> CategoricalParameters { get; set; } = new();

        // Early stopping
        public bool UseEarlyStopping { get; set; } = true;
        public int EarlyStoppingPatience { get; set; } = 20;
        public decimal EarlyStoppingThreshold { get; set; } = 0.001m;

        // Ensemble optimization
        public bool OptimizeEnsemble { get; set; } = true;
        public string EnsembleOptimizationMethod { get; set; } = "weighted_average";
        public int MaxEnsembleSize { get; set; } = 10;

        // Performance optimization
        public bool EnableJIT { get; set; } = true; // Just-In-Time compilation
        public bool UseVectorization { get; set; } = true;
        public bool OptimizeMemoryUsage { get; set; } = true;
        public bool EnableCaching { get; set; } = true;
    }

    #endregion

    #region 📊 CONFIGURAÇÕES DE AVALIAÇÃO

    public class EvaluationConfig
    {
        // Cross-validation
        public bool UseCrossValidation { get; set; } = true;
        public int CVFolds { get; set; } = 5;
        public string CVStrategy { get; set; } = "time_series"; // kfold, stratified, time_series
        public bool ShuffleSplit { get; set; } = false;

        // Walk-forward analysis
        public bool UseWalkForward { get; set; } = true;
        public int WalkForwardWindow { get; set; } = 1000;
        public int WalkForwardStep { get; set; } = 100;
        public decimal TrainTestSplit { get; set; } = 0.8m; // 80% treino, 20% teste

        // Bootstrap
        public bool UseBootstrap { get; set; } = true;
        public int BootstrapSamples { get; set; } = 1000;
        public decimal BootstrapConfidence { get; set; } = 0.95m;

        // Out-of-sample testing
        public bool UseOutOfSampleTesting { get; set; } = true;
        public decimal OutOfSampleRatio { get; set; } = 0.2m; // 20% para teste final
        public bool BlindTesting { get; set; } = true;

        // Backtesting
        public bool EnableBacktesting { get; set; } = true;
        public DateTime BacktestStartDate { get; set; } = DateTime.Now.AddMonths(-3);
        public DateTime BacktestEndDate { get; set; } = DateTime.Now.AddDays(-7);
        public decimal BacktestInitialCapital { get; set; } = 1000.0m;

        // Paper trading
        public bool EnablePaperTrading { get; set; } = true;
        public decimal PaperTradingCapital { get; set; } = 1000.0m;
        public int PaperTradingDays { get; set; } = 30;

        // Performance attribution
        public bool AnalyzePerformanceAttribution { get; set; } = true;
        public bool DecomposeReturns { get; set; } = true;
        public bool AnalyzeRiskFactors { get; set; } = true;

        // Stress testing
        public bool EnableStressTesting { get; set; } = true;
        public List<string> StressScenarios { get; set; } = new()
        {
            "high_volatility", "low_volatility", "trending_market", "sideways_market", "crash_scenario"
        };

        // Robustness testing
        public bool TestRobustness { get; set; } = true;
        public decimal NoiseLevel { get; set; } = 0.05m; // 5% de ruído
        public int RobustnessIterations { get; set; } = 100;

        // Model comparison
        public bool CompareModels { get; set; } = true;
        public List<string> ComparisonMetrics { get; set; } = new()
        {
            "accuracy", "precision", "recall", "f1", "auc", "sharpe_ratio", "max_drawdown"
        };
        public string ModelSelectionCriteria { get; set; } = "sharpe_ratio";
    }

    #endregion

    #region 🔄 CONFIGURAÇÕES DE ADAPTAÇÃO

    public class AdaptationConfig
    {
        // Aprendizado online
        public bool EnableOnlineLearning { get; set; } = true;
        public decimal LearningRate { get; set; } = 0.01m;
        public int AdaptationFrequency { get; set; } = 100; // A cada 100 amostras
        public decimal ForgettingFactor { get; set; } = 0.99m;

        // Concept drift detection
        public bool DetectConceptDrift { get; set; } = true;
        public string DriftDetectionMethod { get; set; } = "adwin"; // adwin, ddm, eddm, page_hinkley
        public decimal DriftThreshold { get; set; } = 0.05m;
        public int DriftWindow { get; set; } = 100;

        // Model updating
        public bool AutoUpdateModels { get; set; } = true;
        public string UpdateStrategy { get; set; } = "incremental"; // incremental, retrain, ensemble
        public int RetrainingTrigger { get; set; } = 1000; // Amostras antes de retreinar
        public decimal PerformanceThreshold { get; set; } = 0.1m; // 10% degradação

        // Ensemble adaptation
        public bool AdaptEnsembleWeights { get; set; } = true;
        public string WeightUpdateMethod { get; set; } = "exponential"; // exponential, linear, performance_based
        public decimal WeightDecayRate { get; set; } = 0.95m;

        // Feature adaptation
        public bool AdaptFeatures { get; set; } = true;
        public bool AutoFeatureSelection { get; set; } = true;
        public string FeatureSelectionMethod { get; set; } = "mutual_info"; // mutual_info, rfe, lasso
        public int MaxFeatures { get; set; } = 50;

        // Parameter adaptation
        public bool AdaptHyperparameters { get; set; } = true;
        public string HyperparameterAdaptationMethod { get; set; } = "meta_learning";
        public int AdaptationHistory { get; set; } = 10; // Últimas 10 adaptações

        // Market regime detection
        public bool DetectMarketRegimes { get; set; } = true;
        public string RegimeDetectionMethod { get; set; } = "hmm"; // hmm, clustering, threshold
        public int RegimeWindow { get; set; } = 200;
        public bool AdaptToRegime { get; set; } = true;

        // Emergency adaptations
        public bool EnableEmergencyMode { get; set; } = true;
        public decimal EmergencyThreshold { get; set; } = 0.3m; // 30% de perda
        public string EmergencyAction { get; set; } = "conservative"; // conservative, stop, adapt_aggressively
    }

    #endregion

    #region 🎨 CONFIGURAÇÕES DE VISUALIZAÇÃO

    public class VisualizationConfig
    {
        // Gráficos habilitados
        public bool EnableCharts { get; set; } = true;
        public bool ShowRealTimeCharts { get; set; } = true;
        public bool ShowPerformanceCharts { get; set; } = true;
        public bool ShowDistributionCharts { get; set; } = false;
        public bool ShowCorrelationMatrix { get; set; } = false;

        // Tipos de gráfico
        public List<string> EnabledChartTypes { get; set; } = new()
        {
            "line", "candlestick", "histogram", "scatter", "heatmap"
        };

        // Configurações visuais
        public string ChartTheme { get; set; } = "dark";
        public int ChartWidth { get; set; } = 800;
        public int ChartHeight { get; set; } = 400;
        public bool ShowGrid { get; set; } = true;
        public bool ShowLegend { get; set; } = true;

        // Dados a mostrar
        public int MaxDataPoints { get; set; } = 1000;
        public bool ShowPredictions { get; set; } = true;
        public bool ShowConfidenceIntervals { get; set; } = true;
        public bool ShowTechnicalIndicators { get; set; } = false;

        // Atualizações
        public int UpdateIntervalMs { get; set; } = 1000; // 1 segundo
        public bool AutoScale { get; set; } = true;
        public bool SmoothAnimations { get; set; } = true;

        // Exportação
        public bool AllowExport { get; set; } = true;
        public List<string> ExportFormats { get; set; } = new() { "png", "svg", "pdf" };
        public int ExportDPI { get; set; } = 300;
    }

    #endregion
}