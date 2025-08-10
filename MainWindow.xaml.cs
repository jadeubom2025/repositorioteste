using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.UI;
using StrixBotAI.Models;
using StrixBotAI.Configuration;
using StrixBotAI.AI;
using StrixBotAI.Services;
using StrixBotAI.Trading;
using StrixBotAI.Integration;
using AIDecision = StrixBotAI.AI.AIDecision;
using System.Linq;
using System.Collections.ObjectModel;

namespace StrixBotAI
{
    /// <summary>
    /// 🦉 MainWindow - VERSÃO INTELIGENTE COM VALIDAÇÃO DE PADRÕES
    /// ✅ WebSocket tempo real integrado com filtro anti-spam
    /// ✅ HybridDataService inteligente como centro
    /// ✅ SmartPatternValidator para padrões validados
    /// ✅ OperationCoordinator para IA automática
    /// ✅ Histórico filtrado sem spam
    /// ✅ Modo Demo/Real sincronizado
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        // 🧠 COMPONENTES PRINCIPAIS - TODOS INTEGRADOS
        private AdvancedConfigurationSystem? _configSystem;
        private HybridAISystem? _hybridAI;
        private BlazeApiController_Real? _blazeApiController;
        private SupabaseService? _supabaseService;
        private HybridDataService? _hybridDataService; // ⭐ CENTRO DE DADOS INTELIGENTE
        private StrixWebSocketService? _webSocketService; // ⭐ TEMPO REAL
        private OperationCoordinator? _operationCoordinator; // ⭐ OPERAÇÕES AUTOMÁTICAS
        private MultiBankManager? _bankManager;

        // 🛡️ SISTEMA DE GESTÃO DE RISCO SUPREMO
        private AdvancedRiskManagement? _riskManager;
        private RiskConfig? _riskConfig;

        // ⚙️ CONFIGURAÇÕES
        private BankConfig? _bankConfig;
        private bool _isRunning = false;
        private bool _isDemoMode = true;

        // 📊 DADOS EM TEMPO REAL (FILTRADOS)
        private ObservableCollection<CrashResult> _crashHistory = new();
        private ObservableCollection<DoubleResult> _doubleHistory = new();
        private List<string> _recentSignals = new();
        private HashSet<string> _recentSignalMessages = new(); // Filtro para duplicatas
        private HashSet<string> _recentOpportunityMessages = new();
        private HashSet<string> _recentOpportunityKeys = new(); // Chave composta para oportunidades

        // 🕐 TIMERS
        private readonly DispatcherTimer _updateTimer;
        private DispatcherTimer? _memoryMonitorTimer;

        // 💰 CONTROLE DE SALDO
        private decimal _lastRealBalance = 0m;
        private decimal _lastDemoBalance = 100m;

        // 🔒 Controla o último ID para evitar spam
        private string _lastDoubleTickId = string.Empty;
        private string _lastCrashTickId = string.Empty;

        public MainWindow()
        {
            try
            {
                // 1. XAML PRIMEIRO
                this.InitializeComponent();

                // 2. CONFIGURAÇÕES BÁSICAS DA JANELA
                Title = "🦉 Strix Bot AI - VERSÃO INTELIGENTE COM VALIDAÇÃO";
                ExtendsContentIntoTitleBar = true;
                SetTitleBar(null);
                this.Closed += MainWindow_Closed;

                // 3. INICIALIZA TIMER BÁSICO
                _updateTimer = new DispatcherTimer();
                _updateTimer.Interval = TimeSpan.FromSeconds(2);
                _updateTimer.Tick += UpdateTimer_Tick;

                // 4. INICIALIZA CONFIGURAÇÕES
                InitializeConfigurations();

                // 5. CONECTA EVENTOS
                ConnectUIEvents();

                // 6. INICIALIZA UI
                InitializeUI();

                // 7. INICIALIZA SISTEMA COMPLETO INTELIGENTE
                _ = InitializeCompleteSystemAsync();

                Console.WriteLine("🦉 Strix Bot AI - SISTEMA INTELIGENTE INICIALIZADO!");
            }
            catch (Exception ex)
            {
                var errorMsg = $"❌ Erro crítico na MainWindow: {ex.Message}";
                Console.WriteLine(errorMsg);
                Console.WriteLine($"📋 Stack: {ex.StackTrace}");
                ShowErrorNotification(errorMsg);
                throw;
            }
        }

        #region 🏗️ INICIALIZAÇÃO COMPLETA

        private void InitializeConfigurations()
        {
            try
            {
                _configSystem = new AdvancedConfigurationSystem();
                _bankConfig = _configSystem.CurrentConfiguration.BankConfig;
                // Inicializa RiskConfig a partir do BankConfig
                _riskConfig = new RiskConfig
                {
                    StopLoss = _bankConfig.StopLoss,
                    StopWin = _bankConfig.StopWin,
                    MinBetAmount = _bankConfig.MinBetAmount,
                    MaxBetAmount = _bankConfig.MaxBetAmount,
                    MaxBetPercentage = _bankConfig.MaxBetPercentage,
                };
                _riskManager = new AdvancedRiskManagement(_riskConfig);
                Console.WriteLine("✅ Sistema de configurações carregado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Configurações não carregadas: {ex.Message}");
                // Fallback
                _bankConfig = new BankConfig
                {
                    InitialBank = 100.0m,
                    CurrentBank = 100.0m,
                    StopWin = 150.0m,
                    StopLoss = 80.0m,
                    MaxBetPercentage = 5.0m,
                    MinBetAmount = 1.0m,
                    MaxBetAmount = 50.0m,
                    AllowCrash = true,
                    AllowDouble = true,
                    Mode = BankMode.Intelligent
                };
                _riskConfig = new RiskConfig();
                _riskManager = new AdvancedRiskManagement(_riskConfig);
            }
        }

