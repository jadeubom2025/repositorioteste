using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StrixBotAI.Models;
using StrixBotAI.Services;
using StrixBotAI.Integration;

namespace StrixBotAI.AI
{
    public class AutonomousIntelligence : IDisposable
    {
        private AutonomousConfig _config;
        private BlazeApiController_Real _blazeApiController;
        public AutonomousIntelligence(BlazeApiController_Real blazeApiController, AutonomousConfig config)
        {
            _blazeApiController = blazeApiController;
            _config = config;
        }

        public AutonomousStats GetStats() => new AutonomousStats { CurrentConfidence = 75 };

        public Task<AutonomousDecision> MakeAutonomousDecisionAsync(List<CrashResult> crashes, List<DoubleResult> doubles, BankConfig config)
        {
            // Return a dummy decision for compilation
            return Task.FromResult(new AutonomousDecision());
        }

        // Métodos ausentes para compatibilidade WinUI 3
        public Task<bool> SaveStateAsync()
        {
            // Implementação dummy
            return Task.FromResult(true);
        }

        public void UpdateConfig(AutonomousConfig config)
        {
            _config = config;
        }

        public void Dispose()
        {
            // Dispose de recursos se necessário
        }

        public void ClearLearningData()
        {
            // Limpa dados de aprendizado (dummy)
        }
    }

    public class AutonomousDecision
    {
        public string Game { get; set; } = "crash";
        public string Action { get; set; } = "WAIT";
        public decimal BetAmount { get; set; } = 0;
        public string Color { get; set; } = "red";
        public decimal Confidence { get; set; } = 50;
        public string Reasoning { get; set; } = "Aguardando...";
        public decimal TargetMultiplier { get; set; } = 2.0m;
        public bool ShouldExecute { get; set; } = false;

        // Adiciona propriedade DisplayText para uso em logs e UI
        public string DisplayText => $"{Game.ToUpper()} | {Action} | Valor: R$ {BetAmount:F2} | Cor: {Color?.ToUpper()} | Alvo: {TargetMultiplier:F2}x | Confiança: {Confidence:F0}%";
    }
}
