import { ThemeProvider } from '@mui/material';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';
import { RecipeCard } from '../components/RecipeCard';
import { theme } from '../theme';
import type { Recipe } from '../types/recipe';

const sampleRecipe: Recipe = {
  id: '52771',
  name: 'Spicy Arrabiata Penne',
  description: 'Classic Roman penne tossed in a garlicky, fiery tomato sauce.',
  cuisine: 'Italian',
  category: 'Vegetarian',
  prepTimeMinutes: 25,
  difficulty: 'Easy',
  ingredients: [
    { name: 'Penne Rigate', measure: '1 lb' },
    { name: 'Olive Oil', measure: '1/4 cup' },
    { name: 'Garlic', measure: '3 cloves' },
    { name: 'Basil', measure: '6 leaves' },
  ],
};

describe('RecipeCard', () => {
  it('renders recipe metadata and ingredient chips', () => {
    render(
      <ThemeProvider theme={theme}>
        <MemoryRouter>
          <RecipeCard
            recipe={sampleRecipe}
            isFavorite={false}
            onToggleFavorite={vi.fn()}
          />
        </MemoryRouter>
      </ThemeProvider>,
    );

    expect(screen.getByText('Spicy Arrabiata Penne')).toBeInTheDocument();
    expect(screen.getByText('Italian')).toBeInTheDocument();
    expect(screen.getByText('25 min')).toBeInTheDocument();
    expect(screen.getByText('Easy')).toBeInTheDocument();
    expect(screen.getByText('Penne Rigate')).toBeInTheDocument();
    expect(screen.getByText('+1 more')).toBeInTheDocument();
  });

  it('calls onToggleFavorite when favorite icon button is clicked', async () => {
    const onToggleFavorite = vi.fn();
    const user = userEvent.setup();

    render(
      <ThemeProvider theme={theme}>
        <MemoryRouter>
          <RecipeCard
            recipe={sampleRecipe}
            isFavorite={false}
            onToggleFavorite={onToggleFavorite}
          />
        </MemoryRouter>
      </ThemeProvider>,
    );

    await user.click(screen.getByRole('button', { name: /add spicy arrabiata penne to favorites/i }));
    expect(onToggleFavorite).toHaveBeenCalledTimes(1);
    expect(onToggleFavorite).toHaveBeenCalledWith(sampleRecipe);
  });
});
