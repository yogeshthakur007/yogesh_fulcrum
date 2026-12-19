import { Box, Chip, Grid2 as Grid, Paper, Stack, Typography } from '@mui/material';
import LocalFireDepartmentIcon from '@mui/icons-material/LocalFireDepartment';
import type { Nutrition } from '../types/recipe';

interface NutritionPanelProps {
  nutrition: Nutrition;
}

export function NutritionPanel({ nutrition }: NutritionPanelProps) {
  const macros = [
    { label: 'Calories', value: `${Math.round(nutrition.calories)}`, unit: 'kcal', color: '#C2410C' },
    { label: 'Protein', value: `${nutrition.protein}`, unit: 'g', color: '#2F6F4E' },
    { label: 'Carbs', value: `${nutrition.carbohydrates}`, unit: 'g', color: '#B45309' },
    { label: 'Fat', value: `${nutrition.fat}`, unit: 'g', color: '#7C2D12' },
    { label: 'Fiber', value: `${nutrition.fiber}`, unit: 'g', color: '#3F6212' },
  ];

  return (
    <Paper
      elevation={0}
      sx={{
        p: 2.5,
        border: '1px solid',
        borderColor: 'divider',
        borderRadius: 3,
        bgcolor: '#FFFDF9',
      }}
    >
      <Stack direction="row" justifyContent="space-between" alignItems="center" flexWrap="wrap" gap={1} mb={2}>
        <Stack direction="row" spacing={1} alignItems="center">
          <LocalFireDepartmentIcon color="primary" fontSize="small" />
          <Typography variant="h6" sx={{ fontSize: '1rem' }}>
            Estimated Nutrition per Serving
          </Typography>
        </Stack>
        <Chip label="GraphQL Orchestrated" size="small" color="secondary" variant="outlined" />
      </Stack>

      <Grid container spacing={1.5}>
        {macros.map((macro) => (
          <Grid key={macro.label} size={{ xs: 6, sm: 2.4 }}>
            <Box
              sx={{
                p: 1.5,
                borderRadius: 2,
                bgcolor: 'background.default',
                border: '1px solid',
                borderColor: 'divider',
                textAlign: 'center',
              }}
            >
              <Typography variant="h6" sx={{ color: macro.color, lineHeight: 1.15 }}>
                {macro.value}
                <Typography component="span" variant="caption" color="text.secondary" sx={{ ml: 0.35 }}>
                  {macro.unit}
                </Typography>
              </Typography>
              <Typography variant="caption" color="text.secondary" fontWeight={600}>
                {macro.label}
              </Typography>
            </Box>
          </Grid>
        ))}
      </Grid>

      <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mt: 1.5 }}>
        Source: {nutrition.source} (resolved lazily via HotChocolate type extension)
      </Typography>
    </Paper>
  );
}
