using HotChocolate;
using HotChocolate.Execution;

namespace RecipeDiscovery.Api.GraphQL;

public sealed class GraphQlErrorFilter(ILogger<GraphQlErrorFilter> logger) : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Exception is not null)
        {
            logger.LogError(error.Exception, "GraphQL execution error: {Message}", error.Message);
        }

        return error;
    }
}
