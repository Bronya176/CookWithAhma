using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ahma
{
    public class RecipeApiService
    {
        private readonly HttpClient _httpClient = new();

        public async Task<List<Recipe>> GetRecipesAsync()
        {
            string url = "https://www.themealdb.com/api/json/v1/1/search.php?f=a"; // Get meals starting with 'a'
            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<RecipeApiResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return result?.Meals ?? new List<Recipe>();
            }

            return new List<Recipe>();
        }
    }

    public class RecipeApiResponse
    {
        public List<Recipe> Meals { get; set; }
    }

    public class Recipe
    {
        public string Name => StrMeal;
        public string Category => StrCategory;
        public string Steps => StrInstructions;
        public string Ingredients => $"{StrIngredient1}, {StrIngredient2}, {StrIngredient3}";
        public string Tips => "Try it with Ahma’s secret sauce!";
        public string Image => StrMealThumb;

        // Raw API fields
        public string StrMeal { get; set; }
        public string StrCategory { get; set; }
        public string StrInstructions { get; set; }
        public string StrIngredient1 { get; set; }
        public string StrIngredient2 { get; set; }
        public string StrIngredient3 { get; set; }
        public string StrMealThumb { get; set; }
    }
}
