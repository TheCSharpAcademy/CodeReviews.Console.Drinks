using System.Text.Json.Serialization;

namespace Drinks.DTOs
{
    internal record DrinksDto
    (
        [property: JsonPropertyName("strDrink")]
        string Name,
        [property: JsonPropertyName("strDrinkThumb")]
        string ThumbnailUrl,
        [property: JsonPropertyName("idDrink")]
        int Id
    );
}
