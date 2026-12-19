import { useCallback, useEffect, useState } from 'react';
import { Alert, Snackbar } from '@mui/material';
import { Route, Routes } from 'react-router-dom';
import {
  addFavoriteRest,
  fetchFavoriteRecipesRest,
  removeFavoriteRest,
} from './api/restClient';
import { Layout } from './components/Layout';
import { CURRENT_USER_ID } from './config';
import { FavoritesPage } from './pages/FavoritesPage';
import { RecipeDetailsPage } from './pages/RecipeDetailsPage';
import { RecipesPage } from './pages/RecipesPage';
import type { Recipe } from './types/recipe';

export function App() {
  const [favoriteIds, setFavoriteIds] = useState<Set<string>>(new Set());
  const [busyFavoriteId, setBusyFavoriteId] = useState<string | null>(null);
  const [toast, setToast] = useState<{ message: string; severity: 'success' | 'error' } | null>(null);

  useEffect(() => {
    let active = true;
    fetchFavoriteRecipesRest(CURRENT_USER_ID)
      .then((recipes) => {
        if (active) setFavoriteIds(new Set(recipes.map((r) => r.id)));
      })
      .catch(() => {
        // Ignore initial background sync failure; page-level queries display errors.
      });
    return () => {
      active = false;
    };
  }, []);

  const syncFavoriteIds = useCallback((nextIds: string[]) => {
    setFavoriteIds(new Set(nextIds));
  }, []);

  const handleToggleFavoriteRest = useCallback(
    async (recipe: Recipe) => {
      setBusyFavoriteId(recipe.id);
      const currentlyFavorite = favoriteIds.has(recipe.id);
      try {
        if (currentlyFavorite) {
          await removeFavoriteRest(CURRENT_USER_ID, recipe.id);
          setFavoriteIds((prev) => {
            const next = new Set(prev);
            next.delete(recipe.id);
            return next;
          });
          setToast({ message: `Removed "${recipe.name}" from favorites.`, severity: 'success' });
        } else {
          const user = await addFavoriteRest(CURRENT_USER_ID, recipe.id);
          setFavoriteIds(new Set(user.favoriteRecipeIds));
          setToast({ message: `Saved "${recipe.name}" to favorites.`, severity: 'success' });
        }
      } catch (err) {
        setToast({
          message: err instanceof Error ? err.message : 'Unable to update favorites.',
          severity: 'error',
        });
      } finally {
        setBusyFavoriteId(null);
      }
    },
    [favoriteIds],
  );

  return (
    <Layout favoriteCount={favoriteIds.size}>
      <Routes>
        <Route
          path="/"
          element={
            <RecipesPage
              favoriteIds={favoriteIds}
              busyFavoriteId={busyFavoriteId}
              onToggleFavoriteRest={handleToggleFavoriteRest}
            />
          }
        />
        <Route
          path="/recipes/:id"
          element={<RecipeDetailsPage onFavoriteIdsSync={syncFavoriteIds} />}
        />
        <Route
          path="/favorites"
          element={<FavoritesPage onFavoriteIdsSync={syncFavoriteIds} />}
        />
      </Routes>

      <Snackbar
        open={Boolean(toast)}
        autoHideDuration={3000}
        onClose={() => setToast(null)}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
      >
        {toast ? (
          <Alert severity={toast.severity} onClose={() => setToast(null)} variant="filled">
            {toast.message}
          </Alert>
        ) : undefined}
      </Snackbar>
    </Layout>
  );
}
