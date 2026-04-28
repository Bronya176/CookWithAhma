using ahma;
using System.Collections.ObjectModel;

namespace ahma
{
    public partial class RecipePage : ContentPage
    {
        private readonly RecipeApiService _apiService;
        private List<Recipe> allRecipes = new();
        public ObservableCollection<Recipe> Recipes { get; set; } = new();

        public RecipePage(RecipeApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            BindingContext = this;
            LoadRecipes();
        }

        private async void LoadRecipes()
        {
            var recipesFromApi = await _apiService.GetRecipesAsync();
            Recipes.Clear();
            foreach (var recipe in recipesFromApi)
            {
                Recipes.Add(recipe);
            }
        }
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchTerm = e.NewTextValue.ToLower();
            var filtered = allRecipes
                .Where(r => r.Name?.ToLower().Contains(searchTerm) == true)
                .ToList();

            Recipes.Clear();
            foreach (var recipe in filtered)
                Recipes.Add(recipe);
        }

        private async void OnRecipeSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0) return;

            var selectedRecipe = e.CurrentSelection.FirstOrDefault() as Recipe;
            if (selectedRecipe != null)
            {
                await Navigation.PushAsync(new RecipeDetailPage(selectedRecipe));
            }

            ((CollectionView)sender).SelectedItem = null; // Deselect
        }
    }
}