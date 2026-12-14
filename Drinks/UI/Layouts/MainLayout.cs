using Drinks.DTOs;
using Drinks.Helpers;
using Drinks.Services;
using Drinks.UI.Components;
using Drinks.UI.Enums;
using Spectre.Console;

namespace Drinks.UI.Layouts
{
    internal class MainLayout
    {
        private readonly DrinksService _drinksService;
        private readonly ImageService _imageService;
        private readonly ApiRetryService _apiRetryService;
        private readonly SideBar _sideBar;
        private readonly MostSelectedDrink _mostSelectedDrink;
        private readonly FavouriteDrinks _favouriteDrinks;
        private readonly MainListNavigation _mainListNavigation;
        private readonly FavouritesListNavigation _favouritesListNavigation;


        private bool _mainListActive = true;
        private bool isRunning = true;
        private readonly Layout layout = new Layout("root");

        private IReadOnlyList<CategoryDto>? categories;

        private string topDrink = "";

        private MenuState _currentState = MenuState.Categories;
        private IReadOnlyList<MenuItemDto> _menuItems;

        public MainLayout(DrinksService drinksService,
            ImageService imageService,
            SideBar sidebar,
            MostSelectedDrink mostSelectedDrink,
            FavouriteDrinks favouriteDrinks,
            ApiRetryService apiRetryService,
            MainListNavigation mainListNavigation,
            FavouritesListNavigation favouritesListNavigation)
        {
            _drinksService = drinksService;
            _imageService = imageService;
            _apiRetryService = apiRetryService;
            _sideBar = sidebar;
            _mostSelectedDrink = mostSelectedDrink;
            _favouriteDrinks = favouriteDrinks;
            _mainListNavigation = mainListNavigation;
            _favouritesListNavigation = favouritesListNavigation;
        }

        internal async Task Show()
        {
            AnsiConsole.Clear();

            categories = await _apiRetryService.ExecuteApiRequestWithRetryAsync(
               () => _drinksService.GetCategoriesAsync(),
               panel => AnsiConsole.Write(panel));

            if (categories is null) return;

            _menuItems = MenuItemMapper.ToMenuItems(categories);

            BuildInitialLayout();

            await AnsiConsole.Live(layout).StartAsync(async ctx =>
            {
                ctx.Refresh();


                while (isRunning)
                {
                    var key = Console.ReadKey(true);
                    NavigationAction action;

                    switch (_mainListActive)
                    {
                        case true:
                            action = _mainListNavigation.HandleKey(key.Key, _menuItems.Count);
                            break;
                        case false:
                            action = _favouritesListNavigation.HandleKey(key.Key, _favouriteDrinks.FavouriteDrinksExists());
                            break;

                    }

                    switch (action)
                    {
                        case NavigationAction.SwitchList:
                            if (_favouriteDrinks.FavouriteDrinksExists() > 0) _mainListActive = !_mainListActive;
                            _favouritesListNavigation.Reset();
                            break;
                        case NavigationAction.Select:
                            if (_mainListActive)
                            {
                                await HandleMainListSelectionAsync(_mainListNavigation.SelectedIndex);
                            }
                            else
                            {
                                await HandleFavouritesSelectionAsync(_favouritesListNavigation.FavouriteIndex);
                            }
                            ctx.Refresh();
                            break;
                        case NavigationAction.ToggleFavourite:
                            if (_currentState == MenuState.Drinks && _menuItems[_mainListNavigation.SelectedIndex].Name != "Back")
                            {
                                HandleFavouritesSelection(_mainListNavigation.SelectedIndex);
                            }
                            ctx.Refresh();
                            break;
                    }


                    layout["SideBarMenu"].Update(_sideBar.Build(_menuItems, _mainListNavigation.SelectedIndex, _mainListNavigation.ScrollOffset, _mainListNavigation.VisibleItems, _mainListActive));
                    layout["Favourites"].Update(_favouriteDrinks.Show(_favouritesListNavigation.FavouriteIndex, _mainListActive));
                    layout["topDrink"].Update(new Panel(new Markup($"[bold]{topDrink}[/]")).Header("[bold]Top Drink[/]").Expand());

                    ctx.Refresh();
                }

                return Task.CompletedTask;
            });

        }

