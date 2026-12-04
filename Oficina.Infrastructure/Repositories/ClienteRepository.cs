using Microsoft.EntityFrameworkCore;
using Oficina.Application.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Infrastructure.Context;

namespace Oficina.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly OficinaDbContext _context;

        public ClienteRepository(OficinaDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente?> ObterPorIdAsync(int id) =>
            await _context.Clientes.FindAsync(id);

        public async Task<Cliente?> ObterPorIdComVeiculosAsync(int id) =>
            await _context.Clientes
                .AsNoTracking()
                .Include(c => c.Veiculos)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<IEnumerable<Cliente>> ObterTodosAsync() =>
            await _context.Clientes.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();

        public async Task<bool> ExisteAsync(int id) =>
            await _context.Clientes.AnyAsync(c => c.Id == id);

        public async Task<bool> CpfExisteAsync(string cpf, int? ignorarId = null) =>
            await _context.Clientes.AnyAsync(c => c.Cpf == cpf && c.Id != ignorarId);

        public async Task<bool> PossuiVeiculosAsync(int id) =>
            await _context.Veiculos.AnyAsync(v => v.ClienteId == id);

        public async Task AdicionarAsync(Cliente cliente) =>
            await _context.Clientes.AddAsync(cliente);

        public void Atualizar(Cliente cliente) =>
            _context.Clientes.Update(cliente);

        public void Remover(Cliente cliente) =>
            _context.Clientes.Remove(cliente);

        public async Task<bool> SalvarAlteracoesAsync() =>
            await _context.SaveChangesAsync() > 0;
    }
}