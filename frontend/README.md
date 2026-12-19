# FulcrumEats — Recipe Discovery Frontend

A TypeScript React application built with **Material UI (MUI v6)**, **React Router**, and **Apollo Client** that pairs with the ASP.NET Core + HotChocolate backend.

## Setup & Run

1. Start the backend API on `http://localhost:5000`:
   ```bash
   dotnet run --project backend/RecipeDiscovery.Api
   ```
2. Install dependencies and start the frontend dev server:
   ```bash
   cd frontend
   npm install
   npm start
   ```
   The app opens at `http://localhost:5173`.

> **Environment variable (optional):** Set `VITE_API_BASE_URL` if the backend runs on a different host/port. It defaults to `http://localhost:5000`.

### Scripts
- `npm start` / `npm run dev` — Start Vite dev server
- `npm run build` — Type-check with `tsc` and build production bundle
- `npm test` — Run Vitest + React Testing Library unit tests

## Architecture & Design Choices

### REST vs. GraphQL Integration
Each page deliberately exercises the right API paradigm so every backend endpoint is used end-to-end:

| Feature / Page | Protocol | Endpoint / Operation |
| --- | --- | --- |
| Recipe browsing, filtering, sorting, pagination | **REST** (`fetch`) | `GET /recipes?cuisine=&ingredient=&search=&sortBy=&page=&pageSize=` |
| Cuisine dropdown population | **REST** (`fetch`) | `GET /recipes/cuisines` |
| Initial favorites badge sync | **REST** (`fetch`) | `GET /users/1/favorites` |
| Toggle favorite from Browse cards | **REST** (`fetch`) | `POST /users/1/favorites` & `DELETE /users/1/favorites/{recipeId}` |
| Recipe details + nested ingredients + orchestrated nutrition | **GraphQL** (`Apollo Client`) | `query GetRecipeDetails($id: ID!, $userId: String!)` |
| Favorites page listing | **GraphQL** (`Apollo Client`) | `query GetFavoriteRecipes($userId: ID!)` |
| Save/remove favorite from Details & Favorites | **GraphQL** (`Apollo Client`) | `mutation AddFavorite` / `mutation RemoveFavorite` |

### UI & Styling (MUI)
- **Zero raw CSS:** All styling uses a centralized MUI theme ([src/theme.ts](src/theme.ts)) and component-level `sx` props.
- **Editorial palette & typography:** Warm cream canvas (`#FAF7F2`), terracotta primary (`#C2410C`), herb sage secondary (`#2F6F4E`), `Fraunces` display headings, and `Plus Jakarta Sans` body text.
- **Feedback states:** Loading views use `CircularProgress`, API errors render with `Alert` + `AlertTitle`, and REST favorite toggles display non-blocking `Snackbar` notifications.
- **Bonus features included:**
  - Full TypeScript strict mode (`tsconfig.json`)
  - MUI `Pagination` across filtered recipe queries
  - Search bar built with MUI `TextField` and `IconButton`
  - Unit tests using Vitest + React Testing Library
  - Hardcoded demo user ID (`"1"`) centralized in [src/config.ts](src/config.ts)

### Folder Structure
```text
src/
├── api/
│   ├── apolloClient.ts    # Apollo Client instance + GraphQL documents
│   └── restClient.ts      # Typed fetch wrappers for REST endpoints
├── components/
│   ├── FilterBar.tsx      # Search, cuisine, ingredient, sort controls
│   ├── Layout.tsx         # Sticky AppBar, navigation, footer
│   ├── NutritionPanel.tsx # GraphQL-orchestrated nutrition readout
│   ├── RecipeCard.tsx     # Recipe summary card with favorite toggle
│   └── StateFeedback.tsx  # Shared CircularProgress / Alert states
├── pages/
│   ├── FavoritesPage.tsx
│   ├── RecipeDetailsPage.tsx
│   └── RecipesPage.tsx
├── test/
│   ├── RecipeCard.test.tsx
│   └── setup.ts
├── App.tsx
├── config.ts
├── main.tsx
├── theme.ts
└── types/recipe.ts
```
