import { useMutation, useQuery } from '@apollo/client';
import { Box, Button, Chip, Grid2 as Grid, Paper, Stack, Typography } from '@mui/material';
import FavoriteBorderIcon from '@mui/icons-material/FavoriteBorder';
import { Link as RouterLink } from 'react-router-dom';
import { GET_FAVORITE_RECIPES, REMOVE_FAVORITE } from '../api/apolloClient';
import { RecipeCard } from '../components/RecipeCard';
import { ErrorState, LoadingState } from '../components/StateFeedback';
import { CURRENT_USER_ID } from '../config';
import type { Recipe } from '../types/recipe';

interface FavoritesPageProps {
  onFavoriteIdsSync: (nextIds: string[]) => void;
}

export function FavoritesPage({ onFavoriteIdsSync }: FavoritesPageProps) {
  const { data, loading, error } = useQuery<{ favoriteRecipes: Recipe[] }>(GET_FAVORITE_RECIPES, {
    variables: { userId: CURRENT_USER_ID },
    fetchPolicy: 'network-only',
    onCompleted: (result) => {
      onFavoriteIdsSync(result.favoriteRecipes.map((r) => r.id));
    },
  });

  const [removeFavorite, { loading: removing }] = useMutation(REMOVE_FAVORITE, {
    refetchQueries: [{ query: GET_FAVORITE_RECIPES, variables: { userId: CURRENT_USER_ID } }],
    onCompleted: (result) => {
      const nextIds = result?.removeFavorite?.user?.favoriteRecipeIds;
      if (Array.isArray(nextIds)) onFavoriteIdsSync(nextIds);
    },
  });

  const favorites = data?.favoriteRecipes ?? [];

  return (
    <Stack spacing={4}>
      <Box>
        <Chip
          label={`GraphQL · favoriteRecipes(userId: "${CURRENT_USER_ID}")`}
          size="small"
          color="secondary"
          variant="outlined"
          sx={{ mb: 1.5 }}
        />
        <Typography variant="h2" sx={{ fontSize: { xs: '2rem', md: '2.6rem' }, mb: 1 }}>
          Your saved favorites
        </Typography>
        <Typography variant="body1" color="text.secondary">
          Quick access to the recipes you want to cook again. Changes sync via GraphQL mutations.
        </Typography>
      </Box>

      {loading && <LoadingState message="Loading your saved recipes..." />}

      {!loading && error && (
        <ErrorState title="Unable to load favorites" message={error.message} />
      )}

      {!loading && !error && favorites.length === 0 && (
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
          <FavoriteBorderIcon sx={{ fontSize: 44, color: 'text.secondary', mb: 1 }} />
          <Typography variant="h5" gutterBottom>
            No favorites yet
          </Typography>
          <Typography variant="body2" color="text.secondary" sx={{ mb: 2.5 }}>
            Explore the recipe collection and tap the heart icon to save dishes here.
          </Typography>
          <Button component={RouterLink} to="/" variant="contained" color="primary">
            Browse Recipes
          </Button>
        </Paper>
      )}

      {!loading && !error && favorites.length > 0 && (
        <Grid container spacing={3}>
          {favorites.map((recipe) => (
            <Grid key={recipe.id} size={{ xs: 12, sm: 6, md: 4 }}>
              <RecipeCard
                recipe={recipe}
                isFavorite
                busy={removing}
                onToggleFavorite={(item) => {
                  void removeFavorite({
                    variables: { userId: CURRENT_USER_ID, recipeId: item.id },
                  });
                }}
              />
            </Grid>
          ))}
        </Grid>
      )}
    </Stack>
  );
}
