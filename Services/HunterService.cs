using Calculadora.Server.Models;
using Calculadora.Server.Repositories;
using Calculadora.Server.Validations;

namespace Calculadora.Server.Services;

public sealed class HunterService(MercadoLivreRepository repository)
{
    public Task<HunterSearchResponse> Buscar(string? marketplace, string? query, int? limit, CancellationToken ct)
    {
        if (marketplace != "mercadoLivre")
        {
            throw new ApiException(400, "Marketplace ainda não conectado.");
        }

        var term = query?.Trim() ?? "";
        if (term.Length is < 2 or > 120)
        {
            throw new ApiException(400, "Digite entre 2 e 120 caracteres para pesquisar.");
        }

        return repository.Buscar(term, Math.Clamp(limit ?? 24, 1, 50), ct);
    }
}
