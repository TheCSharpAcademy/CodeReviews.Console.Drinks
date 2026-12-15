using Drinks.DTOs;
using System.Net.Http.Json;

namespace Drinks.Api
{
    internal class DrinkApiClient : IDrinkApiClient
    {
        private readonly HttpClient _httpClient;

        public DrinkApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetDrinkCategoriesAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<CategoryResponseDto>("list.php?c=list");

            return response?.Categories ?? [];
        }

        public async Task<IReadOnlyList<DrinksDto>> GetDrinksByCategoryAsync(string category)
        {
            var response = await _httpClient.GetFromJsonAsync<DrinksResponseDto>($"filter.php?c={category}");

            return response?.Drinks ?? [];
        }

        public async Task<DrinksInfoDto?> GetDrinkInfoByIdAsync(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<DrinksInfoResponseDto>($"lookup.php?i={id}");

            return response?.drinksInfo?.FirstOrDefault();
        }
    }
}
