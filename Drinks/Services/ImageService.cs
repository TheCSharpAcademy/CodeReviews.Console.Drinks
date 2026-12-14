using Drinks.DTOs;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Drinks.Services
{
    internal class ImageService
    {
        private readonly HttpClient _httpClient;
        public ImageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        internal async Task<IRenderable> GetImageAsync(DrinksInfoDto drinksInfo)
        {
            var imageUrl = typeof(DrinksInfoDto).GetProperty("strDrinkThumb")?.GetValue(drinksInfo) as string;

            if (string.IsNullOrWhiteSpace(imageUrl)) return new Markup("[grey]No image found[/]");
            try
            {
                var imageBytes = await _httpClient.GetByteArrayAsync(imageUrl + "/small");

                return new CanvasImage(imageBytes).MaxWidth(200).BicubicResampler();
            }
            catch (HttpRequestException)
            {
                return new Markup("[red]Unable to load image[/]");
            }

        }
    }
}
