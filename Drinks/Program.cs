using Drinks.Extensions;
using Drinks.Helpers;
using Drinks.Services;
using Drinks.UI.Layouts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);
builder.Services.AddCustomServices();
builder.Services.AddHttpClient<ImageService>();

//EnsureMinimumSize.EnsureMinSize(150, 50);


using var host = builder.Build();
using var scope = host.Services.CreateAsyncScope();

var mainLayout = scope.ServiceProvider.GetRequiredService<MainLayout>();

await mainLayout.Show();
