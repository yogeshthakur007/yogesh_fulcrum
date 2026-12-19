import { FormEvent } from 'react';
import {
  Button,
  FormControl,
  IconButton,
  InputAdornment,
  InputLabel,
  MenuItem,
  Paper,
  Select,
  Stack,
  TextField,
} from '@mui/material';
import ClearIcon from '@mui/icons-material/Clear';
import SearchIcon from '@mui/icons-material/Search';
import type { RecipeQueryParams } from '../types/recipe';

interface FilterBarProps {
  searchInput: string;
  onSearchInputChange: (value: string) => void;
  onSearchSubmit: () => void;
  cuisine: string;
  onCuisineChange: (value: string) => void;
  ingredient: string;
  onIngredientChange: (value: string) => void;
  sortBy: NonNullable<RecipeQueryParams['sortBy']>;
  onSortByChange: (value: NonNullable<RecipeQueryParams['sortBy']>) => void;
  cuisines: string[];
  onReset: () => void;
}

export function FilterBar({
  searchInput,
  onSearchInputChange,
  onSearchSubmit,
  cuisine,
  onCuisineChange,
  ingredient,
  onIngredientChange,
  sortBy,
  onSortByChange,
  cuisines,
  onReset,
}: FilterBarProps) {
  const hasFilters = Boolean(searchInput || cuisine || ingredient || sortBy !== 'name');

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault();
    onSearchSubmit();
  };

  return (
    <Paper
      component="form"
      onSubmit={handleSubmit}
      elevation={0}
      sx={{
        p: { xs: 2, md: 2.5 },
        border: '1px solid',
        borderColor: 'divider',
        borderRadius: 3,
      }}
    >
      <Stack direction={{ xs: 'column', md: 'row' }} spacing={2} alignItems={{ md: 'center' }}>
        <TextField
          fullWidth
          size="small"
          label="Search recipes"
          placeholder="Arrabiata, salmon, curry..."
          value={searchInput}
          onChange={(event) => onSearchInputChange(event.target.value)}
          InputProps={{
            endAdornment: (
              <InputAdornment position="end">
                {searchInput && (
                  <IconButton
                    size="small"
                    aria-label="Clear search"
                    onClick={() => onSearchInputChange('')}
                  >
                    <ClearIcon fontSize="small" />
                  </IconButton>
                )}
                <IconButton
                  type="submit"
                  size="small"
                  color="primary"
                  aria-label="Search recipes"
                >
                  <SearchIcon fontSize="small" />
                </IconButton>
              </InputAdornment>
            ),
          }}
        />

        <FormControl size="small" sx={{ minWidth: { xs: '100%', md: 170 } }}>
          <InputLabel id="cuisine-filter-label">Cuisine</InputLabel>
          <Select
            labelId="cuisine-filter-label"
            label="Cuisine"
            value={cuisine}
            onChange={(event) => onCuisineChange(event.target.value)}
          >
            <MenuItem value="">All cuisines</MenuItem>
            {cuisines.map((item) => (
              <MenuItem key={item} value={item}>
                {item}
              </MenuItem>
            ))}
          </Select>
        </FormControl>

        <TextField
          size="small"
          label="Ingredient"
          placeholder="e.g. Garlic"
          value={ingredient}
          onChange={(event) => onIngredientChange(event.target.value)}
          sx={{ minWidth: { xs: '100%', md: 165 } }}
        />

        <FormControl size="small" sx={{ minWidth: { xs: '100%', md: 155 } }}>
          <InputLabel id="sort-by-label">Sort by</InputLabel>
          <Select
            labelId="sort-by-label"
            label="Sort by"
            value={sortBy}
            onChange={(event) =>
              onSortByChange(event.target.value as NonNullable<RecipeQueryParams['sortBy']>)
            }
          >
            <MenuItem value="name">Name (A–Z)</MenuItem>
            <MenuItem value="prepTime">Prep time</MenuItem>
            <MenuItem value="cuisine">Cuisine</MenuItem>
            <MenuItem value="difficulty">Difficulty</MenuItem>
          </Select>
        </FormControl>

        {hasFilters && (
          <Button
            variant="text"
            color="inherit"
            onClick={onReset}
            sx={{ whiteSpace: 'nowrap', flexShrink: 0 }}
          >
            Reset
          </Button>
        )}
      </Stack>
    </Paper>
  );
}
