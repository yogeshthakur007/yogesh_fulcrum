export const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL?.replace(/\/$/, '') ?? 'http://localhost:5000';

export const GRAPHQL_ENDPOINT = `${API_BASE_URL}/graphql`;

/** Hardcoded demo user seeded in the backend store. */
export const CURRENT_USER_ID = '1';
