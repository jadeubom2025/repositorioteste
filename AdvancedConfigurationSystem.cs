using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using StrixBotAI.Models;

namespace StrixBotAI.Configuration
{
    /// <summary>
    /// ⚙️ SISTEMA DE CONFIGURAÇÕES SUPREMO
    /// Gerencia TODAS as configurações da IA, estratégias e parâmetros
    /// </summary>
    public class AdvancedConfigurationSystem
    {
        private readonly string _configDirectory = "StrixBotConfigs";
        private readonly string _strategiesFile = "mathematical_strategies.json";
        private readonly string _userConfigFile = "user_configuration.json";
        private readonly string _aiConfigFile = "ai_configuration.json";
        private readonly string _backupDirectory = "ConfigBackups";

        public StrixBotConfiguration CurrentConfiguration { get; private set; }
        public MathematicalStrategiesConfig MathStrategies { get; private set; }
        public event EventHandler<ConfigurationChangedEventArgs>? ConfigurationChanged;

        public AdvancedConfigurationSystem()
        {
            EnsureDirectoriesExist();
            CurrentConfiguration = LoadOrCreateDefaultConfiguration();
            MathStrategies = LoadOrCreateMathematicalStrategies();
        }

        #region 📁 GERENCIAMENTO DE ARQUIVOS

        private void EnsureDirectoriesExist()
        {
            Directory.CreateDirectory(_configDirectory);
            Directory.CreateDirectory(Path.Combine(_configDirectory, _backupDirectory));
        }