        internal async Task HandleMainListSelectionAsync(int selectedIndex)
        {
            if (_menuItems[selectedIndex].Name == "Exit")
            {
                isRunning = false;
            }
            else if (_menuItems[selectedIndex].Name == "Back" && _currentState == MenuState.Drinks)
            {
                _menuItems = MenuItemMapper.ToMenuItems(categories);
                _mainListNavigation.Reset();
                _currentState = MenuState.Categories;
            }
            else if (_currentState == MenuState.Categories && _menuItems[selectedIndex].Name != "Exit")
            {
                var drinks = await _apiRetryService.ExecuteApiRequestWithRetryAsync(
                    () => _drinksService.GetDrinksByCategoryAsync(_menuItems[selectedIndex].Name),
                    panel => layout["content"].Update(panel));

                if (drinks is not null)
                {
                    _menuItems = MenuItemMapper.ToMenuItems(drinks);
                    _currentState = MenuState.Drinks;
                    _mainListNavigation.Reset();
                }
            }
            else if (_currentState == MenuState.Drinks && _menuItems[selectedIndex].Name != "Back")
            {
                var drinkInfo = await _apiRetryService.ExecuteApiRequestWithRetryAsync(
                    () => _drinksService.GetDrinkInfoByIdAsync(_menuItems[selectedIndex].Id),
                    panel => layout["Content"].Update(panel));

                if (drinkInfo is not null)
                {
                    var image = await _imageService.GetImageAsync(drinkInfo);
                    var panel = await contentPanel.Build(drinkInfo, image);
                    _mostSelectedDrink.AddDrinkToSelectionList(drinkInfo.Name);
                    topDrink = _mostSelectedDrink.ShowMostSelectedDrink();

                    layout["content"].Update(panel);
                }
            }
        }

        internal async Task HandleFavouritesSelectionAsync(int favouriteIndex)
        {
            var selectedDrink = _favouriteDrinks.GetFavouriteDrinkItem(favouriteIndex);

            if (selectedDrink is not null)
            {
                var drinkInfo = await _apiRetryService.ExecuteApiRequestWithRetryAsync(
                        () => _drinksService.GetDrinkInfoByIdAsync(selectedDrink.Id),
                        panel => layout["Content"].Update(panel));

                if (drinkInfo is not null)
                {
                    var image = await _imageService.GetImageAsync(drinkInfo);
                    var panel = await contentPanel.Build(drinkInfo, image);
                    _mostSelectedDrink.AddDrinkToSelectionList(drinkInfo.Name);
                    topDrink = _mostSelectedDrink.ShowMostSelectedDrink();

                    layout["content"].Update(panel);
                }
            }
        }

        internal void HandleFavouritesSelection(int selectedIndex)
        {
            _favouriteDrinks.AddDrinkToFavourites(_menuItems[selectedIndex]);
            var panel = _favouriteDrinks.Show(_favouritesListNavigation.FavouriteIndex, _mainListActive);
            layout["Favourites"].Update(panel);
        }

        internal void BuildInitialLayout()
        {
            layout["root"].SplitColumns(
               new Layout("SideBar").Size(30).MinimumSize(15),
               new Layout("Content"));

            layout["Sidebar"].SplitRows(
                new Layout("SideBarMenu").Ratio(6),
                new Layout("Drinks").Ratio(4));

            layout["SideBarMenu"].Update(_sideBar.Build(_menuItems, 0, 0, _mainListNavigation.VisibleItems, _mainListActive).Expand());

            var text = Align.Center(new Markup($"{Asci.Show()}"), VerticalAlignment.Middle);
            var initialPanel = new Panel(text).Expand();

            layout["Content"].Update(initialPanel);
            layout["Drinks"].SplitRows(
                new Layout("Favourites").Ratio(3),
                new Layout("TopDrink").Ratio(1));

            layout["Favourites"].Update(_favouriteDrinks.Show(_favouritesListNavigation.FavouriteIndex, _mainListActive));
            layout["TopDrink"].Update(new Panel(new Markup($"[bold]Top drink not found[/]")).Header("[bold]Top Drink[/]").Expand());
        }

    }

}
