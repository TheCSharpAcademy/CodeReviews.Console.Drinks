using Spectre.Console;

namespace Drinks.Helpers
{
    internal static class EnsureMinimumSize
    {
        internal static void EnsureMinSize(int minWidth, int minHeight)
        {
            while (Console.WindowWidth < minWidth || Console.WindowHeight < minHeight)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[bold red]Window too small: {Console.WindowWidth} x {Console.WindowHeight}[/] \n\n Please increase the size until the console window is at least 200 x 100");
                System.Threading.Thread.Sleep(250);
            }
            AnsiConsole.Clear();
        }
    }
}
