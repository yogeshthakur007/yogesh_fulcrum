import { API_BASE_URL } from '../config';
import type { PagedResult, Recipe, RecipeQueryParams, User } from '../types/recipe';

async function requestJson<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...init?.headers,
    },
    ...init,
  });

  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    try {
      const problem = (await response.json()) as { detail?: string; title?: string };
      message = problem.detail ?? problem.title ?? message;
    } catch {
      // Fall back to generic status message.
    }
    throw new Error(message);
  }

  return (await response.json()) as T;
}

export async function fetchRecipesRest(params: RecipeQueryParams): Promise<PagedResult<Recipe>> {
  const searchParams = new URLSearchParams();
  if (params.cuisine) searchParams.set('cuisine', params.cuisine);
  if (params.ingredient) searchParams.set('ingredient', params.ingredient);
  if (params.search) searchParams.set('search', params.search);
  if (params.sortBy) searchParams.set('sortBy', params.sortBy);
  if (params.sortOrder) searchParams.set('sortOrder', params.sortOrder);
  searchParams.set('page', String(params.page ?? 1));
  searchParams.set('pageSize', String(params.pageSize ?? 9));

  return requestJson<PagedResult<Recipe>>(`/recipes?${searchParams.toString()}`);
}

export async function fetchCuisinesRest(): Promise<string[]> {
  return requestJson<string[]>('/recipes/cuisines');
}

export async function fetchFavoriteRecipesRest(userId: string): Promise<Recipe[]> {
  return requestJson<Recipe[]>(`/users/${encodeURIComponent(userId)}/favorites`);
}

export async function addFavoriteRest(userId: string, recipeId: string): Promise<User> {
  return requestJson<User>(`/users/${encodeURIComponent(userId)}/favorites`, {
    method: 'POST',
    body: JSON.stringify({ recipeId }),
  });
}

export async function removeFavoriteRest(userId: string, recipeId: string): Promise<void> {
  const response = await fetch(
    `${API_BASE_URL}/users/${encodeURIComponent(userId)}/favorites/${encodeURIComponent(recipeId)}`,
    { method: 'DELETE' },
  );

  if (!response.ok) {
    throw new Error(`Failed to remove favorite (${response.status})`);
  }
}
