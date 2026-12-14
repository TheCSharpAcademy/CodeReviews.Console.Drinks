# Drinks Console Application

A C# console application for browsing cocktail categories and drinks using [TheCocktailDB API](https://www.thecocktaildb.com/). The application uses [Spectre.Console](https://spectreconsole.net/) to provide an interactive terminal interface, including keyboard navigation, drink details, favourites and a most-selected-drink summary.

This project was built as a practical learning exercise to strengthen my C# and .NET skills, particularly around application structure, separation of responsibilities, dependency injection and managing application state.

## Features

- **Browse drink categories** retrieved from TheCocktailDB.
- **Browse drinks by category** and select a drink to view its details.
- **View drink information**, including available ingredients, measurements, instructions and a reference image.
- **Navigate using the keyboard** rather than a sequence of text prompts.
- **Manage a favourites list** shared across the application. The list keeps up to five favourites, removing the oldest entry when another is added.
- **Track the most-selected drink** during the current application run.
- **Handle API failures** with user-facing error messages and retry handling for request timeouts.
- **Display an interactive terminal layout** with a sidebar, content panel, favourites panel and most-selected-drink panel.

## Screenshots

### Main interface

![Main interface](Drinks/Screenshots/Main-menu.png)

### Drink details

![Drink details](Drinks/Screenshots/Most-selected.png)

### Favourites

![Favourites](Drinks/Screenshots/Favourites-menu.png)

### Most-selected drink

![Most-selected drink](Drinks/screenshots/Most-selected-drink.png)

## Technology

- **C#**
- **.NET 10**
- **Spectre.Console** — terminal UI, panels, layouts, tables and styling.
- **Spectre.Console.ImageSharp** — displaying drink images in the terminal.
- **Microsoft.Extensions.Hosting** — application host and service configuration.
- **Microsoft.Extensions.DependencyInjection** — dependency injection and service lifetimes.
- **Microsoft.Extensions.Http** — typed `HttpClient` registration.
- **System.Net.Http.Json** — deserialising API responses.
- **TheCocktailDB API** — cocktail categories, drink listings and drink details.

## Application structure

The project is organised by responsibility rather than placing all application logic in the entry point or main UI class.

```text
Drinks/
├── Api/
│   ├── DrinkApiClient.cs
│   └── IDrinkApiClient.cs
│
├── DTOs/
│   ├── CategoryDto.cs
│   ├── CategoryResponseDto.cs
│   ├── DrinksDto.cs
│   ├── DrinksInfoDto.cs
│   ├── DrinksInfoResponseDto.cs
│   ├── DrinksResponseDto.cs
│   └── MenuItemDto.cs
│
├── Extensions/
│   └── ServiceCollectionExtension.cs
│
├── Helpers/
│   ├── Asci.cs
│   ├── EnsureMinimumSize.cs
│   └── MenuItemMapper.cs
│
├── Services/
│   ├── ApiRetryService.cs
│   ├── DrinksService.cs
│   ├── FavoritesListNavigation.cs
│   ├── ImageService.cs
│   └── MainListNavigation.cs
│
├── UI/
│   ├── Components/
│   │   ├── ContentPanel.cs
│   │   ├── FavoriteDrinks.cs
│   │   ├── MostSelectedDrink.cs
│   │   └── SideBar.cs
│   │
│   ├── Enums/
│   │   ├── MenuState.cs
│   │   └── NavigationAction.cs
│   │
│   └── Layouts/
│       └── MainLayout.cs
│
└── Program.cs
```

### Responsibilities at a glance

- **Api** contains the HTTP client abstraction and its implementation for communicating with TheCocktailDB.
- **DTOs** represent the data transferred from the API and the menu items used by the application.
- **Services** contain application operations such as retrieving drinks, handling API retries and processing navigation input.
- **UI/Components** contains reusable pieces of the terminal interface and application state holders for favourites and drink selections.
- **UI/Layouts** coordinates the main application layout, user interactions and updates to the displayed interface.
- **UI/Enums** defines menu states and the actions returned by navigation.
- **Helpers** contains supporting functionality such as mapping API data into menu items and checking the terminal dimensions.
- **Extensions** keeps dependency injection registrations together rather than placing all registrations in `Program.cs`.

## Architecture and learning outcomes

A major goal of this project was to move beyond writing code that simply works and learn how to organise an application so that it remains understandable and maintainable.

### Separating navigation from the UI

Initially, keyboard handling and navigation behaviour were closely tied to the main layout. As the interface became more interactive, this made the main layout increasingly difficult to read and maintain.

I refactored navigation into separate classes:

