using Drinks.UI.Enums;

namespace Drinks.Services
{
    internal class MainListNavigation
    {
        private int _selectedIndex;
        private int _scrollOffset;
        private const int _visibleItems = 20;
        public int SelectedIndex => _selectedIndex;
        public int VisibleItems => _visibleItems;
        public int ScrollOffset => _scrollOffset;

        internal NavigationAction HandleKey(ConsoleKey key, int menuItemsCount)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    HandleNavigation(key, menuItemsCount);
                    return NavigationAction.None;
                case ConsoleKey.DownArrow:
                    HandleNavigation(key, menuItemsCount);
                    return NavigationAction.None;
                case ConsoleKey.Enter:
                    return menuItemsCount > 0 ? NavigationAction.Select : NavigationAction.None;
                case ConsoleKey.Tab:
                    return menuItemsCount > 0 ? NavigationAction.SwitchList : NavigationAction.None;
                case ConsoleKey.F:
                    return menuItemsCount > 0 ? NavigationAction.ToggleFavourite : NavigationAction.None;
            }

            return NavigationAction.None;
        }

        internal void HandleNavigation(ConsoleKey key, int menuItemsCount)
        {
            if (menuItemsCount <= 0) return;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _selectedIndex = Math.Max(0, _selectedIndex - 1);
                    UpdateScrollPosition(menuItemsCount);
                    break;
                case ConsoleKey.DownArrow:
                    _selectedIndex = Math.Min(menuItemsCount - 1, _selectedIndex + 1);
                    UpdateScrollPosition(menuItemsCount);
                    break;
            }
        }

        internal void Reset()
        {
            _selectedIndex = 0;
            _scrollOffset = 0;
        }

        private void UpdateScrollPosition(int itemCount)
        {
            if (_selectedIndex < _scrollOffset)
            {
                _scrollOffset = _selectedIndex;
            }
            else if (_selectedIndex >= _scrollOffset + _visibleItems)
            {
                _scrollOffset = _selectedIndex - _visibleItems + 1;
            }
        }
    }
}
