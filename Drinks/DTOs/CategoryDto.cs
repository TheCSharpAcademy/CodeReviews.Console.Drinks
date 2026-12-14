using System.Text.Json.Serialization;

namespace Drinks.DTOs
{
    internal record CategoryDto
    (
        [property: JsonPropertyName("strCategory")]
        string Name
    );
}
