using Drinks.DTOs;

namespace Drinks.Api
{
    internal interface IDrinkApiClient
    {
        Task<IReadOnlyList<CategoryDto>> GetDrinkCategoriesAsync();
        Task<IReadOnlyList<DrinksDto>> GetDrinksByCategoryAsync(string category);
        Task<DrinksInfoDto?> GetDrinkInfoByIdAsync(int id);
    }
}
