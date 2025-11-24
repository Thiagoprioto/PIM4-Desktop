using PIM4_Desktop.DTO;
using PIM4_Desktop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace PIM4_Desktop.Services
{
    public class APIService : IAPIService
    {
        private readonly HttpClient _client;
        private string _token;

        public APIService()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("http://localhost:5043");
        }

        public async Task<bool> LoginAsync(string email, string senha)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/Auth/login", new LoginRequest { Email = email, Senha = senha });
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<LoginResponse>();

                    if (data.Perfil != "Tecnico" && data.Perfil != "Técnico") return false;

                    _token = data.Token;
                    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
                    return true;
                }
            }
            catch { /* Log erro de conexão */ }
            return false;
        }

        public async Task<List<Ticket>> GetAllAsync()
        {
            try
            {
                var dtos = await _client.GetFromJsonAsync<List<ChamadoDTO>>("/api/Chamados/todos");

                if (dtos == null) return new List<Ticket>();

                return dtos.Select(d => new Ticket
                {
                    Id = d.IdChamado,
                    Title = d.Titulo,
                    Description = d.Descricao,
                    Requester = $"ID {d.IdUsuarioSolicitante}",
                    CreatedAt = d.DataAbertura,
                    Status = MapStatus(d.IdStatus),
                    Progress = d.IdStatus == 3 ? 100 : (d.IdStatus == 2 ? 50 : 0)
                }).OrderByDescending(t => t.CreatedAt).ToList();
            }
            catch (Exception ex)
            {
                return new List<Ticket> { new Ticket { Title = "ERRO: " + ex.Message, Description = "Verifique se o Backend está rodando." } };
            }
        }

        public async Task<Ticket> CreateAsync(Ticket t)
        {
            return t;
        }

        public async Task<Ticket> UpdateAsync(Ticket t)
        {
            try
            {
                if (t.Status == "Resolvido")
                {
                    await _client.PutAsync($"/api/Chamados/{t.Id}/finalizar", null);
                }
                else if (t.Status == "Em Progresso")
                {
                    await _client.PutAsync($"/api/Chamados/{t.Id}/assumir", null);
                }
            }
            catch { }
            return t;
        }

        public async Task<List<string>> AskAiSuggestionsAsync(Ticket t)
        {
            try
            {
                string promptRico = $@"
                        Atue como um Especialista de Suporte de TI Sênior.
                        Analise o seguinte chamado técnico e forneça um plano de ação.

                        Dados do Chamado:
                        - Título: {t.Title}
                        - Descrição do Usuário: '{t.Description}'
                        - Status Atual: {t.Status}

                        Instruções:
                        1. Identifique a provável causa raiz técnica.
                        2. Liste 3 passos técnicos avançados para resolver (use comandos de terminal, verificação de logs, etc).
                        3. Seja direto e técnico, não use linguagem de atendimento ao cliente.
                        ";

                var requestBody = new { Pergunta = promptRico, SessionId = "desktop_specialist" };

                var response = await _client.PostAsJsonAsync("/api/Ia/chat", requestBody);

                if (response.IsSuccessStatusCode)
                {
                    var iaResp = await response.Content.ReadFromJsonAsync<dynamic>();

                    string textoCompleto = iaResp.GetProperty("resposta").GetString();


                    return textoCompleto.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
                }
            }
            catch { }

            return new List<string> { "A IA não conseguiu analisar este caso no momento." };
        }

        public async Task SimulateProgressAsync(Ticket t, IProgress<int> progress)
        {
            for (int i = 0; i <= 100; i += 20)
            {
                progress.Report(i);
                await Task.Delay(100);
            }
        }

        public Task<Ticket?> GetByIdAsync(int id) => Task.FromResult<Ticket?>(null);

        private string MapStatus(int id)
        {
            return id switch
            {
                1 => "Aberto",
                2 => "Em Progresso",
                3 => "Resolvido",
                _ => "Outro"
            };
        }

        public async Task<bool> RegisterUserAsync(string nome, string email, string senha, string perfil, int idDepartamento)
        {
            try
            {
                var novoUsuario = new
                {
                    Nome = nome,
                    Email = email,
                    Senha = senha,
                    Perfil = perfil,
                    IdDepartamento = idDepartamento
                };

                var response = await _client.PostAsJsonAsync("/api/Auth/register", novoUsuario);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}