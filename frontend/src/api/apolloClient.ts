import { ApolloClient, HttpLink, InMemoryCache, gql } from '@apollo/client';
import { GRAPHQL_ENDPOINT } from '../config';

export const apolloClient = new ApolloClient({
  link: new HttpLink({ uri: GRAPHQL_ENDPOINT }),
  cache: new InMemoryCache(),
});

export const GET_RECIPE_DETAILS = gql`
  query GetRecipeDetails($id: ID!, $userId: String!) {
    recipe(id: $id) {
      id
      name
      description
      cuisine
      category
      prepTimeMinutes
      difficulty
      imageUrl
      instructions
      sourceUrl
      youtubeUrl
      isFavorite(userId: $userId)
      ingredients {
        name
        measure
      }
      nutrition {
        calories
        protein
        carbohydrates
        fat
        fiber
        source
      }
    }
  }
`;

export const GET_FAVORITE_RECIPES = gql`
  query GetFavoriteRecipes($userId: ID!) {
    favoriteRecipes(userId: $userId) {
      id
      name
      description
      cuisine
      category
      prepTimeMinutes
      difficulty
      imageUrl
      ingredients {
        name
        measure
      }
      nutrition {
        calories
        protein
        carbohydrates
        fat
        fiber
        source
      }
    }
  }
`;

export const ADD_FAVORITE = gql`
  mutation AddFavorite($userId: ID!, $recipeId: ID!) {
    addFavorite(userId: $userId, recipeId: $recipeId) {
      success
      message
      user {
        id
        favoriteRecipeIds
      }
      recipe {
        id
        name
      }
    }
  }
`;

export const REMOVE_FAVORITE = gql`
  mutation RemoveFavorite($userId: ID!, $recipeId: ID!) {
    removeFavorite(userId: $userId, recipeId: $recipeId) {
      success
      message
      user {
        id
        favoriteRecipeIds
      }
    }
  }
`;