- `MainListNavigation` handles movement and selection in the main menu.
- `FavoritesListNavigation` handles movement and selection in the favourites list.
- `NavigationAction` communicates the action requested by the user, such as selecting an item, switching lists or toggling a favourite.

The navigation classes process keyboard input and maintain their own navigation state, such as the selected index and scroll offset. They do not directly update Spectre.Console panels or execute API requests.

`MainLayout` receives the resulting `NavigationAction` and decides what the application should do.

This helped me understand how to separate input handling, navigation state, application behaviour and UI rendering instead of putting all those responsibilities into one large class.

### Understanding and managing application state

The application has state that needs to be shared across different parts of the UI.

For example:

- `FavoriteDrinks` maintains the application's shared favourites list.
- `MostSelectedDrink` tracks drink selections and determines which drink has been selected most often.

These services are registered as **singletons** in the dependency injection container:

```csharp
services.AddSingleton<FavoriteDrinks>();
services.AddSingleton<MostSelectedDrink>();
```

I chose singleton lifetimes because these objects represent application-wide state, not state belonging to an individual menu or layout instance.

This helped me understand the difference between transient, scoped and singleton services, and how the lifetime of a service affects the lifetime and sharing of its in-memory state.

The state is retained while the same application host and dependency injection container remain alive. It is not permanent storage: restarting the application creates new instances and resets this in-memory state.

### Abstracting complex code into smaller classes

As the application grew, I learned to recognise when a method or class was taking on too many responsibilities.

Rather than keeping all the implementation details in `MainLayout`, I extracted functionality into focused classes. Examples include:

- `MenuItemMapper` for converting API DTOs into menu items.
- `ContentPanel` for building the drink details interface.
- `SideBar` for rendering the main menu.
- `ApiRetryService` for handling API request failures and retry behaviour.
- `ImageService` for retrieving and displaying drink images.
- The navigation classes for handling keyboard input and navigation state.

This improved readability by allowing the main layout to coordinate the application without containing every implementation detail.

It also helped me understand that abstraction should solve a real readability or responsibility problem. Adding more classes or design patterns is not automatically better; each class should have a clear purpose.

### Dependency injection and the Generic Host

The application uses `Host.CreateApplicationBuilder(args)` to configure the application and its services.

Service registrations are grouped in `ServiceCollectionExtension`, keeping `Program.cs` focused on application startup.

The project also uses a typed `HttpClient` for the drinks API. This helped me practise constructor injection, service registration and choosing service lifetimes based on how an object is intended to be used.

## Running the application

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- An internet connection to access TheCocktailDB API.
- A terminal window large enough to display the application interface.

### Run locally

Clone the repository:

```bash
git clone <repository-url>
```

Navigate to the solution directory:

```bash
cd Drinks
```

Run the application:

```bash
dotnet run --project Drinks/Drinks.csproj
```

If your repository layout differs, adjust the project path accordingly.

The application retrieves its drink data from TheCocktailDB at runtime, so an internet connection is required.

## Keyboard controls

| Key | Action |
|---|---|
| `↑` / `↓` | Move through the active list |
| `Enter` | Select the highlighted item |
| `Tab` | Switch between the main list and favourites |
| `F` | Add the selected drink to favourites (when browsing drinks) |

The application also provides menu entries such as `Back` and `Exit` where appropriate.

## Current limitations

- Favourites and most-selected-drink statistics are held in memory. They reset when the application is restarted.
- The favourites list is limited to five entries; adding another removes the oldest favourite.
- The most-selected-drink statistic counts selections during the current application run.
- The application depends on TheCocktailDB API and an internet connection for drink data.
- The application is designed as a console learning project rather than a production multi-user system.

## What I learned

This project gave me practical experience with:

- Consuming a REST API using `HttpClient`.
- Deserialising JSON responses into C# DTOs.
- Using interfaces to separate an API abstraction from its implementation.
- Building a terminal UI with Spectre.Console.
- Managing keyboard navigation and UI state.
- Separating navigation logic from UI rendering and application behaviour.
- Using enums to represent application states and navigation actions.
- Applying dependency injection with the .NET Generic Host.
- Understanding singleton, scoped and transient service lifetimes.
- Extracting complex or repetitive implementation details into smaller, focused classes.
- Improving readability and maintainability through separation of responsibilities.
- Handling HTTP errors, timeouts and retry scenarios.

## Future improvements

Possible next steps for the project include:

- Adding unit tests for navigation boundaries, selected indices and returned navigation actions.
- Improving validation around collection indices and empty lists.
- Refining API error handling and user feedback.
- Continuing to improve the separation between application state, UI components and application orchestration.

---

**Purpose:** A hands-on C#/.NET project focused on learning, experimentation and improving software design through practical implementation.
