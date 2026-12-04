namespace Oficina.Application.DTOs
{
    public record CriarClienteDto(string Nome, string Cpf, string Telefone, string Email);

    public record AtualizarClienteDto(string Nome, string Cpf, string Telefone, string Email);

    public record ClienteDto(int Id, string Nome, string Cpf, string Telefone, string Email, DateTime DataCadastro);

    public record ClienteDetalheDto(int Id, string Nome, string Cpf, string Telefone, string Email, DateTime DataCadastro, IEnumerable<VeiculoDto> Veiculos);
}