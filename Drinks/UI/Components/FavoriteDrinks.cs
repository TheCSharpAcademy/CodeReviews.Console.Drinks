using Drinks.DTOs;
using Spectre.Console;

namespace Drinks.UI.Components
{
    internal class FavoriteDrinks
    {
        List<MenuItemDto> favoriteDrinks = new();

        public void AddDrinkToFavorites(MenuItemDto drink)
        {
            if (favoriteDrinks.Contains(drink)) return;

            favoriteDrinks.Add(drink);
            RemoveOldestFavoriteDrink();
        }

        public void RemoveOldestFavoriteDrink()
        {
            if (favoriteDrinks.Count > 5)
            {
                favoriteDrinks.RemoveAt(0);
            }
        }

        public Panel Show(int favoritesIndex, bool mainListActive)
        {
            var drinks = "";
            //int index = 1;

            var rows = favoriteDrinks.Select((v, index) =>
           index == favoritesIndex ? $"[bold green]{index + 1}. {v.Name}[/]" : $"{index + 1}.  {v.Name}"
       );

            foreach (var r in rows)
            {
                drinks = drinks + $"{r} \n";
            }

            return new Panel(FavoriteDrinksExists() > 0 ? drinks : "No Favorite Drinks Found")
                .Header("Favorite Drinks")
                .Border(mainListActive ? BoxBorder.Square : BoxBorder.Double)
                .BorderColor(mainListActive ? Color.Orange3 : Color.Orange1)
                .Expand();
        }

        public MenuItemDto? GetFavoriteDrinkItem(int favoritesIndex)
        {
            return favoriteDrinks[favoritesIndex];
        }

        public int FavoriteDrinksExists()
        {
            return favoriteDrinks.Count;
        }

    }
}
