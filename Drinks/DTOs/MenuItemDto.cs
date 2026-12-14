namespace Drinks.DTOs
{
    internal record MenuItemDto
    {
        public int Id { get; set; } = 0;
        public int Number { get; set; }
        public string Name { get; set; } = string.Empty;
    };
}
