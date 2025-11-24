using PIM4_Desktop.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PIM4_Desktop.Services
{
    public interface IAPIService
    {
        Task<List<Ticket>> GetAllAsync();
        Task<Ticket> CreateAsync(Ticket t);
        Task<Ticket?> GetByIdAsync(int id);
        Task<Ticket> UpdateAsync(Ticket t);
        Task<List<string>> AskAiSuggestionsAsync(Ticket t);
        Task SimulateProgressAsync(Ticket t, System.IProgress<int> progress);
        Task<bool> RegisterUserAsync(string nome, string email, string senha, string perfil, int idDepartamento);
    }
}
