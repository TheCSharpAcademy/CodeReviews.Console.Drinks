using Drinks.DTOs;
using Spectre.Console;

namespace Drinks.UI.Components
{
    internal class FavouriteDrinks
    {
        List<MenuItemDto> favouriteDrinks = new();

        public void AddDrinkToFavourites(MenuItemDto drink)
        {
            if (favouriteDrinks.Contains(drink)) return;

            favouriteDrinks.Add(drink);
            RemoveOldestFavouriteDrink();
        }

        public void RemoveOldestFavouriteDrink()
        {
            if (favouriteDrinks.Count > 5)
            {
                favouriteDrinks.RemoveAt(0);
            }
        }

        public Panel Show(int favouritesIndex, bool mainListActive)
        {
            var drinks = "";
            //int index = 1;

            var rows = favouriteDrinks.Select((v, index) =>
           index == favouritesIndex ? $"[bold green]{index + 1}. {v.Name}[/]" : $"{index + 1}.  {v.Name}"
       );

            foreach (var r in rows)
            {
                drinks = drinks + $"{r} \n";
            }

            return new Panel(FavouriteDrinksExists() > 0 ? drinks : "No Favourite Drinks Found")
                .Header("Favourite Drinks")
                .Border(mainListActive ? BoxBorder.Square : BoxBorder.Double)
                .BorderColor(mainListActive ? Color.Orange3 : Color.Orange1)
                .Expand();
        }

        public MenuItemDto? GetFavouriteDrinkItem(int favouritesIndex)
        {
            return favouriteDrinks[favouritesIndex];
        }

        public int FavouriteDrinksExists()
        {
            return favouriteDrinks.Count;
        }

    }
}
