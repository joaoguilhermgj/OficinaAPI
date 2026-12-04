using Moq;
using Oficina.Application.DTOs;
using Oficina.Application.Interfaces;
using Oficina.Application.Service;
using Oficina.Domain.Entities;

namespace Oficina.Tests.Services
{
    public class ClienteServiceTests
    {
        private readonly Mock<IClienteRepository> _repositoryMock;
        private readonly ClienteService _service;

        public ClienteServiceTests()
        {
            _repositoryMock = new Mock<IClienteRepository>();
            _service = new ClienteService(_repositoryMock.Object);

            _repositoryMock
                .Setup(r => r.CpfExisteAsync(It.IsAny<string>(), It.IsAny<int?>()))
                .ReturnsAsync(false);

            _repositoryMock
                .Setup(r => r.PossuiVeiculosAsync(It.IsAny<int>()))
                .ReturnsAsync(false);

            _repositoryMock
                .Setup(r => r.SalvarAlteracoesAsync())
                .ReturnsAsync(true);
        }

        // ---------- Dados de apoio ----------

        private static CriarClienteDto CriarDtoValido() =>
            new("Carlos Souza", "12345678909", "(21) 99999-0000", "carlos@email.com");

        private static AtualizarClienteDto AtualizarDtoValido() =>
            new("Carlos Souza Lima", "12345678909", "(21) 98888-0000", "carlos.lima@email.com");

        private static Cliente ClienteNoBanco() => new()
        {
            Id = 1,
            Nome = "Carlos Souza",
            Cpf = "12345678909",
            Telefone = "(21) 99999-0000",
            Email = "carlos@email.com"
        };

        // ---------- CriarAsync: caminho feliz ----------

