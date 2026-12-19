import { useMutation, useQuery } from '@apollo/client';
import {
  Box,
  Button,
  Chip,
  Divider,
  Grid2 as Grid,
  List,
  ListItem,
  ListItemIcon,
  ListItemText,
  Paper,
  Stack,
  Typography,
} from '@mui/material';
import AccessTimeIcon from '@mui/icons-material/AccessTime';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import CheckCircleOutlineIcon from '@mui/icons-material/CheckCircleOutline';
import FavoriteIcon from '@mui/icons-material/Favorite';
import FavoriteBorderIcon from '@mui/icons-material/FavoriteBorder';
import OpenInNewIcon from '@mui/icons-material/OpenInNew';
import RestaurantIcon from '@mui/icons-material/Restaurant';
import SignalCellularAltIcon from '@mui/icons-material/SignalCellularAlt';
import { Link as RouterLink, useParams } from 'react-router-dom';
import {
  ADD_FAVORITE,
  GET_FAVORITE_RECIPES,
  GET_RECIPE_DETAILS,
  REMOVE_FAVORITE,
} from '../api/apolloClient';
import { NutritionPanel } from '../components/NutritionPanel';
import { ErrorState, LoadingState } from '../components/StateFeedback';
import { CURRENT_USER_ID } from '../config';
import type { Recipe } from '../types/recipe';

interface RecipeDetailsPageProps {
  onFavoriteIdsSync: (nextIds: string[]) => void;
}

