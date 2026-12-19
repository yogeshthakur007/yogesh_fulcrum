export interface Ingredient {
  name: string;
  measure: string;
}

export interface Nutrition {
  calories: number;
  protein: number;
  carbohydrates: number;
  fat: number;
  fiber: number;
  source: string;
}

export interface Recipe {
  id: string;
  name: string;
  description: string;
  ingredients: Ingredient[];
  cuisine: string;
  prepTimeMinutes: number;
  difficulty: string;
  category: string;
  imageUrl?: string | null;
  instructions?: string | null;
  sourceUrl?: string | null;
  youtubeUrl?: string | null;
  nutrition?: Nutrition | null;
  isFavorite?: boolean;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface RecipeQueryParams {
  cuisine?: string;
  ingredient?: string;
  search?: string;
  sortBy?: 'name' | 'prepTime' | 'cuisine' | 'difficulty';
  sortOrder?: 'asc' | 'desc';
  page?: number;
  pageSize?: number;
}

export interface User {
  id: string;
  username: string;
  favoriteRecipeIds: string[];
}
