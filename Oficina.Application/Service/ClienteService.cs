using Oficina.Application.DTOs;
using Oficina.Application.Interfaces;
using Oficina.Domain.Entities;

namespace Oficina.Application.Service
{
    public class ClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ClienteDto>> ObterTodosClientesAsync()
        {
            var clientes = await _repository.ObterTodosAsync();
            return clientes.Select(MapToDto);
        }

        public async Task<ClienteDetalheDto?> ObterPorIdAsync(int id)
        {
            var cliente = await _repository.ObterPorIdComVeiculosAsync(id);
            return cliente is null ? null : MapToDetalheDto(cliente);
        }

        public async Task<ClienteDto> CriarAsync(CriarClienteDto dto)
        {
            var cpf = NormalizarCpf(dto.Cpf);
            ValidarCliente(dto.Nome, cpf, dto.Email);

            if (await _repository.CpfExisteAsync(cpf))
                throw new ArgumentException("Já existe um cliente cadastrado com esse CPF.");

            var cliente = new Cliente
            {
                Nome = dto.Nome.Trim(),
                Cpf = cpf,
                Telefone = (dto.Telefone ?? string.Empty).Trim(),
                Email = (dto.Email ?? string.Empty).Trim()
            };

            await _repository.AdicionarAsync(cliente);
            await _repository.SalvarAlteracoesAsync();

            return MapToDto(cliente);
        }

        public async Task<bool> AtualizarAsync(int id, AtualizarClienteDto dto)
        {
            var cliente = await _repository.ObterPorIdAsync(id);
            if (cliente is null) return false;

            var cpf = NormalizarCpf(dto.Cpf);
            ValidarCliente(dto.Nome, cpf, dto.Email);

            if (await _repository.CpfExisteAsync(cpf, id))
                throw new ArgumentException("Já existe outro cliente cadastrado com esse CPF.");

            cliente.Nome = dto.Nome.Trim();
            cliente.Cpf = cpf;
            cliente.Telefone = (dto.Telefone ?? string.Empty).Trim();
            cliente.Email = (dto.Email ?? string.Empty).Trim();

            _repository.Atualizar(cliente);
            return await _repository.SalvarAlteracoesAsync();
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var cliente = await _repository.ObterPorIdAsync(id);
            if (cliente is null) return false;

            if (await _repository.PossuiVeiculosAsync(id))
                throw new ArgumentException("Não é possível remover um cliente que possui veículos cadastrados.");

            _repository.Remover(cliente);
            return await _repository.SalvarAlteracoesAsync();
        }

        private static string NormalizarCpf(string cpf) =>
            new string((cpf ?? string.Empty).Where(char.IsAsciiDigit).ToArray());

        private static void ValidarCliente(string nome, string cpf, string email)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome é obrigatório.");

            if (!CpfValido(cpf))
                throw new ArgumentException("CPF inválido.");

            if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@'))
                throw new ArgumentException("Email inválido.");
        }

        private static bool CpfValido(string cpf)
        {
            if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
                return false;

            var soma = 0;
            for (var i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);
            var resto = soma % 11;
            var digito1 = resto < 2 ? 0 : 11 - resto;

            soma = 0;
            for (var i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);
            resto = soma % 11;
            var digito2 = resto < 2 ? 0 : 11 - resto;

            return cpf[9] - '0' == digito1 && cpf[10] - '0' == digito2;
        }

        private static ClienteDto MapToDto(Cliente c) =>
            new(c.Id, c.Nome, c.Cpf, c.Telefone, c.Email, c.DataCadastro);

        private static ClienteDetalheDto MapToDetalheDto(Cliente c) =>
        new(c.Id, c.Nome, c.Cpf, c.Telefone, c.Email, c.DataCadastro,
        c.Veiculos.Select(v => new VeiculoDto(v.Id, v.Placa, v.Marca, v.Modelo, v.Ano, v.Cor, v.Quilometragem, v.Tipo, v.Status, v.DataCadastro, v.ClienteId)));
    }
}