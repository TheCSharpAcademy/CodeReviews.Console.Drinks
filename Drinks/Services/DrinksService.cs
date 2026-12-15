using Drinks.Api;
using Drinks.DTOs;

namespace Drinks.Services
{
    internal class DrinksService
    {
        private readonly IDrinkApiClient _drinkApiClient;

        public DrinksService(IDrinkApiClient drinkApiClient)
        {
            _drinkApiClient = drinkApiClient;
        }

        internal async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync()
        {
            return await _drinkApiClient.GetDrinkCategoriesAsync();
        }

        internal async Task<IReadOnlyList<DrinksDto>> GetDrinksByCategoryAsync(string category)
        {
            return await _drinkApiClient.GetDrinksByCategoryAsync(category);
        }

        internal async Task<DrinksInfoDto?> GetDrinkInfoByIdAsync(int id)
        {
            return await _drinkApiClient.GetDrinkInfoByIdAsync(id);
        }
    }
}
