using Drinks.Api;
using Drinks.Services;
using Drinks.UI.Components;
using Drinks.UI.Layouts;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Drinks.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddCustomServices(this IServiceCollection services)
        {
            services.AddTransient<MainLayout>();
            services.AddTransient<DrinksService>();
            services.AddTransient<SideBar>();
            services.AddScoped<ImageService>();
            services.AddSingleton<MostSelectedDrink>();
            services.AddSingleton<FavouriteDrinks>();
            services.AddScoped<ApiRetryService>();
            services.AddTransient<MainListNavigation>();
            services.AddTransient<FavouritesListNavigation>();

            services.AddHttpClient<IDrinkApiClient, DrinkApiClient>(client =>
            {
                client.BaseAddress = new Uri("http://www.thecocktaildb.com/api/json/v1/1/");

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            return services;
        }
    }

}
