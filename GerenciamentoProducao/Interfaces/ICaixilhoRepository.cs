using GerenciamentoProducao.Models;

namespace GerenciamentoProducao.Interfaces
{
    public interface ICaixilhoRepository
    {
        Task<List<Caixilho>> GetAllAsync();
         Task<List<Caixilho>> GetByObraIdAsync(int obraId);
         Task<Caixilho> GetById(int id);
         Task AddAsync(Caixilho caixilho);
         Task UpdateAsync(Caixilho caixilho);
         Task DeleteAsync(int id);
    }
}
