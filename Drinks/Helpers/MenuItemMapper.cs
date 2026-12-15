using Drinks.DTOs;

namespace Drinks.Helpers
{
    internal static class MenuItemMapper
    {
        public static IReadOnlyList<MenuItemDto> ToMenuItems(IEnumerable<CategoryDto> categories)
        {
            var list = categories.Select((c, Index) => new MenuItemDto
            {
                Number = Index,
                Name = c.Name
            }).ToList();

            list.Add(new MenuItemDto { Number = list.Count, Name = "Exit" });

            return list;
        }

        public static IReadOnlyList<MenuItemDto> ToMenuItems(IEnumerable<DrinksDto> drinks)
        {
            var list = drinks.Select((d, Index) => new MenuItemDto
            {
                Id = d.Id,
                Number = Index,
                Name = d.Name
            }).ToList();

            list.Add(new MenuItemDto { Id = list.Count, Name = "Back" });

            return list;
        }
    }
}
