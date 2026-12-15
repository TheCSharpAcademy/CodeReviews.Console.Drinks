using Drinks.DTOs;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Drinks.UI.Components
{
    internal class contentPanel
    {
        private static readonly string[] DisplayProperties =
            [
                nameof(DrinksInfoDto.Id),
                nameof(DrinksInfoDto.strTags),
                nameof(DrinksInfoDto.strIBA),
                nameof(DrinksInfoDto.strAlcoholic),
                nameof(DrinksInfoDto.strGlass),

            ];
        internal static async Task<Panel> Build(DrinksInfoDto drinksInfo, IRenderable image)
        {
            var instruction = typeof(DrinksInfoDto).GetProperty($"strInstructions")?.GetValue(drinksInfo) as string;
            var imageUrl = typeof(DrinksInfoDto).GetProperty("strDrinkThumb")?.GetValue(drinksInfo) as string;

            var table = new Table()
                .HideHeaders()
                .AddColumns(["Info", "Measurement"])
                .BorderColor(Color.Yellow3)
                .ShowRowSeparators()
                .Expand();

            var ingredientsTable = new Table()
                .AddColumns(["Ingredient", "Measurement"])
                .BorderColor(Color.Red)
                .Expand();


            var instructionsPanel = new Panel(instruction ?? "No Instructions Found.").BorderColor(Color.Purple).Expand();
            var imagePanel = new Panel(image).Header("Reference Image \\_( ' _ ' )_/").BorderColor(Color.Aquamarine1).PadTop(3).Expand();

            var layout = new Layout("Content")
                .SplitColumns(
                new Layout("Info"),
                new Layout(imagePanel)).Size(200);

            layout["Info"].SplitRows(
                new Layout("tables").Ratio(1),
                new Layout(instructionsPanel).Ratio(1).MinimumSize(2));

            layout["tables"].SplitRows(
                new Layout(table).Ratio(1),
                new Layout(ingredientsTable).Ratio(2));

            for (int i = 1; i < 16; i++)
            {
                var ingredient = typeof(DrinksInfoDto).GetProperty($"strIngredient{i}")?.GetValue(drinksInfo) as string;
                var measurement = typeof(DrinksInfoDto).GetProperty($"strMeasure{i}")?.GetValue(drinksInfo) as string;

                if (string.IsNullOrWhiteSpace(ingredient))
                {
                    continue;
                }

                ingredientsTable.AddRow(ingredient.Trim(), measurement?.Trim() ?? "-");
            }


            foreach (var propertyName in DisplayProperties)
            {
                var property = typeof(DrinksInfoDto).GetProperty(propertyName);

                var value = property?.GetValue(drinksInfo);

                if (value is null || string.IsNullOrWhiteSpace(value.ToString())) continue;

                table.AddRow(property.Name.Replace("str", ""), value.ToString());
            }

            return new Panel(layout).Header(drinksInfo.Name).BorderColor(Color.Orange1).Expand();
        }

    }
}
