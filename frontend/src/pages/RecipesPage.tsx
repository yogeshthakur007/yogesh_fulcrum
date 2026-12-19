import { useEffect, useState } from 'react';
import {
  Box,
  Grid2 as Grid,
  Pagination,
  Paper,
  Stack,
  Typography,
} from '@mui/material';
import SearchOffIcon from '@mui/icons-material/SearchOff';
import { fetchCuisinesRest, fetchRecipesRest } from '../api/restClient';
import { FilterBar } from '../components/FilterBar';
import { RecipeCard } from '../components/RecipeCard';
import { ErrorState, LoadingState } from '../components/StateFeedback';
import type { PagedResult, Recipe, RecipeQueryParams } from '../types/recipe';

interface RecipesPageProps {
  favoriteIds: Set<string>;
  busyFavoriteId: string | null;
  onToggleFavoriteRest: (recipe: Recipe) => void;
}

const PAGE_SIZE = 9;

export function RecipesPage({
  favoriteIds,
  busyFavoriteId,
  onToggleFavoriteRest,
}: RecipesPageProps) {
  const [searchInput, setSearchInput] = useState('');
  const [search, setSearch] = useState('');
  const [cuisine, setCuisine] = useState('');
  const [ingredient, setIngredient] = useState('');
  const [sortBy, setSortBy] = useState<NonNullable<RecipeQueryParams['sortBy']>>('name');
  const [page, setPage] = useState(1);

  const [cuisines, setCuisines] = useState<string[]>([]);
  const [data, setData] = useState<PagedResult<Recipe> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    fetchCuisinesRest()
      .then((list) => {
        if (active) setCuisines(list);
      })
      .catch(() => {
        // Keep page functional even if cuisine list fails.
      });
    return () => {
      active = false;
    };
  }, []);

  useEffect(() => {
    let active = true;
    setLoading(true);
    setError(null);

    fetchRecipesRest({
      search: search || undefined,
      cuisine: cuisine || undefined,
      ingredient: ingredient || undefined,
      sortBy,
      sortOrder: 'asc',
      page,
      pageSize: PAGE_SIZE,
    })
      .then((result) => {
        if (active) setData(result);
      })
      .catch((err: Error) => {
        if (active) setError(err.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [search, cuisine, ingredient, sortBy, page]);

  const handleReset = () => {
    setSearchInput('');
    setSearch('');
    setCuisine('');
    setIngredient('');
    setSortBy('name');
    setPage(1);
  };

  return (
    <Stack spacing={4}>
      <Box>
        <Typography variant="h2" sx={{ fontSize: { xs: '2rem', md: '2.75rem' }, mb: 1 }}>
          Discover tonight&apos;s favorite dish
        </Typography>
        <Typography variant="body1" color="text.secondary" sx={{ maxWidth: 620 }}>
          Browse global recipes, filter by cuisine or pantry ingredients, and tap any card to explore
          step-by-step instructions and estimated nutrition details for every meal.
        </Typography>
        {data && !loading && (
          <Typography variant="caption" color="text.secondary" fontWeight={600} sx={{ display: 'block', mt: 1.5 }}>
            {data.totalCount} {data.totalCount === 1 ? 'recipe' : 'recipes'} ready to explore
          </Typography>
        )}
      </Box>

      <FilterBar
        searchInput={searchInput}
        onSearchInputChange={setSearchInput}
        onSearchSubmit={() => {
          setSearch(searchInput.trim());
          setPage(1);
        }}
        cuisine={cuisine}
        onCuisineChange={(value) => {
          setCuisine(value);
          setPage(1);
        }}
        ingredient={ingredient}
        onIngredientChange={(value) => {
          setIngredient(value);
          setPage(1);
        }}
        sortBy={sortBy}
        onSortByChange={(value) => {
          setSortBy(value);
          setPage(1);
        }}
        cuisines={cuisines}
        onReset={handleReset}
      />

      {loading && <LoadingState message="Fetching recipes from the kitchen..." />}

      {!loading && error && (
        <ErrorState
          title="Unable to load recipes"
          message={`${error}. Make sure the ASP.NET Core backend is running at http://localhost:5000.`}
        />
      )}

      {!loading && !error && data && data.items.length === 0 && (
        <Paper
          elevation={0}
          sx={{
            p: 6,
            textAlign: 'center',
            border: '1px dashed',
            borderColor: 'divider',
            borderRadius: 3,
          }}
        >
          <SearchOffIcon sx={{ fontSize: 44, color: 'text.secondary', mb: 1 }} />
          <Typography variant="h5" gutterBottom>
            No matching recipes
          </Typography>
          <Typography variant="body2" color="text.secondary">
            Try clearing a filter or searching for another dish or ingredient.
          </Typography>
        </Paper>
      )}

      {!loading && !error && data && data.items.length > 0 && (
        <>
          <Grid container spacing={3}>
            {data.items.map((recipe) => (
              <Grid key={recipe.id} size={{ xs: 12, sm: 6, md: 4 }}>
                <RecipeCard
                  recipe={recipe}
                  isFavorite={favoriteIds.has(recipe.id)}
                  onToggleFavorite={onToggleFavoriteRest}
                  busy={busyFavoriteId === recipe.id}
                />
              </Grid>
            ))}
          </Grid>

          {data.totalPages > 1 && (
            <Stack alignItems="center" pt={2}>
              <Pagination
                count={data.totalPages}
                page={data.page}
                onChange={(_event, nextPage) => {
                  setPage(nextPage);
                  window.scrollTo({ top: 0, behavior: 'smooth' });
                }}
                color="primary"
                shape="rounded"
                size="large"
              />
            </Stack>
          )}
        </>
      )}
    </Stack>
  );
}
