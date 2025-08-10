using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.AI;

namespace StrixBotAI.Services
{
    /// <summary>
    /// 🔥 WebSocket Service para Strix Bot - TEMPO REAL + IA
    /// Baseado no seu sistema funcionando, adaptado para o Strix Bot
    /// </summary>
    public class StrixWebSocketService : IDisposable
    {
        private static StrixWebSocketService? _instance;
        private static readonly object _lock = new object();

        private ClientWebSocket? _webSocket;
        private CancellationTokenSource? _cancellationToken;
        private bool _isConnected = false;
        private bool _isCapturing = false;

        // 📊 Eventos para o Strix Bot
        public event EventHandler<CrashResult>? OnCrashResult;
        public event EventHandler<DoubleResult>? OnDoubleResult;
        public event EventHandler<GameTiming>? OnGameTiming;
        public event EventHandler<string>? OnStatusChanged;

        // 🎯 Detecção de timing
        private GameTiming _currentCrashTiming = new();
        private GameTiming _currentDoubleTiming = new();

        // URL do WebSocket da Blaze
        private const string BLAZE_WEBSOCKET_URL = "wss://api-gaming.blaze.bet.br/replication/?EIO=3&transport=websocket";

        // Singleton pattern
        public static StrixWebSocketService GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    _instance ??= new StrixWebSocketService();
                }
            }
            return _instance;
        }

        // Private constructor for singleton
        private StrixWebSocketService() { }

        /// <summary>
        /// 🔌 Conecta no WebSocket da Blaze
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            try
            {
                if (_isConnected) return true;

                OnStatusChanged?.Invoke(this, "🔄 Conectando WebSocket...");

                _webSocket = new ClientWebSocket();
                _cancellationToken = new CancellationTokenSource();

                // Headers para evitar bloqueio
                _webSocket.Options.SetRequestHeader("User-Agent",
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
                _webSocket.Options.SetRequestHeader("Origin", "https://api-gaming.blaze.com");

                var uri = new Uri(BLAZE_WEBSOCKET_URL);
                await _webSocket.ConnectAsync(uri, _cancellationToken.Token);

                _isConnected = true;
                OnStatusChanged?.Invoke(this, "✅ WebSocket conectado!");

                // Inicia loops
                _ = ReceiveLoop();
                _ = PingLoop();

                // Envia handshake
                await Task.Delay(500);
                await SendSocketIOHandshake();

                return true;
            }
            catch (Exception ex)
            {
                OnStatusChanged?.Invoke(this, $"❌ Erro: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 📡 Envia subscrições para Crash e Double
        /// </summary>
        private async Task SendSocketIOHandshake()
        {
            try
            {
                // Ping inicial
                await SendMessage("2");
                await Task.Delay(500);

                // Subscribe Crash
                await SendMessage("420[\"cmd\",{\"id\":\"subscribe\",\"payload\":{\"room\":\"crash_room_4\"}}]");
                await Task.Delay(300);

                // Subscribe Double (múltiplas tentativas)
                var doubleRooms = new[] { "double_room_1", "double_room_4", "double_v2" };
                foreach (var room in doubleRooms)
                {
                    await SendMessage($"420[\"cmd\",{{\"id\":\"subscribe\",\"payload\":{{\"room\":\"{room}\"}}}}]");
                    await Task.Delay(300);
                }

                OnStatusChanged?.Invoke(this, "📡 Subscrições enviadas!");
            }
            catch (Exception ex)
            {
                OnStatusChanged?.Invoke(this, $"❌ Erro handshake: {ex.Message}");
            }
        }

        /// <summary>
        /// 📥 Loop principal de recebimento
        /// </summary>
        private async Task ReceiveLoop()
        {
            var buffer = new byte[16384];

            try
            {
                while (_webSocket!.State == WebSocketState.Open && !_cancellationToken!.Token.IsCancellationRequested)
                {
                    var result = await _webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), _cancellationToken.Token);

                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        await ProcessMessage(message);
                    }
                }
            }
            catch (Exception ex)
            {
                OnStatusChanged?.Invoke(this, $"❌ Erro no loop: {ex.Message}");
                _isConnected = false;
            }
        }

        /// <summary>
        /// 🔍 Processa mensagens do WebSocket
        /// </summary>
        private async Task ProcessMessage(string message)
        {
            try
            {
                // Ping/Pong do Socket.IO
                if (message == "2")
                {
                    await SendMessage("3"); // Pong
                    return;
                }

                // Busca padrão de dados: 42["data",{...}]
                var match = Regex.Match(message, @"^\d+\[""data"",\s*({.*})\]$");
                if (match.Success)
                {
                    var jsonData = match.Groups[1].Value;
                    var dataObj = JsonSerializer.Deserialize<JsonElement>(jsonData);

                    if (dataObj.TryGetProperty("id", out var idElem))
                    {
                        var eventId = idElem.GetString();

                        if (eventId == "crash.tick" && dataObj.TryGetProperty("payload", out var crashPayload))
                        {
                            await ProcessCrashTick(crashPayload);
                        }
                        else if (eventId == "double.tick" && dataObj.TryGetProperty("payload", out var doublePayload))
                        {
                            await ProcessDoubleTick(doublePayload);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao processar: {ex.Message}");
            }
        }

        /// <summary>
        /// 🚀 Processa dados do Crash
        /// </summary>
        private async Task ProcessCrashTick(JsonElement payload)
        {
            try
            {
                if (!payload.TryGetProperty("status", out var statusElement)) return;

                var status = statusElement.GetString();
                var gameId = payload.TryGetProperty("id", out var idElem) ? idElem.GetString() : "";

                // 🎯 TIMING: Detecta quando janela abre/fecha
                if (status == "waiting")
                {
                    _currentCrashTiming = new GameTiming
                    {
                        Game = "crash",
                        GameId = gameId ?? "",
                        Status = "OPEN",
                        CanBet = true,
                        TimeDetected = DateTime.Now
                    };

                    OnGameTiming?.Invoke(this, _currentCrashTiming);
                }
                else if (status == "complete" && payload.TryGetProperty("crash_point", out var crashPointElement))
                {
                    // 🎯 RESULTADO: Jogo terminou
                    _currentCrashTiming.Status = "CLOSED";
                    _currentCrashTiming.CanBet = false;
                    OnGameTiming?.Invoke(this, _currentCrashTiming);

                    // Converte resultado
                    if (decimal.TryParse(crashPointElement.GetString(), out decimal crashPoint))
                    {
                        var crashResult = new CrashResult
                        {
                            Id = 0, // Será preenchido quando salvar
                            CrashPoint = crashPoint,
                            CreatedAt = DateTime.Now,
                            Color = "" // Crash não tem cor
                        };

                        OnCrashResult?.Invoke(this, crashResult);
                        Console.WriteLine($"🚀 CRASH: {crashPoint:F2}x");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro crash tick: {ex.Message}");
            }
        }

        /// <summary>
        /// 🎯 Processa dados do Double
        /// </summary>
        private async Task ProcessDoubleTick(JsonElement payload)
        {
            try
            {
                if (!payload.TryGetProperty("status", out var statusElement)) return;

                var status = statusElement.GetString();
                var gameId = payload.TryGetProperty("id", out var idElem) ? idElem.GetString() : "";

                // 🎯 TIMING: Detecta quando janela abre/fecha
                if (status == "waiting")
                {
                    _currentDoubleTiming = new GameTiming
                    {
                        Game = "double",
                        GameId = gameId ?? "",
                        Status = "OPEN",
                        CanBet = true,
                        TimeDetected = DateTime.Now
                    };

                    // 📊 Captura apostas em tempo real (para IA analisar)
                    if (payload.TryGetProperty("total_red_eur_bet", out var redBet) &&
                        payload.TryGetProperty("total_black_eur_bet", out var blackBet) &&
                        payload.TryGetProperty("total_white_eur_bet", out var whiteBet))
                    {
                        _currentDoubleTiming.BettingData = new Dictionary<string, decimal>
                        {
                            ["red"] = redBet.GetDecimal(),
                            ["black"] = blackBet.GetDecimal(),
                            ["white"] = whiteBet.GetDecimal()
                        };
                    }

                    OnGameTiming?.Invoke(this, _currentDoubleTiming);
                }
                else if (status == "complete" && payload.TryGetProperty("roll", out var rollElement))
                {
                    // 🎯 RESULTADO: Jogo terminou
                    _currentDoubleTiming.Status = "CLOSED";
                    _currentDoubleTiming.CanBet = false;
                    OnGameTiming?.Invoke(this, _currentDoubleTiming);

                    var roll = rollElement.GetInt32();
                    if (roll >= 0 && roll <= 14)
                    {
                        var color = roll == 0 ? "white" : (roll <= 7 ? "red" : "black");

                        var doubleResult = new DoubleResult
                        {
                            Id = 0, // Será preenchido quando salvar
                            Roll = roll,
                            Color = color,
                            CreatedAt = DateTime.Now
                        };

                        OnDoubleResult?.Invoke(this, doubleResult);
                        Console.WriteLine($"🎯 DOUBLE: {color.ToUpper()} ({roll})");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro double tick: {ex.Message}");
            }
        }

        /// <summary>
        /// ⏰ Loop de ping para manter conexão
        /// </summary>
        private async Task PingLoop()
        {
            try
            {
                while (_isConnected && !_cancellationToken!.Token.IsCancellationRequested)
                {
                    await Task.Delay(25000, _cancellationToken.Token); // 25 segundos
                    await SendMessage("2"); // Ping
                }
            }
            catch (Exception) { }
        }

        /// <summary>
        /// 📤 Envia mensagem via WebSocket
        /// </summary>
        private async Task SendMessage(string message)
        {
            if (_webSocket?.State == WebSocketState.Open)
            {
                var buffer = Encoding.UTF8.GetBytes(message);
                await _webSocket.SendAsync(new ArraySegment<byte>(buffer),
                    WebSocketMessageType.Text, true, _cancellationToken?.Token ?? CancellationToken.None);
            }
        }

        /// <summary>
        /// 🎮 Verifica se pode apostar em um jogo específico
        /// </summary>
        public bool CanBet(string game)
        {
            return game.ToLower() switch
            {
                "crash" => _currentCrashTiming.CanBet,
                "double" => _currentDoubleTiming.CanBet,
                _ => false
            };
        }

        /// <summary>
        /// 📊 Retorna timing atual dos jogos
        /// </summary>
        public (GameTiming crash, GameTiming @double) GetCurrentTiming()
        {
            return (_currentCrashTiming, _currentDoubleTiming);
        }

        /// <summary>
        /// ▶️ Inicia captura (para compatibilidade)
        /// </summary>
        public void StartCapture()
        {
            _isCapturing = true;
            OnStatusChanged?.Invoke(this, "▶️ Captura iniciada");
        }

        /// <summary>
        /// ⏹️ Para captura
        /// </summary>
        public void StopCapture()
        {
            _isCapturing = false;
            OnStatusChanged?.Invoke(this, "⏹️ Captura pausada");
        }

        /// <summary>
        /// 🔌 Desconecta
        /// </summary>
        public async Task DisconnectAsync()
        {
            try
            {
                _isConnected = false;
                _isCapturing = false;

                _cancellationToken?.Cancel();

                if (_webSocket?.State == WebSocketState.Open)
                {
                    await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure,
                        "Disconnecting", CancellationToken.None);
                }

                OnStatusChanged?.Invoke(this, "🔌 Desconectado");
            }
            catch (Exception ex)
            {
                OnStatusChanged?.Invoke(this, $"❌ Erro ao desconectar: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _ = DisconnectAsync();
            _webSocket?.Dispose();
            _cancellationToken?.Dispose();
        }
    }

    /// <summary>
    /// ⏰ Modelo para timing dos jogos
    /// </summary>
    public class GameTiming
    {
        public string Game { get; set; } = "";
        public string GameId { get; set; } = "";
        public string Status { get; set; } = ""; // OPEN, CLOSED
        public bool CanBet { get; set; } = false;
        public DateTime TimeDetected { get; set; }
        public Dictionary<string, decimal> BettingData { get; set; } = new();

        public string DisplayText => $"{Game.ToUpper()}: {Status} - {(CanBet ? "✅ PODE APOSTAR" : "❌ FECHADO")}";
    }
}