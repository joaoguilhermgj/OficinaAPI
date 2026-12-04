using Oficina.Domain.Enums;

namespace Oficina.Application.DTOs
{
    public record CriarVeiculoDto(string Placa, string Marca, string Modelo, int Ano, string Cor, int Quilometragem, TipoVeiculo Tipo, int ClienteId);
    public record AtualizarVeiculoDto(string Placa, string Marca, string Modelo, int Ano, string Cor, int Quilometragem, TipoVeiculo Tipo, StatusManutencao Status, int ClienteId);
    public record VeiculoDto(int Id, string Placa, string Marca, string Modelo, int Ano, string Cor, int Quilometragem, TipoVeiculo Tipo, StatusManutencao Status, DateTime DataCadastro, int ClienteId);
}