export function RecipeDetailsPage({ onFavoriteIdsSync }: RecipeDetailsPageProps) {
  const { id } = useParams<{ id: string }>();

  const { data, loading, error } = useQuery<{ recipe: Recipe | null }>(GET_RECIPE_DETAILS, {
    variables: { id, userId: CURRENT_USER_ID },
    skip: !id,
    fetchPolicy: 'network-only',
  });

  const [addFavorite, { loading: adding }] = useMutation(ADD_FAVORITE, {
    refetchQueries: [
      { query: GET_RECIPE_DETAILS, variables: { id, userId: CURRENT_USER_ID } },
      { query: GET_FAVORITE_RECIPES, variables: { userId: CURRENT_USER_ID } },
    ],
    onCompleted: (result) => {
      const nextIds = result?.addFavorite?.user?.favoriteRecipeIds;
      if (Array.isArray(nextIds)) onFavoriteIdsSync(nextIds);
    },
  });

  const [removeFavorite, { loading: removing }] = useMutation(REMOVE_FAVORITE, {
    refetchQueries: [
      { query: GET_RECIPE_DETAILS, variables: { id, userId: CURRENT_USER_ID } },
      { query: GET_FAVORITE_RECIPES, variables: { userId: CURRENT_USER_ID } },
    ],
    onCompleted: (result) => {
      const nextIds = result?.removeFavorite?.user?.favoriteRecipeIds;
      if (Array.isArray(nextIds)) onFavoriteIdsSync(nextIds);
    },
  });

  if (loading) {
    return <LoadingState message="Loading recipe details & orchestrated nutrition..." />;
  }

  if (error) {
    return (
      <ErrorState
        title="Could not load recipe"
        message={error.message}
        action={
          <Button component={RouterLink} to="/" color="inherit" size="small">
            Back to Browse
          </Button>
        }
      />
    );
  }

  const recipe = data?.recipe;
  if (!recipe) {
    return (
      <ErrorState
        title="Recipe not found"
        message={`We could not find a recipe with ID "${id}".`}
        action={
          <Button component={RouterLink} to="/" color="inherit" size="small">
            Back to Browse
          </Button>
        }
      />
    );
  }

  const isFavorite = Boolean(recipe.isFavorite);
  const busy = adding || removing;
  const steps = (recipe.instructions ?? '')
    .split(/\n+/)
    .map((line) => line.trim())
    .filter(Boolean);

  const handleToggleFavorite = () => {
    if (isFavorite) {
      void removeFavorite({ variables: { userId: CURRENT_USER_ID, recipeId: recipe.id } });
    } else {
      void addFavorite({ variables: { userId: CURRENT_USER_ID, recipeId: recipe.id } });
    }
  };

  return (
    <Stack spacing={3.5}>
      <Stack direction="row" justifyContent="space-between" alignItems="center" flexWrap="wrap" gap={1.5}>
        <Button component={RouterLink} to="/" startIcon={<ArrowBackIcon />} color="inherit">
          Back to recipes
        </Button>
        <Chip label="GraphQL Query · recipe(id)" size="small" color="secondary" variant="outlined" />
      </Stack>

      <Paper
        elevation={0}
        sx={{
          overflow: 'hidden',
          border: '1px solid',
          borderColor: 'divider',
          borderRadius: 4,
        }}
      >
        <Grid container>
          <Grid size={{ xs: 12, md: 5 }}>
            <Box
              component="img"
              src={
                recipe.imageUrl ||
                `https://placehold.co/800x600/EFE7DC/6B5E54?text=${encodeURIComponent(recipe.cuisine)}`
              }
              alt={recipe.name}
              sx={{
                width: '100%',
                height: { xs: 280, md: '100%' },
                minHeight: { md: 360 },
                objectFit: 'cover',
                display: 'block',
                bgcolor: '#EFE7DC',
              }}
            />
          </Grid>

          <Grid size={{ xs: 12, md: 7 }}>
            <Stack spacing={2.5} sx={{ p: { xs: 3, md: 4.5 }, height: '100%' }}>
              <Stack direction="row" spacing={1} flexWrap="wrap" gap={1}>
                <Chip label={recipe.cuisine} color="primary" size="small" />
                <Chip label={recipe.category} variant="outlined" size="small" />
              </Stack>

              <Typography variant="h2" sx={{ fontSize: { xs: '1.9rem', md: '2.45rem' }, lineHeight: 1.15 }}>
                {recipe.name}
              </Typography>

              <Typography variant="body1" color="text.secondary" sx={{ lineHeight: 1.7 }}>
                {recipe.description}
              </Typography>

              <Stack direction="row" spacing={3} flexWrap="wrap" sx={{ py: 0.5 }}>
                <Stack direction="row" spacing={1} alignItems="center">
                  <AccessTimeIcon color="primary" fontSize="small" />
                  <Typography variant="body2" fontWeight={600}>
                    {recipe.prepTimeMinutes} min prep
                  </Typography>
                </Stack>
                <Stack direction="row" spacing={1} alignItems="center">
                  <SignalCellularAltIcon color="secondary" fontSize="small" />
                  <Typography variant="body2" fontWeight={600}>
                    {recipe.difficulty}
                  </Typography>
                </Stack>
                <Stack direction="row" spacing={1} alignItems="center">
                  <RestaurantIcon color="action" fontSize="small" />
                  <Typography variant="body2" fontWeight={600}>
                    {recipe.ingredients.length} ingredients
                  </Typography>
                </Stack>
              </Stack>

              <Divider />

              <Stack direction="row" spacing={1.5} flexWrap="wrap" alignItems="center" sx={{ mt: 'auto' }}>
                <Button
                  variant={isFavorite ? 'outlined' : 'contained'}
                  color="primary"
                  size="large"
                  disabled={busy}
                  startIcon={isFavorite ? <FavoriteIcon /> : <FavoriteBorderIcon />}
                  onClick={handleToggleFavorite}
                >
                  {isFavorite ? 'Saved to Favorites' : 'Add to Favorites'}
                </Button>
                {recipe.youtubeUrl && (
                  <Button
                    component="a"
                    href={recipe.youtubeUrl}
                    target="_blank"
                    rel="noreferrer"
                    variant="text"
                    color="inherit"
                    endIcon={<OpenInNewIcon fontSize="small" />}
                  >
                    Watch Tutorial
                  </Button>
                )}
              </Stack>
            </Stack>
          </Grid>
        </Grid>
      </Paper>

      {recipe.nutrition && <NutritionPanel nutrition={recipe.nutrition} />}

      <Grid container spacing={3}>
        <Grid size={{ xs: 12, md: 5 }}>
          <Paper
            elevation={0}
            sx={{ p: 3, border: '1px solid', borderColor: 'divider', borderRadius: 3, height: '100%' }}
          >
            <Typography variant="h4" sx={{ fontSize: '1.45rem', mb: 2 }}>
              Ingredients
            </Typography>
            <List disablePadding>
              {recipe.ingredients.map((ingredient, index) => (
                <ListItem
                  key={`${ingredient.name}-${index}`}
                  disableGutters
                  divider={index < recipe.ingredients.length - 1}
                  sx={{ py: 1.1 }}
                >
                  <ListItemIcon sx={{ minWidth: 32 }}>
                    <CheckCircleOutlineIcon color="secondary" fontSize="small" />
                  </ListItemIcon>
                  <ListItemText
                    primary={
                      <Stack direction="row" justifyContent="space-between" spacing={2}>
                        <Typography variant="body2" fontWeight={600}>
                          {ingredient.name}
                        </Typography>
                        <Typography variant="body2" color="text.secondary" sx={{ textAlign: 'right' }}>
                          {ingredient.measure}
                        </Typography>
                      </Stack>
                    }
                  />
                </ListItem>
              ))}
            </List>
          </Paper>
        </Grid>

        <Grid size={{ xs: 12, md: 7 }}>
          <Paper
            elevation={0}
            sx={{ p: 3, border: '1px solid', borderColor: 'divider', borderRadius: 3, height: '100%' }}
          >
            <Typography variant="h4" sx={{ fontSize: '1.45rem', mb: 2 }}>
              Preparation
            </Typography>
            {steps.length > 0 ? (
              <Stack spacing={2}>
                {steps.map((step, index) => (
                  <Stack key={index} direction="row" spacing={2} alignItems="flex-start">
                    <Box
                      sx={{
                        width: 28,
                        height: 28,
                        borderRadius: '50%',
                        bgcolor: 'primary.main',
                        color: 'primary.contrastText',
                        fontSize: '0.8rem',
                        fontWeight: 700,
                        display: 'grid',
                        placeItems: 'center',
                        flexShrink: 0,
                        mt: 0.25,
                      }}
                    >
                      {index + 1}
                    </Box>
                    <Typography variant="body1" color="text.primary" sx={{ lineHeight: 1.75 }}>
                      {step}
                    </Typography>
                  </Stack>
                ))}
              </Stack>
            ) : (
              <Typography variant="body2" color="text.secondary">
                No detailed preparation steps are available for this recipe.
              </Typography>
            )}
          </Paper>
        </Grid>
      </Grid>
    </Stack>
  );
}
