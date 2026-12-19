using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Data;

/// <summary>
/// Curated fallback recipes mirroring authentic TheMealDB meal IDs so the API
/// remains functional if TheMealDB is unreachable or rate-limited.
/// </summary>
public static class FallbackRecipes
{
    public static IReadOnlyList<Recipe> All { get; } =
    [
        new Recipe
        {
            Id = "52771",
            Name = "Spicy Arrabiata Penne",
            Description = "Classic Roman penne tossed in a garlicky, fiery tomato sauce finished with fresh basil and Parmigiano-Reggiano.",
            Cuisine = "Italian",
            Category = "Vegetarian",
            PrepTimeMinutes = 25,
            Difficulty = "Easy",
            ImageUrl = "https://www.themealdb.com/images/media/meals/ustsqw1468250014.jpg",
            Instructions = "Bring a large pot of salted water to a boil and cook penne until al dente. Heat olive oil in a skillet, gently saute minced garlic and crushed red chili flakes until fragrant. Pour in crushed San Marzano tomatoes, simmer 12 minutes, season with salt, and toss with drained pasta and torn basil leaves. Serve warm with grated Parmigiano-Reggiano.",
            Ingredients =
            [
                new("Penne Rigate", "1 pound"),
                new("Olive Oil", "1/4 cup"),
                new("Garlic", "3 cloves"),
                new("Chopped Tomatoes", "1 tin"),
                new("Red Chilli Flakes", "1/2 teaspoon"),
                new("Italian Seasoning", "1/2 teaspoon"),
                new("Basil", "6 leaves"),
                new("Parmigiano-Reggiano", "spinkling")
            ]
        },
        new Recipe
        {
            Id = "52772",
            Name = "Teriyaki Chicken Casserole",
            Description = "Tender baked chicken glazed in a glossy homemade soy-ginger teriyaki sauce over fluffy jasmine rice and steamed vegetables.",
            Cuisine = "Japanese",
            Category = "Chicken",
            PrepTimeMinutes = 45,
            Difficulty = "Medium",
            ImageUrl = "https://www.themealdb.com/images/media/meals/wvpsxx1468256321.jpg",
            Instructions = "Whisk soy sauce, water, brown sugar, minced garlic, and grated ginger in a saucepan; thicken with a cornstarch slurry until glossy. Layer bite-sized chicken, cooked rice, and blanched broccoli in a baking dish. Pour teriyaki sauce over the top and bake at 190°C for 30 minutes until bubbling and caramelized.",
            Ingredients =
            [
                new("Soy Sauce", "3/4 cup"),
                new("Water", "1/2 cup"),
                new("Brown Sugar", "1/4 cup"),
                new("Ground Ginger", "1/2 teaspoon"),
                new("Garlic", "1/2 teaspoon"),
                new("Cornstarch", "4 Tablespoons"),
                new("Chicken Breasts", "2"),
                new("Rice", "1 cup")
            ]
        },
        new Recipe
        {
            Id = "52807",
            Name = "Baingan Bharta",
            Description = "Smoky roasted eggplant mashed and simmered with caramelized onions, tomatoes, ginger, garlic, and warm Indian spices.",
            Cuisine = "Indian",
            Category = "Vegetarian",
            PrepTimeMinutes = 40,
            Difficulty = "Medium",
            ImageUrl = "https://www.themealdb.com/images/media/meals/urtpqw1487341253.jpg",
            Instructions = "Char whole eggplants over an open flame or under a hot broiler until blistered and completely soft. Peel off the charred skin and mash the flesh. Saute cumin seeds, finely diced onions, ginger, garlic, and green chilies in oil. Add chopped tomatoes, turmeric, and garam masala, cook until rich, then fold in the smoky eggplant and simmer 10 minutes. Finish with fresh cilantro.",
            Ingredients =
            [
                new("Eggplant", "2 large"),
                new("Onion", "1 large"),
                new("Tomatoes", "2 medium"),
                new("Garlic", "4 cloves"),
                new("Ginger", "1 tbsp"),
                new("Cumin Seeds", "1 tsp"),
                new("Garam Masala", "1 tsp"),
                new("Coriander Leaves", "1/4 cup")
            ]
        },
        new Recipe
        {
            Id = "52806",
            Name = "Tandoori Chicken",
            Description = "Succulent bone-in chicken marinated overnight in tangy spiced yogurt and roasted until lightly charred and aromatic.",
            Cuisine = "Indian",
            Category = "Chicken",
            PrepTimeMinutes = 50,
            Difficulty = "Medium",
            ImageUrl = "https://www.themealdb.com/images/media/meals/qptpvt1487339892.jpg",
            Instructions = "Score chicken thighs and legs deeply. Whisk thick yogurt with lemon juice, garlic-ginger paste, paprika, cumin, coriander, turmeric, and garam masala. Coat chicken thoroughly and marinate at least 4 hours. Roast at 220°C for 30 minutes, basting with melted butter, then broil 3 minutes for smoky edges.",
            Ingredients =
            [
                new("Chicken Legs", "8"),
                new("Plain Yogurt", "1 cup"),
                new("Lemon Juice", "2 tbsp"),
                new("Garlic", "5 cloves"),
                new("Ginger", "2 tbsp"),
                new("Paprika", "1 tbsp"),
                new("Garam Masala", "1 tbsp"),
                new("Butter", "2 tbsp")
            ]
        },
        new Recipe
        {
            Id = "52951",
            Name = "General Tso's Chicken",
            Description = "Crisp bite-sized chicken glazed in a vibrant sweet, tangy, and mildly spicy sesame-garlic sauce.",
            Cuisine = "Chinese",
            Category = "Chicken",
            PrepTimeMinutes = 35,
            Difficulty = "Medium",
            ImageUrl = "https://www.themealdb.com/images/media/meals/1529444113.jpg",
            Instructions = "Toss diced chicken thighs in egg white and cornstarch, then fry until golden and crisp. Simmer soy sauce, rice vinegar, chicken broth, sugar, ginger, garlic, and dried chilies with a cornstarch slurry until glossy. Toss fried chicken through the sauce and scatter sliced scallions and toasted sesame seeds.",
            Ingredients =
            [
                new("Chicken Thighs", "600g"),
                new("Cornstarch", "1/2 cup"),
                new("Soy Sauce", "3 tbsp"),
                new("Rice Vinegar", "2 tbsp"),
                new("Brown Sugar", "3 tbsp"),
                new("Garlic", "4 cloves"),
                new("Ginger", "1 tbsp"),
                new("Sesame Seeds", "1 tbsp")
            ]
        },
        new Recipe
        {
            Id = "52819",
            Name = "Cajun Spiced Fish Tacos",
            Description = "Flaky blackened white fish nestled in charred corn tortillas with zesty lime slaw and creamy avocado.",
            Cuisine = "Mexican",
            Category = "Seafood",
            PrepTimeMinutes = 25,
            Difficulty = "Easy",
            ImageUrl = "https://www.themealdb.com/images/media/meals/uvuyxu1503067369.jpg",
            Instructions = "Coat white fish fillets in paprika, cumin, oregano, garlic powder, salt, and pepper. Sear in a hot skillet 3 minutes per side until flaky. Toss shredded cabbage with lime juice, olive oil, and cilantro. Warm corn tortillas and assemble with fish, crunchy slaw, and sliced avocado.",
            Ingredients =
            [
                new("White Fish", "450g"),
                new("Corn Tortillas", "8"),
                new("Cabbage", "2 cups"),
                new("Avocado", "1 large"),
                new("Lime", "2"),
                new("Paprika", "1 tbsp"),
                new("Cumin", "1 tsp"),
                new("Coriander Leaves", "1/2 cup")
            ]
        },
        new Recipe
        {
            Id = "52874",
            Name = "Margherita Rustic Pizza",
            Description = "Airy blistered Neapolitan-style crust topped with bright crushed tomatoes, fresh mozzarella, and fragrant sweet basil.",
            Cuisine = "Italian",
            Category = "Vegetarian",
            PrepTimeMinutes = 35,
            Difficulty = "Medium",
            ImageUrl = "https://www.themealdb.com/images/media/meals/x0lk931587671540.jpg",
            Instructions = "Stretch rested pizza dough into a thin 12-inch circle on a floured peel. Spread salted crushed San Marzano tomatoes evenly, dot with torn fresh mozzarella, drizzle with extra-virgin olive oil, and bake on a preheated steel at 250°C for 8–10 minutes until puffed and blistered. Finish with fresh basil.",
            Ingredients =
            [
                new("Bread Flour", "250g"),
                new("Mozzarella", "150g"),
                new("Chopped Tomatoes", "1 cup"),
                new("Olive Oil", "2 tbsp"),
                new("Basil", "10 leaves"),
                new("Sea Salt", "1 tsp")
            ]
        },
        new Recipe
        {
            Id = "52809",
            Name = "Thai Green Curry",
            Description = "Velvety coconut milk curry perfumed with lemongrass, green chili paste, Thai basil, and crisp seasonal vegetables.",
            Cuisine = "Thai",
            Category = "Chicken",
            PrepTimeMinutes = 30,
            Difficulty = "Easy",
            ImageUrl = "https://www.themealdb.com/images/media/meals/sstssx1487349585.jpg",
            Instructions = "Bloom green curry paste in thick coconut cream until aromatic and oils separate. Add sliced chicken and stir until coated. Pour in remaining coconut milk, bamboo shoots, bell peppers, and fish sauce. Simmer gently for 12 minutes, balance with palm sugar and lime juice, and stir in Thai basil leaves.",
            Ingredients =
            [
                new("Chicken Breasts", "500g"),
                new("Coconut Milk", "400ml"),
                new("Green Curry Paste", "3 tbsp"),
                new("Bell Pepper", "1 large"),
                new("Bamboo Shoots", "1/2 cup"),
                new("Fish Sauce", "1 tbsp"),
                new("Lime", "1"),
                new("Basil", "1/2 cup")
            ]
        },
        new Recipe
        {
            Id = "52928",
            Name = "French Onion Soup",
            Description = "Deeply caramelized sweet onions simmered in rich herb-infused broth and crowned with toasted baguette and melted Gruyere.",
            Cuisine = "French",
            Category = "Starter",
            PrepTimeMinutes = 60,
            Difficulty = "Hard",
            ImageUrl = "https://www.themealdb.com/images/media/meals/xvrrux1511783685.jpg",
            Instructions = "Slowly caramelize thinly sliced yellow onions in butter and olive oil over low heat for 35 minutes until mahogany brown. Deglaze with dry white wine, add fresh thyme, bay leaf, and beef broth, and simmer 20 minutes. Ladle into oven-safe crocks, top with toasted baguette slices and grated Gruyere, and broil until bubbling.",
            Ingredients =
            [
                new("Yellow Onions", "5 large"),
                new("Butter", "3 tbsp"),
                new("Beef Stock", "1.2L"),
                new("White Wine", "1/2 cup"),
                new("Gruyere Cheese", "150g"),
                new("Baguette", "4 slices"),
                new("Thyme", "4 sprigs")
            ]
        },
        new Recipe
        {
            Id = "52960",
            Name = "Salmon Avocado Poke Bowl",
            Description = "Vibrant sushi-grade salmon tossed in sesame-soy dressing over warm seasoned rice with cucumber, edamame, and avocado.",
            Cuisine = "Japanese",
            Category = "Seafood",
            PrepTimeMinutes = 20,
            Difficulty = "Easy",
            ImageUrl = "https://www.themealdb.com/images/media/meals/1548772327.jpg",
            Instructions = "Season cooked short-grain rice with rice vinegar and a pinch of sugar. Toss cubed sushi-grade salmon with soy sauce, toasted sesame oil, grated ginger, and sliced scallions. Divide rice into bowls and top neatly with salmon, diced avocado, sliced cucumber, edamame, and sesame seeds.",
            Ingredients =
            [
                new("Salmon", "300g"),
                new("Rice", "1 cup"),
                new("Avocado", "1"),
                new("Cucumber", "1/2"),
                new("Edamame", "1/2 cup"),
                new("Soy Sauce", "2 tbsp"),
                new("Sesame Oil", "1 tsp"),
                new("Sesame Seeds", "1 tbsp")
            ]
        },
        new Recipe
        {
            Id = "53013",
            Name = "Greek Lemon Herb Souvlaki",
            Description = "Juicy grilled chicken skewers marinated in olive oil, lemon zest, garlic, and oregano served with crisp cucumber tzatziki.",
            Cuisine = "Greek",
            Category = "Chicken",
            PrepTimeMinutes = 30,
            Difficulty = "Easy",
            ImageUrl = "https://www.themealdb.com/images/media/meals/0206h11699013358.jpg",
            Instructions = "Whisk olive oil, lemon juice, zest, minced garlic, dried oregano, and black pepper. Marinate cubed chicken for 30 minutes, thread onto skewers, and grill 10–12 minutes until golden with light char. Serve warm with flatbread and cool Greek yogurt-cucumber tzatziki.",
            Ingredients =
            [
                new("Chicken Breasts", "500g"),
                new("Olive Oil", "1/4 cup"),
                new("Lemon", "1 large"),
                new("Garlic", "3 cloves"),
                new("Oregano", "2 tsp"),
                new("Plain Yogurt", "1 cup"),
                new("Cucumber", "1/2"),
                new("Pita Bread", "4")
            ]
        },
        new Recipe
        {
            Id = "52844",
            Name = "Lasagne",
            Description = "Comforting layered Italian bake of slow-simmered beef ragu, velvety bechamel, tender pasta sheets, and golden melted cheese.",
            Cuisine = "Italian",
            Category = "Pasta",
            PrepTimeMinutes = 75,
            Difficulty = "Hard",
            ImageUrl = "https://www.themealdb.com/images/media/meals/wtsvxx1511296896.jpg",
            Instructions = "Brown minced beef with finely diced onion, carrot, celery, and garlic; simmer with crushed tomatoes and herbs for 30 minutes. Prepare a smooth butter-flour-milk bechamel sauce. Layer ragu, lasagne sheets, bechamel, and mozzarella in a baking dish, finish with Parmesan, and bake at 180°C for 40 minutes until deeply golden.",
            Ingredients =
            [
                new("Olive Oil", "2 tbsp"),
                new("Minced Beef", "500g"),
                new("Onion", "1 medium"),
                new("Garlic", "2 cloves"),
                new("Chopped Tomatoes", "400g"),
                new("Lasagne Sheets", "9"),
                new("Mozzarella", "150g"),
                new("Parmigiano-Reggiano", "75g"),
                new("Milk", "500ml"),
                new("Butter", "50g")
            ]
        }
    ];
}