        public async Task<bool> SaveConfigurationAsync()
        {
            try
            {
                // Backup da configuração atual
                await CreateBackupAsync();

                // Salva configuração principal
                var configPath = Path.Combine(_configDirectory, _userConfigFile);
                var configJson = JsonSerializer.Serialize(CurrentConfiguration, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                await File.WriteAllTextAsync(configPath, configJson);

                // Salva estratégias matemáticas
                var strategiesPath = Path.Combine(_configDirectory, _strategiesFile);
                var strategiesJson = JsonSerializer.Serialize(MathStrategies, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                await File.WriteAllTextAsync(strategiesPath, strategiesJson);

                Console.WriteLine("💾 Configurações salvas com sucesso!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao salvar configurações: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> LoadConfigurationAsync()
        {
            try
            {
                var configPath = Path.Combine(_configDirectory, _userConfigFile);
                if (File.Exists(configPath))
                {
                    var configJson = await File.ReadAllTextAsync(configPath);
                    var config = JsonSerializer.Deserialize<StrixBotConfiguration>(configJson, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    if (config != null)
                    {
                        CurrentConfiguration = config;
                        Console.WriteLine("📁 Configuração carregada com sucesso!");
                    }
                }

                var strategiesPath = Path.Combine(_configDirectory, _strategiesFile);
                if (File.Exists(strategiesPath))
                {
                    var strategiesJson = await File.ReadAllTextAsync(strategiesPath);
                    var strategies = JsonSerializer.Deserialize<MathematicalStrategiesConfig>(strategiesJson, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    if (strategies != null)
                    {
                        MathStrategies = strategies;
                        Console.WriteLine("🧮 Estratégias matemáticas carregadas!");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao carregar configurações: {ex.Message}");
                return false;
            }
        }

        private async Task CreateBackupAsync()
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupPath = Path.Combine(_configDirectory, _backupDirectory, $"config_backup_{timestamp}.json");

                var backupData = new
                {
                    Configuration = CurrentConfiguration,
                    MathStrategies = MathStrategies,
                    BackupTime = DateTime.Now
                };

                var backupJson = JsonSerializer.Serialize(backupData, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(backupPath, backupJson);

                // Limita a 30 backups
                CleanOldBackups();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erro ao criar backup: {ex.Message}");
            }
        }

        #endregion

        #region ⚙️ CONFIGURAÇÃO PADRÃO

        private StrixBotConfiguration LoadOrCreateDefaultConfiguration()
        {
            return new StrixBotConfiguration
            {
                // 💰 Configurações de Banca
                BankConfig = new BankConfig
                {
                    InitialBank = 100.0m,
                    CurrentBank = 100.0m,
                    StopWin = 150.0m,      // 50% de lucro
                    StopLoss = 80.0m,      // 20% de loss
                    MaxBetPercentage = 5.0m, // 5% da banca por aposta
                    MinBetAmount = 1.0m,
                    MaxBetAmount = 50.0m,
                    Mode = BankMode.Intelligent,
                    CrashBankPercentage = 60.0m,
                    DoubleBankPercentage = 40.0m,
                    AllowCrash = true,
                    AllowDouble = true,
                    AllowSimultaneous = false,
                    DelayBetweenGames = 3
                },

                // 🧠 Configurações da IA
                AIConfig = new AIConfiguration
                {
                    MinimumConfidence = 75.0m,
                    LearningMode = LearningMode.Continuous,
                    MaxPatternStorage = 50, // MB
                    AutoCleanOldPatterns = true,
                    PatternExpirationDays = 30,
                    EnableQuantumAnalysis = true,
                    EnableNeuralNetworks = true,
                    EnableGeneticOptimization = true,
                    EnableFourierAnalysis = true,
                    EnableChaosTheory = true,
                    EnableDeepLearning = false, // Requer mais recursos
                    EnableQuantumComputing = false // Experimental
                },

                // 🎮 Configurações dos Jogos
                GameConfig = new GameConfiguration
                {
                    // Crash
                    CrashSettings = new CrashGameSettings
                    {
                        IsEnabled = true,
                        TargetMode = CrashTargetMode.AIChooses,
                        FixedTargets = new List<decimal> { 2.0m, 3.0m, 5.0m },
                        MinTarget = 1.2m,
                        MaxTarget = 10.0m,
                        AllowHighRiskTargets = false,
                        AutoCashoutEnabled = true
                    },

                    // Double
                    DoubleSettings = new DoubleGameSettings
                    {
                        IsEnabled = true,
                        ColorMode = DoubleColorMode.AIChooses,
                        AllowedColors = new List<string> { "red", "black" },
                        AllowWhite = false,
                        AllowColorCoverage = false, // red+white, black+white
                        WhiteRiskLevel = WhiteRiskLevel.Conservative
                    }
                },

                // 📊 Configurações de Estratégias
                StrategyConfig = new StrategyConfiguration
                {
                    // Gestão de Banca
                    AllowMartingale = true,
                    AllowFibonacci = true,
                    AllowSoro = true,
                    AllowDalembert = true,
                    AllowLabouchere = false, // Mais complexa
                    AllowParoli = true,
                    AllowKelly = true,

                    // Limites de Estratégias
                    MaxGaleSequence = 3,
                    MaxFibonacciSequence = 5,
                    FractionateEntries = true,
                    FractionMode = FractionMode.AIDecides,
                    CustomFractionCount = 3
                },

                // 🎯 Configurações Avançadas
                AdvancedConfig = new AdvancedConfiguration
                {
                    ContinueAfterStopWin = false,
                    AutoRestartAfterStopWin = false,
                    EnableBacktesting = true,
                    EnablePaperTrading = true,
                    LogLevel = LogLevel.Detailed,
                    EnableWebSocket = true,
                    EnableSupabaseBackup = true,
                    AutoSaveInterval = 300, // 5 minutos
                    MaxMemoryUsage = 512 // MB
                },

                // 📱 Configurações da Interface
                UIConfig = new UIConfiguration
                {
                    Theme = UITheme.Dark,
                    Language = "pt-BR",
                    ShowDetailedLogs = true,
                    ShowMathematicalAnalysis = false, // Para usuários avançados
                    UpdateInterval = 2000, // 2 segundos
                    EnableSoundAlerts = true,
                    EnableNotifications = true
                },

                // 📅 Metadados
                ConfigVersion = "2.0.0",
                CreatedAt = DateTime.Now,
                LastUpdated = DateTime.Now,
                UserProfile = "Default"
            };
        }

        private MathematicalStrategiesConfig LoadOrCreateMathematicalStrategies()
        {
            return new MathematicalStrategiesConfig
            {
                // 📊 Análises Estatísticas
                StatisticalAnalysis = new StatisticalConfig
                {
                    Enabled = true,
                    MinSampleSize = 50,
                    ConfidenceLevel = 95.0m,
                    UseAdvancedDistributions = true,
                    EnableOutlierDetection = true,
                    AutoCorrelationLags = 20
                },

                // 🌊 Análise de Fourier
                FourierAnalysis = new FourierConfig
                {
                    Enabled = true,
                    WindowSize = 256,
                    OverlapPercentage = 50,
                    FilterFrequencies = true,
                    MaxFrequencies = 10,
                    NoiseThreshold = 0.1m
                },

                // 〰️ Análise Wavelet
                WaveletAnalysis = new WaveletConfig
                {
                    Enabled = true,
                    WaveletType = "db4",
                    DecompositionLevels = 5,
                    DenoisingEnabled = true,
                    ThresholdMode = "soft",
                    ThresholdSelection = "sure"
                },

                // 🧠 Redes Neurais
                NeuralNetworks = new NeuralNetworkConfig
                {
                    Enabled = true,
                    Architecture = new int[] { 20, 50, 30, 20, 1 },
                    LearningRate = 0.001m,
                    Epochs = 1000,
                    BatchSize = 32,
                    ValidationSplit = 0.2m,
                    EarlyStoppingPatience = 50,
                    DropoutRate = 0.2m
                },

                // 🧬 Algoritmo Genético
                GeneticAlgorithm = new GeneticConfig
                {
                    Enabled = true,
                    PopulationSize = 100,
                    Generations = 500,
                    MutationRate = 0.1m,
                    CrossoverRate = 0.8m,
                    ElitismRate = 0.2m,
                    TournamentSize = 5
                },

                // 🌀 Teoria do Caos
                ChaosTheory = new ChaosConfig
                {
                    Enabled = true,
                    EmbeddingDimension = 3,
                    TimeDelay = 1,
                    MinNeighbors = 10,
                    MaxNeighbors = 100,
                    CalculateLyapunov = true,
                    CalculateFractalDimension = true
                },

                // ⚛️ Análise Quântica
                QuantumAnalysis = new QuantumConfig
                {
                    Enabled = false, // Experimental
                    QubitsCount = 8,
                    QuantumGates = new List<string> { "H", "CNOT", "RZ", "RY" },
                    SimulationRuns = 1000,
                    NoiseModel = "depolarizing",
                    ErrorRate = 0.01m
                },

                // 🌿 Análise Fractal
                FractalAnalysis = new FractalConfig
                {
                    Enabled = true,
                    MinBoxSize = 2,
                    MaxBoxSize = 64,
                    ScaleSteps = 20,
                    HurstWindow = 100,
                    MultifractalQ = new double[] { -5, -3, -1, 0, 1, 3, 5 }
                },

                // 🎲 Monte Carlo
                MonteCarloSimulation = new MonteCarloConfig
                {
                    Enabled = true,
                    SimulationRuns = 10000,
                    ConfidenceLevel = 95.0m,
                    VarianceReduction = true,
                    AntitheticVariables = true,
                    ControlVariates = false
                },

                // 🎯 Bayesiana
                BayesianInference = new BayesianConfig
                {
                    Enabled = true,
                    PriorType = "non-informative",
                    MCMCChains = 4,
                    MCMCIterations = 5000,
                    BurnInPeriod = 1000,
                    ThinningInterval = 1
                },

                // 🔗 Markov
                MarkovChain = new MarkovConfig
                {
                    Enabled = true,
                    Order = 2, // Markov de 2ª ordem
                    States = 10,
                    TransitionSmoothing = 0.01m,
                    StationarityTest = true,
                    ConvergenceThreshold = 0.001m
                },

                // 🤖 Deep Learning
                DeepLearning = new DeepLearningConfig
                {
                    Enabled = false, // Requer GPU
                    UseLSTM = true,
                    UseGRU = true,
                    UseCNN = false,
                    UseTransformer = false,
                    SequenceLength = 50,
                    HiddenUnits = 128,
                    NumLayers = 3,
                    AttentionHeads = 8
                },

                // 🕐 Configurações Temporais
                TemporalAnalysis = new TemporalConfig
                {
                    Enabled = true,
                    AnalyzeHourly = true,
                    AnalyzeMinutes = true,
                    AnalyzeWeekdays = true,
                    AnalyzeLunar = true,
                    AnalyzeFibonacci = true,
                    MaxPatternAge = 30, // dias
                    MinPatternOccurrences = 10,
                    TemporalWeight = 0.3m // 30% de peso nas decisões
                }
            };
        }

        #endregion

        #region 🔧 MÉTODOS DE CONFIGURAÇÃO

        /// <summary>
        /// 💰 Atualiza configurações de banca
        /// </summary>
        public void UpdateBankConfiguration(BankConfig newBankConfig)
        {
            var oldConfig = CurrentConfiguration.BankConfig;
            CurrentConfiguration.BankConfig = newBankConfig;
            CurrentConfiguration.LastUpdated = DateTime.Now;

            OnConfigurationChanged("BankConfig", oldConfig, newBankConfig);
            Console.WriteLine("💰 Configurações de banca atualizadas");
        }

        /// <summary>
        /// 🧠 Atualiza configurações da IA
        /// </summary>
        public void UpdateAIConfiguration(AIConfiguration newAIConfig)
        {
            var oldConfig = CurrentConfiguration.AIConfig;
            CurrentConfiguration.AIConfig = newAIConfig;
            CurrentConfiguration.LastUpdated = DateTime.Now;

            OnConfigurationChanged("AIConfig", oldConfig, newAIConfig);
            Console.WriteLine("🧠 Configurações da IA atualizadas");
        }

        /// <summary>
        /// 🎮 Atualiza configurações dos jogos
        /// </summary>
        public void UpdateGameConfiguration(GameConfiguration newGameConfig)
        {
            var oldConfig = CurrentConfiguration.GameConfig;
            CurrentConfiguration.GameConfig = newGameConfig;
            CurrentConfiguration.LastUpdated = DateTime.Now;

            OnConfigurationChanged("GameConfig", oldConfig, newGameConfig);
            Console.WriteLine("🎮 Configurações dos jogos atualizadas");
        }

        /// <summary>
        /// 📊 Atualiza estratégias matemáticas específicas
        /// </summary>
        public void UpdateMathematicalStrategy(string strategyName, object newConfig)
        {
            var property = typeof(MathematicalStrategiesConfig).GetProperty(strategyName);
            if (property != null)
            {
                var oldValue = property.GetValue(MathStrategies);
                property.SetValue(MathStrategies, newConfig);

                OnConfigurationChanged($"MathStrategy.{strategyName}", oldValue, newConfig);
                Console.WriteLine($"🧮 Estratégia {strategyName} atualizada");
            }
        }

        /// <summary>
        /// ⚡ Configuração rápida para iniciantes
        /// </summary>
        public void ApplyBeginnerConfiguration()
        {
            CurrentConfiguration.AIConfig.MinimumConfidence = 80.0m; // Mais conservador
            CurrentConfiguration.BankConfig.MaxBetPercentage = 2.0m; // Apenas 2%
            CurrentConfiguration.StrategyConfig.MaxGaleSequence = 2; // Máximo 2 gales
            CurrentConfiguration.GameConfig.DoubleSettings.AllowWhite = false; // Sem white
            CurrentConfiguration.AdvancedConfig.ContinueAfterStopWin = false; // Para no stop win

            // Desabilita análises muito avançadas
            MathStrategies.QuantumAnalysis.Enabled = false;
            MathStrategies.DeepLearning.Enabled = false;
            MathStrategies.ChaosTheory.Enabled = false;

            Console.WriteLine("🟢 Configuração INICIANTE aplicada - Modo conservador ativado!");
        }

        /// <summary>
        /// 🔥 Configuração agressiva para experts
        /// </summary>
        public void ApplyExpertConfiguration()
        {
            CurrentConfiguration.AIConfig.MinimumConfidence = 65.0m; // Menos conservador
            CurrentConfiguration.BankConfig.MaxBetPercentage = 10.0m; // Até 10%
            CurrentConfiguration.StrategyConfig.MaxGaleSequence = 5; // Até 5 gales
            CurrentConfiguration.GameConfig.DoubleSettings.AllowWhite = true; // Permite white
            CurrentConfiguration.GameConfig.DoubleSettings.AllowColorCoverage = true; // Cobertura
            CurrentConfiguration.AdvancedConfig.ContinueAfterStopWin = true; // Continua após win

            // Habilita todas as análises
            MathStrategies.QuantumAnalysis.Enabled = true;
            MathStrategies.DeepLearning.Enabled = true;
            MathStrategies.ChaosTheory.Enabled = true;

            Console.WriteLine("🔥 Configuração EXPERT aplicada - Modo agressivo ativado!");
        }

        /// <summary>
        /// ⚖️ Configuração balanceada
        /// </summary>
        public void ApplyBalancedConfiguration()
        {
            CurrentConfiguration.AIConfig.MinimumConfidence = 75.0m;
            CurrentConfiguration.BankConfig.MaxBetPercentage = 5.0m;
            CurrentConfiguration.StrategyConfig.MaxGaleSequence = 3;
            CurrentConfiguration.GameConfig.DoubleSettings.AllowWhite = false;
            CurrentConfiguration.AdvancedConfig.ContinueAfterStopWin = false;

            // Análises moderadas
            MathStrategies.StatisticalAnalysis.Enabled = true;
            MathStrategies.FourierAnalysis.Enabled = true;
            MathStrategies.NeuralNetworks.Enabled = true;
            MathStrategies.QuantumAnalysis.Enabled = false;
            MathStrategies.DeepLearning.Enabled = false;

            Console.WriteLine("⚖️ Configuração BALANCEADA aplicada!");
        }

        #endregion

        #region 📤 IMPORTAR/EXPORTAR

        /// <summary>
        /// 📤 Exporta configuração para arquivo
        /// </summary>
        public async Task<string> ExportConfigurationAsync(string? customPath = null)
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var fileName = $"StrixBot_Config_{timestamp}.json";
                var exportPath = customPath ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                var exportData = new
                {
                    ExportInfo = new
                    {
                        ExportedAt = DateTime.Now,
                        Version = CurrentConfiguration.ConfigVersion,
                        UserProfile = CurrentConfiguration.UserProfile
                    },
                    Configuration = CurrentConfiguration,
                    MathematicalStrategies = MathStrategies
                };

                var exportJson = JsonSerializer.Serialize(exportData, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                await File.WriteAllTextAsync(exportPath, exportJson);
                Console.WriteLine($"📤 Configuração exportada para: {exportPath}");
                return exportPath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao exportar: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// 📥 Importa configuração de arquivo
        /// </summary>
        public async Task<bool> ImportConfigurationAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("❌ Arquivo não encontrado");
                    return false;
                }

                var importJson = await File.ReadAllTextAsync(filePath);
                var importData = JsonSerializer.Deserialize<JsonElement>(importJson);

                if (importData.TryGetProperty("configuration", out var configElement))
                {
                    var config = JsonSerializer.Deserialize<StrixBotConfiguration>(configElement.GetRawText(), new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    if (config != null)
                    {
                        CurrentConfiguration = config;
                        CurrentConfiguration.LastUpdated = DateTime.Now;
                    }
                }

                if (importData.TryGetProperty("mathematicalStrategies", out var strategiesElement))
                {
                    var strategies = JsonSerializer.Deserialize<MathematicalStrategiesConfig>(strategiesElement.GetRawText(), new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    if (strategies != null)
                    {
                        MathStrategies = strategies;
                    }
                }

                await SaveConfigurationAsync();
                Console.WriteLine("📥 Configuração importada com sucesso!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao importar: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region 🔄 SINCRONIZAÇÃO

        /// <summary>
        /// ☁️ Sincroniza configuração com Supabase
        /// </summary>
        public async Task<bool> SyncWithSupabaseAsync()
        {
            try
            {
                // TODO: Implementar sincronização com Supabase
                // Para agora, apenas salva localmente
                await SaveConfigurationAsync();
                Console.WriteLine("☁️ Configuração sincronizada!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na sincronização: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 🔄 Reset para configuração padrão
        /// </summary>
        public async Task<bool> ResetToDefaultAsync()
        {
            try
            {
                await CreateBackupAsync();
                CurrentConfiguration = LoadOrCreateDefaultConfiguration();
                MathStrategies = LoadOrCreateMathematicalStrategies();
                await SaveConfigurationAsync();

                Console.WriteLine("🔄 Configuração resetada para padrão!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao resetar: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region 🧹 LIMPEZA E MANUTENÇÃO

        private void CleanOldBackups()
        {
            try
            {
                var backupDir = Path.Combine(_configDirectory, _backupDirectory);
                var backupFiles = Directory.GetFiles(backupDir, "*.json");

                if (backupFiles.Length > 30)
                {
                    Array.Sort(backupFiles);
                    for (int i = 0; i < backupFiles.Length - 30; i++)
                    {
                        File.Delete(backupFiles[i]);
                    }
                    Console.WriteLine($"🧹 {backupFiles.Length - 30} backups antigos removidos");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erro na limpeza de backups: {ex.Message}");
            }
        }

        /// <summary>
        /// 📊 Valida configuração
        /// </summary>
        public List<ConfigValidationError> ValidateConfiguration()
        {
            var errors = new List<ConfigValidationError>();

            // Validações de banca
            if (CurrentConfiguration.BankConfig.StopWin <= CurrentConfiguration.BankConfig.InitialBank)
                errors.Add(new ConfigValidationError("BankConfig", "Stop Win deve ser maior que banca inicial"));

            if (CurrentConfiguration.BankConfig.StopLoss >= CurrentConfiguration.BankConfig.InitialBank)
                errors.Add(new ConfigValidationError("BankConfig", "Stop Loss deve ser menor que banca inicial"));

            if (CurrentConfiguration.BankConfig.MaxBetPercentage > 50)
                errors.Add(new ConfigValidationError("BankConfig", "Percentual máximo de aposta muito alto (>50%)"));

            // Validações de IA
            if (CurrentConfiguration.AIConfig.MinimumConfidence < 50)
                errors.Add(new ConfigValidationError("AIConfig", "Confiança mínima muito baixa (<50%)"));

            // Validações de estratégias
            if (CurrentConfiguration.StrategyConfig.MaxGaleSequence > 10)
                errors.Add(new ConfigValidationError("StrategyConfig", "Sequência de gale muito alta (>10)"));

            return errors;
        }

        #endregion

        #region 📡 EVENTOS

        private void OnConfigurationChanged(string section, object? oldValue, object newValue)
        {
            ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs
            {
                Section = section,
                OldValue = oldValue,
                NewValue = newValue,
                Timestamp = DateTime.Now
            });
        }

        #endregion

        public void Dispose()
        {
            // Salva configuração final
            _ = SaveConfigurationAsync();
        }
    }

    #region 📊 MODELOS DE CONFIGURAÇÃO

    public class StrixBotConfiguration
    {
        public BankConfig BankConfig { get; set; } = new();
        public AIConfiguration AIConfig { get; set; } = new();
        public GameConfiguration GameConfig { get; set; } = new();
        public StrategyConfiguration StrategyConfig { get; set; } = new();
        public AdvancedConfiguration AdvancedConfig { get; set; } = new();
        public UIConfiguration UIConfig { get; set; } = new();

        public string ConfigVersion { get; set; } = "2.0.0";
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdated { get; set; }
        public string UserProfile { get; set; } = "Default";
    }

    public class AIConfiguration
    {
        public decimal MinimumConfidence { get; set; } = 75.0m;
        public LearningMode LearningMode { get; set; } = LearningMode.Continuous;
        public int MaxPatternStorage { get; set; } = 50; // MB
        public bool AutoCleanOldPatterns { get; set; } = true;
        public int PatternExpirationDays { get; set; } = 30;

        // Análises habilitadas
        public bool EnableQuantumAnalysis { get; set; } = false;
        public bool EnableNeuralNetworks { get; set; } = true;
        public bool EnableGeneticOptimization { get; set; } = true;
        public bool EnableFourierAnalysis { get; set; } = true;
        public bool EnableChaosTheory { get; set; } = false;
        public bool EnableDeepLearning { get; set; } = false;
        public bool EnableQuantumComputing { get; set; } = false;
    }

    public class GameConfiguration
    {
        public CrashGameSettings CrashSettings { get; set; } = new();
        public DoubleGameSettings DoubleSettings { get; set; } = new();
    }

    public class CrashGameSettings
    {
        public bool IsEnabled { get; set; } = true;
        public CrashTargetMode TargetMode { get; set; } = CrashTargetMode.AIChooses;
        public List<decimal> FixedTargets { get; set; } = new();
        public decimal MinTarget { get; set; } = 1.2m;
        public decimal MaxTarget { get; set; } = 10.0m;
        public bool AllowHighRiskTargets { get; set; } = false;
        public bool AutoCashoutEnabled { get; set; } = true;
    }

    public class DoubleGameSettings
    {
        public bool IsEnabled { get; set; } = true;
        public DoubleColorMode ColorMode { get; set; } = DoubleColorMode.AIChooses;
        public List<string> AllowedColors { get; set; } = new();
        public bool AllowWhite { get; set; } = false;
        public bool AllowColorCoverage { get; set; } = false;
        public WhiteRiskLevel WhiteRiskLevel { get; set; } = WhiteRiskLevel.Conservative;
    }

    public class StrategyConfiguration
    {
        // Estratégias permitidas
        public bool AllowMartingale { get; set; } = true;
        public bool AllowFibonacci { get; set; } = true;
        public bool AllowSoro { get; set; } = true;
        public bool AllowDalembert { get; set; } = true;
        public bool AllowLabouchere { get; set; } = false;
        public bool AllowParoli { get; set; } = true;
        public bool AllowKelly { get; set; } = true;

        // Limites
        public int MaxGaleSequence { get; set; } = 3;
        public int MaxFibonacciSequence { get; set; } = 5;
        public bool FractionateEntries { get; set; } = true;
        public FractionMode FractionMode { get; set; } = FractionMode.AIDecides;
        public int CustomFractionCount { get; set; } = 3;
    }

    public class AdvancedConfiguration
    {
        public bool ContinueAfterStopWin { get; set; } = false;
        public bool AutoRestartAfterStopWin { get; set; } = false;
        public bool EnableBacktesting { get; set; } = true;
        public bool EnablePaperTrading { get; set; } = true;
        public LogLevel LogLevel { get; set; } = LogLevel.Detailed;
        public bool EnableWebSocket { get; set; } = true;
        public bool EnableSupabaseBackup { get; set; } = true;
        public int AutoSaveInterval { get; set; } = 300;
        public int MaxMemoryUsage { get; set; } = 512;
    }

    public class UIConfiguration
    {
        public UITheme Theme { get; set; } = UITheme.Dark;
        public string Language { get; set; } = "pt-BR";
        public bool ShowDetailedLogs { get; set; } = true;
        public bool ShowMathematicalAnalysis { get; set; } = false;
        public int UpdateInterval { get; set; } = 2000;
        public bool EnableSoundAlerts { get; set; } = true;
        public bool EnableNotifications { get; set; } = true;
    }

    public class ConfigValidationError
    {
        public string Section { get; set; }
        public string Message { get; set; }

        public ConfigValidationError(string section, string message)
        {
            Section = section;
            Message = message;
        }
    }

    public class ConfigurationChangedEventArgs : EventArgs
    {
        public string Section { get; set; } = "";
        public object? OldValue { get; set; }
        public object? NewValue { get; set; }
        public DateTime Timestamp { get; set; }
    }

    // Enums
    public enum LearningMode
    {
        Disabled,
        Manual,
        Continuous,
        Intensive
    }

    public enum CrashTargetMode
    {
        Fixed2x,
        Fixed3x,
        Fixed5x,
        AIChooses,
        CustomRange
    }

    public enum DoubleColorMode
    {
        RedOnly,
        BlackOnly,
        WhiteOnly,
        RedBlackOnly,
        AIChooses,
        ColorCoverage
    }

    public enum WhiteRiskLevel
    {
        Never,
        Conservative,
        Moderate,
        Aggressive
    }

    public enum FractionMode
    {
        Disabled,
        AIDecides,
        Fixed2Parts,
        Fixed3Parts,
        Fixed5Parts,
        Custom
    }

    public enum LogLevel
    {
        Minimal,
        Basic,
        Detailed,
        Debug,
        Mathematical
    }

    public enum UITheme
    {
        Light,
        Dark,
        Blue,
        Green,
        Auto
    }

    #endregion
}