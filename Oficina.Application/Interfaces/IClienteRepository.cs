using Oficina.Domain.Entities;

namespace Oficina.Application.Interfaces
{
    public interface IClienteRepository
    {
        Task<Cliente?> ObterPorIdAsync(int id);
        Task<Cliente?> ObterPorIdComVeiculosAsync(int id);
        Task<IEnumerable<Cliente>> ObterTodosAsync();
        Task<bool> ExisteAsync(int id);
        Task<bool> CpfExisteAsync(string cpf, int? ignorarId = null);
        Task<bool> PossuiVeiculosAsync(int id);
        Task AdicionarAsync(Cliente cliente);
        void Atualizar(Cliente cliente);
        void Remover(Cliente cliente);
        Task<bool> SalvarAlteracoesAsync();
    }
}