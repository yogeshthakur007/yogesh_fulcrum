# Recipe Discovery Platform (FulcrumEats)

Full-stack **Recipe Discovery Platform** featuring an **ASP.NET Core (.NET 10)** backend engineered with **SOLID principles**, exposing both **REST** (with **Swagger UI**) and **HotChocolate GraphQL** (with **Nitro IDE**) APIs over TheMealDB, paired with a **React + TypeScript + Material UI (MUI)** frontend.

## Quick Start

### 1. Run the Backend (`http://localhost:5000`)
```bash
dotnet run --project backend/RecipeDiscovery.Api
```
- **Swagger UI (REST tester):** `http://localhost:5000/swagger` (also redirected from `/`)
- **OpenAPI JSON:** `http://localhost:5000/swagger/v1/swagger.json`
- **GraphQL Nitro IDE (GraphQL tester):** `http://localhost:5000/graphql`
- **GraphQL Schema (SDL):** `http://localhost:5000/graphql?sdl`
- **Health check:** `http://localhost:5000/health`

### 2. Run the Frontend (`http://localhost:5173`)
```bash
cd frontend
npm install
npm start
```
See [frontend/README.md](frontend/README.md) for frontend architecture and design choices.

### 3. Run Tests
```bash
# Backend xUnit tests (REST controllers, GraphQL resolvers, SOLID services)
dotnet test backend/RecipeDiscovery.Tests

# Frontend Vitest + React Testing Library tests
cd frontend && npm test
```

## SOLID Architecture Overview

| Principle | Implementation |
| --- | --- |
| **Single Responsibility (SRP)** | `MealDbClient` handles pure HTTP calls; `CachedMealDbClient` handles caching; `RecipeQueryEngine` handles filtering/sorting/pagination; `RecipeEnricher` attaches nutrition; `FavoritesWorkflowService` handles user/recipe validation & hydration; controllers are thin HTTP adapters. |
| **Open/Closed (OCP)** | `RecipeQueryEngine` uses an extensible sort-strategy dictionary; `CachedMealDbClient` decorates `IMealDbClient` without modifying it; `NutritionService` consumes `IIngredientNutritionProvider` so new nutrition APIs can be plugged in without modifying aggregation logic. |
| **Liskov Substitution (LSP)** | `CachedMealDbClient` transparently substitutes `IMealDbClient`; `StaticFallbackRecipeProvider` honors `IFallbackRecipeProvider`. |
| **Interface Segregation (ISP)** | Favorites persistence is segregated into `IUserReader`, `IFavoritesReader`, and `IFavoritesWriter` so consumers depend only on what they use (e.g., `RecipeExtensions.GetIsFavorite` only injects `IFavoritesReader`). |
| **Dependency Inversion (DIP)** | Controllers, GraphQL resolvers, and services depend strictly on abstractions wired in `Extensions/ServiceCollectionExtensions.cs`. |

## Solution Layout
```text
.
├── RecipeDiscovery.sln
├── backend/
│   ├── RecipeDiscovery.Api/
│   │   ├── Controllers/          # Thin REST controllers with Swagger XML docs
│   │   ├── Data/                 # Curated fallback recipes
│   │   ├── Extensions/           # DI, Swagger, GraphQL, and CORS composition extensions
│   │   ├── GraphQL/              # Query, Mutation, RecipeExtensions, UserExtensions, ErrorFilter
│   │   ├── Middleware/           # RFC 7807 ProblemDetails exception middleware
│   │   ├── Models/               # Domain models & TheMealDB DTOs
│   │   └── Services/             # SOLID abstractions, Decorator, QueryEngine, Enricher, Workflow
│   └── RecipeDiscovery.Tests/    # xUnit tests for REST, GraphQL execution, and SOLID services
└── frontend/                     # React + TypeScript + Vite + MUI v6 + Apollo Client
```

## API Reference

### REST API (Test at `/swagger`)
| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/recipes` | Paginated recipe list with optional `cuisine`, `ingredient`, `search`, `sortBy` (`name`, `prepTime`, `cuisine`, `difficulty`), `sortOrder` (`asc`/`desc`), `page`, `pageSize` |
| `GET` | `/recipes/cuisines` | Available cuisine filters |
| `GET` | `/recipes/{id}` | Single recipe by ID with optional `?includeNutrition=true` (`404 ProblemDetails` if missing) |
| `GET` | `/users/{userId}/favorites` | List a user's favorite recipes (`404` if user missing) |
| `POST` | `/users/{userId}/favorites` | Add a favorite with `{ "recipeId": "52772" }` (`400`/`404` validation) |
| `DELETE` | `/users/{userId}/favorites/{recipeId}` | Remove a favorite (`204` / `404`) |

Seeded demo user: `id = "1"` (`chef_alex`), pre-seeded with favorite recipe `"52771"` (*Spicy Arrabiata Penne*).

### GraphQL API (Test at `/graphql`)
- **Queries:**
  - `recipes(cuisine, ingredient, search, sortBy, sortOrder, page, pageSize): [Recipe!]!`
  - `recipesPage(...): PagedResultOfRecipe!`
  - `recipe(id: ID!): Recipe`
  - `cuisines: [String!]!`
  - `user(id: ID!): User`
  - `favoriteRecipes(userId: ID!): [Recipe!]!`
- **Mutations:**
  - `addFavorite(userId: ID!, recipeId: ID!): FavoritePayload!`
  - `removeFavorite(userId: ID!, recipeId: ID!): FavoritePayload!`

Example query to paste in `/graphql`:
```graphql
query GetRecipeWithNutrition {
  recipe(id: "52771") {
    id
    name
    cuisine
    prepTimeMinutes
    difficulty
    isFavorite(userId: "1")
    ingredients {
      name
      measure
    }
    nutrition {
      calories
      protein
      carbohydrates
      fat
      fiber
      source
    }
  }
}
```
