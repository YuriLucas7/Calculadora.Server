using System.Text.Json.Serialization;

namespace Calculadora.Server.Models;

public sealed record HunterSearchResponse(IReadOnlyList<HunterListing> Results);

public sealed record HunterListing(
    string Id,
    string Title,
    decimal Price,
    [property: JsonPropertyName("original_price")] decimal? OriginalPrice,
    string? Thumbnail,
    string Permalink,
    string? Condition,
    HunterShipping? Shipping,
    HunterSeller? Seller,
    HunterInstallments? Installments);

public sealed record HunterShipping([property: JsonPropertyName("free_shipping")] bool FreeShipping);
public sealed record HunterSeller(string? Nickname);
public sealed record HunterInstallments(int Quantity, decimal Amount);
