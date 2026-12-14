using System.Text.Json.Serialization;

namespace Drinks.DTOs
{
    internal record DrinksInfoResponseDto
    (
        [property: JsonPropertyName("drinks")]
        List<DrinksInfoDto>? drinksInfo
    );
}
