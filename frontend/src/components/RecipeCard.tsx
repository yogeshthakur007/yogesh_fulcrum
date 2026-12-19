import {
  Box,
  Card,
  CardActionArea,
  CardContent,
  CardMedia,
  Chip,
  IconButton,
  Stack,
  Tooltip,
  Typography,
} from '@mui/material';
import AccessTimeIcon from '@mui/icons-material/AccessTime';
import FavoriteIcon from '@mui/icons-material/Favorite';
import FavoriteBorderIcon from '@mui/icons-material/FavoriteBorder';
import SignalCellularAltIcon from '@mui/icons-material/SignalCellularAlt';
import { Link as RouterLink } from 'react-router-dom';
import type { Recipe } from '../types/recipe';

interface RecipeCardProps {
  recipe: Recipe;
  isFavorite: boolean;
  onToggleFavorite: (recipe: Recipe) => void;
  busy?: boolean;
}

const difficultyColor: Record<string, 'success' | 'warning' | 'error'> = {
  Easy: 'success',
  Medium: 'warning',
  Hard: 'error',
};

export function RecipeCard({
  recipe,
  isFavorite,
  onToggleFavorite,
  busy = false,
}: RecipeCardProps) {
  const topIngredients = recipe.ingredients.slice(0, 3);
  const remainingCount = Math.max(0, recipe.ingredients.length - topIngredients.length);

  return (
    <Card
      sx={{
        height: '100%',
        display: 'flex',
        flexDirection: 'column',
        position: 'relative',
        overflow: 'hidden',
        '&:hover': {
          transform: 'translateY(-4px)',
          boxShadow: '0 14px 32px rgba(31, 26, 23, 0.10)',
          borderColor: 'primary.light',
        },
      }}
    >
      <Tooltip title={isFavorite ? 'Remove from favorites' : 'Add to favorites'}>
        <span>
          <IconButton
            aria-label={isFavorite ? `Remove ${recipe.name} from favorites` : `Add ${recipe.name} to favorites`}
            onClick={(event) => {
              event.preventDefault();
              event.stopPropagation();
              onToggleFavorite(recipe);
            }}
            disabled={busy}
            size="small"
            sx={{
              position: 'absolute',
              top: 12,
              right: 12,
              zIndex: 2,
              bgcolor: 'rgba(255, 255, 255, 0.92)',
              backdropFilter: 'blur(6px)',
              color: isFavorite ? 'primary.main' : 'text.secondary',
              '&:hover': {
                bgcolor: '#FFFFFF',
                color: 'primary.main',
              },
            }}
          >
            {isFavorite ? <FavoriteIcon fontSize="small" /> : <FavoriteBorderIcon fontSize="small" />}
          </IconButton>
        </span>
      </Tooltip>

      <CardActionArea
        component={RouterLink}
        to={`/recipes/${recipe.id}`}
        sx={{ display: 'flex', flexDirection: 'column', alignItems: 'stretch', flex: 1 }}
      >
        <Box sx={{ position: 'relative', overflow: 'hidden', bgcolor: '#EFE7DC' }}>
          <CardMedia
            component="img"
            height="196"
            image={
              recipe.imageUrl ||
              `https://placehold.co/640x400/EFE7DC/6B5E54?text=${encodeURIComponent(recipe.cuisine)}`
            }
            alt={recipe.name}
            sx={{ objectFit: 'cover' }}
          />
          <Chip
            label={recipe.cuisine}
            size="small"
            sx={{
              position: 'absolute',
              bottom: 12,
              left: 12,
              bgcolor: 'rgba(31, 26, 23, 0.78)',
              color: '#FFFFFF',
              backdropFilter: 'blur(6px)',
            }}
          />
        </Box>

        <CardContent sx={{ flex: 1, display: 'flex', flexDirection: 'column', gap: 1.5, p: 2.5 }}>
          <Box>
            <Typography
              variant="h5"
              component="h2"
              sx={{
                fontSize: '1.2rem',
                lineHeight: 1.25,
                mb: 0.75,
                display: '-webkit-box',
                WebkitLineClamp: 2,
                WebkitBoxOrient: 'vertical',
                overflow: 'hidden',
              }}
            >
              {recipe.name}
            </Typography>
            <Typography
              variant="body2"
              color="text.secondary"
              sx={{
                display: '-webkit-box',
                WebkitLineClamp: 2,
                WebkitBoxOrient: 'vertical',
                overflow: 'hidden',
                lineHeight: 1.55,
              }}
            >
              {recipe.description}
            </Typography>
          </Box>

          <Stack direction="row" flexWrap="wrap" gap={0.75} sx={{ mt: 'auto' }}>
            {topIngredients.map((ingredient) => (
              <Chip
                key={`${recipe.id}-${ingredient.name}`}
                label={ingredient.name}
                size="small"
                variant="outlined"
                sx={{ borderColor: 'divider', color: 'text.secondary', fontSize: '0.72rem' }}
              />
            ))}
            {remainingCount > 0 && (
              <Chip
                label={`+${remainingCount} more`}
                size="small"
                variant="outlined"
                sx={{ borderColor: 'divider', color: 'text.secondary', fontSize: '0.72rem' }}
              />
            )}
          </Stack>

          <Stack
            direction="row"
            justifyContent="space-between"
            alignItems="center"
            sx={{ pt: 1.5, borderTop: '1px solid', borderColor: 'divider' }}
          >
            <Stack direction="row" spacing={0.5} alignItems="center" color="text.secondary">
              <AccessTimeIcon sx={{ fontSize: 16 }} />
              <Typography variant="caption" fontWeight={600}>
                {recipe.prepTimeMinutes} min
              </Typography>
            </Stack>
            <Chip
              icon={<SignalCellularAltIcon sx={{ fontSize: '14px !important' }} />}
              label={recipe.difficulty}
              size="small"
              color={difficultyColor[recipe.difficulty] ?? 'default'}
              variant="outlined"
              sx={{ height: 24, fontSize: '0.72rem' }}
            />
          </Stack>
        </CardContent>
      </CardActionArea>
    </Card>
  );
}
