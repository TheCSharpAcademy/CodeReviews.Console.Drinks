using Spectre.Console;
using System.Text.Json;

namespace Drinks.Services
{
    internal class ApiRetryService
    {
        internal async Task<T?> ExecuteApiRequestWithRetryAsync<T>(Func<Task<T>> request, Action<Panel> displayError) where T : class
        {
            const int maxAttempts = 3;

            for (int i = 1; i <= maxAttempts; i++)
            {
                try
                {
                    return await request();
                }
                catch (HttpRequestException)
                {
                    displayError(new Panel("Unable to communicate with CocktailDB.\n\n Please check your connection or try again later.")
                        .BorderColor(Color.Red)
                        .Expand());

                    Console.ReadKey(true);

                    return null;
                }
                catch (JsonException)
                {
                    displayError(new Panel("We receive an invalid response from CockTailDB\n\nPlease contact support \n\n The application will now close, press any key to continue...")
                    .BorderColor(Color.Red)
                    .Expand());

                    Console.ReadKey(true);

                    return null;
                }
                catch (TaskCanceledException) when (i < maxAttempts)
                {
                    displayError(new Panel($"The request timed out\n\nPress any key to retry...\n\n Retry attempt: ({i} of {maxAttempts})")
                   .BorderColor(Color.Red)
                   .Expand());

                    Console.ReadKey();
                }
                catch (TaskCanceledException)
                {
                    displayError(new Panel("The request timed out and the retry limit has been reached\n\nThe application will close, press any key to continue...")
                   .BorderColor(Color.Red)
                   .Expand());

                    Console.ReadKey(true);

                    return null;
                }
            }

            return null;
        }
    }
}
