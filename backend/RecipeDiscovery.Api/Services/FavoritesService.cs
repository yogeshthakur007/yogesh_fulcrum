using System.Collections.Concurrent;
using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

/// <summary>
/// Thread-safe in-memory store implementing segregated read/write interfaces (ISP).
/// Seeded with user "1" so the demo client can immediately browse and save favorites.
/// </summary>
public sealed class FavoritesService : IFavoritesService, IUserReader, IFavoritesReader, IFavoritesWriter
{
    private sealed class UserRecord
    {
        public required string Id { get; init; }
        public required string Username { get; init; }
        public Lock SyncRoot { get; } = new();
        public List<string> Favorites { get; } = [];
    }

    private readonly ConcurrentDictionary<string, UserRecord> _users = new(StringComparer.OrdinalIgnoreCase);

    public FavoritesService()
    {
        var defaultUser = new UserRecord
        {
            Id = "1",
            Username = "chef_alex"
        };
        defaultUser.Favorites.Add("52771");
        _users[defaultUser.Id] = defaultUser;
    }

    public User? GetUser(string userId) =>
        _users.TryGetValue(userId.Trim(), out var record) ? ToUser(record) : null;

    public IReadOnlyList<string>? GetFavoriteIds(string userId)
    {
        if (!_users.TryGetValue(userId.Trim(), out var record))
        {
            return null;
        }

        lock (record.SyncRoot)
        {
            return record.Favorites.ToList();
        }
    }

    public User? AddFavorite(string userId, string recipeId)
    {
        if (!_users.TryGetValue(userId.Trim(), out var record))
        {
            return null;
        }

        var normalizedRecipeId = recipeId.Trim();
        lock (record.SyncRoot)
        {
            if (!record.Favorites.Contains(normalizedRecipeId, StringComparer.OrdinalIgnoreCase))
            {
                record.Favorites.Add(normalizedRecipeId);
            }
        }

        return ToUser(record);
    }

    public User? RemoveFavorite(string userId, string recipeId)
    {
        if (!_users.TryGetValue(userId.Trim(), out var record))
        {
            return null;
        }

        var normalizedRecipeId = recipeId.Trim();
        lock (record.SyncRoot)
        {
            record.Favorites.RemoveAll(id => string.Equals(id, normalizedRecipeId, StringComparison.OrdinalIgnoreCase));
        }

        return ToUser(record);
    }

    private static User ToUser(UserRecord record)
    {
        lock (record.SyncRoot)
        {
            return new User
            {
                Id = record.Id,
                Username = record.Username,
                FavoriteRecipeIds = record.Favorites.ToList()
            };
        }
    }
}