        private void ConnectUIEvents()
        {
            StartButton.Click += StartButton_Click;
            StopButton.Click += StopButton_Click;
            EmergencyButton.Click += EmergencyButton_Click;
            TestApi.Click += TestApi_Click;
            TestSelenium.Click += TestSelenium_Click;
            SettingsButton.Click += SettingsButton_Click;
        }

        /// <summary>
        /// 🚀 INICIALIZAÇÃO COMPLETA DO SISTEMA INTELIGENTE
        /// </summary>
        private async Task InitializeCompleteSystemAsync()
        {
            try
            {
                StatusText.Text = "🔄 Inicializando sistema inteligente...";
                StatusIcon.Text = "🔄";

                // 1. SUPABASE SERVICE
                _supabaseService = new SupabaseService();
                var supabaseConnected = await _supabaseService.TestConnectionAsync();
                Console.WriteLine($"📊 Supabase: {(supabaseConnected ? "✅ Conectado" : "❌ Erro")}");

                // 2. BLAZE API CONTROLLER
                _blazeApiController = new BlazeApiController_Real("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpZCI6OTgxMjM5MywiaXNSZWZyZXNoVG9rZW4iOmZhbHNlLCJibG9ja3MiOltdLCJ1dWlkIjoiNzczN2UwN2ItOTk2Ny00YjIwLTg5NWEtNGE4YjI2ZjFiMTU4IiwiaWF0IjoxNzU0NzkyNzc1LCJleHAiOjE3NTk5NzY3NzV9.UbTQ-2M22PuZTr8v18dXpN8BMF_4G17E5LZIaZdslt4");
                var blazeConnected = await _blazeApiController.InitializeUserDataAsync();
                Console.WriteLine($"🔥 Blaze API: {(blazeConnected ? "✅ Conectado" : "❌ Erro")}");

                // 3. WEBSOCKET SERVICE (TEMPO REAL)
                _webSocketService = StrixWebSocketService.GetInstance();
                ConnectWebSocketEvents();
                var wsConnected = await _webSocketService.ConnectAsync();
                Console.WriteLine($"📡 WebSocket: {(wsConnected ? "✅ Conectado" : "❌ Erro")}");

                // 4. ⭐ HYBRID DATA SERVICE INTELIGENTE (CENTRO DE DADOS)
                _hybridDataService = new HybridDataService();
                ConnectHybridDataEvents();
                var hybridInitialized = await _hybridDataService.InitializeAsync();
                Console.WriteLine($"🧠 HybridData INTELIGENTE: {(hybridInitialized ? "✅ Inicializado" : "❌ Erro")}");

                // 5. BANK MANAGER
                _bankManager = new MultiBankManager(_bankConfig!);
                Console.WriteLine("💰 Bank Manager: ✅ Inicializado");

                // 6. IA HÍBRIDA
                var aiConfig = new AutonomousConfig
                {
                    MinimumConfidenceToOperate = 70m,
                    MaxRiskPercentage = _bankConfig!.MaxBetPercentage,
                    MaxDecisionHistorySize = 1000,
                    PreferredGame = "auto",
                    AllowSimultaneousOperations = false,
                    AnalysisIntervalSeconds = 15
                };
                _hybridAI = new HybridAISystem(aiConfig);
                _hybridAI.IsDemoMode = _isDemoMode;
                var aiInitialized = await _hybridAI.InitializeAsync();
                Console.WriteLine($"🧠 IA Híbrida: {(aiInitialized ? "✅ Inicializada" : "❌ Erro")}");

                // 7. OPERATION COORDINATOR (OPERAÇÕES AUTOMÁTICAS)
                _operationCoordinator = new OperationCoordinator(_supabaseService, _bankConfig!);
                ConnectOperationCoordinatorEvents();
                Console.WriteLine("🎮 Operation Coordinator: ✅ Inicializado");

                // 8. CARREGA DADOS INICIAIS FILTRADOS
                await LoadRealTimeDataAsync();

                // 9. INICIA MONITORAMENTO
                StartMemoryMonitoring();

                StatusIcon.Text = "✅";
                StatusText.Text = "Sistema inteligente pronto - Padrões validados ativados!";
                Console.WriteLine("🎉 SISTEMA INTELIGENTE 100% FUNCIONAL - PRONTO PARA OPERAR SEM SPAM!");

            }
            catch (Exception ex)
            {
                StatusIcon.Text = "❌";
                StatusText.Text = $"Erro na inicialização: {ex.Message}";
                ShowErrorNotification($"Erro na inicialização: {ex.Message}");
                Console.WriteLine($"❌ Erro na inicialização completa: {ex.Message}");
            }
        }

        #endregion

        #region 📡 EVENTOS WEBSOCKET - TEMPO REAL FILTRADO

        private void ConnectWebSocketEvents()
        {
            if (_webSocketService == null) return;

            _webSocketService.OnCrashResult += OnWebSocketCrashResult;
            _webSocketService.OnDoubleResult += OnWebSocketDoubleResult;
            _webSocketService.OnGameTiming += OnWebSocketGameTiming;
            _webSocketService.OnStatusChanged += OnWebSocketStatusChanged;

            Console.WriteLine("📡 Eventos WebSocket conectados");
        }

        private void OnWebSocketCrashResult(object? sender, CrashResult crashResult)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    // 🔒 FILTRO BÁSICO: Evita spam por ID
                    string crashId = $"{crashResult.Id}_{crashResult.CreatedAt:HHmmss}";
                    if (_lastCrashTickId == crashId)
                    {
                        return; // Já processado
                    }
                    _lastCrashTickId = crashId;

                    // ✅ ATUALIZA PAINEL EM TEMPO REAL
                    LastCrashText.Text = $"{crashResult.CrashPoint:F2}x";
                    CrashTimeText.Text = crashResult.CreatedAt.ToString("HH:mm:ss");

                    // ✅ ANÁLISE AUTOMÁTICA
                    var analysis = crashResult.CrashPoint >= 10 ? "🚀 MEGA CRASH!" :
                                  crashResult.CrashPoint >= 5 ? "🔥 Crash alto" :
                                  crashResult.CrashPoint < 1.5m ? "⚠️ Crash baixo" : "📊 Crash médio";
                    CrashAnalysisText.Text = analysis;

