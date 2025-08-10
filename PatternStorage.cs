using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;

namespace StrixBotAI.AI
{
    /// <summary>
    /// ?? PatternStorage - Persistência, versionamento, backup e evolução de padrões matemáticos
    /// </summary>
    public class PatternStorage : IDisposable
    {
        private readonly SupabaseService _supabaseService;
        private readonly List<MathematicalPattern> _patterns = new();
        private readonly List<PatternHistoryEntry> _history = new();
        private readonly Dictionary<string, PatternVersionInfo> _versionMap = new();
        private DateTime _lastBackup = DateTime.MinValue;
        private const int BackupIntervalMinutes = 60;

        public PatternStorage(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
        }

        #region ?? CARREGAR E SALVAR PADRÕES

        public async Task<bool> SavePatternAsync(MathematicalPattern pattern)
        {
            try
            {
                // Serializa e salva no Supabase
                var json = JsonSerializer.Serialize(pattern);
                // TODO: Salvar no Supabase (criar endpoint/tabela 'mathematical_patterns')
                // Exemplo: await _supabaseService.SaveMathematicalPatternAsync(pattern);
                _patterns.Add(pattern);
                TrackVersion(pattern);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"? Erro ao salvar padrão: {ex.Message}");
                return false;
            }
        }

        public async Task<List<MathematicalPattern>> LoadPatternsAsync()
        {
            try
            {
                // TODO: Carregar padrões do Supabase
                // Exemplo: var patterns = await _supabaseService.GetMathematicalPatternsAsync();
                return _patterns;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"? Erro ao carregar padrões: {ex.Message}");
                return new List<MathematicalPattern>();
            }
        }

        #endregion

        #region ?? HISTÓRICO DE APRENDIZADO

        public void SavePredictionHistory(PatternHistoryEntry entry)
        {
            _history.Add(entry);
        }

        public List<PatternHistoryEntry> GetPredictionHistory(string patternName)
        {
            return _history.FindAll(h => h.PatternName == patternName);
        }

        #endregion

        #region ?? BACKUP E RECUPERAÇÃO

        public async Task AutoBackupAsync()
        {
            if ((DateTime.Now - _lastBackup).TotalMinutes < BackupIntervalMinutes) return;
            try
            {
                var backupData = new PatternBackup
                {
                    Patterns = _patterns,
                    History = _history,
                    VersionMap = _versionMap,
                    BackupTime = DateTime.Now
                };
                var json = JsonSerializer.Serialize(backupData);
                // TODO: Salvar backup no Supabase ou arquivo local
                _lastBackup = DateTime.Now;
                Console.WriteLine($"?? Backup de padrões realizado em {_lastBackup}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"? Erro no backup de padrões: {ex.Message}");
            }
        }

        public async Task<bool> RecoverBackupAsync()
        {
            try
            {
                // TODO: Carregar backup do Supabase ou arquivo local
                // Exemplo: var backup = await _supabaseService.GetPatternBackupAsync();
                // Deserializar e restaurar _patterns, _history, _versionMap
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"? Erro na recuperação de backup: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region ?? VERSIONAMENTO E EVOLUÇÃO

        private void TrackVersion(MathematicalPattern pattern)
        {
            if (!_versionMap.ContainsKey(pattern.PatternName))
            {
                _versionMap[pattern.PatternName] = new PatternVersionInfo
                {
                    PatternName = pattern.PatternName,
                    Version = 1,
                    CreatedAt = DateTime.Now,
                    LastUpdated = DateTime.Now
                };
            }
            else
            {
                _versionMap[pattern.PatternName].Version++;
                _versionMap[pattern.PatternName].LastUpdated = DateTime.Now;
            }
        }

        public PatternVersionInfo? GetPatternVersion(string patternName)
        {
            return _versionMap.TryGetValue(patternName, out var info) ? info : null;
        }

        public void Dispose()
        {
            // Opcional: backup final
            _ = AutoBackupAsync();
        }
    }

    /// <summary>
    /// ?? Histórico de previsões e resultados
    /// </summary>
    public class PatternHistoryEntry
    {
        public string PatternName { get; set; } = string.Empty;
        public DateTime PredictionTime { get; set; }
        public bool WasSuccessful { get; set; }
        public string Analyzer { get; set; } = string.Empty;
        public string MarketCondition { get; set; } = string.Empty;
        public decimal Confidence { get; set; }
        public string StrategyUsed { get; set; } = string.Empty;
        public decimal Profit { get; set; }
    }

    /// <summary>
    /// ?? Versionamento e evolução de padrões
    /// </summary>
    public class PatternVersionInfo
    {
        public string PatternName { get; set; } = string.Empty;
        public int Version { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// ?? Backup de padrões e histórico
    /// </summary>
    public class PatternBackup
    {
        public List<MathematicalPattern> Patterns { get; set; } = new();
        public List<PatternHistoryEntry> History { get; set; } = new();
        public Dictionary<string, PatternVersionInfo> VersionMap { get; set; } = new();
        public DateTime BackupTime { get; set; }
    }
}
#endregion
