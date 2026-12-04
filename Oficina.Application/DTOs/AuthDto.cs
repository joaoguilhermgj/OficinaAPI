namespace Oficina.Application.DTOs
{
      public record LoginDto(string Email, string Senha);

      public record LoginRespostaDto(string Token, string Nome, string Email, IEnumerable<string> Perfis);

      public record CriarUsuarioDto(string Nome, string Email, string Senha, string Perfil);
    }