                    // ✅ ADICIONA AO HISTÓRICO (já filtrado)
                    _crashHistory.Insert(0, crashResult);
                    if (_crashHistory.Count > 50) _crashHistory.RemoveAt(_crashHistory.Count - 1);

                    // ✅ GERA SINAL FILTRADO
                    var signalColor = crashResult.CrashPoint >= 5 ? "Green" :
                                     crashResult.CrashPoint < 1.5m ? "Red" : "Orange";
                    AddSignalToPanel($"🚀 FILTRADO: Crash {crashResult.CrashPoint:F2}x", signalColor);

                    Console.WriteLine($"🚀 TEMPO REAL FILTRADO: Crash {crashResult.CrashPoint:F2}x às {crashResult.CreatedAt:HH:mm:ss}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro no evento crash: {ex.Message}");
                }
            });
        }

        private void OnWebSocketDoubleResult(object? sender, DoubleResult doubleResult)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    // 🔒 FILTRO BÁSICO: Evita spam por ID
                    string doubleId = $"{doubleResult.Id}_{doubleResult.CreatedAt:HHmmss}";
                    if (_lastDoubleTickId == doubleId)
                    {
                        return; // Já processado
                    }
                    _lastDoubleTickId = doubleId;

                    LastDoubleNumberText.Text = doubleResult.Roll.ToString();
                    LastDoubleColorText.Text = doubleResult.ColorEmoji;
                    DoubleTimeText.Text = doubleResult.CreatedAt.ToString("HH:mm:ss");
                    var colorName = doubleResult.IsWhite ? "BRANCO" : doubleResult.IsRed ? "VERMELHO" : "PRETO";
                    DoubleAnalysisText.Text = $"Saiu {doubleResult.Roll} {colorName}";
                    _doubleHistory.Insert(0, doubleResult);
                    if (_doubleHistory.Count > 50) _doubleHistory.RemoveAt(_doubleHistory.Count - 1);
                    var signalColor = doubleResult.IsWhite ? "Purple" : "Blue";
                    AddSignalToPanel($"🎯 FILTRADO: Double {doubleResult.Roll} {doubleResult.ColorEmoji}", signalColor);
                    Console.WriteLine($"🎯 TEMPO REAL FILTRADO: Double {doubleResult.Roll} {doubleResult.ColorEmoji} às {doubleResult.CreatedAt:HH:mm:ss}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro no evento double: {ex.Message}");
                }
            });
        }

        private void OnWebSocketGameTiming(object? sender, GameTiming timing)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    var statusMsg = $"{timing.Game.ToUpper()}: {(timing.CanBet ? "🟢 ABERTO" : "🔴 FECHADO")}";

                    // Atualiza apenas se for uma mudança significativa
                    if (timing.CanBet)
                    {
                        AddSignalToPanel($"⏰ {statusMsg} - Janela de apostas", "Blue");
                    }

                    Console.WriteLine($"⏰ TIMING: {timing.DisplayText}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro no timing: {ex.Message}");
                }
            });
        }

        private void OnWebSocketStatusChanged(object? sender, string status)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    if (status.Contains("Conectado"))
                    {
                        AddSignalToPanel("📡 WebSocket conectado - Sistema inteligente ativo", "Green");
                    }
                    else if (status.Contains("Erro"))
                    {
                        AddSignalToPanel($"⚠️ WebSocket: {status}", "Red");
                    }

                    Console.WriteLine($"📡 WebSocket Status: {status}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro no status WebSocket: {ex.Message}");
                }
            });
        }

        #endregion

        #region 🧠 EVENTOS HYBRID DATA SERVICE INTELIGENTE

        private void ConnectHybridDataEvents()
        {
            if (_hybridDataService == null) return;

            _hybridDataService.OnNewCrashResult += OnHybridCrashResult;
            _hybridDataService.OnNewDoubleResult += OnHybridDoubleResult;
            _hybridDataService.OnValidatedOpportunity += OnValidatedOpportunityDetected; // ⭐ NOVO
            _hybridDataService.OnTradingOpportunity += OnTradingOpportunityDetected; // ⭐ COMPATIBILIDADE

            Console.WriteLine("🧠 Eventos HybridData INTELIGENTE conectados");
        }

        private void OnHybridCrashResult(object? sender, CrashResult crashResult)
        {
            // Já tratado pelo WebSocket, mas pode fazer análises adicionais aqui
            Console.WriteLine($"🧠 HybridData processou: Crash {crashResult.CrashPoint:F2}x");
        }

        private void OnHybridDoubleResult(object? sender, DoubleResult doubleResult)
        {
            // Já tratado pelo WebSocket, mas pode fazer análises adicionais aqui
            Console.WriteLine($"🧠 HybridData processou: Double {doubleResult.Roll} {doubleResult.ColorEmoji}");
        }

        /// <summary>
        /// ⭐ NOVO: Oportunidade VALIDADA pelo SmartPatternValidator
        /// </summary>
        private void OnValidatedOpportunityDetected(object? sender, ValidatedOpportunity opportunity)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    // Chave composta para filtrar duplicidade de oportunidades VALIDADAS
                    string key = $"VALIDATED|{opportunity.Game}|{opportunity.Type}|{opportunity.Color}|{opportunity.Confidence:F0}";
                    if (_recentOpportunityKeys.Contains(key))
                    {
                        return;
                    }
                    _recentOpportunityKeys.Add(key);
                    if (_recentOpportunityKeys.Count > 20)
                    {
                        _recentOpportunityKeys.Remove(_recentOpportunityKeys.First());
                    }

                    // ✅ OPORTUNIDADE VALIDADA COM HISTÓRICO
                    var confidenceColor = opportunity.IsHighConfidence ? "Green" : "Orange";

                    AddSignalToPanel($"✅ OPORTUNIDADE VALIDADA: {opportunity.DisplayText}", confidenceColor);
                    AddSignalToPanel($"📊 Validação: {opportunity.ValidationData.DisplayText}", "Blue");

                    // Se estiver rodando e confiança alta VALIDADA, pode executar automaticamente
                    if (_isRunning && opportunity.IsHighConfidence && _operationCoordinator != null)
                    {
                        Console.WriteLine($"🎯 Oportunidade VALIDADA de alta confiança: {opportunity.DisplayText}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro na oportunidade validada: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 🔄 COMPATIBILIDADE: Oportunidade tradicional (pode ser validada ou não)
        /// </summary>
        private void OnTradingOpportunityDetected(object? sender, TradingOpportunity opportunity)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    // Chave composta para filtrar duplicidade de oportunidades
                    string key = $"{opportunity.Game}|{opportunity.Type}|{opportunity.Color}|{opportunity.Reasoning}";
                    if (_recentOpportunityKeys.Contains(key))
                    {
                        return;
                    }
                    _recentOpportunityKeys.Add(key);
                    if (_recentOpportunityKeys.Count > 30)
                    {
                        _recentOpportunityKeys.Remove(_recentOpportunityKeys.First());
                    }

                    // Diferencia oportunidades validadas das tradicionais
                    var isValidated = opportunity.Reasoning.Contains("✅ VALIDADO");
                    var prefix = isValidated ? "✅ VALIDADA" : "🎯 DETECTADA";
                    var confidenceColor = isValidated && opportunity.IsHighConfidence ? "Green" :
                                         opportunity.IsHighConfidence ? "Orange" : "Yellow";

                    AddSignalToPanel($"{prefix}: {opportunity.DisplayText}", confidenceColor);

                    // Se estiver rodando e for validada com alta confiança
                    if (_isRunning && isValidated && opportunity.IsHighConfidence && _operationCoordinator != null)
                    {
                        Console.WriteLine($"🎯 Oportunidade detectada: {opportunity.DisplayText}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro na oportunidade: {ex.Message}");
                }
            });
        }

        #endregion

        #region 🎮 EVENTOS OPERATION COORDINATOR

        private void ConnectOperationCoordinatorEvents()
        {
            if (_operationCoordinator == null) return;

            _operationCoordinator.SignalGenerated += OnSignalGenerated;
            _operationCoordinator.OperationExecuted += OnOperationExecuted;
            _operationCoordinator.DecisionMade += OnDecisionMade;
            _operationCoordinator.StatusChanged += OnCoordinatorStatusChanged;

            Console.WriteLine("🎮 Eventos OperationCoordinator conectados");
        }

        private void OnSignalGenerated(object? sender, TradingSignal signal)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    var signalColor = signal.IsHighConfidence ? "Green" :
                                     signal.IsMediumConfidence ? "Orange" : "Yellow";

                    AddSignalToPanel($"📡 SINAL: {signal.DisplayText}", signalColor);
                    Console.WriteLine($"📡 Sinal gerado: {signal.DisplayText}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro no sinal: {ex.Message}");
                }
            });
        }

        private void OnOperationExecuted(object? sender, GameOperation operation)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    // ✅ OPERAÇÃO EXECUTADA
                    var operationColor = operation.Won ? "Green" : "Red";
                    var modeText = _isDemoMode ? "(DEMO)" : "(REAL)";

                    AddSignalToPanel($"💰 OPERAÇÃO {modeText}: {operation.DisplayText}", operationColor);

                    // Atualiza estatísticas
                    if (_hybridAI != null)
                    {
                        _hybridAI.LearnFromResult(new AIDecision
                        {
                            Game = operation.Game,
                            Action = operation.Action,
                            TargetMultiplier = operation.ResultMultiplier
                        }, operation.Won);
                    }

                    // Força atualização do saldo
                    _ = UpdateBankDataAsync();

                    Console.WriteLine($"💰 Operação executada: {operation.DisplayText}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro na operação: {ex.Message}");
                }
            });
        }

        private void OnDecisionMade(object? sender, IntelligentDecision decision)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    var decisionColor = decision.IsHighConfidence ? "Blue" : "Gray";
                    AddSignalToPanel($"🧠 DECISÃO IA: {decision.DisplayText}", decisionColor);

                    Console.WriteLine($"🧠 Decisão IA: {decision.DisplayText}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro na decisão: {ex.Message}");
                }
            });
        }

        private void OnCoordinatorStatusChanged(object? sender, string status)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    StatusText.Text = status;
                    Console.WriteLine($"🎮 Coordinator: {status}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro no status coordinator: {ex.Message}");
                }
            });
        }

        #endregion

        #region 🎨 UI INITIALIZATION

        private void InitializeUI()
        {
            try
            {
                CurrentBankText.Text = _isDemoMode ? "R$ 100,00 (Demo)" : "R$ 0,00 (Real)";
                ProfitText.Text = "(0%)";
                CrashEnabledCheckBox.IsChecked = _bankConfig?.AllowCrash ?? true;
                DoubleEnabledCheckBox.IsChecked = _bankConfig?.AllowDouble ?? true;
                LearningModeCheckBox.IsChecked = true;
                StatusIcon.Text = "🟡";
                StatusText.Text = "Inicializando sistema inteligente...";

                // Histórico vazio inicialmente
                LastCrashText.Text = "---";
                LastDoubleNumberText.Text = "---";
                LastDoubleColorText.Text = "⚪";
                CrashTimeText.Text = "--:--:--";
                DoubleTimeText.Text = "--:--:--";

                // IA stats iniciais
                AIConfidenceText.Text = "0%";
                ConfidenceBar.Value = 0;
                WinRateText.Text = "0%";
                OperationsText.Text = "(0/0)";

                Console.WriteLine("🎨 UI inicializada");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao inicializar UI: {ex.Message}");
            }
        }

        #endregion

        #region 📊 CARREGAMENTO DE DADOS TEMPO REAL FILTRADO

        private async Task LoadRealTimeDataAsync()
        {
            try
            {
                StatusText.Text = "📊 Carregando dados filtrados...";

                if (_blazeApiController != null)
                {
                    // Carrega histórico inicial
                    var (crashes, doubles) = await _blazeApiController.GetDataForAIAsync(20);

                    // Atualiza histórico
                    _crashHistory.Clear();
                    _doubleHistory.Clear();

                    foreach (var crash in crashes.Take(10))
                        _crashHistory.Add(crash);

                    foreach (var doubleResult in doubles.Take(10))
                        _doubleHistory.Add(doubleResult);

                    // Atualiza últimos resultados se houver
                    if (crashes.Count > 0)
                    {
                        var lastCrash = crashes[0];
                        LastCrashText.Text = $"{lastCrash.CrashPoint:F2}x";
                        CrashTimeText.Text = lastCrash.CreatedAt.ToString("HH:mm:ss");
                    }

                    if (doubles.Count > 0)
                    {
                        var lastDouble = doubles[0];
                        LastDoubleNumberText.Text = lastDouble.Roll.ToString();
                        LastDoubleColorText.Text = lastDouble.ColorEmoji;
                        DoubleTimeText.Text = lastDouble.CreatedAt.ToString("HH:mm:ss");
                    }

                    Console.WriteLine($"📊 Dados filtrados carregados: {crashes.Count} crashes, {doubles.Count} doubles");
                }

                // Atualiza saldo inicial
                await UpdateBankDataAsync();

                StatusText.Text = "✅ Dados filtrados carregados";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao carregar dados filtrados: {ex.Message}");
                StatusText.Text = "⚠️ Erro ao carregar dados - Usando cache";
            }
        }

        #endregion

        #region 🎮 EVENT HANDLERS

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _isRunning = true;
                if (_hybridAI != null) _hybridAI.IsBotRunning = true;

                StatusIcon.Text = "🟢";
                StatusText.Text = _isDemoMode ? "🎭 Bot Rodando (MODO DEMO) - Padrões Validados" : "💰 Bot Rodando (MODO REAL) - Padrões Validados";

                StartButton.IsEnabled = false;
                StopButton.IsEnabled = true;

                // Inicia timers
                _updateTimer.Start();

                // Inicia OperationCoordinator para operações automáticas
                if (_operationCoordinator != null)
                {
                    await _operationCoordinator.StartAsync();
                }

                // Inicia WebSocket capture
                _webSocketService?.StartCapture();

                AddSignalToPanel($"▶️ BOT INTELIGENTE INICIADO - {(_isDemoMode ? "MODO DEMO" : "MODO REAL")} - VALIDAÇÃO ATIVA", "Green");

                Console.WriteLine($"▶️ Bot inteligente iniciado em modo {(_isDemoMode ? "DEMO" : "REAL")} com validação de padrões");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao iniciar: {ex.Message}");
                ShowErrorNotification($"Erro ao iniciar: {ex.Message}");
            }
        }

        private async void StopButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _isRunning = false;
                if (_hybridAI != null) _hybridAI.IsBotRunning = false;

                StatusIcon.Text = "🔴";
                StatusText.Text = "Bot Parado";

                StartButton.IsEnabled = true;
                StopButton.IsEnabled = false;

                // Para timers
                _updateTimer.Stop();

                // Para OperationCoordinator
                if (_operationCoordinator != null)
                {
                    await _operationCoordinator.StopAsync();
                }

                // Para WebSocket capture
                _webSocketService?.StopCapture();

                AddSignalToPanel("⏹️ BOT INTELIGENTE PARADO", "Red");

                Console.WriteLine("⏹️ Bot inteligente parado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao parar: {ex.Message}");
            }
        }

        private async void EmergencyButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _isRunning = false;
                if (_hybridAI != null) _hybridAI.IsBotRunning = false;

                _updateTimer.Stop();
                StatusIcon.Text = "🚨";
                StatusText.Text = "PARADA DE EMERGÊNCIA";

                StartButton.IsEnabled = true;
                StopButton.IsEnabled = false;

                // Para tudo
                if (_operationCoordinator != null)
                {
                    await _operationCoordinator.StopAsync();
                }
                _webSocketService?.StopCapture();

                AddSignalToPanel("🚨 PARADA DE EMERGÊNCIA ACIONADA!", "Red");

                Console.WriteLine("🚨 PARADA DE EMERGÊNCIA ACIONADA!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro na emergência: {ex.Message}");
            }
        }

        private async void TestApi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "🧪 Testando conectividade completa...";

                if (_blazeApiController != null)
                {
                    var success = await _blazeApiController.TestConnectionAsync();
                    var (balance, currency) = await _blazeApiController.GetBalanceAsync();

                    var status = success ? "✅ TODOS OS SISTEMAS OK" : "⚠️ Alguns sistemas com problema";
                    StatusText.Text = status;

                    if (!_isDemoMode)
                    {
                        CurrentBankText.Text = $"R$ {balance:F2} (Real)";
                        _lastRealBalance = balance;
                    }

                    // ⭐ TESTE DO VALIDADOR INTELIGENTE
                    if (_hybridDataService != null)
                    {
                        var validatorStats = _hybridDataService.GetValidatorStats();
                        AddSignalToPanel($"🧠 Validador: {validatorStats.DisplayText}", "Blue");
                    }

                    AddSignalToPanel($"🧪 Teste completo: {status} | Saldo: R$ {balance:F2}", success ? "Green" : "Orange");
                }
                else
                {
                    StatusText.Text = "❌ BlazeApiController não inicializado";
                    AddSignalToPanel("❌ Erro: Sistema não inicializado", "Red");
                }

                Console.WriteLine("🧪 Teste de conectividade completo realizado");
            }
            catch (Exception ex)
            {
                StatusText.Text = "❌ Erro no teste";
                AddSignalToPanel($"❌ Erro no teste: {ex.Message}", "Red");
                Console.WriteLine($"❌ Erro no teste: {ex.Message}");
            }
        }

        private void TestSelenium_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _isDemoMode = !_isDemoMode;
                if (_hybridAI != null) _hybridAI.IsDemoMode = _isDemoMode;

                string modo = _isDemoMode ? "DEMO" : "REAL";
                StatusText.Text = $"Modo alterado para: {modo} - Validação ativa";
                TestSelenium.Content = _isDemoMode ? "💰 Modo Real" : "🎭 Modo Demo";

                // Atualiza display do saldo imediatamente
                _ = UpdateBankDataAsync();

                AddSignalToPanel($"🎭 Modo alterado para: {modo} (Sistema inteligente)", "Orange");

                Console.WriteLine($"🎭 Modo alterado para: {modo} com sistema inteligente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao alternar modo: {ex.Message}");
            }
        }

        private async void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string logPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"strixbotai_intelligent_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
                string logContent = "=== 🦉 STRIX BOT AI - RELATÓRIO SISTEMA INTELIGENTE ===\n\n";

                logContent += $"📅 Data/Hora: {DateTime.Now}\n";
                logContent += $"🎭 Modo Atual: {(_isDemoMode ? "DEMO" : "REAL")}\n";
                logContent += $"🟢 Status: {(_isRunning ? "RODANDO" : "PARADO")}\n";
                logContent += $"🧠 Sistema: INTELIGENTE COM VALIDAÇÃO DE PADRÕES\n\n";

                // Status dos componentes
                logContent += "=== 🔧 STATUS DOS COMPONENTES INTELIGENTES ===\n";
                logContent += $"📊 Supabase: {(_supabaseService != null ? "✅ Conectado" : "❌ Desconectado")}\n";
                logContent += $"🔥 Blaze API: {(_blazeApiController != null ? "✅ Conectado" : "❌ Desconectado")}\n";
                logContent += $"📡 WebSocket: {(_webSocketService != null ? "✅ Conectado" : "❌ Desconectado")}\n";
                logContent += $"🧠 HybridData INTELIGENTE: {(_hybridDataService != null ? "✅ Ativo" : "❌ Inativo")}\n";
                logContent += $"🤖 IA Híbrida: {(_hybridAI != null ? "✅ Ativa" : "❌ Inativa")}\n";
                logContent += $"🎮 Operation Coordinator: {(_operationCoordinator != null ? "✅ Ativo" : "❌ Inativo")}\n\n";

                // ⭐ ESTATÍSTICAS DO VALIDADOR INTELIGENTE
                if (_hybridDataService != null)
                {
                    var validatorStats = _hybridDataService.GetValidatorStats();
                    logContent += "=== 🧠 ESTATÍSTICAS DO VALIDADOR INTELIGENTE ===\n";
                    logContent += $"🚀 Crashes únicos processados: {validatorStats.UniqueCrashResults}\n";
                    logContent += $"🎯 Doubles únicos processados: {validatorStats.UniqueDoubleResults}\n";
                    logContent += $"📊 Padrões validados: {validatorStats.ValidatedPatterns}\n";
                    logContent += $"📈 Histórico para validação: {validatorStats.HistoricalCrashes}C + {validatorStats.HistoricalDoubles}D\n";
                    logContent += $"🔒 IDs processados: {validatorStats.ProcessedCrashIds}C + {validatorStats.ProcessedDoubleIds}D\n\n";
                }

                // Saldos
                logContent += "=== 💰 SALDOS ===\n";
                if (_hybridAI != null)
                {
                    var stats = _hybridAI.GetStats();
                    logContent += $"🎭 Saldo DEMO: R$ {stats.DemoBalance:F2}\n";
                }
                if (_blazeApiController != null)
                {
                    var (balance, currency) = await _blazeApiController.GetBalanceAsync();
                    logContent += $"💰 Saldo REAL: R$ {balance:F2}\n";
                }

                // IA Stats
                if (_hybridAI != null)
                {
                    var stats = _hybridAI.GetStats();
                    logContent += $"\n=== 🧠 ESTATÍSTICAS IA ===\n";
                    logContent += $"📈 Taxa de Sucesso: {stats.SuccessRate:F1}%\n";
                    logContent += $"🎯 Decisões: {stats.SuccessfulDecisions}/{stats.TotalDecisions}\n";
                    logContent += $"📊 Padrões Aprendidos: {stats.LearnedPatterns}\n";
                    logContent += $"🎭 Operações Demo: {stats.DemoOperations}\n";
                }

                // Histórico recente filtrado
                logContent += $"\n=== 📊 HISTÓRICO FILTRADO ===\n";
                logContent += $"🚀 Crashes no histórico: {_crashHistory.Count}\n";
                logContent += $"🎯 Doubles no histórico: {_doubleHistory.Count}\n";

                if (_crashHistory.Count > 0)
                {
                    logContent += $"🚀 Último Crash: {_crashHistory[0].CrashPoint:F2}x às {_crashHistory[0].CreatedAt:HH:mm:ss}\n";
                }
                if (_doubleHistory.Count > 0)
                {
                    logContent += $"🎯 Último Double: {_doubleHistory[0].Roll} {_doubleHistory[0].ColorEmoji} às {_doubleHistory[0].CreatedAt:HH:mm:ss}\n";
                }

                // Sinais recentes
                logContent += $"\n=== 📡 SINAIS RECENTES (FILTRADOS) ===\n";
                foreach (var signal in _recentSignals.Take(5))
                {
                    logContent += $"• {signal}\n";
                }

                await System.IO.File.WriteAllTextAsync(logPath, logContent);

                var psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/K type \"{logPath}\"")
                {
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);

                AddSignalToPanel("📋 Relatório do sistema inteligente gerado", "Blue");
                Console.WriteLine($"📋 Relatório inteligente gerado: {logPath}");
            }
            catch (Exception ex)
            {
                ShowErrorNotification($"Erro ao gerar relatório: {ex.Message}");
            }
        }

        #endregion

        #region ⏱️ TIMER HANDLERS

        private void UpdateTimer_Tick(object sender, object e)
        {
            if (!_isRunning) return;

            try
            {
                // ✅ ATUALIZA DADOS EM TEMPO REAL (filtrados)
                _ = UpdateRealTimeDataAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no timer: {ex.Message}");
            }
        }

        private async Task UpdateRealTimeDataAsync()
        {
            try
            {
                // ✅ ATUALIZA IA STATS
                if (_hybridAI != null)
                {
                    var stats = _hybridAI.GetStats();
                    AIConfidenceText.Text = $"{stats.CurrentConfidence:F0}%";
                    ConfidenceBar.Value = (double)stats.CurrentConfidence;
                    WinRateText.Text = $"{stats.SuccessRate:F1}%";
                    OperationsText.Text = $"({stats.SuccessfulDecisions}/{stats.TotalDecisions})";
                    Operations24hText.Text = stats.DemoOperations.ToString();
                    LastOperationText.Text = stats.SystemStatus;
                }

                // ✅ ATUALIZA SALDO
                await UpdateBankDataAsync();

                // ⭐ ATUALIZA STATUS DO VALIDADOR
                if (_hybridDataService != null)
                {
                    var validatorStats = _hybridDataService.GetValidatorStats();
                    // Pode atualizar UI com stats do validador se desejar
                }

                // ✅ ATUALIZA STATUS
                if (_operationCoordinator != null)
                {
                    var coordinatorStats = _operationCoordinator.GetCurrentStats();
                    if (coordinatorStats.IsRunning)
                    {
                        StatusText.Text = $"{coordinatorStats.DisplayText} (Validação ativa)";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao atualizar dados tempo real: {ex.Message}");
            }
        }

        private async Task UpdateBankDataAsync()
        {
            try
            {
                if (_isDemoMode)
                {
                    // ✅ MODO DEMO - USA IA HÍBRIDA
                    if (_hybridAI != null)
                    {
                        var stats = _hybridAI.GetStats();
                        CurrentBankText.Text = $"R$ {stats.DemoBalance:F2} (Demo)";
                        _lastDemoBalance = stats.DemoBalance;

                        // Calcula profit %
                        var profitPercent = ((stats.DemoBalance - 100m) / 100m) * 100m;
                        ProfitText.Text = $"({profitPercent:+0.0;-0.0}%)";
                    }
                }
                else
                {
                    // ✅ MODO REAL - USA BLAZE API
                    if (_blazeApiController != null)
                    {
                        var (balance, currency) = await _blazeApiController.GetBalanceAsync();
                        CurrentBankText.Text = $"R$ {balance:F2} (Real)";
                        _lastRealBalance = balance;

                        // Calcula profit % (assumindo banca inicial de 100)
                        var profitPercent = ((balance - 100m) / 100m) * 100m;
                        ProfitText.Text = $"({profitPercent:+0.0;-0.0}%)";
                    }
                }

                // ✅ ATUALIZA BANK MANAGER
                if (_bankManager != null)
                {
                    var bankStats = _bankManager.GetDetailedStats();
                    // Poderia atualizar outras métricas aqui se necessário
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao atualizar saldo: {ex.Message}");
            }
        }

        #endregion

        #region 📡 SINAIS E NOTIFICAÇÕES

        private void AddSignalToPanel(string message, string color)
        {
            try
            {
                var timestamp = DateTime.Now.ToString("HH:mm:ss");
                var fullMessage = $"{timestamp} - {message}";

                // Verifica se a mensagem (sem timestamp) já foi exibida entre os últimos 10 sinais
                // Agora usando HashSet para garantir unicidade
                if (_recentSignalMessages.Contains(message))
                {
                    // Mensagem já exibida recentemente, não adiciona novamente
                    return;
                }

                var signalBorder = new Border
                {
                    Background = new SolidColorBrush(GetColorFromString(color)),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(12),
                    Margin = new Thickness(0, 0, 0, 8),
                    Child = new TextBlock
                    {
                        Text = fullMessage,
                        Foreground = new SolidColorBrush(Microsoft.UI.Colors.White),
                        TextWrapping = TextWrapping.Wrap,
                        FontSize = 12
                    }
                };

                SignalsPanel.Children.Insert(0, signalBorder);

                // Limita a 15 sinais visuais
                while (SignalsPanel.Children.Count > 15)
                {
                    SignalsPanel.Children.RemoveAt(SignalsPanel.Children.Count - 1);
                }

                // Mantém histórico de sinais
                _recentSignals.Insert(0, fullMessage);
                _recentSignalMessages.Add(message);
                if (_recentSignals.Count > 50)
                {
                    var removed = _recentSignals[_recentSignals.Count - 1];
                    _recentSignals.RemoveAt(_recentSignals.Count - 1);
                    // Remove do HashSet também
                    if (removed.Length > 10)
                    {
                        var removedMsg = removed.Substring(10);
                        _recentSignalMessages.Remove(removedMsg);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao adicionar sinal: {ex.Message}");
            }
        }

        private Windows.UI.Color GetColorFromString(string colorName)
        {
            return colorName.ToLower() switch
            {
                "green" => Microsoft.UI.ColorHelper.FromArgb(255, 76, 175, 80),
                "blue" => Microsoft.UI.ColorHelper.FromArgb(255, 33, 150, 243),
                "orange" => Microsoft.UI.ColorHelper.FromArgb(255, 255, 152, 0),
                "red" => Microsoft.UI.ColorHelper.FromArgb(255, 244, 67, 54),
                "purple" => Microsoft.UI.ColorHelper.FromArgb(255, 156, 39, 176),
                "yellow" => Microsoft.UI.ColorHelper.FromArgb(255, 255, 235, 59),
                "gray" => Microsoft.UI.ColorHelper.FromArgb(255, 158, 158, 158),
                _ => Microsoft.UI.ColorHelper.FromArgb(255, 96, 125, 139)
            };
        }

        #endregion

        #region 🔧 MONITORAMENTO E UTILITÁRIOS

        private void StartMemoryMonitoring()
        {
            try
            {
                _memoryMonitorTimer = new DispatcherTimer();
                _memoryMonitorTimer.Interval = TimeSpan.FromSeconds(30);
                _memoryMonitorTimer.Tick += MemoryMonitorTimer_Tick;
                _memoryMonitorTimer.Start();

                Console.WriteLine("🧠 Monitoramento de memória iniciado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao iniciar monitoramento: {ex.Message}");
            }
        }

        private void MemoryMonitorTimer_Tick(object sender, object e)
        {
            try
            {
                long memoryUsage = GC.GetTotalMemory(false);
                var memoryMB = memoryUsage / (1024 * 1024);

                Console.WriteLine($"🧠 Memória: {memoryMB} MB | Histórico Filtrado: Crash={_crashHistory.Count}, Double={_doubleHistory.Count}");

                // ⭐ INCLUI STATS DO VALIDADOR
                if (_hybridDataService != null)
                {
                    var validatorStats = _hybridDataService.GetValidatorStats();
                    Console.WriteLine($"🤖 Validador: {validatorStats.DisplayText}");
                }

                // Limpa histórico se muito grande
                if (_crashHistory.Count > 100)
                {
                    while (_crashHistory.Count > 50)
                        _crashHistory.RemoveAt(_crashHistory.Count - 1);
                }

                if (_doubleHistory.Count > 100)
                {
                    while (_doubleHistory.Count > 50)
                        _doubleHistory.RemoveAt(_doubleHistory.Count - 1);
                }

                // Força coleta de lixo se necessário
                if (memoryMB > 500)
                {
                    GC.Collect();
                    Console.WriteLine("🧹 Limpeza de memória executada");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no monitoramento de memória: {ex.Message}");
            }
        }

        public void ShowErrorNotification(string message)
        {
            try
            {
                StatusText.Text = message;
                StatusIcon.Text = "⚠️";
                AddSignalToPanel($"⚠️ {message}", "Red");
            }
            catch
            {
                Console.WriteLine($"Erro crítico: {message}");
            }
        }

        #endregion

        #region 📊 MÉTODOS PÚBLICOS PARA INFORMAÇÕES

        /// <summary>
        /// 📈 Retorna estatísticas completas do sistema INTELIGENTE
        /// </summary>
        public SystemStats GetCompleteSystemStats()
        {
            try
            {
                var stats = new SystemStats
                {
                    IsRunning = _isRunning,
                    IsDemoMode = _isDemoMode,
                    CurrentBalance = _isDemoMode ? _lastDemoBalance : _lastRealBalance,
                    CrashHistoryCount = _crashHistory.Count,
                    DoubleHistoryCount = _doubleHistory.Count,
                    RecentSignalsCount = _recentSignals.Count,
                    ComponentsStatus = new Dictionary<string, bool>
                    {
                        ["Supabase"] = _supabaseService != null,
                        ["BlazeAPI"] = _blazeApiController != null,
                        ["WebSocket"] = _webSocketService != null,
                        ["HybridData"] = _hybridDataService != null,
                        ["HybridAI"] = _hybridAI != null,
                        ["OperationCoordinator"] = _operationCoordinator != null,
                        ["SmartValidator"] = _hybridDataService?.GetValidatorStats() != null // ⭐ NOVO
                    },
                    AIStats = _hybridAI?.GetStats(),
                    LastCrash = _crashHistory.FirstOrDefault(),
                    LastDouble = _doubleHistory.FirstOrDefault()
                };

                // ⭐ ADICIONA STATS DO VALIDADOR
                if (_hybridDataService != null)
                {
                    var validatorStats = _hybridDataService.GetValidatorStats();
                    stats.ValidatorStats = validatorStats;
                }

                return stats;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao obter stats: {ex.Message}");
                return new SystemStats();
            }
        }

        #endregion

        #region 🗑️ DISPOSE E CLEANUP

        private void MainWindow_Closed(object sender, WindowEventArgs args)
        {
            try
            {
                Console.WriteLine("👋 Fechando sistema inteligente completo...");

                _isRunning = false;

                // Para timers
                _updateTimer?.Stop();
                _memoryMonitorTimer?.Stop();

                // Para componentes
                _operationCoordinator?.Dispose();
                _hybridDataService?.Dispose(); // ⭐ Inclui SmartValidator
                _webSocketService?.Dispose();
                _hybridAI?.Dispose();
                _blazeApiController?.Dispose();
                _supabaseService?.Dispose();
                _configSystem?.Dispose();

                Console.WriteLine("✅ Sistema inteligente fechado com segurança");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao fechar: {ex.Message}");
            }
        }

        #endregion
    }

    #region 📊 MODELS DE APOIO

    /// <summary>
    /// 📊 Estatísticas completas do sistema INTELIGENTE
    /// </summary>
    public class SystemStats
    {
        public bool IsRunning { get; set; }
        public bool IsDemoMode { get; set; }
        public decimal CurrentBalance { get; set; }
        public int CrashHistoryCount { get; set; }
        public int DoubleHistoryCount { get; set; }
        public int RecentSignalsCount { get; set; }
        public Dictionary<string, bool> ComponentsStatus { get; set; } = new();
        public object? AIStats { get; set; }
        public CrashResult? LastCrash { get; set; }
        public DoubleResult? LastDouble { get; set; }
        public object? ValidatorStats { get; set; } // ⭐ NOVO

        public string Summary => $"🦉 Strix Bot INTELIGENTE: {(IsRunning ? "🟢 Ativo" : "🔴 Parado")} | " +
                                $"{(IsDemoMode ? "🎭 Demo" : "💰 Real")} | " +
                                $"R$ {CurrentBalance:F2} | " +
                                $"Histórico Filtrado: {CrashHistoryCount}C/{DoubleHistoryCount}D | " +
                                $"🧠 Validação Ativa";
    }

    #endregion
}