        [Fact]
        public async Task CriarAsync_ComDadosValidos_DeveSalvarCliente()
        {
            await _service.CriarAsync(CriarDtoValido());

            _repositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Cliente>()), Times.Once);
            _repositoryMock.Verify(r => r.SalvarAlteracoesAsync(), Times.Once);
        }

        [Theory]
        [InlineData("123.456.789-09")]
        [InlineData("123 456 789 09")]
        [InlineData("12345678909")]
        public async Task CriarAsync_DeveNormalizarCpf(string cpfDigitado)
        {
            var dto = CriarDtoValido() with { Cpf = cpfDigitado };

            var resultado = await _service.CriarAsync(dto);

            Assert.Equal("12345678909", resultado.Cpf);
        }

        [Theory]
        [InlineData("12345678909")]
        [InlineData("52998224725")]
        public async Task CriarAsync_ComCpfValido_DeveCriar(string cpf)
        {
            var dto = CriarDtoValido() with { Cpf = cpf };

            var resultado = await _service.CriarAsync(dto);

            Assert.Equal(cpf, resultado.Cpf);
        }

        [Fact]
        public async Task CriarAsync_DeveRemoverEspacosDosTextos()
        {
            var dto = CriarDtoValido() with { Nome = "  Carlos Souza  ", Email = " carlos@email.com " };

            var resultado = await _service.CriarAsync(dto);

            Assert.Equal("Carlos Souza", resultado.Nome);
            Assert.Equal("carlos@email.com", resultado.Email);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public async Task CriarAsync_ComEmailVazio_DevePermitir(string? email)
        {
            var dto = CriarDtoValido() with { Email = email! };

            var resultado = await _service.CriarAsync(dto);

            Assert.Equal(string.Empty, resultado.Email);
        }

        // ---------- CriarAsync: validações ----------

        [Theory]
        [InlineData("12345678900")]
        [InlineData("11111111111")]
        [InlineData("1234567890")]
        [InlineData("123456789091")]
        [InlineData("abc")]
        [InlineData("")]
        [InlineData(null)]
        public async Task CriarAsync_ComCpfInvalido_DeveLancarExcecao(string? cpf)
        {
            var dto = CriarDtoValido() with { Cpf = cpf! };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CriarAsync(dto));
            _repositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Cliente>()), Times.Never);
        }

        [Fact]
        public async Task CriarAsync_ComCpfDuplicado_DeveLancarExcecao()
        {
            _repositoryMock
                .Setup(r => r.CpfExisteAsync("12345678909", It.IsAny<int?>()))
                .ReturnsAsync(true);

            var dto = CriarDtoValido() with { Cpf = "123.456.789-09" };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CriarAsync(dto));
            _repositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Cliente>()), Times.Never);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task CriarAsync_ComNomeVazio_DeveLancarExcecao(string? nome)
        {
            var dto = CriarDtoValido() with { Nome = nome! };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CriarAsync(dto));
        }

        [Fact]
        public async Task CriarAsync_ComEmailSemArroba_DeveLancarExcecao()
        {
            var dto = CriarDtoValido() with { Email = "carlos.email.com" };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CriarAsync(dto));
        }

        // ---------- AtualizarAsync ----------

        [Fact]
        public async Task AtualizarAsync_ClienteInexistente_DeveRetornarFalse()
        {
            _repositoryMock.Setup(r => r.ObterPorIdAsync(99)).ReturnsAsync((Cliente?)null);

            var resultado = await _service.AtualizarAsync(99, AtualizarDtoValido());

            Assert.False(resultado);
            _repositoryMock.Verify(r => r.Atualizar(It.IsAny<Cliente>()), Times.Never);
        }

        [Fact]
        public async Task AtualizarAsync_ComDadosValidos_DeveAtualizarCliente()
        {
            var cliente = ClienteNoBanco();
            _repositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(cliente);

            var resultado = await _service.AtualizarAsync(1, AtualizarDtoValido());

            Assert.True(resultado);
            Assert.Equal("Carlos Souza Lima", cliente.Nome);
            Assert.Equal("carlos.lima@email.com", cliente.Email);
            _repositoryMock.Verify(r => r.Atualizar(cliente), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_ComCpfDeOutroCliente_DeveLancarExcecao()
        {
            _repositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(ClienteNoBanco());
            _repositoryMock.Setup(r => r.CpfExisteAsync("12345678909", 1)).ReturnsAsync(true);

            await Assert.ThrowsAsync<ArgumentException>(() => _service.AtualizarAsync(1, AtualizarDtoValido()));
        }

        [Fact]
        public async Task AtualizarAsync_ComCpfInvalido_DeveLancarExcecao()
        {
            _repositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(ClienteNoBanco());

            var dto = AtualizarDtoValido() with { Cpf = "12345678900" };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.AtualizarAsync(1, dto));
        }

        // ---------- RemoverAsync ----------

        [Fact]
        public async Task RemoverAsync_ClienteInexistente_DeveRetornarFalse()
        {
            _repositoryMock.Setup(r => r.ObterPorIdAsync(99)).ReturnsAsync((Cliente?)null);

            var resultado = await _service.RemoverAsync(99);

            Assert.False(resultado);
            _repositoryMock.Verify(r => r.Remover(It.IsAny<Cliente>()), Times.Never);
        }

        [Fact]
        public async Task RemoverAsync_ClienteComVeiculos_DeveLancarExcecao()
        {
            _repositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(ClienteNoBanco());
            _repositoryMock.Setup(r => r.PossuiVeiculosAsync(1)).ReturnsAsync(true);

            await Assert.ThrowsAsync<ArgumentException>(() => _service.RemoverAsync(1));
            _repositoryMock.Verify(r => r.Remover(It.IsAny<Cliente>()), Times.Never);
        }

        [Fact]
        public async Task RemoverAsync_ClienteSemVeiculos_DeveRemover()
        {
            var cliente = ClienteNoBanco();
            _repositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(cliente);

            var resultado = await _service.RemoverAsync(1);

            Assert.True(resultado);
            _repositoryMock.Verify(r => r.Remover(cliente), Times.Once);
        }

        // ---------- Consultas ----------

        [Fact]
        public async Task ObterPorIdAsync_ClienteInexistente_DeveRetornarNull()
        {
            _repositoryMock.Setup(r => r.ObterPorIdComVeiculosAsync(99)).ReturnsAsync((Cliente?)null);

            var resultado = await _service.ObterPorIdAsync(99);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ObterPorIdAsync_DeveRetornarClienteComVeiculos()
        {
            var cliente = ClienteNoBanco();
            cliente.Veiculos.Add(new Veiculo { Id = 1, Placa = "ABC1D23", ClienteId = 1 });
            cliente.Veiculos.Add(new Veiculo { Id = 2, Placa = "XYZ9K87", ClienteId = 1 });
            _repositoryMock.Setup(r => r.ObterPorIdComVeiculosAsync(1)).ReturnsAsync(cliente);

            var resultado = await _service.ObterPorIdAsync(1);

            Assert.NotNull(resultado);
            Assert.Equal(2, resultado.Veiculos.Count());
        }

        [Fact]
        public async Task ObterTodosClientesAsync_DeveRetornarTodosOsClientes()
        {
            var clientes = new List<Cliente> { ClienteNoBanco(), ClienteNoBanco() };
            _repositoryMock.Setup(r => r.ObterTodosAsync()).ReturnsAsync(clientes);

            var resultado = await _service.ObterTodosClientesAsync();

            Assert.Equal(2, resultado.Count());
        }
    }
}