using Drinks.UI.Enums;

namespace Drinks.Services
{
    internal class FavouritesListNavigation
    {
        private int _favouriteIndex;
        public int FavouriteIndex => _favouriteIndex;

        internal NavigationAction HandleKey(ConsoleKey key, int favouriteDrinksCount)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    HandleNavigation(key, favouriteDrinksCount);
                    return NavigationAction.None;
                case ConsoleKey.DownArrow:
                    HandleNavigation(key, favouriteDrinksCount);
                    return NavigationAction.None;
                case ConsoleKey.Tab:
                    return NavigationAction.SwitchList;
                case ConsoleKey.Enter:
                    return NavigationAction.Select;
            }
            return NavigationAction.None;
        }

        internal void HandleNavigation(ConsoleKey key, int favouriteDrinksCount)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _favouriteIndex = Math.Max(0, _favouriteIndex - 1);
                    break;
                case ConsoleKey.DownArrow:
                    _favouriteIndex = Math.Min(favouriteDrinksCount - 1, _favouriteIndex + 1);
                    break;
            }
        }

        internal void Reset()
        {
            _favouriteIndex = 0;
        }
    }
}

