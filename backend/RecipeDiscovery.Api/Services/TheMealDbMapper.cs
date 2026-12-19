using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

public static class TheMealDbMapper
{
    public static Recipe Map(MealDbMeal meal)
    {
        var ingredients = meal
            .EnumerateIngredientPairs()
            .Where(pair => !string.IsNullOrWhiteSpace(pair.Ingredient))
            .Select(pair => new Ingredient(
                pair.Ingredient!.Trim(),
                string.IsNullOrWhiteSpace(pair.Measure) ? "to taste" : pair.Measure!.Trim()))
            .ToList();

        var instructions = NormalizeWhitespace(meal.StrInstructions);
        var prepTimeMinutes = EstimatePrepTime(ingredients.Count, instructions.Length);
        var difficulty = EstimateDifficulty(ingredients.Count, prepTimeMinutes);
        var cuisine = string.IsNullOrWhiteSpace(meal.StrArea) ? "International" : meal.StrArea.Trim();
        var category = string.IsNullOrWhiteSpace(meal.StrCategory) ? "General" : meal.StrCategory.Trim();

        return new Recipe
        {
            Id = meal.IdMeal?.Trim() ?? Guid.NewGuid().ToString("N"),
            Name = meal.StrMeal?.Trim() ?? "Untitled Recipe",
            Description = BuildDescription(cuisine, category, instructions),
            Ingredients = ingredients,
            Cuisine = cuisine,
            PrepTimeMinutes = prepTimeMinutes,
            Difficulty = difficulty,
            Category = category,
            ImageUrl = string.IsNullOrWhiteSpace(meal.StrMealThumb) ? null : meal.StrMealThumb.Trim(),
            Instructions = string.IsNullOrWhiteSpace(instructions) ? null : instructions,
            SourceUrl = string.IsNullOrWhiteSpace(meal.StrSource) ? null : meal.StrSource.Trim(),
            YoutubeUrl = string.IsNullOrWhiteSpace(meal.StrYoutube) ? null : meal.StrYoutube.Trim()
        };
    }

    private static string BuildDescription(string cuisine, string category, string instructions)
    {
        if (string.IsNullOrWhiteSpace(instructions))
        {
            return $"A flavorful {cuisine} {category.ToLowerInvariant()} dish crafted with fresh, pantry-friendly ingredients.";
        }

        var sentenceEnd = instructions.IndexOfAny(['.', '!', '?']);
        var firstSentence = sentenceEnd > 0 ? instructions[..(sentenceEnd + 1)] : instructions;
        if (firstSentence.Length <= 155)
        {
            return firstSentence;
        }

        var truncated = firstSentence[..152].TrimEnd();
        return $"{truncated}...";
    }

    private static int EstimatePrepTime(int ingredientCount, int instructionLength)
    {
        var baseMinutes = 15 + (ingredientCount * 2) + Math.Min(35, instructionLength / 75);
        return (int)(Math.Round(baseMinutes / 5.0) * 5);
    }

    private static string EstimateDifficulty(int ingredientCount, int prepTimeMinutes) =>
        (ingredientCount, prepTimeMinutes) switch
        {
            ( <= 7, <= 30) => "Easy",
            ( >= 12, _) or (_, >= 55) => "Hard",
            _ => "Medium"
        };

    private static string NormalizeWhitespace(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return value
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Trim();
    }
}
