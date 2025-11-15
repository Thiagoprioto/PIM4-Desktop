using PIM4_Desktop.Models;
using PIM4_Desktop.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PIM4_Desktop.Services
{
    public class SimulatedSupportService : ISupportService
    {
        private readonly List<Ticket> _store = new();
        private int _nextId = 1;
        private readonly Random _rnd = new();

        public SimulatedSupportService()
        {
            // seed a few items
            for (int i = 0; i < 4; i++) SeedOne();
        }

        private void SeedOne()
        {
            var t = new Ticket
            {
                Id = _nextId++,
                Requester = $"User{_rnd.Next(1, 100)}",
                Title = $"Problema #{_nextId} - erro {_rnd.Next(100, 999)}",
                Description = _rnd.Next(2) == 0 ? "Não conecta à impressora" : "Tela azul ao abrir app",
                CreatedAt = DateTime.Now.AddMinutes(-_rnd.Next(0, 5000))
            };
            _store.Add(t);
        }

        public Task<List<Ticket>> GetAllAsync()
        {
            // simulate short latency
            return Task.Delay(250).ContinueWith(_ => _store.Select(Clone).ToList());
        }

        public Task<Ticket> CreateAsync(Ticket t)
        {
            t.Id = _nextId++;
            t.CreatedAt = DateTime.Now;
            _store.Add(Clone(t));
            return Task.Delay(200).ContinueWith(_ => Clone(t));
        }

        public Task<Ticket?> GetByIdAsync(int id)
        {
            var found = _store.FirstOrDefault(x => x.Id == id);
            return Task.Delay(150).ContinueWith(_ => found is null ? null : Clone(found));
        }

        public Task<Ticket> UpdateAsync(Ticket t)
        {
            var idx = _store.FindIndex(x => x.Id == t.Id);
            if (idx >= 0) _store[idx] = Clone(t);
            return Task.Delay(150).ContinueWith(_ => Clone(t));
        }

        public Task<List<string>> AskAiSuggestionsAsync(Ticket t)
        {
            // Simulated "AI": simple rules + random templates
            return Task.Run(async () =>
            {
                await Task.Delay(900 + _rnd.Next(0, 1200)); // simulate longer op
                var suggestions = new List<string>();
                var desc = (t.Description ?? "").ToLower();
                if (desc.Contains("impressora") || desc.Contains("printer"))
                {
                    suggestions.Add("Verifique se a impressora está ligada e compartilhada na rede.");
                    suggestions.Add("Atualizar driver da impressora para a versão mais recente.");
                }
                if (desc.Contains("tela azul") || desc.Contains("bsod") || desc.Contains("erro"))
                {
                    suggestions.Add("Checar atualização de drivers de vídeo; testar memória com MemTest.");
                    suggestions.Add("Analisar evento no Event Viewer (System) para identificar código de erro.");
                }
                if (!suggestions.Any())
                {
                    suggestions.Add("Reiniciar o equipamento e reproduzir o erro. Coletar logs se persistir.");
                    suggestions.Add("Verificar permissões do usuário e tentar com outro usuário para isolar o problema.");
                }
                // Add one templated suggestion
                suggestions.Add($"Sugestão automática: consultar FAQ relacionada ({_rnd.Next(1, 50)})");
                return suggestions;
            });
        }

        public async Task SimulateProgressAsync(Ticket t, IProgress<int> progress)
        {
            // marks progress over time, updating internal store copy
            t.Status = "Em Progresso";
            for (int p = t.Progress; p <= 100; p += _rnd.Next(10, 25))
            {
                await Task.Delay(400 + _rnd.Next(0, 300));
                t.Progress = Math.Min(100, p);
                progress.Report(t.Progress);
                // update store so other callers see it if needed
                var idx = _store.FindIndex(x => x.Id == t.Id);
                if (idx >= 0) _store[idx].Progress = t.Progress;
            }
            t.Status = "Em Progresso";
        }

        // helper for returning independent instances (simulate DTO)
        private Ticket Clone(Ticket t) => new Ticket
        {
            Id = t.Id,
            Requester = t.Requester,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            CreatedAt = t.CreatedAt,
            Progress = t.Progress
        };
    }
}
