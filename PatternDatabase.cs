using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;
using StrixBotAI.Models;

namespace StrixBotAI.AI
{
    /// <summary>
    /// PatternDatabase - Armazena, compara, expira, rastreia e persiste padrões aprendidos
    /// </summary>
    public class PatternDatabase
    {
        private List<MathematicalPattern> _patterns = new();
        private readonly string _storagePath = "patterns_db.json";

        // Adiciona ou atualiza padrão
        public void AddOrUpdatePattern(MathematicalPattern pattern)
        {
            var existing = _patterns.FirstOrDefault(p => p.PatternName == pattern.PatternName);
            if (existing != null)
            {
                // Atualiza padrão existente
                existing.TimesDetected += pattern.TimesDetected;
                existing.SuccessfulPredictions += pattern.SuccessfulPredictions;
                existing.LastSeen = DateTime.Now;
                existing.Version++;
            }
            else
            {
                pattern.Version = 1;
                pattern.LastSeen = DateTime.Now;
                _patterns.Add(pattern);
            }
        }

        // Adiciona padrão (wrapper para AddOrUpdatePattern)
        public void AddPattern(MathematicalPattern pattern)
        {
            AddOrUpdatePattern(pattern);
        }

        // Busca padrões similares (por nome e features)
        public List<MathematicalPattern> GetSimilarPatterns(MathematicalPattern pattern, decimal similarityThreshold = 0.8m)
        {
            // Similaridade simples: nome + features
            return _patterns.Where(p => p.PatternName == pattern.PatternName && FeatureSimilarity(p.Features, pattern.Features) >= similarityThreshold).ToList();
        }

        // Calcula similaridade entre features
        private decimal FeatureSimilarity(Dictionary<string, decimal> a, Dictionary<string, decimal> b)
        {
            if (a == null || b == null || a.Count == 0 || b.Count == 0) return 0;
            var keys = a.Keys.Intersect(b.Keys).ToList();
            if (keys.Count == 0) return 0;
            decimal total = 0;
            foreach (var k in keys)
            {
                var va = a[k];
                var vb = b[k];
                total += 1 - Math.Abs(va - vb) / (Math.Abs(va) + Math.Abs(vb) + 1e-6m);
            }
            return total / keys.Count;
        }

        // Expira padrões antigos
        public void ExpireOldPatterns(TimeSpan expiration)
        {
            var now = DateTime.Now;
            _patterns.RemoveAll(p => (now - p.LastSeen) > expiration);
        }

        // Busca padrões confiáveis
        public List<MathematicalPattern> GetReliablePatterns(decimal minSuccessRate = 60m)
        {
            return _patterns.Where(p => p.SuccessfulPredictions > 10 && (p.SuccessfulPredictions * 100.0m / Math.Max(p.TimesDetected, 1)) >= minSuccessRate).ToList();
        }

        // Rastreia performance do padrão
        public void TrackPatternPerformance(MathematicalPattern pattern, bool wasSuccessful)
        {
            var existing = _patterns.FirstOrDefault(p => p.PatternName == pattern.PatternName);
            if (existing != null)
            {
                existing.TimesDetected++;
                if (wasSuccessful) existing.SuccessfulPredictions++;
                existing.LastSeen = DateTime.Now;
            }
        }

        // Persistência: salva padrões em arquivo
        public void SavePatterns()
        {
            var json = JsonSerializer.Serialize(_patterns);
            File.WriteAllText(_storagePath, json);
        }

        // Persistência: carrega padrões do arquivo
        public void LoadPatterns()
        {
            if (File.Exists(_storagePath))
            {
                var json = File.ReadAllText(_storagePath);
                var loaded = JsonSerializer.Deserialize<List<MathematicalPattern>>(json);
                if (loaded != null) _patterns = loaded;
            }
        }

        // Limpa padrões obsoletos
        public void CleanupPatterns()
        {
            _patterns.RemoveAll(p => p.TimesDetected < 3 && (DateTime.Now - p.LastSeen).TotalDays > 30);
        }

        // Retorna todos os padrões
        public List<MathematicalPattern> GetAllPatterns() => _patterns;
    }
}
