using System.Text.Json.Serialization;

namespace Drinks.DTOs
{
    internal record CategoryResponseDto
    (
        [property: JsonPropertyName("drinks")]
        List<CategoryDto> Categories
    );
}
