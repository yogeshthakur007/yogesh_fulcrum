using HotChocolate.AspNetCore;
using RecipeDiscovery.Api.Extensions;
using RecipeDiscovery.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRecipeDiscoverySwagger();
builder.Services.AddRecipeDiscoveryCors(builder.Configuration);
builder.Services.AddRecipeDiscoveryServices(builder.Configuration);
builder.Services.AddRecipeDiscoveryGraphQL();

var app = builder.Build();

var apiDocsEnabled = app.Environment.IsDevelopment()
    || app.Configuration.GetValue("ApiDocs:Enabled", true);

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors("FrontendPolicy");

if (apiDocsEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Recipe Discovery API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "FulcrumEats API — Swagger & GraphQL Docs";
        options.DisplayRequestDuration();
    });
}

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    swaggerUi = "/swagger",
    graphQlIde = "/graphql"
}));

app.MapControllers();
app.MapGraphQL("/graphql").WithOptions(options =>
{
    options.Tool.Enable = apiDocsEnabled;
});

app.Run();
