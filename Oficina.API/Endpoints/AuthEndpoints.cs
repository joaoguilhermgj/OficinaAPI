using Microsoft.AspNetCore.Identity;
using Oficina.Application.Interfaces;
using Oficina.Infrastructure.Identity;
using Oficina.Application.DTOs;

namespace Oficina.API.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/auth")
            .WithTags("Autenticação");

            grupo.MapPost("/login", async (
                LoginDto dto,
                UserManager<ApplicationUser> userManager,
                SignInManager<ApplicationUser> signInManager,
                ITokenService tokenService) =>
            {
                var usuario = await userManager.FindByEmailAsync(dto.Email ?? string.Empty);
                if (usuario is null)
                    return Results.Unauthorized();

                var resultado = await signInManager.CheckPasswordSignInAsync(usuario, dto.Senha ?? string.Empty, lockoutOnFailure: true);
                if (!resultado.Succeeded)
                    return Results.Unauthorized();

                var roles = await userManager.GetRolesAsync(usuario);
                var token = tokenService.GerarToken(usuario.Id, usuario.Email!, usuario.Nome, roles);

                return Results.Ok(new LoginRespostaDto(token, usuario.Nome, usuario.Email!, roles));
            })
            .AllowAnonymous();

            grupo.MapPost("/usuarios", async (
                    CriarUsuarioDto dto,
                    UserManager<ApplicationUser> userManager) =>
            {
                if (!Perfis.Todos.Contains(dto.Perfil))
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Requisição inválida",
                        detail: $"Perfil inválido. Use: {string.Join(", ", Perfis.Todos)}.");

                var usuario = new ApplicationUser
                {
                    UserName = dto.Email,
                    Email = dto.Email,
                    Nome = dto.Nome
                };

                var resultado = await userManager.CreateAsync(usuario, dto.Senha);

                if (!resultado.Succeeded)
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Requisição inválida",
                        detail: string.Join(" ", resultado.Errors.Select(e => e.Description)));

                await userManager.AddToRoleAsync(usuario, dto.Perfil);

                return Results.Created($"/api/auth/usuarios/{usuario.Id}",
                    new { usuario.Id, usuario.Nome, usuario.Email, Perfil = dto.Perfil });
            })
            .RequireAuthorization(politica => politica.RequireRole(Perfis.Admin));


        }
    }
}
