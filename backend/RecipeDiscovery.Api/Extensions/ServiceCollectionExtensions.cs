using System.Reflection;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.OpenApi;
using RecipeDiscovery.Api.GraphQL;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRecipeDiscoveryServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMemoryCache();

        var mealDbBaseUrl = configuration["TheMealDb:BaseUrl"] ?? "https://www.themealdb.com/api/json/v1/1/";
        var timeoutSeconds = configuration.GetValue("TheMealDb:TimeoutSeconds", 5);

        // Register pure HTTP client separately, then decorate with CachedMealDbClient (Decorator pattern).
        services.AddHttpClient<MealDbClient>(client =>
        {
            client.BaseAddress = new Uri(mealDbBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
        });

        services.AddTransient<IMealDbClient>(sp =>
            new CachedMealDbClient(
                sp.GetRequiredService<MealDbClient>(),
                sp.GetRequiredService<IMemoryCache>()));

        services.AddSingleton<IFallbackRecipeProvider, StaticFallbackRecipeProvider>();
        services.AddSingleton<IRecipeQueryEngine, RecipeQueryEngine>();
        services.AddSingleton<IIngredientNutritionProvider, InMemoryIngredientNutritionProvider>();
        services.AddSingleton<INutritionService, NutritionService>();
        services.AddSingleton<IRecipeEnricher, RecipeEnricher>();
        services.AddScoped<IRecipeService, RecipeService>();

        // Register one thread-safe store instance behind segregated ISP interfaces.
        services.AddSingleton<FavoritesService>();
        services.AddSingleton<IFavoritesService>(sp => sp.GetRequiredService<FavoritesService>());
        services.AddSingleton<IUserReader>(sp => sp.GetRequiredService<FavoritesService>());
        services.AddSingleton<IFavoritesReader>(sp => sp.GetRequiredService<FavoritesService>());
        services.AddSingleton<IFavoritesWriter>(sp => sp.GetRequiredService<FavoritesService>());

        services.AddScoped<IFavoriteRecipesWorkflow, FavoritesWorkflowService>();

        return services;
    }

    public static IServiceCollection AddRecipeDiscoveryGraphQL(this IServiceCollection services)
    {
        services
            .AddGraphQLServer()
            .AddApplicationService<ILogger<GraphQlErrorFilter>>()
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddTypeExtension<RecipeExtensions>()
            .AddTypeExtension<UserExtensions>()
            .AddErrorFilter<GraphQlErrorFilter>();

        return services;
    }

    public static IServiceCollection AddRecipeDiscoverySwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Recipe Discovery Platform API",
                Version = "v1",
                Description = """
                    Interactive REST API explorer for **FulcrumEats — Recipe Discovery Platform**.

                    - **Test GraphQL APIs:** Open the [Nitro GraphQL IDE](/graphql) to run queries & mutations with live schema autocomplete and nutrition orchestration.
                    - **Download GraphQL Schema (SDL):** [`/graphql?sdl`](/graphql?sdl)
                    - **Demo User:** Pre-seeded user ID is `"1"` (`chef_alex`), with favorite recipe `"52771"` (*Spicy Arrabiata Penne*).
                    - **Data Source:** Powered by [TheMealDB](https://www.themealdb.com/api.php) with resilient offline fallback.
                    """
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }

    public static IServiceCollection AddRecipeDiscoveryCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:5173", "http://localhost:3000"];

        services.AddCors(options =>
        {
            options.AddPolicy("FrontendPolicy", policy =>
            {
                policy
                    .WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }
}
