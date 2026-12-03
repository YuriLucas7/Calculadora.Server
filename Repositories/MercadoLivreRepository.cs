using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Calculadora.Server.Models;
using Calculadora.Server.Validations;
using Microsoft.AspNetCore.WebUtilities;

namespace Calculadora.Server.Repositories;

public sealed class MercadoLivreRepository(HttpClient client, IConfiguration configuration)
{
    public async Task<HunterSearchResponse> Buscar(string term, int limit, CancellationToken ct)
    {
        var accessToken = configuration["MERCADO_LIVRE_ACCESS_TOKEN"]?.Trim();
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new ApiException(503, "Credenciais do Mercado Livre não configuradas.");
        }

        var path = QueryHelpers.AddQueryString("sites/MLB/search", new Dictionary<string, string?>
        {
            ["q"] = term,
            ["limit"] = limit.ToString(System.Globalization.CultureInfo.InvariantCulture)
        });
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        try
        {
            using var response = await client.SendAsync(request, ct);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                throw new ApiException(502, "O Mercado Livre recusou a consulta. Verifique o token e as permissões da aplicação.");
            }
            if (!response.IsSuccessStatusCode)
            {
                throw new ApiException(502, "O Mercado Livre não conseguiu responder à consulta.");
            }

            return await response.Content.ReadFromJsonAsync<HunterSearchResponse>(ct)
                ?? throw new ApiException(502, "O Mercado Livre retornou uma resposta vazia.");
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new ApiException(504, "A consulta ao Mercado Livre excedeu o tempo limite.");
        }
        catch (HttpRequestException)
        {
            throw new ApiException(502, "Falha de conexão com o Mercado Livre.");
        }
        catch (JsonException)
        {
            throw new ApiException(502, "O Mercado Livre retornou uma resposta inválida.");
        }
    }
}
