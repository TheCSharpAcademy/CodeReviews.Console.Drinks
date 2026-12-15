using Drinks.DTOs;
using Spectre.Console;

namespace Drinks.UI.Components
{
    internal class SideBar
    {
        internal Panel Build(IReadOnlyList<MenuItemDto> menuItems, int selectedIndex, int scrollOffset, int visableItems, bool mainListActive)
        {
            var visableItemsList = menuItems.Skip(scrollOffset).Take(visableItems).ToList();

            var rows = visableItemsList.Select((v, index) =>
                index == selectedIndex - scrollOffset ? $"[bold green] {v.Name}[/]" : $"  {v.Name}"
            );


            return new Panel("\n\n" + string.Join("\n", rows))
                .Header(" Drinks Info ")
                .Border(mainListActive ? BoxBorder.Double : BoxBorder.Heavy)
                .BorderColor(Color.BlueViolet)
                .Expand();
        }
    }
}
