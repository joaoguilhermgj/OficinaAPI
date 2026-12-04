using Oficina.Application.DTOs;
using Oficina.Application.Service;
using Oficina.Infrastructure.Identity;

namespace Oficina.API.Endpoints
{
    public static class ClienteEndpoints
    {
        public static void MapClienteEndpoints(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/clientes")
                .WithTags("Clientes")
                .RequireAuthorization();

            grupo.MapGet("/", async (ClienteService service) =>
                Results.Ok(await service.ObterTodosClientesAsync()));

            grupo.MapGet("/{id:int}", async (int id, ClienteService service) =>
            {
                var cliente = await service.ObterPorIdAsync(id);
                return cliente is null ? Results.NotFound() : Results.Ok(cliente);
            });

            grupo.MapPost("/", async (CriarClienteDto dto, ClienteService service) =>
            {
                var criado = await service.CriarAsync(dto);
                return Results.Created($"/api/clientes/{criado.Id}", criado);
            });

            grupo.MapPut("/{id:int}", async (int id, AtualizarClienteDto dto, ClienteService service) =>
            {
                var atualizado = await service.AtualizarAsync(id, dto);
                return atualizado ? Results.NoContent() : Results.NotFound();
            });

            grupo.MapDelete("/{id:int}", async (int id, ClienteService service) =>
            {
                var removido = await service.RemoverAsync(id);
                return removido ? Results.NoContent() : Results.NotFound();
            })
            .RequireAuthorization(politica => politica.RequireRole(Perfis.Admin));
        }
    }
}