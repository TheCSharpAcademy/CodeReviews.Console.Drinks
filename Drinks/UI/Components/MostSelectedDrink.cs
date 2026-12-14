namespace Drinks.UI.Components
{
    internal class MostSelectedDrink
    {
        List<string> drinks = new();
        internal void AddDrinkToSelectionList(string name)
        {
            drinks.Add(name);
        }

        internal string? ShowMostSelectedDrink()
        {
            return drinks.GroupBy(x => x)
                    .MaxBy(x => x.Count())
                    .Key;
        }
    }
}
